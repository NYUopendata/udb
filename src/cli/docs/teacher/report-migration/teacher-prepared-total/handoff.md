# Session Handoff

**Repository:** `/home/cys/core/projects/udb-teacher`
**Branch:** `refactor/teacher`

## Current State

refactor/teacher 教1-2、教1-3已隔離完成；教1-3 commit43f889baf45b78cce78ddd4e89fcd9fa45fdf7ef。正式未驗、未push。

## Next Recommended Actions

- 固定下一張教1-4，先鎖source profile與legacy view/consumer，提交derived contract與QA供root gate。
- 依真Behavior RED gate取得build/discovery/IDs/assertion failure證據後fill。
- 共用raw importer不重匯；每張各自SQL全欄與參照snapshot驗證、review及commit。

## Guardrails / Decisions to Preserve

- 原plan-work唯讀，禁止連正式DB、ACTIVE發布、歷史rank更新。
- 唯一teacher容器udb-acceptance-teacher-20261003/127.0.0.1:14347，不reset或重匯原明細。
- 每次DB操作須root review gate；環境變數顯式隔離。
- 長期測試不放本次日期/count/port等任務流程；本地runner與receipt在.local。
- 只本地commit，不push。

## Unresolved Blockers

_(none)_

## Open Questions

_(none)_

## Evidence Refs

- `src/cli/docs/teacher/report-migration/teacher-prepared-total/isolated-acceptance.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-total/red-evidence.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-total/green-and-regression-evidence.md`
- `plan/reviews/migration-batch-closeout/2026-10-03-teacher-prepared-total-second-agent-review.md`

## File Refs

- `src/cli/docs/contracts/teacher-prepared-total.contract.yaml`
- `src/cli/docs/teacher/report-migration/inventory.json`

## Command Refs

- `python3 src/cli/.local/teacher-prepared-total-acceptance-task.py approved-create-and-verify`
- `git diff --cached --check`
