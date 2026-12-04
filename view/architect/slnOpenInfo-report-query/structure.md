# Report Query Structure

## Controller 家族

### 1. 目錄導覽

| 類別 | 型別 | 說明 |
|---|---|---|
| `ReportController` | 具體 controller | 報表分類頁與明細列表 |

### 2. 標準報表查詢

| 類別 | 型別 | 說明 |
|---|---|---|
| `ReportBaseController<TViewModel>` | 抽象基底 | 標準報表查詢、PartialRead、TourCard、Export、Download |
| `Evaluation/*Controller` | 具體 controller | 校務評鑑類報表 |
| `Finance/*Controller` | 具體 controller | 財務類報表 |
| `Research/*Controller` | 具體 controller | 研究類報表 |
| `School/*Controller` | 具體 controller | 校務類報表 |
| `Student/*Controller` | 具體 controller | 學生類報表 |
| `Teahcer/*Controller` | 具體 controller | 教職類報表 |

### 3. 舊式查詢

| 類別 | 型別 | 說明 |
|---|---|---|
| `StatStudentStatisticsController` | 具體 controller | 舊式學生統計入口 |
| `TourStatStudentStatisticsController` | 具體 controller | Tour 模式學生統計入口 |
| `FilterBaseController<...>` | 外部基底 | 原始碼未在目前 repo 中出現 |

## 共通抽象

| 名稱 | 來源 | 角色 |
|---|---|---|
| `IReadOnlyAppService<TViewModel>` | `Infrastructure/Service/Interface/IReadOnlyAppService.cs` | controller 對外唯讀查詢入口，只有 `GetAll(string Parameter)` |
| `IReadOnlyReportModel<T>` | `IP_Web.Domain.Report.WebExtension.Interface` | 報表頁面模型契約 |
| `IStatCardAppService<TViewModel>` | `IP_Web.Service.Report` | Tour/統計卡片輸出 |
| `IReportExport` | `IP_Web.Domain.Service.Interface` / `IP_Web.Service.Report` | 匯出欄位、表頭、統計定義、金額單位 |
| `ReadOnlyAppReportService<TViewModel>` | `IP_Web.Service.Report` | 把 controller 的 `GetAll(Parameter)` 轉交給底層 `IReadOnlyReportService<TViewModel>` |
| `ReadOnlyReportService<TViewModel, TEntity>` | `IP_Web.Domain.Service.Report` | 以 repository / definition collection 建立唯讀報表 domain service |
| `ReadOnlyReportService<TViewModel>` | `IP_Web.Domain.Service.Report` | 不直接綁定 repository 類型的唯讀報表 domain service |

## `ReportBaseController<TViewModel>` 對外行為

| 介面 | 類型 | 說明 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | 載入 `ReportBasePage` |
| `Filter(string parameters)` | HTTP POST | 執行查詢並回 `DisplayForm` partial |
| `Read(FormDataRequest Parameter)` | HTTP POST | 分頁刷新 |
| `PartialRead(FormDataRequest Parameter)` | HTTP POST | 分頁刷新別名 |
| `TourCard(string Card, string Parameter)` | HTTP action | 產生統計卡 |
| `TourFilter(string Parameter)` | HTTP action | Tour 模式查詢 |
| `Export(string FileType, string Parameter)` | HTTP POST | 產生暫存匯出檔 |
| `Download(string fileGuid, string fileName)` | HTTP GET | 下載匯出檔 |
| `CreateUniversityList(string[] BuildType, string[] UniversityType, string RptType)` | HTTP action | 動態學校清單 |
| `Initial(FormDataRequest Parameter)` | 抽象覆寫 | 各報表準備篩選資料 |
| `FilterExecuting(string Parameter)` | virtual | 預設走 `ReadOnlyAppReportService.GetAll` |

## 具體 controller 的最小差異面

大多數具體 controller 只有這幾件事：

1. 注入 domain/service layer service 介面。
2. 注入 `IReadOnlyAppService<TViewModel>`。
3. 注入 `IStatCardAppService<TViewModel>`。
4. 注入 `IReadOnlyReportModel<TViewModel>`。
5. 注入該報表專屬 `DefinitionCollection`。
6. 在建構子設定：
   - `FormModel.ControllerName`
   - `FormModel.DisplayForm`
   - `FormModel.FilterForm`
   - `FormModel.RptType`
   - `FormModel.DefinitionCollection`
7. 在 `Initial()` 準備 `ViewBag` 的 Period / BuildType / UniversityType / UniversityList / domain-specific 下拉。

## 分類規模

| 分類 | controller 數量 |
|---|---:|
| `Student` | 53 |
| `Teahcer` | 39 |
| `Finance` | 19 |
| `School` | 19 |
| `Research` | 13 |
| `Evaluation` | 5 |

*最後更新：2026-07-09*
