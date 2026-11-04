# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W06f已修正AI備註誤用人工UTF-16容量限制；181項SQL、15項DDL、846項一般測試通過。W07封包解析尚未實作，整體遷移未完成。

## Next Recommended Actions

- 開始W07：讀凍結Python decision.py／predicate.py／responses相關程式及offline-equivalence契約，完成14個wire oracle案例與response→Classification/RemarkResult等價解析。
- 接HTTP adapters與有限重試／Retry-After／fatal停派工／未知確認，將原始回應與usage先保存，費率公式另驗，補教師鍵遮蔽。
- 將Start/Finish/IReviewResultStore接入執行器；驗成功job零HTTP、取消與失鎖、從已保存response重建projection及RUN狀態。
- 接W08 CLI五命令與review Excel，然後依原計畫處理網站、B04及切換退役；每明確邊界持續worklog/handoff/原子提交。

## Guardrails / Decisions to Preserve

- AI備註最多200個Unicode碼點，nvarchar(max) JSON完整保存；人工nvarchar(200)容量檢查不可套到AI projection。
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

- `core/design/ulist-expertise-ai/evidence/w06f-ai-remark-capacity.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/result-projection.md`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewResultStore.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewResultProjectionDatabaseTests.cs`

## Command Refs

- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w06f-final.json --store-tests --case-tests`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
