"""Zero-dependency client and local workflow runner for LAN LM Studio servers."""

from __future__ import annotations

import concurrent.futures
import json
import os
import re
import subprocess
import threading
import urllib.error
import urllib.request
from pathlib import Path
from typing import Any

DEFAULT_HOSTS: dict[str, dict[str, Any]] = {
    "ladice": {
        "base_url": "http://ladice.robertimpey.com:1234/v1",
        "default_model": "google/gemma-4-e4b",
        "slots": 4,
        "ctx": 32768,
    },
    "qalhata": {
        "base_url": "http://qalhata.robertimpey.com:1234/v1",
        "default_model": "ibm-granite-4-1-8b",
        "slots": 4,
        "ctx": 32768,
    },
    "iset": {
        "base_url": "http://iset.robertimpey.com:1234/v1",
        "default_model": "coder-lfm3-1.7b-qwen4-max",
        "slots": 4,
        "ctx": 262144,
    },
}

_THINK_RE = re.compile(r"<think>.*?</think>", re.DOTALL | re.IGNORECASE)
_FENCE_BLOCK_RE = re.compile(r"```[^\n]*\n(.*?)```", re.DOTALL)
_VERIFY_LOCKS: dict[str, threading.Lock] = {}
_VERIFY_LOCKS_GUARD = threading.Lock()


def get_hosts() -> dict[str, dict[str, Any]]:
    """Return configured LAN LM Studio hosts, honoring LAN_LLM_HOSTS_JSON if set."""
    raw = os.environ.get("LAN_LLM_HOSTS_JSON", "").strip()
    if not raw:
        return {k: dict(v) for k, v in DEFAULT_HOSTS.items()}
    parsed = json.loads(raw)
    if not isinstance(parsed, dict):
        raise ValueError("LAN_LLM_HOSTS_JSON must decode to a JSON object.")
    return parsed


def resolve_host(host: str, model: str = "") -> tuple[str, str, str]:
    """Resolve a host alias or URL to (host_label, base_url, model_id)."""
    hosts = get_hosts()
    key = (host or "ladice").strip()
    if key in hosts:
        cfg = hosts[key]
        base_url = str(cfg["base_url"]).rstrip("/")
        resolved_model = (model or str(cfg.get("default_model", ""))).strip()
        return key, base_url, resolved_model
    if key.startswith(("http://", "https://")):
        return key, key.rstrip("/"), model.strip()
    available = ", ".join(sorted(hosts.keys()))
    raise ValueError(f"Unknown host '{host}'. Known hosts: {available} (or pass an http(s):// URL).")


def _get_verify_lock(key: str) -> threading.Lock:
    with _VERIFY_LOCKS_GUARD:
        lock = _VERIFY_LOCKS.get(key)
        if lock is None:
            lock = threading.Lock()
            _VERIFY_LOCKS[key] = lock
        return lock


def _http_json(
    url: str,
    payload: dict[str, Any] | None = None,
    timeout_seconds: float = 600.0,
) -> dict[str, Any]:
    headers = {"Accept": "application/json"}
    data: bytes | None = None
    method = "GET"
    if payload is not None:
        method = "POST"
        headers["Content-Type"] = "application/json"
        data = json.dumps(payload).encode("utf-8")

    req = urllib.request.Request(url, data=data, headers=headers, method=method)
    try:
        with urllib.request.urlopen(req, timeout=timeout_seconds) as resp:
            body = resp.read().decode("utf-8", errors="replace")
            return json.loads(body)
    except urllib.error.HTTPError as exc:
        err_body = exc.read().decode("utf-8", errors="replace") if exc.fp else ""
        raise RuntimeError(f"HTTP {exc.code} from {url}: {err_body[:1000]}") from exc
    except urllib.error.URLError as exc:
        raise RuntimeError(f"Connection error to {url}: {exc.reason}") from exc


def list_models(host: str = "all", timeout_seconds: float = 10.0) -> dict[str, Any]:
    """Query /v1/models on one or all configured LAN LM Studio hosts."""
    hosts = get_hosts()
    targets = list(hosts.keys()) if host in ("", "all") else [host]
    results: dict[str, Any] = {}
    for target in targets:
        label, base_url, default_model = resolve_host(target)
        try:
            data = _http_json(f"{base_url}/models", timeout_seconds=timeout_seconds)
            models = [m.get("id") for m in data.get("data", []) if isinstance(m, dict)]
            results[label] = {
                "ok": True,
                "base_url": base_url,
                "default_model": default_model,
                "models": models,
            }
        except Exception as exc:  # noqa: BLE001 - report per-host availability cleanly
            results[label] = {
                "ok": False,
                "base_url": base_url,
                "default_model": default_model,
                "error": str(exc),
            }
    return results


def strip_think_blocks(text: str) -> str:
    """Remove <think>...</think> reasoning blocks if a model emits them."""
    return _THINK_RE.sub("", text).strip()


