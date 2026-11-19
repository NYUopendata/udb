# 學校表冊檢核清單的 HTTP 關鍵情境

本輪只修改 `src/verification/tests/IP.Verification.Api.Tests/ReportCheckListApiTests.cs`。修改前完整原碼已封存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/ReportCheckListApiTests.cs`，SHA-256 為 `97f613dd781f5a4738a2bf5bc0109985906ff73da4c19eab261941d6988681af`，與本輪起始 HEAD 相同；封存檔未修改。

| 業務風險 | 保留的案例判準 |
| --- | --- |
| 清單換頁與查詢 | 預設頁大小、游標換頁及頁大小調整仍使用同一清單；篩選與排序取得指定表冊，不相符的表冊回空清單。 |
| 空讀取權限與資料完整性 | 沒有個別表冊讀取權時只回空清單；即使讀取範圍為空，成員資格資料未知仍回 503，不能視為正常空清單。 |
| 請求進入前的安全檢查 | 非法期程路徑回 400；缺少身分回 401，兩者都不得讀取授權來源或儲存庫。 |
| 取消請求後恢復 | 取消訊號到達儲存庫且 HTTP 請求取消；同一用戶端後續仍能讀取清單。此為單一連續故障復原情境。 |

不同業務結果分案，取消與恢復保留在同一連續故障情境；未新增欄位排列組合。以 WI-18-0004 封存的原版 CSharpTestRule Analyzer/Contracts 暫時載入後，目標檔 4 筆 CTR002 降為 0；整體 API 測試專案仍有 37 筆診斷（CTR002 32、CTR005 5），分析器建置退出碼為 1。暫時的 `Directory.Build.targets` 已移除。

焦點 HTTP 案例與完整 API 回歸均通過，原始輸出保存於 `probe-logs.tar.gz`。測試執行數僅可用於核對範圍，**不得用來評價品質或推算功能完成率**。本輪使用合成身分與替身儲存庫，尚未證明正式 IdentityServer、SQL、實際學校資料或即時進度驗收；正式分析器接入、E／AC 與獨立複核仍待完成。CSR 效能議題依使用者指示由既有工作處理。
