# Current State

## 已驗證的 repo 與事實

### `report.web`

位置：

- `/home/cys/core/projects/程式碼/report.web/report.web.sln`

solution 內目前有：

- `web/Report.Frontend`
- `accountingurl.api`
- `tests/Report.UnitTests`

### `Report.API`

位置：

- `/home/cys/core/projects/程式碼/Report.API`

目前可直接讀到的內容非常少，實際上接近空倉或剛建立狀態；至少在本次掃描中，尚未看到與 `openapi.yaml` 對應的已實作 API 專案結構。

## `Report.Frontend` 現況

### 技術型態

- ASP.NET Core MVC
- `TargetFramework = net9.0`

### 已有能力

- 透過 `IReportService` 呼叫外部 API
- 目前已實作 `GetReportHeadersAsync(categories, report)`
- `HeaderHelper` 可根據 JSON header 結構計算 `colSpan` / `rowSpan`
- `AppSetting.BaseURI` 由環境或設定檔提供

### 已驗證的限制

- `HomeController.Index()` 目前寫死：
  - `categories = "學生類"`
  - `report = "StatStudent"`
- `_FilterForm.cshtml`、`_ResultForm.cshtml`、`_DefinitionForm.cshtml` 目前大多是靜態 HTML 範例，不是由 API metadata 動態生成。
- `ReportService` 目前只抓 `headers`，尚未實作：
  - categories
  - report list
  - filters
  - definitions
  - query data
  - pagination
  - export/download

## `report.web` 對新架構的意義

它已經證明兩件事：

1. 通用容器是可行的
2. 標題可由外部 API 驅動

但它距離最終目標仍有差距：

- 啟動參數仍是 hard-coded
- 容器狀態模型尚未抽象化
- 其他報表資源還未 API 化

## `Report.API` 對新架構的意義

因為 `Report.API` 目前尚未 materialize，所以 `openapi.yaml` 在這個階段具有兩個角色：

- 契約草案
- 架構目標

也因此，本次 migration overview 必須明確區分：

- 現在有什麼
- 目標要成為什麼
