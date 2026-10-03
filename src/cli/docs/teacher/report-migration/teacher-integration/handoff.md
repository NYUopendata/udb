# Session Handoff

**Repository:** `/home/cys/core/projects/udb-teacher`
**Branch:** `refactor/teacher`

## Current State

refactor/teacher首張教1-2隔離驗收PASS，所有變更仍未commit，待root最終review。

## Next Recommended Actions

- root審查隔離receipts、測試與runtime邊界。
- 只有review通過並確認後才scoped commit；不可push。
- 教1-3另立derived contract/oracle，不再匯入共享raw一次；逐張SOP。

## Guardrails / Decisions to Preserve

- 不可連正式DB；唯一允許隔離容器udb-acceptance-teacher-20261003/127.0.0.1:14347，現有資料不可reset。
- CLI Opendata/Ulist env必須覆寫隔離庫，JSON也會readonly lookup。
- 原始plan-work唯讀；不修改歷史rank、不ACTIVE發布。
- identity缺號可合法；SYS_SEQ不可反推RPT_SEQ。
- 不要把.local task runner/fixture移入長期test專案。

## Unresolved Blockers

_(none)_

## Open Questions

- 等待最終獨立review裁決與commit gate。

## Evidence Refs

- `src/cli/docs/teacher/report-migration/teacher-integration/isolated-acceptance.json`
- `src/cli/docs/teacher/report-migration/teacher-integration/verification-progress.json`
- `src/cli/docs/teacher/report-migration/teacher-integration/architecture-observed.json`

## File Refs

- `src/cli/docs/teacher/report-migration/inventory.json`
- `src/cli/docs/contracts/teacher-stat-teacher-integration.contract.yaml`

## Command Refs

- `python3 src/cli/.local/teacher-integration-acceptance-task.py verify-first`
- `python3 src/cli/.local/teacher-integration-acceptance-task.py second`
- `python3 src/cli/.local/teacher-integration-rollback-task.py`
- `git diff --check`
