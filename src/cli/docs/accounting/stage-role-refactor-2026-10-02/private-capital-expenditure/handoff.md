# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；PrivateCapitalExpenditure VERIFIED，程式與驗收commit 95e692ac7b70fa6014f28844f98c5a50176d07f6。SH01僅FinancialSituation尚未開始；整體accounting未完成。

## Next Recommended Actions

- 下一張FinancialSituation／財2-9：先讀本handoff、audit-board與SOP，再獨立contract／QA／red／架構／green／來源驗收。不得沿用本張PASS。

## Guardrails / Decisions to Preserve

- 僅新.NET accounting；正式DB零寫入、不push
- 財2-8無百分比／ToEven更動；TOTAL來源值與LIBEARY不變
- 固定udb-acceptance-accounting-capital/127.0.0.1:14340/IPWEB_ACCOUNTING_SH01_PRIVATE_CAPITAL_EXPENDITURE；1428列／SEQ1428
- 兩輪間不reset；--reset只清本張固定DB；before DLL不可被after覆蓋
- 既有formal snapshot、target documented ERD，非本次live capture；原始資料與密碼不提交
- 1148／1195／1R04缺CURRENT，依原predicate保留空key；不得以nonempty key混同reference完整性

## Unresolved Blockers

_(none)_

## Open Questions

- shared allocator容量另批，fake key只驗adapter邊界

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/acceptance-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/private-capital-expenditure/architecture-facts.json`

## File Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-sop-review.md`

## Command Refs

- `test.py run --repo . --verification-plan-file /tmp/private-capital-expenditure-trx-plan.json`
- `test.py run --repo . --type pytest --project src/cli/tests/python`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-private-capital-expenditure-replay.py --phase after --reset`
