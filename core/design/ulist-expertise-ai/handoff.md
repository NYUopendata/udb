# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W07d回應判讀及逐次費用公式完成，request報價與response完成時間可凍結在收據。1106項一般、185項SQL、15項DDL通過；整體遷移未完成。

## Next Recommended Actions

- 固定正式有效費率的設定來源與適用條件契約；不硬編碼或猜定價格。將completion對應到保存的HTTP／usage／報價證據，避免傳入互相矛盾的費用或狀態。
- 接Start→單次HTTP→response收據落盤→判讀→語意解析→Finish→RESULT；使用已保存CompletedAt排程Retry-After，成功job零HTTP、取消失鎖、有限重試與跨程序恢復需實測。
- 接W08 CLI五命令與review Excel，然後依原計畫處理網站、B04及切換退役；每明確邊界持續worklog/handoff/原子提交。

## Guardrails / Decisions to Preserve

- 使用者明示AI審查備註最多75個Unicode碼點、純文字且禁止表情符號；無效須拒絕，不截斷或刪符號後當成功。人工200字／UTF-16容量規則維持。
- replay.json與Python原基準未改；160案例中156保留原預期，4個備註案例為明示差異。B04舊成果及原始回應不得截斷。
- 新prepare與API請求使用既有protocolVersion=2，區分75字指令及教師鍵遮蔽；版本1快照只保留原樣重建／讀回，不偷改RUN或重新派工。
- ReviewHttpOutcome.Received僅表示完整HTTP回應；NotSent僅用於送出前已取消，開始Send後故障保守Unknown，不自動重試。response.Http可空以讀舊收據，metadata不得當模型成功證明。
- 原產品COMMIT包裝已通過真實TCP驗證；四份mutation檔完全還原，不可把臨時一般例外版本提交。
- 舊lease失效永久；提交不明先以新連線核對自然鍵，不盲目再發HTTP或新增attempt。
- 這些測試用合成已解析projection與新lease；跨程序CLI/raw response重建仍須W07/W08驗收。
- 測試代理Encrypt=Optional僅限marker核對的loopback測試庫；正式加密及憑證設定不由測試決定。
- 保留41項既有修改，不推送；B04不可用backtest替代正式manifest。
- 判讀Status為null僅表示須繼續語意解析；未知費用保留NULL。已知費用合計須搭配未知筆數，不當成完整帳單。報價由request收據凍結，無報價不猜價格。

## Unresolved Blockers

- Windows網站環境、正式B04 manifest及正式模型／批次／預算／artifact設定尚待到位；離線工作可續作。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w07d-response-assessment.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/response-assessment.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewAttempts.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewTransport.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewResponseAssessment.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Domain/ExpertiseReview/ReviewCostRules.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewHttpTransport.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewResponseInspector.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewResponseInspectorTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewResponseCostDatabaseTests.cs`

## Command Refs

- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w07d-sql.json --store-tests --case-tests`
