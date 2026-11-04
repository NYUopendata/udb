# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W07b白名單請求完成，包含教師鍵遮蔽、K投影及75字純文字備註指令。既有protocolVersion遞增2，舊1快照可讀但不得派工。1018項一般、184項SQL、15項DDL通過；整體遷移未完成。

## Next Recommended Actions

- W07c接HTTP adapters與收據：不自動重試／redirect，先保存原始回應及usage再解析；延遲、fatal停派工及未知確認由執行器協調。
- 完成usage／費用公式及Retry-After／有限重試，接Start/Finish/IReviewResultStore；成功job零HTTP、取消失鎖、跨程序從收據恢復需實測。
- 接W08 CLI五命令與review Excel，然後依原計畫處理網站、B04及切換退役；每明確邊界持續worklog/handoff/原子提交。

## Guardrails / Decisions to Preserve

- 使用者明示AI審查備註最多75個Unicode碼點、純文字且禁止表情符號；無效須拒絕，不截斷或刪符號後當成功。人工200字／UTF-16容量規則維持。
- replay.json與Python原基準未改；160案例中156保留原預期，4個備註案例為明示差異。B04舊成果及原始回應不得截斷。
- 新prepare與API請求使用既有protocolVersion=2，區分75字指令及教師鍵遮蔽；版本1快照只保留原樣重建／讀回，不偷改RUN或重新派工。
- 原產品COMMIT包裝已通過真實TCP驗證；四份mutation檔完全還原，不可把臨時一般例外版本提交。
- 舊lease失效永久；提交不明先以新連線核對自然鍵，不盲目再發HTTP或新增attempt。
- 這些測試用合成已解析projection與新lease；跨程序CLI/raw response重建仍須W07/W08驗收。
- 測試代理Encrypt=Optional僅限marker核對的loopback測試庫；正式加密及憑證設定不由測試決定。
- 保留41項既有修改，不推送；B04不可用backtest替代正式manifest。

## Unresolved Blockers

- Windows網站環境、正式B04 manifest及正式模型／批次／預算／artifact設定尚待到位；離線工作可續作。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w07b-request-building.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/request-building.md`
- `core/design/ulist-expertise-ai/contracts/preparation.md`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewRequestBuilder.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewPreparationService.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewPreparation.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Domain/ExpertiseReview/Remarks.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewRequestBuilderTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/IPWeb.Ulist.UnitTests.csproj`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewRunDatabaseTests.cs`
- `src/ulist-cli/tests/ExpertiseReviewOracle/generate_context.py`
- `src/ulist-cli/tests/ExpertiseReviewOracle/context.json`

## Command Refs

- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w07b-final-sql.json --store-tests --case-tests`
