# 學校進度清單的完整名冊與 HTTP 分頁案例整理

本輪只修改 `SchoolProgressListTests.cs` 與 `SchoolProgressListApiTests.cs`。修改前完整原碼已封存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/`；兩檔 SHA-256 分別為 `dcd876bcb0bb6c3828e02a0b819a8c2e1ef61d635f070a817aff26a47e6d4a8b`、`ef14995f10445a0e8dbba69ea74ddee1ced036e4a538b9a11d0746e32cd8cf90`，均與起始 HEAD 一致；封存檔未改動。

| 原案例 | 本輪處理與保留的判準 |
| --- | --- |
| 全名冊與逐校 Get 對照，CTR005 | List 仍須列出未開始、進行中、已完成、零適用四種狀態及全部四所學校；原迴圈對四校的 Get 投影對照改成四列獨立案例，逐校比較進度、ETag 與快照時間，沒有刪減學校。 |
| 統計代碼排序與換頁，CTR002 | 同一換頁流程先取得兩頁，再確認首列、名稱不洩漏於 token、頁大小調整後到結尾及授權查詢次數。 |
| HTTP 預設／上限與撤權，CTR002 | 預設兩筆、下一頁指定超上限但到結尾；簽發的游標在權限撤銷後不能繼續讀取且儲存庫不再新增讀取，分案驗證。 |
| HTTP 篩選排序與零筆，CTR002 | 進行中學校依名稱降冪回傳；不符合學校＋狀態條件時回傳空清單且無下一頁，分案驗證。 |

原迴圈的四所學校改為四次獨立執行，加上兩個原本混合的 HTTP 行為分案，完整 API 測試由 1827 增至 1833；沒有新增輸入組合，這個數字只用於回歸對帳。以 WI-18-0004 原版 CSharpTestRule Analyzer/Contracts 暫時載入，`dotnet build --no-restore -t:Rebuild -p:UseSharedCompilation=false`：兩檔合計 3 筆 CTR002、1 筆 CTR005 降至 0；整體唯一診斷由 50 降至 46（CTR002 40、CTR005 6）。其餘 46 筆仍使分析器建置退出碼為 1，正式 gate 未通過。暫時的 `Directory.Build.targets` 已移除，原始輸出收在 `probe-logs.tar.gz`。

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore --filter 'FullyQualifiedName~SchoolProgressListTests|FullyQualifiedName~SchoolProgressListApiTests'` 通過 98/98；完整 API 測試通過 1833/1833。這些使用合成身分、替身名冊與資料快照，不能代表正式 IdentityServer、SQL、即時全校報表或 WI-18 E／AC 驗收。剩餘 CTR、正式 analyzer 接入與獨立複核仍未完成；CSR 效能調查依使用者指示由既有工作處理。
