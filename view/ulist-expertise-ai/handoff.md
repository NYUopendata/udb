# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W07a完成choice／predicate／Responses固定封包解析；AI生成備註依使用者要求改為75字且禁止表情符號，人工既有規則不變。989項一般、183項SQL、15項DDL通過；整體遷移未完成。

## Next Recommended Actions

- W07b建立白名單請求，備註instructions/schema要求75字且禁止表情符號；K不送Decision，教師鍵遮蔽、single多分類零HTTP；不新增命令參數或設定開關。
- 接HTTP adapters與有限重試／Retry-After／fatal停派工／未知確認，將原始回應與usage先保存，費率公式另驗，補教師鍵遮蔽。
- 將Start/Finish/IReviewResultStore接入執行器；驗成功job零HTTP、取消與失鎖、從已保存response重建projection及RUN狀態。
- 接W08 CLI五命令與review Excel，然後依原計畫處理網站、B04及切換退役；每明確邊界持續worklog/handoff/原子提交。

## Guardrails / Decisions to Preserve

- 使用者明示AI審查備註最多75個Unicode碼點、純文字且禁止表情符號；無效須拒絕，不截斷或刪符號後當成功。人工200字／UTF-16容量規則維持。
- replay.json與Python原基準未改；160案例中156保留原預期，4個備註案例為明示差異。B04舊成果及原始回應不得截斷。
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

- `core/design/ulist-expertise-ai/evidence/w07a-response-parsing.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/response-parsing.md`
- `core/design/ulist-expertise-ai/contracts/offline-equivalence.md`
- `core/design/ulist-expertise-ai/contracts/result-projection.md`
- `core/design/ulist-expertise-ai/migration-plan.md`
- `core/design/ulist-expertise-ai/acceptance-spec.md`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewResponseParser.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Domain/ExpertiseReview/Remarks.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewResponseParserTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ExpertiseRemarkRulesTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewResultProjectionDatabaseTests.cs`

## Command Refs

- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w07a-sql.json --store-tests --case-tests`
