# 批次作業清單的分頁與授權案例整理

本輪只修改 `BatchOperationListTests`。修改前完整原碼已封存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/BatchOperationListTests.cs`；SHA-256 `270725fddc0639780a860c21c7a081d02b9ac76d9e0ec5d7cbc1fd02be7c38e0` 與起始 HEAD 相同，封存檔未改動。

| 情境 | 修改與保留的判準 |
| --- | --- |
| 導航與 HTTP 換頁 | 同一換頁流程先取得兩頁，再斷言原上界、排序、進度更新、標準 ListOperations 訊息與下一頁資料。新增作業不得插入已簽發 token 的舊範圍。 |
| 游標期限 | 換頁不延長原期限，以及讀取期間才到期也須拒絕，拆成兩個不同時間點的案例。 |
| 未實作參數與權限 | 同一請求在有權限時回傳 InvalidRequest／Unimplemented；撤銷權限後回傳 Denied，且兩次都不進入儲存庫。原四種請求變體保留。 |
| 空清單與父資源不存在 | 空清單是成功的空頁；父資源不存在回傳 NotFound，分案驗證。 |
| 取消 | 進入儲存庫前取消不得讀取；讀取中取消須傳達至等待中的要求，分案驗證。 |
| HTTP 結果分離 | 將原本未被分析器標出的 `returnPartialSuccess` 未實作與無權限、未設定服務與無權限／未登入回應拆開，維持 501、503、403、401 及無儲存庫讀取判準。 |

本輪沒有增加輸入變體。拆分不同目的後，本檔測試執行數增加 6，完整 API 測試由 1820 增至 1826；數量只供回歸對帳。以 WI-18-0004 原版 CSharpTestRule Analyzer/Contracts 暫時載入，`dotnet build --no-restore -t:Rebuild -p:UseSharedCompilation=false` 對本檔的 6 筆 CTR002 降至 0，整體唯一診斷由 61 降至 55（CTR002 47、CTR005 8）。其餘診斷令分析器建置退出碼仍為 1，正式 gate 未通過。暫時的 `Directory.Build.targets` 已移除；原始輸出收在 `probe-logs.tar.gz`。

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore --filter FullyQualifiedName~BatchOperationListTests` 通過 58/58；完整 API 測試通過 1826/1826。HTTP 測試使用合成身分及替身儲存庫，不代表正式 IdentityServer、SQL 或 WI-18 的 E／AC 驗收。剩餘 CTR、正式 analyzer 接入與獨立複核仍未完成；CSR 效能調查依使用者指示由既有工作處理。
