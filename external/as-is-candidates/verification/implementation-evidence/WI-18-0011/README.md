# 回報歷史讀取的授權與分頁測試整理

本輪只修改 `CheckResponseReadTests`。修改前完整原碼已封存在 `test-problem-sources/development/WI-18-0004/analyzer-baseline/src/verification/tests/IP.Verification.Api.Tests/CheckResponseReadTests.cs`，SHA-256 `680e01e435099803bab65ac053169b3fc381c8cce8b437b184868fd708372343` 與本輪起始 HEAD 一致；封存檔未改動。

| 原診斷範圍 | 本輪處理及保留的業務判準 |
| --- | --- |
| 歷史能力、跨校／跨期拒絕、失效快照及依賴故障的 Get／List，CTR002 | 同一條授權或資料完整性規則須在兩種讀取入口得到一致結果；先取得兩份觀察，再確認拒絕／故障分類與儲存庫未被越權呼叫。原有角色、故障與資料變體維持。 |
| 空歷史與未來修訂號，CTR002 | 已知父資源沒有歷史時，List 為空成功、Get 第一筆為不存在；已有第一筆時，Get 未來修訂號仍為不存在，分成獨立案例。 |
| 游標綁定、授權撤銷及過期，CTR002 | 保留 actor／parent／有效期／內容竄改變體；簽發的原 token 必須非空。撤權後不得進入儲存庫，換頁不延長原 token 有效期，兩者分案。 |
| 分頁巡覽，CTR002／CTR005 | 用 5 筆原有歷史作兩頁代表情境：先取 2 筆，新增第 6 筆後用同一 token 改取 3 筆。驗證數值排序、無重複或遺漏、原上界仍為 5、第二頁到結尾及新資料不混入；移除原先對 12 筆資料的迴圈遍歷。原始多頁案例可由封存檔追溯。 |
| `long.MaxValue` 與非法資源形狀，CTR002 | 極大修訂號的合法 Get 與不完整 List 分案；非法 Get 名稱、以 response 當 List parent、null List 請求仍應先於授權與儲存庫拒絕。 |

這次只增加三個可辨識的獨立執行：已有歷史時讀取未來修訂號、撤權後重用 token、極大修訂號 List 資料不完整。測試數由 1817 增至 1820；不以數量代表完成率。

以 WI-18-0004 原版 CSharpTestRule Analyzer/Contracts 暫時載入 API 測試專案，`dotnet build --no-restore -t:Rebuild -p:UseSharedCompilation=false`：本檔 10 筆 CTR002、1 筆 CTR005 降至 0；整體唯一診斷由 72 降至 61（CTR002 53、CTR005 8）。其餘 61 筆仍使分析器建置退出碼為 1，正式 gate 未通過。暫時的 `Directory.Build.targets` 已移除，原始輸出收在 `probe-logs.tar.gz`。

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet test src/verification/tests/IP.Verification.Api.Tests/IP.Verification.Api.Tests.csproj --no-restore --filter FullyQualifiedName~CheckResponseReadTests` 通過 80/80；完整 API 測試通過 1820/1820。這些是替身授權與儲存庫的應用服務測試，不能代表正式 IdentityServer、SQL 或 WI-18 的 E／AC 驗收。剩餘 CTR、正式 analyzer 接入及獨立複核仍未完成；CSR 效能調查依使用者指示由既有工作處理。
