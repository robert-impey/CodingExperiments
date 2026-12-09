"""Standalone CLI for zero-cloud-cost local legacy code modernization via LM Studio."""

from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

_SERVER_DIR = Path(__file__).resolve().parent
if str(_SERVER_DIR) not in sys.path:
    sys.path.insert(0, str(_SERVER_DIR))

import lm_client  # noqa: E402


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(
        description="Run local LM Studio tasks on ladice/qalhata with zero cloud token usage."
    )
    sub = parser.add_subparsers(dest="command", required=True)

    p_models = sub.add_parser("models", help="List available models on LAN hosts.")
    p_models.add_argument("--host", default="all", help="all, ladice, qalhata, or URL")

    p_ask = sub.add_parser("ask", help="Send a prompt to a LAN LM Studio host.")
    p_ask.add_argument("prompt", help="Prompt text")
    p_ask.add_argument("--host", default="ladice")
    p_ask.add_argument("--model", default="")
    p_ask.add_argument("--system", default="")

    p_tf = sub.add_parser("transform", help="Transform a file locally with optional verification.")
    p_tf.add_argument("--input", required=True, dest="input_path")
    p_tf.add_argument("--output", required=True, dest="output_path")
    p_tf.add_argument("--instruction", required=True)
    p_tf.add_argument("--host", default="ladice")
    p_tf.add_argument("--model", default="")
    p_tf.add_argument("--verify", default="", dest="verify_cmd")
    p_tf.add_argument("--verify-cwd", default="")
    p_tf.add_argument("--max-attempts", type=int, default=3)
    p_tf.add_argument("--fallback-host", default="")
    p_tf.add_argument("--fallback-model", default="")

    p_batch = sub.add_parser("batch", help="Run a JSON manifest of transform tasks in parallel.")
    p_batch.add_argument("manifest", help="Path to JSON file containing a list of task objects or {'tasks': [...]}")
    p_batch.add_argument("--workers", type=int, default=4)

    args = parser.parse_args(argv)

    if args.command == "models":
        print(json.dumps(lm_client.list_models(args.host), indent=2))
        return 0

    if args.command == "ask":
        res = lm_client.ask(
            prompt=args.prompt,
            host=args.host,
            model=args.model,
            system=args.system,
        )
        print(res["content"])
        return 0

    if args.command == "transform":
        res = lm_client.transform_file(
            input_path=args.input_path,
            output_path=args.output_path,
            instruction=args.instruction,
            host=args.host,
            model=args.model,
            verify_cmd=args.verify_cmd,
            verify_cwd=args.verify_cwd,
            max_attempts=args.max_attempts,
            fallback_host=args.fallback_host,
            fallback_model=args.fallback_model,
        )
        print(json.dumps(res, indent=2))
        return 0 if res.get("status") == "ok" else 1

    if args.command == "batch":
        raw = json.loads(Path(args.manifest).read_text(encoding="utf-8"))
        tasks = raw["tasks"] if isinstance(raw, dict) and "tasks" in raw else raw
        res = lm_client.batch_transform(tasks=tasks, max_workers=args.workers)
        print(json.dumps(res, indent=2))
        return 0 if res.get("failed", 0) == 0 else 1

    return 2


if __name__ == "__main__":
    raise SystemExit(main())
