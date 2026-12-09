"""Zero-dependency MCP stdio server exposing LAN LM Studio hosts to Antigravity."""

from __future__ import annotations

import json
import sys
import traceback
from pathlib import Path
from typing import Any

# Ensure sibling module import works regardless of working directory.
_SERVER_DIR = Path(__file__).resolve().parent
if str(_SERVER_DIR) not in sys.path:
    sys.path.insert(0, str(_SERVER_DIR))

import lm_client  # noqa: E402

SUPPORTED_PROTOCOL_VERSIONS = ("2025-03-26", "2024-11-05")

TOOLS: list[dict[str, Any]] = [
    {
        "name": "lan_list_models",
        "description": (
            "List available and loaded models on your LAN LM Studio hosts "
            "(ladice: google/gemma-4-e4b, qalhata: ibm-granite-4-1-8b, iset: coder-lfm3-1.7b-qwen4-max)."
        ),
        "inputSchema": {
            "type": "object",
            "properties": {
                "host": {
                    "type": "string",
                    "description": "Host alias ('all', 'ladice', 'qalhata', 'iset') or http(s)://.../v1 URL.",
                    "default": "all",
                }
            },
        },
    },
    {
        "name": "lan_ask",
        "description": (
            "Send a prompt to a LAN LM Studio model (ladice, qalhata, or iset) for analysis, "
            "summarization, code review, or drafting without spending cloud tokens on generation."
        ),
        "inputSchema": {
            "type": "object",
            "properties": {
                "prompt": {"type": "string", "description": "User prompt to send."},
                "host": {
                    "type": "string",
                    "description": "Target host ('ladice', 'qalhata', 'iset', or URL). Default: 'ladice'.",
                    "default": "ladice",
                },
                "model": {
                    "type": "string",
                    "description": "Optional model ID override. Leave empty to use the host's preloaded model.",
                    "default": "",
                },
                "system": {"type": "string", "description": "Optional system prompt.", "default": ""},
                "temperature": {"type": "number", "default": 0.2},
                "max_tokens": {"type": "integer", "default": 4096},
            },
            "required": ["prompt"],
        },
    },
    {
        "name": "lan_transform_file",
        "description": (
            "Low-cloud-cost file modernization: reads input_path locally, runs the transformation "
            "on ladice, qalhata, or iset, writes output_path locally, and optionally runs verify_cmd "
            "(e.g., 'dotnet build') with automatic local error-fix retries. Returns only a compact summary."
        ),
        "inputSchema": {
            "type": "object",
            "properties": {
                "input_path": {"type": "string", "description": "Path to the source/legacy file."},
                "output_path": {"type": "string", "description": "Path to write the modernized file."},
                "instruction": {"type": "string", "description": "Transformation/modernization instructions."},
                "host": {
                    "type": "string",
                    "description": "Target host ('ladice', 'qalhata', 'iset', or URL). Default: 'ladice'.",
                    "default": "ladice",
                },
                "model": {"type": "string", "description": "Optional model ID override.", "default": ""},
                "system": {"type": "string", "description": "Optional system prompt.", "default": ""},
                "verify_cmd": {
                    "type": "string",
                    "description": "Optional verification command (e.g., 'dotnet build path/to/Proj.csproj').",
                    "default": "",
                },
                "verify_cwd": {
                    "type": "string",
                    "description": "Working directory for verify_cmd. Defaults to output_path's parent.",
                    "default": "",
                },
                "max_attempts": {
                    "type": "integer",
                    "description": "Max generation+verify attempts on failure. Default: 3.",
                    "default": 3,
                },
                "fallback_host": {
                    "type": "string",
                    "description": "Optional host to escalate to on the final retry (e.g., 'qalhata').",
                    "default": "",
                },
                "fallback_model": {
                    "type": "string",
                    "description": "Optional model override for the fallback retry (prefer leaving empty to use fallback_host's preloaded model).",
                    "default": "",
                },
                "extract_code": {
                    "type": "boolean",
                    "description": "Extract fenced code block if present. Default: true.",
                    "default": True,
                },
                "temperature": {"type": "number", "default": 0.1},
                "max_tokens": {"type": "integer", "default": 8192},
            },
            "required": ["input_path", "output_path", "instruction"],
        },
    },
    {
        "name": "lan_batch_transform",
        "description": (
            "Run multiple lan_transform_file tasks concurrently across ladice, qalhata, and iset "
            "(host='auto' round-robins across hosts; each host has 4 slots). "
            "Ideal for overnight/low-cloud-cost legacy code migration."
        ),
        "inputSchema": {
            "type": "object",
            "properties": {
                "tasks": {
                    "type": "array",
                    "description": "List of task objects matching lan_transform_file parameters (host defaults to 'auto').",
                    "items": {"type": "object"},
                },
                "max_workers": {
                    "type": "integer",
                    "description": "Concurrent worker threads across hosts (1-12). Default: 6.",
                    "default": 6,
                },
                "continue_on_error": {"type": "boolean", "default": True},
            },
            "required": ["tasks"],
        },
    },
]


