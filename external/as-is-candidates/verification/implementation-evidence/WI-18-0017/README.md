# 表冊檢核回報歷史的游標與取消情境

本輪只修改 `src/verification/tests/IP.Verification.Api.Tests/CheckResponseApiTests.cs`。修改前完整原碼已封存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/CheckResponseApiTests.cs`，SHA-256 為 `a77f623bed9e7dfd6b48c6884b657a593649f168f711c8c4a1647d3b7ba997b7`，與起始 HEAD 相同；封存檔未修改。

| 業務風險 | 保留的判準 |
| --- | --- |
| 回報歷史換頁 | 首頁維持數字版本排序；取得游標後即使新增版本，後頁仍以原邊界讀取，不混入新回報。 |
| 游標上下文 | 變更排序時游標回 400；原讀取權撤銷後持舊游標回 403。兩者各自不得讀儲存庫。 |
| 取消與復原 | 取消訊號到達歷史儲存庫、請求確實取消；同一用戶端可再讀 Get 或 List。取消後復原是同一連續故障情境。 |

游標排序變更與撤權改為兩列獨立情境；其餘只是把斷言放在連續動作結束後，未新增排列組合。以 WI-18-0004 封存的原版 CSharpTestRule Analyzer/Contracts 暫時載入，目標檔 3 筆 CTR002 降為 0；整體 API 測試專案仍有 34 筆診斷（CTR002 29、CTR005 5），分析器建置退出碼為 1。暫時的 `Directory.Build.targets` 已移除。

焦點 HTTP 案例與完整 API 回歸均通過，原始輸出保存於 `probe-logs.tar.gz`。測試執行數僅作範圍對帳，**不得當作品質指標或功能完成率**。本輪使用合成身分、替身授權來源及儲存庫，未驗證正式 IdentityServer、SQL 與實際學校資料；正式分析器接入、E／AC 及獨立複核仍待完成。CSR 效能議題依使用者指示由既有工作處理。
