# Report Query Rules

## Business Rules

- `ReportController.DetailReportList` 不是硬編碼所有報表，而是依 `SBR_REPORT_DISPLAY` 與 `SBR_REPORT_GROUP` 的啟用資料組清單。
- `ReportDisplayStatus=Current` 時，報表清單只取 `DISPLAY_ON_OPENDATA` 包含 `Current` 的資料。
- 標準報表查詢使用 `ParameterRequest` / domain-specific request 的 JSON 參數來決定分頁與篩選。
- `ReadOnlyAppReportService.GetAll` 會依 `AuditStatus` 與 `IsReportAuditOperator` 切換查詢語義。
- `DefinitionCollection` 是報表統計說明與輸出定義的一級來源，且可從 JSON 檔動態載入。

## Preconditions

- `Filter` / `Read` / `PartialRead` / `TourFilter` 的參數必須是合法 JSON。
- `Export` 的 `FileType` 只能是允許的格式，現行程式碼明確處理 `xlsx`、`ods`、`csv`。
- `Download` 的 `fileName` 不能含 `/`、`\`、`:` 等非法路徑字元。
- `Initial()` 必須先設定好 `FormModel.Entity`，否則頁面初始 state 不完整。

## Forbidden / Guardrails

- 不可把具體報表 controller 當成主要商業邏輯所在；大多數邏輯其實在下層 `ReadOnlyAppReportService` / `ReadOnlyReportService` / domain service。
- 不可假設每支報表的匯出欄位是硬編碼在 controller；很多欄位改由 `ReportDisplayForm` 或 `DefinitionCollection` 決定。
- 不可把 `Report` 子系統視為只依賴本專案；它明顯跨 `IP_Web.Service.*`、`IP_Web.Domain.*`、`IP_Web.DataAccess.*`。
- 不可把 `FilterBaseController` 家族視為可完全在本 repo 追溯；基底源碼目前不可見。

## Notable Exceptions

- `StatStudentStatisticsController`、`TourStatStudentStatisticsController` 沒走 `ReportBaseController<TViewModel>`，而是舊式 `FilterBaseController` 路線。
- `TourStatStudentStatisticsController` 會直接在 controller 內用 `MemoryCache.Cache.Get(FormName, () => Service.GetAll())` 後再自行加條件。
- `StatStudentDefinitionCollection` 會先找 `Static/udata/json/{academicYear}/學生類/StatStudent.json`，找不到才 fallback 到硬編碼定義。
- `ReportBaseController.Export` 的資料查詢與檔案寫入在同一 action 內完成，且寫到 `AppSettings["exportGuidFile"]` 指定路徑。

## Missing Source Boundaries

- `FilterBaseController` 本體未在 repo 中找到。
- `OpenData.Models.ComBoBoxList.DropDownList` 的內部資料來源未在本次 artifact 深入展開。
- 部分 controller 引用的實體 service 實作雖能從 namespace 推回 domain project，但沒有逐一展開每支報表的底層 SQL。

*最後更新：2026-07-09*
