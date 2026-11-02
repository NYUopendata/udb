# Report Query Dependencies

## 總覽

`slnOpenInfo/OpenInfo.csproj` 直接引用了這些與報表查詢密切相關的 project：

- `Infrastructure.WebExtension`
- `Infrastructure`
- `IP_Web.DataAccess.Heip`
- `IP_Web.DataAccess.IP`
- `IP_Web.DataAccess.Repository`
- `IP_Web.Domain`
- `IP_Web.Domain.Common`
- `IP_Web.Domain.Evaluation`
- `IP_Web.Domain.Finance`
- `IP_Web.Domain.ReportBase`
- `IP_Web.Domain.ReportVerification`
- `IP_Web.Domain.School`
- `IP_Web.Domain.Student`
- `IP_Web.Domain.System`
- `IP_Web.Domain.Teacher`
- `IP_Web.Domain.Research`
- `IP_Web.Service.Report`
- `IP_Web.Service.ReportBase`
- `IP_Web.Service.ReportVerification`
- `IP_Web.Service.System`

這表示 `Report` controller 不是薄薄一層 UI，而是直接站在大量 domain/service/data project 之上。

## 標準報表 controller 相依鏈

```mermaid
flowchart TD
  A[Concrete Report Controller] --> B[ReportBaseController<TViewModel>]
  B --> C[IReadOnlyAppService<TViewModel>]
  C --> D[ReadOnlyAppReportService<TViewModel>]
  D --> E[IReadOnlyReportService<TViewModel>]
  E --> F[ReadOnlyReportService<TViewModel> 或 ReadOnlyReportService<TViewModel,TEntity>]
  F --> G[Domain ServiceLayer Implementation]
  G --> H[IReadOnlyRepository<TEntity> 或 OpenData Provider Interface]
  H --> I[IP_Web.DataAccess.Repository]
  I --> J[IP_Web.DataAccess.IP / IP_Web.DataAccess.Heip]
  J --> K[SQL Server / View]
```

## 標準報表 controller 的側向依賴

```mermaid
flowchart TD
  A[Concrete Report Controller] --> B[IReadOnlyReportModel<TViewModel>]
  A --> C[IStatCardAppService<TViewModel>]
  A --> D[DefinitionCollection]
  B --> E[畫面 Partial / Form 狀態]
  C --> F[TourCard / 統計卡]
  D --> G[統計說明 / 匯出欄位語意]
  D --> H[Static udata json fallback]
```

## 具體實例：`StatStudentController`

### Controller constructor 依賴

- `IStatStudentService`
- `IReadOnlyAppService<StatStudentViewModel>`
- `IStatCardAppService<StatStudentViewModel>`
- `IReadOnlyReportModel<StatStudentViewModel>`
- `StatStudentDefinitionCollection`

### 對應鏈

```text
StatStudentController
-> ReportBaseController<StatStudentViewModel>
-> IReadOnlyAppService<StatStudentViewModel>
-> IP_Web.Service.Report.ReadOnlyAppReportService<StatStudentViewModel>
-> IStatStudentService / IReadOnlyReportService<StatStudentViewModel>
-> IP_Web.Domain.Student.ServiceLayer.StatStudentService
-> IP_Web.Domain.Service.Report.ReadOnlyReportService<StatStudentViewModel, OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW>
-> IStatStudent / IReadOnlyRepository<OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW>
-> IP_Web.DataAccess.Heip / Repository / underlying report view
```

### 旁路

- `StatStudentDefinitionCollection`
  - 優先讀 `Static/udata/json/{CurrentAcademicYear}/學生類/StatStudent.json`
  - 找不到就 fallback 到硬編碼定義
- `IReportDisplayFormService`
  - 決定 `NEXT/NOW` 匯出表頭、欄位
- `CurrentStateSpecification<StatStudentViewModel>`
  - 參與 sample/stat card 的聚合邏輯

## `ReadOnlyAppReportService<TViewModel>` 的角色

它是 MVC controller 跟 domain 報表 service 之間的橋接層：

1. 接收 controller 傳來的 `Parameter` JSON。
2. 判斷目前使用者是否是 `IsReportAuditOperator`。
3. 視 `AuditStatus` 決定是否進入 audit 查詢語義。
4. 轉呼叫底層 `_ReportService.FilterExecuting(Parameter, IsAudit)`。
5. 另外提供：
   - `ExportSheetHeader`
   - `ExportSheetColumn`
   - `ExportStatisticalDefinition`
   - `MoneyUnit`

這也是為什麼 controller 看起來只做 `GetAll(Parameter)`，實際上背後已經摻入報表顯示設定與 audit 規則。

## `ReadOnlyReportService` 抽象層的角色

### `ReadOnlyReportService<TViewModel>`

- 適合直接由 provider 或聚合邏輯提供 `GetAll()` 的情境。
- 提供：
  - `FilterExecuting(Parameter, IsAudit)`
  - `GetAll()`
  - `AddCondition(...)`
  - `GetAllbyMemory(...)`

### `ReadOnlyReportService<TViewModel, TEntity>`

- 適合直接綁 `IReadOnlyRepository<TEntity>` 的情境。
- 內建：
  - AutoMapper `TEntity <-> TViewModel`
  - `Repository.GetQueryable()`
  - `GetAll(whereCondition)`
  - `Query(...)`
  - `Count(...)`
  - 記憶體快取讀取

## 舊式 `FilterBaseController` 相依鏈

```mermaid
flowchart TD
  A[StatStudentStatisticsController / TourStatStudentStatisticsController] --> B[FilterBaseController<...>]
  B --> C[StatStudentStatisticsReportViewService 或 StatStudentService]
  C --> D[MemoryCache / Service.GetAll]
  D --> E[Controller 內手動篩選]
  E --> F[PartialView / TourReportBasePage]
```

### 可見限制

- `FilterBaseController` 原始碼未在 repo 中。
- `StatStudentStatisticsController` 使用 `IP_Web.Service.Student.OpenData` namespace，但本 repo 可直接讀到的 `StatStudentService` 在 `IP_Web.Domain.Student.ServiceLayer`。
- 因此這條鏈可以看到入口與部分 service，但無法像 `ReportBaseController` 那樣完整展開基底源碼。

## `ReportController` 目錄鏈

```text
ReportController
-> RptGeoupService (IP_Web.Service.ReportBase)
-> ContextManager.GetObjectSet(...)
-> SBR_REPORT_DISPLAY / SBR_REPORT_GROUP
-> DataAccessIP context
```

這條鏈不是查詢單一報表資料，而是查「有哪些報表要顯示」。

## 外部套件與基礎設施依賴

- `GemBox.Spreadsheet`
  - 用於 `Export` 產生 Excel/ODS/CSV
- `Newtonsoft.Json`
  - 參數反序列化
- `Infrastructure.Helper.*`
  - `Result`、`PageParameter`、`MemoryCache`、validation specification
- `Infrastructure.WebExtension.*`
  - `FormDataRequest`、`PagingAttribute`、form model contracts
- `EntityFramework`
  - `ContextManager`、`AsNoTracking()`、底層資料來源

*最後更新：2026-07-09*