def extract_code_block(text: str) -> str:
    """Extract the primary code block from an LLM reply, or return cleaned text."""
    cleaned = strip_think_blocks(text)
    lines = cleaned.splitlines()
    if len(lines) >= 2 and lines[0].lstrip().startswith("```") and lines[-1].strip() == "```":
        return "\n".join(lines[1:-1]).rstrip() + "\n"

    matches = _FENCE_BLOCK_RE.findall(cleaned)
    if matches:
        best = max(matches, key=len)
        return best.rstrip() + "\n"

    return cleaned.rstrip() + ("\n" if cleaned else "")


def chat_completion(
    messages: list[dict[str, str]],
    host: str = "ladice",
    model: str = "",
    temperature: float = 0.2,
    max_tokens: int = 8192,
    timeout_seconds: float = 600.0,
) -> dict[str, Any]:
    """Send a chat completion request to an OpenAI-compatible LM Studio host."""
    label, base_url, resolved_model = resolve_host(host, model)
    payload: dict[str, Any] = {
        "messages": messages,
        "temperature": temperature,
        "max_tokens": max_tokens,
        "stream": False,
    }
    if resolved_model:
        payload["model"] = resolved_model

    resp = _http_json(
        f"{base_url}/chat/completions",
        payload=payload,
        timeout_seconds=timeout_seconds,
    )
    choices = resp.get("choices") or []
    if not choices:
        raise RuntimeError(f"Empty choices in response from {label}: {resp}")

    content = choices[0].get("message", {}).get("content", "")
    return {
        "host": label,
        "model": resp.get("model", resolved_model),
        "content": strip_think_blocks(content),
        "raw_content": content,
        "usage": resp.get("usage", {}),
        "finish_reason": choices[0].get("finish_reason"),
    }


def ask(
    prompt: str,
    host: str = "ladice",
    model: str = "",
    system: str = "",
    temperature: float = 0.2,
    max_tokens: int = 4096,
    timeout_seconds: float = 600.0,
) -> dict[str, Any]:
    """Send a single-turn prompt to a LAN LM Studio host."""
    messages: list[dict[str, str]] = []
    if system.strip():
        messages.append({"role": "system", "content": system.strip()})
    messages.append({"role": "user", "content": prompt})
    return chat_completion(
        messages=messages,
        host=host,
        model=model,
        temperature=temperature,
        max_tokens=max_tokens,
        timeout_seconds=timeout_seconds,
    )


def _run_verify(cmd: str, cwd: Path, timeout_seconds: float = 180.0) -> tuple[int, str]:
    lock = _get_verify_lock(str(cwd.resolve()))
    with lock:
        proc = subprocess.run(
            cmd,
            shell=True,
            cwd=str(cwd),
            capture_output=True,
            text=True,
            encoding="utf-8",
            errors="replace",
            timeout=timeout_seconds,
        )
    combined = (proc.stdout or "") + ("\n" + proc.stderr if proc.stderr else "")
    return proc.returncode, combined.strip()


