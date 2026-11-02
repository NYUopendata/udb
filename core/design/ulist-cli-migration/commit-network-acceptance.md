# 提交時連線中斷驗收

I11以隔離SQL Server容器及真實TCP代理，驗證三個寫入store的提交恢復：import、expertise-diff、create-material-view。52項容器測試全部通過，其中9項是本批新增的網路故障情境。未查詢或修改正式資料庫，容器測後已確認移除。

## 故障與判準

| 故障位置 | 當次預期 | 新連線查核與恢復 |
|---|---|---|
| COMMIT請求尚未轉送 | 連線錯誤，交易回滾 | 收據、業務列、row map未新增，配號不前進；重試正常提交一次 |
| SQL Server完整回應已收到，未送達客戶端 | store另連線讀回已提交收據 | 已提交資料保留；回AlreadyImported／AlreadyCommitted，不重建archive |
| 上述回應遺失，恢復連線也拒絕 | ImportCommitUnknownException | 不能宣稱回滾；繞過代理的新連線證明收據已存在，連線恢復後重送不增列、不取號 |

每案都再送一次，驗證相同報告archive、單一收據、候選列／row map數量及SYS_SEQ。這些斷線不是以repository mock或報告寫檔失敗模擬。

## 測試邊界

[CommitFaultProxy](../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/CommitFaultProxy.cs)只允許loopback及固定測試DB，啟動前驗證容器用途marker。它依[Microsoft TDS交易管理封包定義](https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-tds/0fb28ba5-ddcb-4d02-95c3-aa5b05ec6092)辨識0x0E訊息及COMMIT request=7；ALL_HEADERS長度依[官方定義](https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-tds/e17e54ae-0fac-48b7-b8a8-c267be297923)處理。不記錄封包或憑證。測試連線使用Encrypt=Optional以辨識提交邊界，產品連線設定未修改。

I11只驗收三個store的合成資料交易；當時CLI的ImportCommitUnknownException→exit4／CommitOutcomeUnknown／Committed=null僅為靜態確認。I20另以真正import進程完成下節驗證；另外兩命令仍以store證據為界，不延伸為所有命令、全量來源故障或書冊渲染。

## 重現與證據

在repository根目錄執行：

```sh
python3 docker/ulist-import-mssql/test-full-schema.py --output /tmp/ulist-network-new-run.json
```

需要已還原.NET測試相依及本機SQL Server容器映像；runner拒絕覆蓋既有輸出。最新摘要及source／私有產物hash見[I11證據](evidence/implementation-commit-network.json)。46項的first為僅完成import時的中間通過結果；52項all-stores才涵蓋三個store。本批沒有修改產品交易程式。


## I20：實際import進程與報告檔案故障

[進程測試](../../../src/ulist-cli/tests/IPWeb.Ulist.IntegrationTests/ImportCliProcessDatabaseTests.cs)使用runner本輪publish的CLI，以`dotnet ulist.dll import`執行，連線只在子進程環境注入。沒有呼叫命令handler替代進程，也沒有用repository替身。

| 情境 | 實際結果 | 恢復證據 |
|---|---|---|
| 報告目的地被檔案占用 | exit5，CommittedReportPending，Committed=true，ReportPublished=false | 提交資料與archive存在；刪除期間基準後仍可重送恢復，證明不需重新prepare；七個檔案發布後再次重送位元hash不變 |
| 報告暫存路徑被檔案占用 | exit4，ImportFailed，Committed=false | 全部dbo資料列與SYS_SEQ不變、無結果目錄；修正路徑後正常提交一次 |
| COMMIT請求未轉送 | exit4，ImportFailed，Committed=false | 新連線核對全部dbo表及配號與操作前一致；重送提交一次 |
| COMMIT回應被截斷，查證可用 | exit2，AlreadyImported，Committed=true | 當次已恢復收據及發布；重送後全部dbo資料列與報告位元hash不變 |
| COMMIT回應被截斷，查證亦失敗 | exit4，CommitOutcomeUnknown，Committed=null | 直連新連線查得唯一收據及資料；連線恢復後重送exit2／AlreadyImported，無重寫或配號 |

合成資料本身有品質issue，成功提交與重送仍回2。所有表的列序先排序再雜湊，包含ledger archive及SYS_SEQ；不宣稱SQL IDENTITY消耗值回復。發布恢復案刪除期間基準屬明示測試操作，恢復前後以刪除後狀態比較。

最終64項容器xUnit通過（新增5項），容器移除已確認。首輪5項因合成基準校漏填UNIVERSITY_KIND／UNIVERSITY_SORT而停於初始化，尚未執行CLI；補齊後second通過，再增加刪基準恢復斷言後third通過。失敗與成功證據見[I20摘要](evidence/implementation-qa-cli-process.json)。正式庫未存取，產品程式未變更。
