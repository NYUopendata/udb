# 核章摘要讀取的分母與版本案例整理

本輪只修改 `VerificationSummaryReadTests`。修改前完整原碼已封存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/VerificationSummaryReadTests.cs`，SHA-256 `eb89d535e4fd1a844c9bd55b6de82524de0d58cf3421e28845cff14e10894150` 與起始 HEAD 相同；封存檔未改動。

| 原診斷 | 修改與保留的判準 |
| --- | --- |
| 9／10 完成與僅三張可見表冊，CTR002／CTR005 | 直接建立三筆個別表冊讀取能力，不以測試內迴圈增列；使第十筆待檢後只讀一次摘要，確認仍是 `ChecksIncomplete` 且不回傳資源。學校分母仍為十張。 |
| 語意快照變更，CTR002 | 原七種變更（核章要求、適用範圍、來源、回報、備註、資料版本、期程政策）均保留；先取得舊版、變更後的下載與新版觀察，再確認舊 ETag 過期且新 ETag 不同。 |
| 相同內容的不同觀察，CTR002 | 仍驗證觀察時間、輸入順序、列 ETag、讀取者變化後摘要 ETag 與內容不變；舊 ETag 仍可下載。 |
| 快照新鮮度，CTR002 | 恰在可接受邊界為成功、讀取途中跨過邊界為資料不可用，分成兩個時間條件不同的案例。 |

原有輸入變體沒有刪減，只因新鮮度邊界拆分而增加一個測試執行，完整 API 測試由 1826 增至 1827；數量不作功能完成率。以 WI-18-0004 原版 CSharpTestRule Analyzer/Contracts 暫時載入，`dotnet build --no-restore -t:Rebuild -p:UseSharedCompilation=false`：本檔 4 筆 CTR002、1 筆 CTR005 降至 0；整體唯一診斷由 55 降至 50（CTR002 43、CTR005 7）。其餘診斷令分析器建置退出碼仍為 1，正式 gate 未通過。暫時的 `Directory.Build.targets` 已移除，原始輸出收在 `probe-logs.tar.gz`。

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore --filter FullyQualifiedName~VerificationSummaryReadTests` 通過 64/64；完整 API 測試通過 1827/1827。這些是合成快照與替身授權測試，不能代表正式資料、總表版面、IdentityServer 或 WI-18 的 E／AC 驗收。剩餘 CTR、正式 analyzer 接入與獨立複核仍未完成；CSR 效能調查依使用者指示由既有工作處理。
