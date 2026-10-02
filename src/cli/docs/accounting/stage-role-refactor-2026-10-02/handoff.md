# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting，失敗基線8517fc4f7124e4ae3c9f55d42b889e8c2d12a3e1已提交。TEST_DELIVERY_REVIEW VERIFIED；FULL_SOURCE_REPLAY FAILED；whole_architecture_signoff NOT_COMPLETE；COE OPEN。尚未修五個追加writer，不可宣稱會計全部完成。

## Next Recommended Actions

- 從CashFlows開始逐writer SOP：讀現行persistence contract/legacy、修訂RPT_SEQ配號與schema策略、QA review、compiled red、實作、fresh Roslyn審查、green、兩輪真來源、commit/handoff；再處理TuitionsFeesIncome、BalanceSheet、WebAddress、BalanceOfPayments
- 正式source verifier須同步新非零配號oracle與完整precision，不能只修task wrapper；Web年度numeric sum另補regression後修復
- 五writer逐一完成後，公私網址共享表連續匯入與全部13profile再驗，才關閉FULL_SOURCE_REPLAY/COE；追蹤名單仍另待domain決策

## Guardrails / Decisions to Preserve

- 本批review PASS僅代表失敗證據可信，不是功能驗收PASS
- 只存取local 14342，容器保留供續驗；prepare與operation拒絕覆寫existing目錄/container，續驗使用不同phase且只reset已核實自有DB
- 目前schema為documented HEIP而非fresh production capture；legacyCashFlows INSERT省略RPT_SEQ，部分legacy bulk DataTable自增，不能聲稱舊部署也必然失敗
- 不得清空兩輪間的target、移除PK、忽略失敗或改expected值取得green；保留全部失敗artifact
- 不修改來源Excel或正式DB，不push；AGENTS、學生與報表矩陣等既有dirty均保留且未提交
- 原有current-school/is_old與excluded-current行為維持；不將參照存在但非current的校碼誤報missing

## Unresolved Blockers

- 五個writer的第二輪RPT_SEQ主鍵衝突阻擋會計整體完成
- 永久WebAddress source verifier型別缺陷仍未修復

## Open Questions

_(none)_

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/full-source-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/test-isolation-facts.json`

## File Refs

- `plan/reviews/migration-batch-closeout/2026-10-02-accounting-full-acceptance-review.md`
- `Docs/COE/2026-10-02-accounting-append-rpt-seq-collision.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/LOCAL_SQL_TESTS.md`

## Command Refs

- `python3 plan/reviews/migration-batch-closeout/2026-10-02-accounting-full-prepare.py`
- `python3 core/operations/import-acceptance-db/run.py --artifacts src/cli/.local/accounting-full-20261002/bootstrap --name udb-acceptance-accounting-full-20261002 --port 14342`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-accounting-full-replay.py --phase verified-baseline --reset`
