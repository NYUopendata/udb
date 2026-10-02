# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；EF01與前兩SH01 slice已commit。PrivateCurrentExpenditure VERIFIED，程式與驗收commit ad5b7a065486ab6ce074811b611bb0f31f16116b。SH01其餘兩張未開始，整體accounting尚未完成。

## Next Recommended Actions

- 下一張PrivateCapitalExpenditure／財2-8，先讀本handoff/audit-board/SOP，再做獨立契約、red、架構、green、來源驗收

## Guardrails / Decisions to Preserve

- 僅新.NET accounting；正式DB零寫入，不push
- 財2-7使用者核准ToEven不延伸其他表冊，TOTAL保留来源不重算
- 固定udb-acceptance-accounting-current/127.0.0.1:14339/IPWEB_ACCOUNTING_SH01_PRIVATE_CURRENT_EXPENDITURE；目前2040列與SEQ2040
- 兩輪間不reset，--reset只清本批固定DB；Before不得用after DLL重寫
- references既有formal snapshot、target documentedERD；不宣稱本次live capture；密碼與原始資料不提交

## Unresolved Blockers

_(none)_

## Open Questions

- sharedallocator容量另批；fakekey案例不證明sharedallocator上界正確

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-current-expenditure/acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-current-expenditure/architecture-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `plan/reviews/migration-batch-closeout/2026-10-02-private-current-expenditure-sop-review.md`

## Command Refs

- `test.py run --repo . --verification-plan-file /tmp/private-current-expenditure-trx-plan.json`
- `test.py run --repo . --type pytest --project src/cli/tests/python`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-private-current-expenditure-replay.py --phase after --reset`
