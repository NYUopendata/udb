# Report Query Context

## Context

- `slnOpenInfo/Controllers/Report` 是公開報表查詢入口，包含：
  - `ReportController`：分類頁與報表清單
  - `148` 支分類報表 controller
  - `StatStudentStatisticsController`：舊式統計入口
- `slnOpenInfo/Controllers/ReportBase` 提供 `7` 個共通基底 controller，真正被大量使用的是 `ReportBaseController<TViewModel>`。
- 現行主流報表 controller 幾乎都只是薄封裝：
  - 設定 `ControllerName`
  - 設定 `DisplayForm`
  - 設定 `FilterForm`
  - 設定 `RptType`
  - 注入 `DefinitionCollection`
  - 在 `Initial()` 準備 `ViewBag` 篩選選單

## Responsibility

- 提供依分類瀏覽報表的入口。
- 提供標準化的查詢、分頁、PartialRead、TourRead、Export、Download。
- 把各報表自身的篩選欄位與統計說明，透過 `DefinitionCollection` 與 `Initial()` 動態掛到畫面。
- 讓不同領域報表共用同一套查詢 / 匯出框架，同時保留 domain-specific service。

## Boundary

- 本 artifact 聚焦在 controller 與它直接呼叫的 application/domain/report service 鏈。
- 不逐支展開每個 `View`、`Static/udata/json` 定義檔內容。
- 不逐支展開所有 `IP_Web.Domain.*` 報表 service 的內部 SQL/Repository 實作，只描述已讀到的共通抽象與明確可見的依賴路徑。
- `FilterBaseController` 本體不在目前 repo 原始碼中，因此舊式報表家族只能追到可見 controller 與可讀 service/namespace 邊界。

## Outcome

### 成功

- 可以把 `Report` 視為一個獨立子系統，而不是 150 支互不相干的 controller。
- 可以區分三條主線：
  - 報表分類導覽線：`ReportController`
  - 標準報表查詢線：`ConcreteReportController -> ReportBaseController<TViewModel>`
  - 舊式報表查詢線：`StatStudentStatisticsController` / `TourStatStudentStatisticsController`
- 可以明確看出查詢與匯出並不直接停在 MVC controller，而是一路深入 `IP_Web.Service.*`、`IP_Web.Domain.*`、`IP_Web.DataAccess.*`。

### 失敗 / 風險

- 若只讀單一 controller，容易誤判它有很多商業邏輯；實際上大多只是設定 `FormModel` 和篩選下拉。
- 若不追 `ReadOnlyAppReportService`、`ReadOnlyReportService`，會看不出 `AuditStatus`、記憶體快取、欄位定義、匯出欄位來源。
- 若不追 `OpenInfo.csproj` project references，會低估跨專案 / 外部 DLL 的耦合深度。

## Constraints

- `Report` 類報表主要是唯讀查詢與匯出，不是 CRUD 主系統。
- `ReportBaseController<TViewModel>` 強依賴 JSON 參數格式與 paging validator。
- 匯出路徑依賴 `AppSettings["exportGuidFile"]`。
- 報表統計說明可能來自 JSON 定義檔，也可能 fallback 到硬編碼 `DefinitionCollection`。

*最後更新：2026-07-09*
