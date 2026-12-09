---
name: lan-llm-modernizer
description: Use the lan-llm-delegate MCP tools or standalone CLI to offload legacy code modernization, translation, test generation, and verification loops to local LM Studio hosts (ladice, qalhata, and iset) at minimal cloud token cost.
---

# LAN LLM Modernizer

When the user wants to modernize, migrate, refactor, or batch-process legacy code while minimizing cloud LLM token usage:

## Preferred Workflow (Lowest Cloud Cost)

1. **Avoid reading or writing large legacy files in cloud context when migrating them.**
   - Use `lan_transform_file` (for single files) or `lan_batch_transform` (for multiple files).
   - Those tools read `input_path`, prompt the LAN LM Studio server (`ladice` or `qalhata`), write `output_path`, and run `verify_cmd` (e.g., `dotnet build ...` or `dotnet test ...`) **entirely locally**, returning only a compact status summary.
2. **Distribute batch work across all three LAN hosts:**
   - `ladice` (`http://ladice.robertimpey.com:1234/v1`): defaults to `google/gemma-4-e4b` (4 slots, 32k context). Also has `bonsai-27b@q4_1`.
   - `qalhata` (`http://qalhata.robertimpey.com:1234/v1`): defaults to `ibm-granite-4-1-8b` (4 slots, 32k context). Also has `qwen4-35b-a3b` and `qwen/qwen3.5-9b`.
   - `iset` (`http://iset.robertimpey.com:1234/v1`): defaults to `coder-lfm3-1.7b-qwen4-max` (4 slots, 262k context — ideal for very large files or broad context).
   - In `lan_batch_transform`, omit `host` or set `"host": "auto"` to round-robin across all three machines, and set `max_workers` up to `6`-`12`.
3. **Always pair transformations with local verification when possible:**
   - Pass `verify_cmd` (for example, `dotnet build path/to/Project.csproj`) and `max_attempts: 3`.
   - Optionally set `fallback_host: "qalhata"` and `fallback_model: "qwen4-35b-a3b"` so if the smaller fast model fails compilation, the final retry escalates automatically to a larger local model—still at zero cloud token cost.
4. **Zero-cloud-cost overnight runs:**
   - For large migrations, generate a JSON manifest of tasks and let the user run:
     `python .agents/plugins/lan-llm-delegate/server/cli.py batch <manifest.json> --workers 4`
