---
name: lan-llm-modernizer
description: Use the lan-llm-delegate MCP tools or standalone CLI to offload legacy code modernization, translation, test generation, and verification loops to local LM Studio hosts (ladice, qalhata, and iset) at minimal cloud token cost.
---

# LAN LLM Modernizer

When the user wants to modernize, migrate, refactor, or batch-process legacy code while minimizing cloud LLM token usage:

## Preferred Workflow (Lowest Cloud Cost)

1. **Avoid reading or writing large legacy files in cloud context when migrating them.**
   - Use `lan_transform_file` (for single files) or `lan_batch_transform` (for multiple files).
   - Those tools read `input_path`, prompt the LAN LM Studio server (`ladice`, `qalhata`, or `iset`), write `output_path`, and run `verify_cmd` (e.g., `dotnet build ...` or `dotnet test ...`) **entirely locally**, returning only a compact status summary.
2. **Choose the right LAN host and stick to preloaded models:**
   - `qalhata` (`http://qalhata.robertimpey.com:1234/v1`): preloaded `ibm-granite-4-1-8b` (4 slots, 32k context) — most reliable for full-file and XML/project rewrites. Do **not** dynamically load `qwen4-35b-a3b` on `qalhata` (crashes with `SIGSEGV`).
   - `ladice` (`http://ladice.robertimpey.com:1234/v1`): preloaded `google/gemma-4-e4b` (4 slots, 32k context) — fast and accurate for focused code/project edits.
   - `iset` (`http://iset.robertimpey.com:1234/v1`): preloaded `coder-lfm3-1.7b-qwen4-max` (4 slots, 262k context) — best reserved for large-context read-only `lan_ask` analysis rather than strict verbatim file rewrites.
   - For reliable code migration batches, assign tasks explicitly to `qalhata` and `ladice` (or set `max_workers` up to `4`-`8`).
3. **Always verify outputs with deterministic tools:**
   - Always pass `verify_cmd` (for example, `dotnet build path/to/Project.csproj` or `dotnet test ...`) and `max_attempts: 3` whenever generating or editing code/project/solution files.
   - Set `fallback_host` to the other preloaded host (`"ladice"` or `"qalhata"`) with `fallback_model` left empty so LM Studio doesn't have to swap models in VRAM on retry.
4. **Zero-cloud-cost overnight runs:**
   - For large migrations, generate a JSON manifest of tasks and let the user run:
     `python .agents/plugins/lan-llm-delegate/server/cli.py batch <manifest.json> --workers 4`
