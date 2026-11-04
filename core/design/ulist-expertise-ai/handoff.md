# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W06c1完成協調鎖獨立邊界；75項SQL、15項DDL、819一般測試通過。尚未把協調能力接進attempt與實際HTTP派工，W06整體仍未完成。

## Next Recommended Actions

- W06c2固定attempt狀態與完整性契約：Started先存、成功job不重送、每次重試新attempt、Unknown須明示原因；費用缺值保持NULL。
- 讓attempt寫入沿用同一持鎖session，短交易內驗所有權；失鎖後舊worker不能透過新連線覆寫結果。HTTP不放入該交易；新owner遇Started/Unknown不得自動重送。
- 完成artifact收據與hash對帳、COMMIT斷線注入，再接W07封包／HTTP與W08 CLI；產品prepare只用原子服務。

## Guardrails / Decisions to Preserve

- 保留41個既有修改；只選擇本案檔案stage。
- 正式來源未明不做B04 commit；不可用backtest取代。
- 保持既有人工流程、暫緩項不擴大。
- SQL session鎖不會因本地15秒資格過期自動被強奪；舊物件失效永久，重取必須建立新物件。

## Unresolved Blockers

- B04正式成果manifest待定位；Windows網站驗收及正式作業設定待確認，離線工作可繼續。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w06c1-run-coordination.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/run-coordination.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewRunLease.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewRunLeaseProvider.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewRunLeaseDatabaseTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewRunDatabaseTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewRunLeaseOptionsTests.cs`

## Command Refs

- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w06c1-final.json --store-tests --case-tests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
