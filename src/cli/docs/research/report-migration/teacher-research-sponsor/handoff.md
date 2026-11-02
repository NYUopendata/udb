# Session Handoff

**Repository:** `/home/cys/core/projects/udb-research`
**Branch:** `refactor/research`

## Current State

refactor/research；研5兩profile離線驗收完成未commit。獨立14355庫保留463492列/SEQ463491。正式NOT_VERIFIED。

## Next Recommended Actions

- 由主agent獨立review研5證據與變更範圍。
- 若要求提交，先依slice選擇檔案/等價closeout/hooks，避免混入其他dirty；未明示不commit/push。

## Guardrails / Decisions to Preserve

- 原Excel唯讀、正式DB零連線；既有container不reset。
- 共用SQL與kernal未改；沿用既有GetUniversityKeyByNormalizedId，0/多筆整批拒絕。
- 保留歷史1.0 expected，不以更新expected掩蓋漂移。

## Unresolved Blockers

_(none)_

## Open Questions

- 正式schema/參照及其餘歷史profile需另行授權與證據；不自動開始研6。

## Evidence Refs

- `src/cli/docs/research/report-migration/teacher-research-sponsor/acceptance.md`
- `src/cli/.local/research5-replay-20261005/receipt.json`
- `/tmp/research5-full-dotnet-green.log`
- `/tmp/research5-final-python-green.log`

## File Refs

- `src/cli/docs/research/report-migration/teacher-research-sponsor/contract-1.1.0.yaml`
- `src/cli/docs/research/report-migration/teacher-research-sponsor/observed-graph-1.1.0.json`
- `src/cli/docs/research/report-migration/research-migration-checklist.yaml`

## Command Refs

- `research_teacher_research_sponsor_acceptance.py render-bundle / verify-replay`
- `core/operations/import-acceptance-db/run.py`
- `normalize_excel.py --source --config --out`
