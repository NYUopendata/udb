# Session Handoff

**Repository:** `/home/cys/core/projects/udb-teacher`
**Branch:** `refactor/teacher`

## Current State

refactor/teacher首張教1-2已經root final review並本地commit 3c7c305ffa730646a185eb5dc86ad1a4f671f89c，未push；正式reference NOT_RUN。

## Next Recommended Actions

- 下一張固定教1-3，先查其來源profile及report view/consumer。
- 另立derived contract/oracle及QA後逐張SOP，不再匯入共享raw一次。
- 新Behavior RED gate須build/discovery/指定tests assertions/logs/TRX及review；不以NotImplemented stub代替。

## Guardrails / Decisions to Preserve

- 不可連正式DB；唯一允許隔離容器udb-acceptance-teacher-20261003/127.0.0.1:14347，現有資料不可reset。
- CLI Opendata/Ulist env必須覆寫隔離庫，JSON也會readonly lookup。
- 原始plan-work唯讀；不修改歷史rank、不ACTIVE發布。
- identity缺號可合法；SYS_SEQ不可反推RPT_SEQ。
- 不要把.local task runner/fixture移入長期test專案。

## Unresolved Blockers

_(none)_

## Open Questions

_(none)_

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
