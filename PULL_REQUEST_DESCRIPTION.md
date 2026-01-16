# 匯入：校務評鑑 bulk 改用 UnitOfWork

## 概述
將 `FrmInstituionalEvaluation` 的批次寫入改為 UnitOfWork + ReportRepository，保留既有資料表映射與欄位行為，同時補上 InMemory IntegrationTests 覆蓋 bulk 接收。

## 主要變更
- 改由 UnitOfWork 執行 bulk persistence，成功後 commit、例外時 rollback
- Processor/DI 鏈路注入 `Func<IUnitOfWork>`，避免直接依賴 `Agent_Conn`
- SqlReportRepository 加入 BatchSize=5000 與舊行為對齊
- 新增 `ImportExcel.IntegrationTests`，用 InMemory UoW 驗證 DataTable 寫入
- 規格檔同步收斂並新增變更紀錄

## 測試
- `dotnet build IP_Web.sln` ❌ 失敗：缺少 `servicesandwebapps/src/services/researchreport/intellectualproperty/intellectualproperty.infrastructure.csproj`
- `dotnet build ImportExcel/ImportExcel.csproj` ❌ 失敗：缺少 .NET Framework 4.8 Targeting Pack
- `dotnet test ImportExcel.IntegrationTests/ImportExcel.IntegrationTests.csproj` ⏸️ 未執行（上述 build 失敗）

## Checklist
- [ ] 安全性檢查（無密碼/SQL 注入）
- [ ] Build 通過
- [ ] Tests 通過
- [ ] 規格文件一致性確認
- [ ] 主要流程手動驗證

## 審查重點
- UnitOfWork 注入鏈是否在所有入口點都有提供
- bulk insert 的交易語意與舊行為差異
- IntegrationTests 覆蓋範圍是否足夠（rollback/error path）
