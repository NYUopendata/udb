# 回報命令測試的單一情境整理

本輪只修改 `ReportCheckCommandTests`。修改前完整原碼已在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/ReportCheckCommandTests.cs` 封存；SHA-256 `cdc86640193f339e976b4fad83bcf86ce4b0b615a5347e220be587a5366f` 與本輪起始 HEAD 一致，封存檔未改動。

| 原案例與診斷 | 分開後的業務判準 |
| --- | --- |
| 重送與撤權，CTR002 | 保留 Respond／Withdraw 兩種原有操作。重送案例確認相同請求仍回傳原收據；撤權案例確認已有收據也不能略過目前權限，且撤權後不進入儲存庫。 |
| 可選備註，CTR005 | 原迴圈的五個輸入值（null、空字串、空白換行、200 個 Unicode scalar、組合字元）逐一成案；保留空值正規化、原始文字與不透明資料版本判準。 |
| 撤回內容與權限，CTR005 | Comment 與 DataRevision 的兩個非法內容各自拒絕且不進入儲存庫；只有 Respond 能力不能執行 Withdraw。 |
| 授權前與授權中取消，CTR002 | 前者不得進入授權或儲存庫；後者不得進入儲存庫，兩者皆須傳遞取消。 |

本輪沒有新增輸入變體或排列組合。原迴圈內的多次操作改為各自可辨識的測試執行，加上確實不同的重送／撤權與取消邊界，讓測試執行數由 1808 增至 1817。這個數字只用於回歸對帳，不能代表功能數或完成率。

以 WI-18-0004 原版 CSharpTestRule Analyzer/Contracts 暫時載入，`dotnet build --no-restore -t:Rebuild -p:UseSharedCompilation=false`：本檔 CTR002 2、CTR005 2 降至 0；API 測試整體唯一診斷從 76 降至 72（CTR002 63、CTR005 9）。其餘 72 筆既有診斷使分析器建置退出碼仍為 1，正式 gate 未通過。暫時的 `Directory.Build.targets` 已移除，完整原始輸出收在 `probe-logs.tar.gz`。

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore --filter FullyQualifiedName~ReportCheckCommandTests` 通過 58/58；完整 API 測試通過 1817/1817。這些是隔離服務與替身儲存庫測試，不是正式 SQL、IdentityServer 或 E／AC 驗收。正式分析器接入、剩餘 CTR、獨立複核及 WI-18 驗收尚未完成。CSR 效能調查依使用者指示交由既有工作處理。