def transform_file(
    input_path: str,
    output_path: str,
    instruction: str,
    host: str = "ladice",
    model: str = "",
    system: str = "",
    verify_cmd: str = "",
    verify_cwd: str = "",
    max_attempts: int = 3,
    fallback_host: str = "",
    fallback_model: str = "",
    extract_code: bool = True,
    temperature: float = 0.1,
    max_tokens: int = 8192,
    timeout_seconds: float = 600.0,
) -> dict[str, Any]:
    """Read input_path locally, transform via LAN LLM, write output_path, and optionally verify."""
    src = Path(input_path)
    if not src.is_file():
        raise FileNotFoundError(f"Input file not found: {input_path}")

    dst = Path(output_path)
    dst.parent.mkdir(parents=True, exist_ok=True)
    source_text = src.read_text(encoding="utf-8", errors="replace")
    original_dst_bytes: bytes | None = dst.read_bytes() if dst.is_file() else None
    in_place = src.resolve() == dst.resolve()

    default_system = (
        "You are a careful code modernization assistant. Follow the user's instructions "
        "precisely. Output only the complete resulting file contents without extra commentary."
    )
    sys_prompt = system.strip() or default_system

    messages: list[dict[str, str]] = [
        {"role": "system", "content": sys_prompt},
        {
            "role": "user",
            "content": (
                f"Task: {instruction}\n\n"
                f"Input file ({src.name}):\n"
                f"```\n{source_text}\n```\n\n"
                f"Target output path: {dst.name}\n"
                "Return the complete updated file contents."
            ),
        },
    ]

    attempts_limit = max(1, int(max_attempts))
    cwd = Path(verify_cwd) if verify_cwd.strip() else dst.parent
    total_prompt_tokens = 0
    total_completion_tokens = 0
    last_verify_rc: int | None = None
    last_verify_output = ""
    used_host = host
    used_model = model

    try:
        for attempt in range(1, attempts_limit + 1):
            active_host = host
            active_model = model
            if attempt == attempts_limit and (fallback_host or fallback_model):
                active_host = fallback_host or host
                active_model = fallback_model or model

            result = chat_completion(
                messages=messages,
                host=active_host,
                model=active_model,
                temperature=temperature,
                max_tokens=max_tokens,
                timeout_seconds=timeout_seconds,
            )
            used_host = result["host"]
            used_model = result["model"]
            usage = result.get("usage") or {}
            total_prompt_tokens += int(usage.get("prompt_tokens") or 0)
            total_completion_tokens += int(usage.get("completion_tokens") or 0)

            generated = (
                extract_code_block(result["content"])
                if extract_code
                else (result["content"].rstrip() + "\n")
            )

            if not generated.strip():
                last_verify_rc = -1
                last_verify_output = "Model returned empty output."
                if attempt < attempts_limit:
                    messages.append({"role": "assistant", "content": result.get("raw_content", "")})
                    messages.append(
                        {
                            "role": "user",
                            "content": (
                                "Your previous response contained no file output. "
                                "Return the complete updated file contents."
                            ),
                        }
                    )
                continue

            dst.write_text(generated, encoding="utf-8")

            if not verify_cmd.strip():
                return {
                    "status": "ok",
                    "host": used_host,
                    "model": used_model,
                    "input_path": str(src),
                    "output_path": str(dst),
                    "attempts": attempt,
                    "verified": False,
                    "output_lines": len(generated.splitlines()),
                    "usage": {
                        "prompt_tokens": total_prompt_tokens,
                        "completion_tokens": total_completion_tokens,
                    },
                }

            rc, verify_out = _run_verify(verify_cmd, cwd)
            last_verify_rc = rc
            last_verify_output = verify_out
            if rc == 0:
                return {
                    "status": "ok",
                    "host": used_host,
                    "model": used_model,
                    "input_path": str(src),
                    "output_path": str(dst),
                    "attempts": attempt,
                    "verified": True,
                    "output_lines": len(generated.splitlines()),
                    "usage": {
                        "prompt_tokens": total_prompt_tokens,
                        "completion_tokens": total_completion_tokens,
                    },
                }

            if attempt < attempts_limit:
                trimmed_err = verify_out[-6000:] if len(verify_out) > 6000 else verify_out
                messages.append({"role": "assistant", "content": generated})
                messages.append(
                    {
                        "role": "user",
                        "content": (
                            f"Verification command `{verify_cmd}` failed with exit code {rc}.\n"
                            f"Output:\n```\n{trimmed_err}\n```\n\n"
                            "Fix the errors and return the complete corrected file contents."
                        ),
                    }
                )
    except Exception:
        if in_place and original_dst_bytes is not None:
            dst.write_bytes(original_dst_bytes)
        raise

    if in_place and original_dst_bytes is not None:
        dst.write_bytes(original_dst_bytes)

    return {
        "status": "failed",
        "host": used_host,
        "model": used_model,
        "input_path": str(src),
        "output_path": str(dst),
        "attempts": attempts_limit,
        "verified": False,
        "verify_returncode": last_verify_rc,
        "verify_output": last_verify_output[-2000:] if len(last_verify_output) > 2000 else last_verify_output,
        "usage": {
            "prompt_tokens": total_prompt_tokens,
            "completion_tokens": total_completion_tokens,
        },
    }


def batch_transform(
    tasks: list[dict[str, Any]],
    max_workers: int = 4,
    continue_on_error: bool = True,
) -> dict[str, Any]:
    """Run multiple transform_file tasks concurrently across ladice and qalhata."""
    if not tasks:
        return {"total": 0, "ok": 0, "failed": 0, "results": []}

    host_names = list(get_hosts().keys()) or ["ladice"]
    normalized: list[dict[str, Any]] = []
    auto_idx = 0
    for item in tasks:
        task = dict(item)
        if task.get("host", "auto") in ("", "auto"):
            task["host"] = host_names[auto_idx % len(host_names)]
            auto_idx += 1
        normalized.append(task)

    def _run_one(idx: int, task: dict[str, Any]) -> tuple[int, dict[str, Any]]:
        try:
            res = transform_file(**task)
            return idx, res
        except Exception as exc:  # noqa: BLE001 - capture per-task failure cleanly
            if not continue_on_error:
                raise
            return idx, {
                "status": "failed",
                "input_path": task.get("input_path", ""),
                "output_path": task.get("output_path", ""),
                "error": str(exc),
            }

    results: list[dict[str, Any] | None] = [None] * len(normalized)
    workers = max(1, min(int(max_workers), len(normalized)))
    with concurrent.futures.ThreadPoolExecutor(max_workers=workers) as pool:
        futures = [pool.submit(_run_one, i, t) for i, t in enumerate(normalized)]
        for fut in concurrent.futures.as_completed(futures):
            idx, res = fut.result()
            results[idx] = res

    final_results = [r for r in results if r is not None]
    ok_count = sum(1 for r in final_results if r.get("status") == "ok")
    return {
        "total": len(final_results),
        "ok": ok_count,
        "failed": len(final_results) - ok_count,
        "results": final_results,
    }
