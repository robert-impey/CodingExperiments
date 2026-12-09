"""Unit tests for LAN LM Studio client and MCP stdio server."""

from __future__ import annotations

import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path
from unittest import mock

_SERVER_DIR = Path(__file__).resolve().parent
if str(_SERVER_DIR) not in sys.path:
    sys.path.insert(0, str(_SERVER_DIR))

import lm_client  # noqa: E402
import mcp_server  # noqa: E402


class TestLmClient(unittest.TestCase):
    def test_extract_code_block_strips_fences_and_think(self) -> None:
        raw = "<think>reasoning</think>\nHere is the code:\n```csharp\nConsole.WriteLine(1);\n```\n"
        self.assertEqual(lm_client.extract_code_block(raw), "Console.WriteLine(1);\n")

    def test_extract_code_block_preserves_plain_text(self) -> None:
        raw = "Console.WriteLine(2);"
        self.assertEqual(lm_client.extract_code_block(raw), "Console.WriteLine(2);\n")

    def test_resolve_host_aliases_and_urls(self) -> None:
        label, url, model = lm_client.resolve_host("ladice")
        self.assertEqual(label, "ladice")
        self.assertEqual(url, "http://ladice.robertimpey.com:1234/v1")
        self.assertEqual(model, "google/gemma-4-e4b")

        label2, url2, model2 = lm_client.resolve_host("qalhata", "qwen/qwen3.5-9b")
        self.assertEqual(label2, "qalhata")
        self.assertEqual(url2, "http://qalhata.robertimpey.com:1234/v1")
        self.assertEqual(model2, "qwen/qwen3.5-9b")

        label_iset, url_iset, model_iset = lm_client.resolve_host("iset")
        self.assertEqual(label_iset, "iset")
        self.assertEqual(url_iset, "http://iset.robertimpey.com:1234/v1")
        self.assertEqual(model_iset, "coder-lfm3-1.7b-qwen4-max")

        label3, url3, _ = lm_client.resolve_host("http://192.168.1.50:1234/v1/", "m1")
        self.assertEqual(url3, "http://192.168.1.50:1234/v1")

    def test_transform_file_retries_until_verify_passes(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            tmp_path = Path(tmp)
            src = tmp_path / "legacy.txt"
            dst = tmp_path / "modern.txt"
            src.write_text("old content", encoding="utf-8")

            responses = [
                {
                    "host": "ladice",
                    "model": "google/gemma-4-e4b",
                    "content": "BAD_CODE",
                    "raw_content": "BAD_CODE",
                    "usage": {"prompt_tokens": 10, "completion_tokens": 5},
                    "finish_reason": "stop",
                },
                {
                    "host": "qalhata",
                    "model": "ibm-granite-4-1-8b",
                    "content": "GOOD_CODE",
                    "raw_content": "GOOD_CODE",
                    "usage": {"prompt_tokens": 15, "completion_tokens": 6},
                    "finish_reason": "stop",
                },
            ]

            verify_py = (
                f'"{sys.executable}" -c '
                '"import pathlib, sys; sys.exit(0 if \'GOOD_CODE\' in pathlib.Path(\'modern.txt\').read_text() else 1)"'
            )

            with mock.patch.object(lm_client, "chat_completion", side_effect=responses) as mocked:
                res = lm_client.transform_file(
                    input_path=str(src),
                    output_path=str(dst),
                    instruction="Fix it",
                    host="ladice",
                    verify_cmd=verify_py,
                    verify_cwd=str(tmp_path),
                    max_attempts=2,
                    fallback_host="qalhata",
                )

            self.assertEqual(res["status"], "ok")
            self.assertTrue(res["verified"])
            self.assertEqual(res["attempts"], 2)
            self.assertEqual(res["host"], "qalhata")
            self.assertEqual(dst.read_text(encoding="utf-8"), "GOOD_CODE\n")
            self.assertEqual(mocked.call_count, 2)

    def test_in_place_transform_restores_original_on_empty_or_failure(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            target = Path(tmp) / "same.txt"
            target.write_text("ORIGINAL", encoding="utf-8")

            empty_resp = {
                "host": "iset",
                "model": "m",
                "content": "<think>only thinking</think>",
                "raw_content": "<think>only thinking</think>",
                "usage": {},
                "finish_reason": "stop",
            }
            with mock.patch.object(lm_client, "chat_completion", return_value=empty_resp):
                res = lm_client.transform_file(
                    input_path=str(target),
                    output_path=str(target),
                    instruction="Update",
                    host="iset",
                    max_attempts=1,
                )

            self.assertEqual(res["status"], "failed")
            self.assertEqual(target.read_text(encoding="utf-8"), "ORIGINAL")

    def test_batch_transform_round_robins_hosts(self) -> None:
        with tempfile.TemporaryDirectory() as tmp:
            tmp_path = Path(tmp)
            tasks = []
            for i in range(6):
                s = tmp_path / f"in_{i}.txt"
                s.write_text(f"input {i}", encoding="utf-8")
                tasks.append(
                    {
                        "input_path": str(s),
                        "output_path": str(tmp_path / f"out_{i}.txt"),
                        "instruction": "Convert",
                        "host": "auto",
                    }
                )

            seen_hosts: list[str] = []

            def fake_chat(messages, host="ladice", **kwargs):  # type: ignore[no-untyped-def]
                seen_hosts.append(host)
                return {
                    "host": host,
                    "model": "m",
                    "content": "done",
                    "raw_content": "done",
                    "usage": {},
                    "finish_reason": "stop",
                }

            with mock.patch.object(lm_client, "chat_completion", side_effect=fake_chat):
                summary = lm_client.batch_transform(tasks, max_workers=3)

            self.assertEqual(summary["total"], 6)
            self.assertEqual(summary["ok"], 6)
            self.assertEqual(summary["failed"], 0)
            self.assertEqual(
                sorted(seen_hosts),
                ["iset", "iset", "ladice", "ladice", "qalhata", "qalhata"],
            )


class TestMcpServer(unittest.TestCase):
    def test_stdio_protocol_handshake_and_tools_list(self) -> None:
        requests = [
            {"jsonrpc": "2.0", "id": 1, "method": "initialize", "params": {"protocolVersion": "2025-03-26"}},
            {"jsonrpc": "2.0", "method": "notifications/initialized"},
            {"jsonrpc": "2.0", "id": 2, "method": "ping"},
            {"jsonrpc": "2.0", "id": 3, "method": "tools/list"},
            {"jsonrpc": "2.0", "id": 4, "method": "unknown/method"},
        ]
        stdin_payload = "\n".join(json.dumps(r) for r in requests) + "\n"
        proc = subprocess.run(
            [sys.executable, "-u", str(_SERVER_DIR / "mcp_server.py")],
            input=stdin_payload,
            capture_output=True,
            text=True,
            encoding="utf-8",
            check=True,
            timeout=10,
        )
        lines = [json.loads(line) for line in proc.stdout.strip().splitlines() if line.strip()]
        self.assertEqual([msg["id"] for msg in lines], [1, 2, 3, 4])
        self.assertEqual(lines[0]["result"]["protocolVersion"], "2025-03-26")
        self.assertEqual(lines[1]["result"], {})
        tool_names = [t["name"] for t in lines[2]["result"]["tools"]]
        self.assertEqual(
            tool_names,
            ["lan_list_models", "lan_ask", "lan_transform_file", "lan_batch_transform"],
        )
        self.assertEqual(lines[3]["error"]["code"], -32601)

    def test_handle_message_tool_error_returns_is_error(self) -> None:
        resp = mcp_server.handle_message(
            {
                "jsonrpc": "2.0",
                "id": 9,
                "method": "tools/call",
                "params": {"name": "no_such_tool", "arguments": {}},
            }
        )
        assert resp is not None
        self.assertTrue(resp["result"]["isError"])


if __name__ == "__main__":
    unittest.main()
