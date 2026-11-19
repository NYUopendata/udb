# 核章摘要下載測試集合比較修正

`VerificationSummaryDownloadTests.Provider.IsCurrentAsync` 原用 `Assert.Equal(Seen, summary)` 比較 `VerificationSummaryView`。該 record 內含集合；原斷言無法明確表達「建立檔案與檢查內容版本使用同一份進度快照」的意圖，研究測試分析器報 `CTR001`。本輪將它改為 `Assert.Same(Seen, summary)`，使協調邊界直接驗證同一份快照實例，其他欄位與檔案內容斷言維持既有業務判準。未增加測試數量。

修改前完整原始碼保存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/VerificationSummaryDownloadTests.cs`，來源提交 `383bdd4d0243d483c6958023ddb33dca535acc5f`；原始碼 SHA-256 以該目錄的 `manifest.json` 為準。這次只修改原檔一處，封存檔不覆寫。

使用同一個 CSharpTestRule 組件對 API 測試專案重跑：原基線 88 筆唯一診斷（CTR001 1、CTR002 76、CTR005 11），本輪為 87 筆（CTR001 0、CTR002 76、CTR005 11）。分析器建置仍因其他 87 筆既有錯誤失敗，不能標為正式接入或整體通過。正常專案的焦點情境 21/21、完整一般回歸 1806/1806 通過；測試數量只是回歸結果，不代表功能完成率。兩份原始 log 收在 `probe-logs.tar.gz`，SHA-256 `a2ca1aaf4e68e589c93ed933d97d003068fc6f46a7fde4bc26936ed24363b5d8`。

尚需依原始碼保全及業務情境逐案處理其餘 CTR002／CTR005、SQL 測試的 CTR 診斷與 CSR 產品程式診斷；正式 analyzer 接入、正式 API 驗收及獨立複核未完成。
