# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；runtime待辦HP01/QL01/DOC01及兩項容量均VERIFIED。容量commit371f31b294e2de07a4e36e83c00e2b0be68504d8；整體board保留NOT_COMPLETE，因測試交付審查findings尚未重構，不能把review完成說成cleanup完成。

## Next Recommended Actions

- 依使用者決定後續測試重構：將舊SQL回歸改自足fixture，保留原覆蓋並移除固定任務環境依賴
- 將純FinancialSituation oracle置於可重用acceptance模組，讓pytest與任務replay共同引用；任務編排留plan/reviews
- 需要PR時先確認既有dirty範圍，不把其他學生/報表矩陣變更併入

## Guardrails / Decisions to Preserve

- 既有測試不直接刪除或skip以取得green；本輪review並非授權全面搬移
- SQL bigint實體schema不變、API仍Int32；新防護不是宣稱legacy本來overflow-safe
- 源資料重播reset不可與依賴相同acceptance DB的SQL tests同時執行
- LocalSqlDatabase只允許local master，私有GUID名稱，CREATE成功後owned，只清除自有DB；不使用正式代理連線
- 查詢predicate、is_old、ID正規化、ACTIVE=N學校整組更新與LOG舊值保留不變；不push或修改正式DB

## Unresolved Blockers

_(none)_

## Open Questions

_(none)_

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/capacity-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/maintenance-facts.json`

## File Refs

- `plan/reviews/migration-batch-closeout/2026-10-02-accounting-capacity-review.md`
- `plan/reviews/migration-batch-closeout/2026-10-02-test-delivery-review.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/LOCAL_SQL_TESTS.md`

## Command Refs

- `test.py run --repo . --state-root /tmp/accounting-capacity-green-serial --verification-plan-file /tmp/accounting-capacity-green-plan.json`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-replay.py --phase capacity --reset`
