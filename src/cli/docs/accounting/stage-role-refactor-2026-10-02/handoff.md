# Session Handoff

**Repository:** `/home/cys/core/projects/udb`
**Branch:** `refactor/accounting`

## Current State

refactor/accounting；測試交付批次f23e731015f1257e05a00cb1700bd87c0521326b已完成。HP01/QL01/DOC01、容量與TEST_DELIVERY_REVIEW均VERIFIED；全部來源驗收尚待完成。

## Next Recommended Actions

- 對/home/cys/external/plan-work/115/會計處四份原始Excel重新normalize；來源前後checksum須一致
- 使用core/operations/import-acceptance-db建立全會計驗收container，沿用已審查reference snapshot並明示非新正式擷取
- 執行10命令/13已實作profile之JSON、SQL、schema、完整值與重複匯入驗收；新發現問題另依SOP修正，不把歷史驗收視為最新成功
- 更新整體board與交接後再評估PR；不push

## Guardrails / Decisions to Preserve

- 任務編排留plan/reviews；長期測試不引用任務腳本或預存DB
- 保留所有業務案例，不以刪測試/skip換green；正式lookup的1skip不可計為通過
- 只使用loopback自有container與已審查snapshot；正式DB零存取、原始Excel零修改
- SYS_SEQ與financial serial維持Int32 API checked邊界、physical bigint不變
- 查詢predicate、is_old、ID正規化、ACTIVE=N整組更新與舊LOG語意不變；未決追蹤名單不自行定義

## Unresolved Blockers

_(none)_

## Open Questions

_(none)_

## Evidence Refs

- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/test-isolation-facts.json`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/capacity-facts.json`

## File Refs

- `plan/reviews/migration-batch-closeout/2026-10-02-accounting-test-isolation-review.md`
- `src/cli/docs/accounting/stage-role-refactor-2026-10-02/audit-board.yaml`
- `src/cli/tests/IPWeb.AccountingImport.IntegrationTests/LOCAL_SQL_TESTS.md`
- `src/cli/tools/acceptance/oracles/financial_situation.py`

## Command Refs

- `test.py run --repo . --state-root /tmp/accounting-isolation-green-final --verification-plan-file /tmp/accounting-isolation-green-plan.json`
- `python3 plan/reviews/migration-batch-closeout/2026-10-02-financial-situation-replay.py --phase test-isolation --reset`
