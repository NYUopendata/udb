# Report Query Flows

## 功能分流

| 路線 | 入口 | 核心基底 | 主要目的 |
|---|---|---|---|
| 報表分類導覽 | `ReportController` | 無共通報表基底 | 顯示類別與報表清單 |
| 標準報表查詢 | `Controllers/Report/*/*Controller.cs` | `ReportBaseController<TViewModel>` | 初始化篩選、查詢、分頁、PartialRead、匯出 |
| 舊式查詢 | `StatStudentStatisticsController`、`TourStatStudentStatisticsController` | `FilterBaseController<...>` | 舊式快取查詢與 Tour 入口 |

## 報表目錄流程

```mermaid
flowchart TD
  A[進入 ReportCategories] --> B[RptGeoupService.GetReportGroupList]
  B --> C[顯示報表分類]
  C --> D[進入 DetailReportList/RptType]
  D --> E[讀 SBR_REPORT_DISPLAY / SBR_REPORT_GROUP]
  E --> F[依 RptType 過濾報表]
  F --> G[決定 partialReportListPage]
  G --> H[顯示分類報表清單]
```

## 標準報表查詢流程

```mermaid
flowchart TD
  A[GET /Report/{Category}/{Controller}/Index] --> B[ConcreteController.Initial]
  B --> C[準備 ViewBag 與 FormModel.Entity]
  C --> D[回 ReportBasePage]
  D --> E[POST Filter(parameters)]
  E --> F[ReportBaseController.FilterExecuted]
  F --> G[ReadOnlyAppReportService.GetAll]
  G --> H[ReadOnlyReportService.FilterExecuting]
  H --> I[AsPagination]
  I --> J[回 PartialView(DisplayForm)]
  J --> K[POST Read / PartialRead]
  K --> L[重新套用 FilterExecuted]
  L --> M[更新局部分頁內容]
```

## 匯出流程

```mermaid
flowchart TD
  A[POST Export(FileType, Parameter)] --> B[驗證副檔名與 JSON 參數]
  B --> C[Deserialize ParameterRequest]
  C --> D[FilterExecuting 取出完整資料]
  D --> E[取 SheetHeader / SheetColumn]
  E --> F[GenerateExcel EntityToExcel]
  F --> G[GemBox Save 到 exportGuidFile 路徑]
  G --> H[回傳 handle 與 fileName]
  H --> I[GET Download(fileGuid, fileName)]
  I --> J[讀檔並回 FileStreamResult]
```

## 舊式統計 / Tour 流程

```mermaid
flowchart TD
  A[進入 StatStudentStatistics 或 TourStatStudentStatistics] --> B[Initial 載入下拉選單]
  B --> C[Filter / TourFilter]
  C --> D[MemoryCache.Cache.Get(FormName, Service.GetAll)]
  D --> E[controller 直接套 Year/BuildType/University/... 條件]
  E --> F[AsPagination]
  F --> G[回 PartialView 或 TourReportBasePage]
```

## 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `ReportCategories`、`DetailReportList`、`Index`、`Filter`、`Read`、`Export`、`Download` |
| `N2` | Request Validation | JSON 格式、paging 參數、匯出副檔名、檔名合法性 |
| `N3` | Service Execution | `GetReportGroupList`、`GetAll`、`FilterExecuting`、`GenerateExcel` |
| `N4` | Projection | `View`、`PartialView`、`Json`、`File` |
| `N5` | Follow-up | 分頁刷新、下載檔案、Tour 重新導頁 |

*最後更新：2026-07-09*
