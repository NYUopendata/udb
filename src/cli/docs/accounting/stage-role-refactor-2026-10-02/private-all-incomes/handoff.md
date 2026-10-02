# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；EF01 a01e3800a、RelatedRatio eab0f92ba已完成。PrivateAllIncomes實作/驗收完成，QA前兩輪PASS，待scoped最終review/commit，不開始下一張。

## Next Recommended Actions

- 先完成本批最後QA及commit，再更新commit reference
- 下一張PrivateCurrentExpenditure／財2-7，先讀handoff/audit-board/SOP再獨立契約、red、架構、green、來源驗收

## Guardrails / Decisions to Preserve

- 僅新.NET accounting；正式DB零寫入，不push
- 財2-6使用者核准ToEven不延伸其他表冊，TOTAL保留来源不重算
- 固定udb-acceptance-accounting-incomes/127.0.0.1:14338/IPWEB_ACCOUNTING_SH01_PRIVATE_ALL_INCOMES；目前1632列與SEQ1632
- 兩輪間不reset，--reset只清本批固定DB；Before不得用after DLL重寫
- references既有formal snapshot、target documentedERD；不宣稱本次live capture；密碼與原始資料不提交

## Unresolved Blockers

_(none)_

## Open Questions

- sharedallocator容量另批；fakekey案例不證明sharedallocator上界正確

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-all-incomes/acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-all-incomes/architecture-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `plan/reviews/migration-batch-closeout/2026-10-02-private-all-incomes-sop-review.md`

## Command Refs

- `test.py run --repo . --verification-plan-file /tmp/private-all-incomes-trx-plan.json`
- `test.py run --repo . --type pytest --project src/cli/tests/python`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-private-all-incomes-replay.py --phase after --reset`
