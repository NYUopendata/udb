# 催辦狀態讀取的安全與結果分類案例整理

本輪只修改 `ReminderStatusApiTests.cs` 與 `ReminderStatusReadServiceTests.cs`。修改前完整原碼已封存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/`，SHA-256 分別為 `b28af2bc89908143e43add73f9f0202071981fa63e08d8039a32b0916b24e5f1`、`0955002dc6ad2a82ba441468b3a27b1b73861627ae239531cfebcab27acf7006`；均與起始 HEAD 相同，封存檔未改動。

| 業務風險 | 修改與保留的判準 |
| --- | --- |
| 傳送後結果不明 | HTTP 資源仍呈現 `UNKNOWN` 與 `TIMEOUT`，保留提供者追蹤碼及收件快照；不把結果不明說成已送達。服務測試另驗證無效收件快照為 `DataUnavailable`。 |
| 越權讀取催辦 | 原迴圈中校方角色及跨校作業小組兩個拒絕條件改成獨立資料列；均回 403／`ACCESS_DENIED` 且不讀儲存庫。 |
| 未設定服務與非法查詢 | 未設定提醒執行服務回 503；不支援的 `recipientSnapshot` 查詢回 400，兩者各自不讀儲存庫。 |
| 清單分頁與篩選 | 第一頁簽發游標、第二頁到結尾；不支援的篩選回 400 且不讀清單儲存庫，分案驗證。 |

原迴圈的兩個授權條件均保留，其他不同業務結果分案；沒有增加輸入組合。測試執行數由 1833 變為 1837，**僅用於對帳執行範圍，禁止作為品質好壞或功能完成率指標**。品質判斷以具體業務判準、失敗模式、正式依賴與未驗邊界為準。此原則也已寫入 state 的進度回報政策。

以 WI-18-0004 原版 CSharpTestRule Analyzer/Contracts 暫時載入，`dotnet build --no-restore -t:Rebuild -p:UseSharedCompilation=false`：兩檔合計 4 筆 CTR002、1 筆 CTR005 降至 0；整體唯一診斷由 46 降至 41（CTR002 36、CTR005 5）。其餘 41 筆仍使分析器建置退出碼為 1，正式 gate 未通過。暫時的 `Directory.Build.targets` 已移除，原始輸出收在 `probe-logs.tar.gz`。

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore --filter 'FullyQualifiedName~ReminderStatusApiTests|FullyQualifiedName~ReminderStatusReadServiceTests'` 執行通過；完整 API 回歸也通過。焦點測試使用合成身分、替身儲存庫及保留的測試收件地址，未驗證正式通知派送、正式 IdentityServer 或 SQL。正式 analyzer 接入、剩餘 CTR、E／AC 及獨立複核仍未完成；CSR 效能調查依使用者指示由既有工作處理。
