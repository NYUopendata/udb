# Session Handoff

**Repository:** `/home/cys/core/projects/udb-docs-ulist-cli-migration-plan`
**Branch:** `docs/ulist-cli-migration-plan`

## Current State

W11k已接CLI import-python report/commit與歷史status/export；14新增一般、7新增SQL案例通過。一般1421、SQL327及15 DDL通過，建置零警告錯誤，隔離容器移除。正式B04 manifest及整體遷移尚未完成。

## Next Recommended Actions

- 固定有效費率的設定來源與適用條件契約；無正式報價仍保留未知費用，不猜價格。
- 完成16,720及另一非固定筆數全流程回放，核案例/job/Excel筆數、耗時及記憶體；正式B04 manifest到位後依原hash執行report及受控承接。
- 完成網站E03/E05與E08、全量回放及Windows驗收，再依D18處理切換與退役；每明確邊界更新worklog/handoff並原子提交。

## Guardrails / Decisions to Preserve

- 使用者明示AI審查備註最多75個Unicode碼點、純文字且禁止表情符號；無效須拒絕，不截斷或刪符號後當成功。人工200字／UTF-16容量規則維持。
- replay.json與Python原基準未改；160案例中156保留原預期，4個備註案例為明示差異。B04舊成果及原始回應不得截斷。
- 新prepare與API請求使用既有protocolVersion=2，區分75字指令及教師鍵遮蔽；版本1快照只保留原樣重建／讀回，不偷改RUN或重新派工。
- ReviewHttpOutcome.Received僅表示完整HTTP回應；NotSent僅用於送出前已取消，開始Send後故障保守Unknown，不自動重試。response.Http可空以讀舊收據，metadata不得當模型成功證明。
- 原產品COMMIT包裝已通過真實TCP驗證；四份mutation檔完全還原，不可把臨時一般例外版本提交。
- 舊lease失效永久；提交不明先以新連線核對自然鍵，不盲目再發HTTP或新增attempt。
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
- W08c僅新增測試；TLS代理僅本機且無上游，憑證信任限子程序環境。正式transport未改；所有輸出為審查記錄，禁止表情符號。
- B04以原qc_key尋找整個候選集合，唯一才核身份；不以教師或原文縮小歧義。已知舊來源對現況NULL列UnverifiableSource，兩個case指同一QC全部列DuplicateTarget。Stale可歷史承接，禁止當現行建議。
- W11b VerifiedCases僅指manifest所列檔案hash通過；不是模型成功或可提交數。共用檔失效影響全部，單案失效只影響該案；解析／commit仍須重讀原參照，不把報告當成檔案鎖。
- W11c以Python原格式核source_hash與run.signature，不使用新RUN的.NET canonical hash。只承接production/openai、choice/predicate v1；多行context與原文不trim，缺原文留NULL並列SourceIncomplete。通過來源不等於分類／備註成果完成。
- W11d離線重建舊版request，不重新送出；結果與raw response逐欄對照含model_result/usage。原Python未保留完整HTTP重試歷程，成本LegacyPython/Incomplete，不補造ATTEMPT。Verified僅表示證據一致。
- W11e舊備註parser隔離於現行生成；1–200碼點及舊符號原樣核對，201依舊程式判錯但raw不裁切。備註須使用同CaseId與RunSignature的Verified分類，single/per-option簽章不同，K內嵌JSON保留Python整數/浮點格式。
- W11f journal依實際行序最後有效紀錄覆蓋；略過無法解析行須留行號/hash，可解析卻無法歸案列例外。檔案限當案manifest，未執行備註可pending；Verified不等於Completed或已匯入。
- W11g保留inactive/checked與全部同QC鍵候選；source JOIN歧義/缺失不是MissingQc。SQL collation可能不分大小寫，必須核原始教師/學校/period/ROW_MAP鍵。快照尚非完整report或可提交核准。
- W11h EvidenceStatus與MappingStatus分列；Eligible需Verified且Ready/Stale。不完整來源或失敗證據仍保留可辨識QC候選並參與DuplicateTarget。公開report不含原文/教師鍵；ReportHash綁所有候選，commit仍須交易內重新核對。
- W11i LegacyPython snapshot不重建PreparedReview；一般reader與lease拒絕，持有中origin變更使lease失效。舊原文與TargetAtImport分開，備註不裁切；專用reader驗InputHash與所有投影。產品commit已由W11j接入。
- W11j只有新增Eligible案件會寫入；相同manifest重送不變更既有RESULT/rowversion。追加修復保留舊快照與report，Actions記實際新增；Imported為累計，Added為本次。COMMIT不明用RunKey新連線對帳，禁止盲目新增；QC目標變更回LegacyImportConflict。
- W11k歷史status/export使用保存的原生快照，原檔可離線；Attempts及EstimatedCost未知為null，備註設定缺失不猜job數。歷史run拒絕且零HTTP，匯入時Stale不代表現況；舊備註原樣保留。

## Unresolved Blockers

- Windows網站環境、正式B04 manifest及正式模型／批次／預算／artifact設定尚待到位；離線工作可續作。

## Open Questions

_(none)_

## Evidence Refs

- `core/design/ulist-expertise-ai/evidence/w11k-python-cli.json`

## File Refs

- `core/design/ulist-expertise-ai/contracts/cli.md`
- `core/design/ulist-expertise-ai/contracts/python-import.md`
- `src/ulist-cli/src/IPWeb.Ulist.Application/ExpertiseReview/ReviewReportRow.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Cli/ExpertiseReviewCommand.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Cli/LegacyPythonImportCommand.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/LegacyPythonReviewPresentation.cs`
- `src/ulist-cli/src/IPWeb.Ulist.Infrastructure/ExpertiseReview/ReviewWorkbook.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/LegacyPythonPresentationTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.UnitTests/LegacyPythonCommandTests.cs`
- `src/ulist-cli/tests/IPWeb.Ulist.ReviewDatabaseTests/LegacyPythonCliDatabaseTests.cs`

## Command Refs

- `dotnet build src/ulist-cli/IPWeb.Ulist.slnx --no-restore -v minimal`
- `dotnet test src/ulist-cli/tests/IPWeb.Ulist.UnitTests --no-build`
- `python3 docker/ulist-import-mssql/test-expertise-review-schema.py --output /tmp/ulist-ai-w11k-final-sql.json --store-tests --case-tests`
