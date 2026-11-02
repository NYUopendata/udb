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

只驗收三個store的合成資料交易；並未以本批結果宣稱完成全量CLI網路故障回放或書冊渲染。CLI既有catch會把ImportCommitUnknownException映射為exit4、Status=CommitOutcomeUnknown、Committed=null；此映射為本批靜態確認，非本批新增CLI程序故障注入證據。

## 重現與證據

在repository根目錄執行：

```sh
python3 docker/ulist-import-mssql/test-full-schema.py --output /tmp/ulist-network-new-run.json
```

需要已還原.NET測試相依及本機SQL Server容器映像；runner拒絕覆蓋既有輸出。最新摘要及source／私有產物hash見[I11證據](evidence/implementation-commit-network.json)。46項的first為僅完成import時的中間通過結果；52項all-stores才涵蓋三個store。本批沒有修改產品交易程式。
