# COE - windows-tests ImportExcel.IntegrationTests 失敗

日期: 2026-01-17
範圍: GitHub Actions `windows-tests`（push/workflow_dispatch）
狀態: 已通過 workflow_dispatch 驗證（run id: 21087279516）

## 影響
- Windows CI 建置失敗，阻斷 `ImportExcel.IntegrationTests` 的執行與後續合併流程

## 症狀與訊息
- `ImportExcel.IntegrationTests` 建置錯誤: `CS0246` 找不到 `IP_Web` 命名空間（已修正）
- `ImportExcel.IntegrationTests` 建置錯誤: `CS1628` out 參數被 lambda 捕捉（`InstituionalEvaluationHandlerTests.cs:131`）
- 相關警告:
- `Dapper` 組件無法解析（`IP_Web.Service.ReportVerification`）
- `System.Threading.Tasks.Extensions` 版本衝突（IntegrationTests 依賴與 `ImportExcel` 輸出不同版本）
- raw.log 顯示 workflow 仍使用較舊 commit（`a95c24b50`），需確認 dispatch 指向最新 commit
- 修正後仍有警告：`System.Runtime.CompilerServices.Unsafe` 版本衝突（已接受為已知警告，後續追蹤）

## 根因
- `ImportExcel.IntegrationTests` 使用 `IP_Web.Service.System.Interface`，但專案未引用 `IP_Web.Service.System`，導致編譯時缺少命名空間。
- 測試輔助方法以 `out` 參數傳遞 `unitOfWork`，lambda 捕捉 `out` 參數導致 `CS1628`。
- 新增 `ImportExcel` 建置後觸發 `IP_Web.Service.ReportVerification` 的組件解析，CI 未完整還原 packages.config 相關相依，產生警告。
- 測試專案與被測專案引用的 `System.Threading.Tasks.Extensions` 版本不同，導致版本衝突警告。

## 處置
- 新增 `ImportExcel.IntegrationTests` 對 `IP_Web.Service.System` 的 `ProjectReference`，修正 `CS0246`。
- 以區域變數取代 `out` 參數捕捉，修正 `CS1628`。
- 在 workflow 與本地 CI 加入 NuGet restore，確保 packages.config 相依可還原。
- 為 `ImportExcel.IntegrationTests` 加入 `System.Threading.Tasks.Extensions` 版本對齊。

## 後續預防
- 確認 `windows-tests` 在含 packages.config 的專案上可完整還原相依（若需，補上 NuGet 還原步驟）。
- 盤點 `System.Threading.Tasks.Extensions` 版本，視需求統一或加入明確綁定策略。
- 以 `workflow_dispatch` 驗證修正後流程，確認 CI 無錯誤通過。
- 確保 dispatch 使用最新 commit（必要時重新觸發）。

## 驗證
- workflow_dispatch run id: 21087093796（success）
- workflow_dispatch run id: 21087279516（success，Dapper 與 System.Threading.Tasks.Extensions 警告已消失）
- 警告處置：`System.Runtime.CompilerServices.Unsafe` 版本衝突已接受並納入後續追蹤

## 相關變更
- `ImportExcel.IntegrationTests/ImportExcel.IntegrationTests.csproj`
