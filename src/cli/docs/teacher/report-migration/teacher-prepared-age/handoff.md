# Session Handoff

**Repository:** `/home/cys/core/projects/udb-teacher`
**Branch:** `refactor/teacher`

## Current State

refactor/teacher 教1-2、1-3、1-4已隔離驗收；教1-4 commit14933cc53b9c2f1a37c57e1ea14303c62e668d17。正式未驗、未push。

## Next Recommended Actions

- 下一張固定教1-5學位分類，先逆向legacy/view/兩來源並送contract/QA gate。
- 共用raw不得重匯，每張需獨立真RED、oracle、全欄SQL/關聯快照、review/commit。
- 維持真Behavior RED與來源唯讀，不能用其他表冊PASS替代本張。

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

- `src/cli/docs/teacher/report-migration/teacher-prepared-age/isolated-acceptance.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-age/red-evidence.json`
- `src/cli/docs/teacher/report-migration/teacher-prepared-age/short-row-red-evidence.md`
- `src/cli/docs/teacher/report-migration/teacher-prepared-age/green-evidence.md`
- `plan/reviews/migration-batch-closeout/2026-10-03-teacher-prepared-age-second-agent-review.md`

## File Refs

- `src/cli/docs/contracts/teacher-prepared-age.contract.yaml`
- `src/cli/docs/teacher/report-migration/inventory.json`

## Command Refs

- `python3 src/cli/.local/teacher-prepared-age-acceptance-task.py approved-create-and-verify`
- `git diff --cached --check`
