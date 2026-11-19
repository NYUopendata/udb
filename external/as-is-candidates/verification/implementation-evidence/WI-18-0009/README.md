# 核章檔本機儲存測試的情境整理

本輪處理 `LocalSignatureFileStoreTests` 的 9 筆 CTR002 診斷。修改前完整原始碼已在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/LocalSignatureFileStoreTests.cs` 封存，SHA-256 `b437197f4ecc3254ae4c8220a33174a4d95ab4c0d2b02591270f296e4c40ccb4` 與起始 HEAD 相同；封存檔不覆寫。

| 情境 | 修改與保留的判準 |
| --- | --- |
| 存檔後重新開啟、相同內容重試 | 拆成兩個獨立案例。前者確認呼叫端修改來源陣列後，重新開啟仍讀到原位元組；後者確認新實例的相同內容重試保留收據、大小與雜湊，沒有暫存檔。 |
| 不同內容重試、並行競爭 | 先取得衝突與持久化內容，再斷言衝突不覆蓋原檔；並行案例仍要求恰好一個成功者且原內容可讀。 |
| 已存內容損毀、符號連結、發布失敗 | 收集讀取、重試與檔案系統觀察後再斷言；保留完整性／衝突例外類型、目標未被修改及暫存檔清理判準。 |
| 刪除、重試刪除、取消刪除 | 將刪除指定檔與遺失檔再刪除拆成獨立案例；保留其他檔案內容。取消與符號連結拒絕案例保留內容不變及拒絕類型。 |

拆分後本檔測試執行數由 12 增至 14，新增的兩案分別對應原本混合的不同業務行為，沒有增加參數窮舉。以 WI-18-0008 使用的原版 CSharpTestRule Analyzer/Contracts 暫時載入，`dotnet build --no-restore -t:Rebuild -p:UseSharedCompilation=false` 對本檔的 CTR002 由 9 降至 0；整個 API 測試專案唯一診斷由 85 降至 76（CTR002 65、CTR005 11）。其餘診斷使分析器建置退出碼仍為 1，正式 gate 未通過。暫時的 `Directory.Build.targets` 已移除；原始輸出保存在 `probe-logs.tar.gz`。

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore --filter FullyQualifiedName~LocalSignatureFileStoreTests` 通過 14/14；完整 API 測試通過 1808/1808。這是本機檔案系統及一般測試結果，不是正式儲存、備份、正式 API 或 WI-18 的驗收。其他 CTR、CSR 正式接入、E／AC 與獨立複核仍未完成；CSR 效能調查依使用者指示交由既有工作處理。
