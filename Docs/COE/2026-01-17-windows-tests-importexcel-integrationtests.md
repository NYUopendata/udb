# COE - windows-tests ImportExcel.IntegrationTests 失敗

日期: 2026-01-17
範圍: GitHub Actions `windows-tests`（push/workflow_dispatch）
狀態: 已修正主要錯誤，等待 workflow_dispatch 驗證

## 影響
- Windows CI 建置失敗，阻斷 `ImportExcel.IntegrationTests` 的執行與後續合併流程

## 症狀與訊息
- `ImportExcel.IntegrationTests` 建置錯誤: `CS0246` 找不到 `IP_Web` 命名空間
- 相關警告:
  - `Dapper` 組件無法解析（`IP_Web.Service.ReportVerification`）
  - `System.Threading.Tasks.Extensions` 版本衝突（IntegrationTests 依賴與 `ImportExcel` 輸出不同版本）

## 根因
- `ImportExcel.IntegrationTests` 使用 `IP_Web.Service.System.Interface`，但專案未引用 `IP_Web.Service.System`，導致編譯時缺少命名空間。
- 新增 `ImportExcel` 建置後觸發 `IP_Web.Service.ReportVerification` 的組件解析，CI 未完整還原 packages.config 相關相依，產生警告。
- 測試專案與被測專案引用的 `System.Threading.Tasks.Extensions` 版本不同，導致版本衝突警告。

## 處置
- 新增 `ImportExcel.IntegrationTests` 對 `IP_Web.Service.System` 的 `ProjectReference`，修正 `CS0246`。

## 後續預防
- 確認 `windows-tests` 在含 packages.config 的專案上可完整還原相依（若需，補上 NuGet 還原步驟）。
- 盤點 `System.Threading.Tasks.Extensions` 版本，視需求統一或加入明確綁定策略。
- 以 `workflow_dispatch` 驗證修正後流程，確認 CI 無錯誤通過。

## 相關變更
- `ImportExcel.IntegrationTests/ImportExcel.IntegrationTests.csproj`