def _call_tool(name: str, arguments: dict[str, Any]) -> Any:
    if name == "lan_list_models":
        return lm_client.list_models(host=arguments.get("host", "all"))
    if name == "lan_ask":
        return lm_client.ask(
            prompt=arguments["prompt"],
            host=arguments.get("host", "ladice"),
            model=arguments.get("model", ""),
            system=arguments.get("system", ""),
            temperature=float(arguments.get("temperature", 0.2)),
            max_tokens=int(arguments.get("max_tokens", 4096)),
        )
    if name == "lan_transform_file":
        return lm_client.transform_file(
            input_path=arguments["input_path"],
            output_path=arguments["output_path"],
            instruction=arguments["instruction"],
            host=arguments.get("host", "ladice"),
            model=arguments.get("model", ""),
            system=arguments.get("system", ""),
            verify_cmd=arguments.get("verify_cmd", ""),
            verify_cwd=arguments.get("verify_cwd", ""),
            max_attempts=int(arguments.get("max_attempts", 3)),
            fallback_host=arguments.get("fallback_host", ""),
            fallback_model=arguments.get("fallback_model", ""),
            extract_code=bool(arguments.get("extract_code", True)),
            temperature=float(arguments.get("temperature", 0.1)),
            max_tokens=int(arguments.get("max_tokens", 8192)),
        )
    if name == "lan_batch_transform":
        return lm_client.batch_transform(
            tasks=arguments["tasks"],
            max_workers=int(arguments.get("max_workers", 4)),
            continue_on_error=bool(arguments.get("continue_on_error", True)),
        )
    raise ValueError(f"Unknown tool: {name}")


def handle_message(msg: dict[str, Any]) -> dict[str, Any] | None:
    """Process one JSON-RPC 2.0 message and return a response dict (or None for notifications)."""
    method = msg.get("method")
    msg_id = msg.get("id")
    params = msg.get("params") or {}

    if msg_id is None:
        return None

    if method == "initialize":
        requested = params.get("protocolVersion")
        version = (
            requested
            if requested in SUPPORTED_PROTOCOL_VERSIONS
            else SUPPORTED_PROTOCOL_VERSIONS[0]
        )
        return {
            "jsonrpc": "2.0",
            "id": msg_id,
            "result": {
                "protocolVersion": version,
                "capabilities": {"tools": {}},
                "serverInfo": {"name": "lan-llm-delegate", "version": "0.1.0"},
            },
        }

    if method == "ping":
        return {"jsonrpc": "2.0", "id": msg_id, "result": {}}

    if method == "tools/list":
        return {"jsonrpc": "2.0", "id": msg_id, "result": {"tools": TOOLS}}

    if method == "tools/call":
        tool_name = params.get("name", "")
        arguments = params.get("arguments") or {}
        try:
            result = _call_tool(tool_name, arguments)
            return {
                "jsonrpc": "2.0",
                "id": msg_id,
                "result": {
                    "content": [{"type": "text", "text": json.dumps(result, indent=2)}],
                    "isError": False,
                },
            }
        except Exception as exc:  # noqa: BLE001 - return MCP tool error payload
            return {
                "jsonrpc": "2.0",
                "id": msg_id,
                "result": {
                    "content": [{"type": "text", "text": f"Error: {exc}"}],
                    "isError": True,
                },
            }

    return {
        "jsonrpc": "2.0",
        "id": msg_id,
        "error": {"code": -32601, "message": f"Method not found: {method}"},
    }


def main() -> int:
    if hasattr(sys.stdin, "reconfigure"):
        sys.stdin.reconfigure(encoding="utf-8")
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", newline="\n")

    for raw_line in sys.stdin:
        line = raw_line.strip()
        if not line:
            continue
        try:
            msg = json.loads(line)
        except json.JSONDecodeError as exc:
            err = {
                "jsonrpc": "2.0",
                "id": None,
                "error": {"code": -32700, "message": f"Parse error: {exc}"},
            }
            sys.stdout.write(json.dumps(err) + "\n")
            sys.stdout.flush()
            continue

        try:
            response = handle_message(msg)
        except Exception as exc:  # noqa: BLE001 - keep server alive on unexpected errors
            traceback.print_exc(file=sys.stderr)
            response = (
                {
                    "jsonrpc": "2.0",
                    "id": msg.get("id"),
                    "error": {"code": -32603, "message": f"Internal error: {exc}"},
                }
                if msg.get("id") is not None
                else None
            )

        if response is not None:
            sys.stdout.write(json.dumps(response) + "\n")
            sys.stdout.flush()
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
