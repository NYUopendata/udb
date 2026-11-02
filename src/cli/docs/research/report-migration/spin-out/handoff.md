# Session Handoff

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Current State

研6全17來源OFFLINE_ACCEPTED，root最終獨立PASS；新隔離14357/DB IPWEB_RESEARCH6_20261005保留主2011/从8041與7reference；未stage/commit/push。

## Next Recommended Actions

- root以本輪精確檔案及shared delta執行scoped stage/hooks/commit並回填hash。
- 正式schema/reference到位後以新隔離庫重建同17來源重播，明確review後才升格正式證據。

## Guardrails / Decisions to Preserve

- 原Excel唯讀、正式DB零連線、其他containers不reset、禁止push。
- 研7不在本輪，不因共用主從表而順手遷移；學術交流已排除不得復活。
- 研2／研3及共同lineage舊內容保持，只有研6更新可stage。

## Unresolved Blockers

_(none)_

## Open Questions

_(none)_

## Evidence Refs

- `src/cli/docs/research/report-migration/spin-out/root-contract-review.md`
- `src/cli/docs/research/report-migration/spin-out/root-expected-review.md`
- `src/cli/docs/research/report-migration/spin-out/root-implementation-review.md`
- `src/cli/docs/research/report-migration/spin-out/root-acceptance-review.md`
- `src/cli/docs/research/report-migration/spin-out/acceptance.md`
- `src/cli/.local/research6-replay-20261005/receipt.json`
- `src/cli/.local/research6-execution-lock-20261005.json`
- `/tmp/research6-corrected-full-green.log`
- `/tmp/research6-final-python-green.log`

## File Refs

- `src/cli/docs/research/report-migration/spin-out/contract.yaml`
- `src/cli/docs/research/report-migration/spin-out/expected-graph.json`
- `src/cli/docs/research/report-migration/spin-out/observed-graph-corrected.json`
- `src/cli/src/IPWeb.AccountingImport.Cli/Research/SpinOutStages.cs`
- `src/cli/tools/acceptance/research_spin_out_acceptance.py`

## Command Refs

- `build collect -> execute --catalog /tmp/research6-build-catalog.json --target research6`
- `test run --type dotnet --solution src/cli/IPWeb.AccountingImport.slnx`
- `PYTHONPATH=/home/cys/.local/lib/python3.10/site-packages /home/cys/core/projects/Agent/.venv/bin/python -m pytest src/cli/tests/python -q`
- `research_spin_out_acceptance.py render / normalize / replay (see usage.md for exact arguments)`
