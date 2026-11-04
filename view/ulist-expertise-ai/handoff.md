# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W08b review Excel/export已接；13組Python正式報表逐欄等價、新快照凍結單位／學校碼、備份與公式防護通過。1179一般、243 SQL、15 DDL通過；Unix新檔競態已修，針對並行發布重驗10輪。整體遷移未完成。

## Next Recommended Actions

- 固定有效費率的設定來源與適用條件契約；無正式報價仍保留未知費用，不猜價格。
- 完成非空假HTTP跨程序中斷與退出碼驗收、全量報表回放；接W11 B04 manifest核對與import-python report/commit。保留人工欄備份、零HTTP及舊成果不裁切要求。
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
- ReviewAttemptEvaluator消費儲存層讀回RUN／Started及已保存收據；以快照重建request bytes核對。備註state由IReviewResultStore讀回，Model保持未合併K原結果，RESULT層合併K。
- ReviewAttemptExecutor只對Start.Created送HTTP；AlreadyRecorded／JobComplete不送出。response固定路徑為RUN_ID:N/request artifact SHA256/response.json。送出後證據保存不沿用已取消派工token，SQL仍必須通過lease檢查。
- ReviewAttemptReconciler無transport；已登錄response只用原hash，未登錄才找固定路徑。新owner的Started缺證據轉Unknown，同owner Started拒絕對帳。保留第一錯誤及FinishedAt；來源／選項原順序不因重播改變。
- ReviewJobRunner遵守凍結MaxAttempts及原RetryNotBefore；Unknown確認綁定精確attempt，不能沿用到下一次Unknown。已完成job零新增HTTP；StopDispatch須由RUN協調層消費。
- ReviewDispatchControl停止與HTTP啟動互斥；停止不取消已啟動HTTP。Started後未送出時保存NotSent／DispatchStopped，不能當Unknown；共享控制在全部worker收尾後才釋放。
- RUN為Prepared／Running／Completed／Partial／Failed／Cancelled；續跑保留首次STARTED_AT，Completed不重設時間與HTTP。分類先行；備註依ResponsesWorkers限制案例並行，同案選項依序。待證據job數不代表未知費用筆數。
- W06l Begin與Finish狀態COMMIT真實TCP三變體各通過；產品mutation已逐位元組還原。空集合恢復僅證生命週期，不代替非空job或跨程序CLI。
- CLI入口為CliEntrypoint，既有CliHost與41項既有變更不改；prepare讀部署settings/rules，run只讀RUN快照。OPENAI_API_KEY不放命令列；無報價費用未知，status費用依幣別及未知筆數分列。
- 新快照可選UnitName/UniversityCode來自QC.UNIT_NAME與SYS_B_UNIVERSITY.UNIVERSITY_ID，未凍結舊值不猜補，NULL省略維持舊hash；API輸入不含新欄。export僅review格式，既有檔案需overwrite並備份。
- Unix File.Move(false)已重現兩個成功發布者；收據與新報表改同目錄hard link排他發布，禁止不安全fallback。超Excel容量或不合法XML文字不裁切，停止發布並保留原檔。

## Unresolved Blockers

- Windows網站環境、正式B04 manifest及正式模型／批次／預算／artifact設定尚待到位；離線工作可續作。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w08b-export.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/cli.md`
- `core/design/ulist-expertise-ai/contracts/review-export.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewPreparation.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewReportRow.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewArtifactStore.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewFilePublication.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewWorkbook.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewExportQuery.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewCaseQuery.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/SqlReviewResultStore.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Cli/CliEntrypoint.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Cli/ExpertiseReviewCommand.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewReportRowTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewWorkbookTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ReviewPreparationTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/ExpertiseReviewCommandTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/IPWeb.Ulist.UnitTests.csproj`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewCaseDatabaseTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/ReviewCliDatabaseTests.cs`
- `src/ulist-cli/tests/ExpertiseReviewOracle/generate_report.py`
- `src/ulist-cli/tests/ExpertiseReviewOracle/report.json`

## Command Refs

- `python3 src/ulist-cli/tests/ExpertiseReviewOracle/generate_report.py --baseline /home/cys/core/projects/udb-spike-decision-api --output src/ulist-cli/tests/ExpertiseReviewOracle/report.json`
- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w08b-verified-sql.json --store-tests --case-tests`
