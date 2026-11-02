# Report Base Set Report Display Structure

## 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `FilterFormBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `FilterFormBaseController` |
| `Filter(string parameters)` | HTTP POST | `FilterFormBaseController` |
| `AddNew / Edit / Delete` | 主表 CRUD | `EditFormBaseController` |
| `RemoveCache(FormDataRequest Parameter)` | HTTP action | `ReportDisplayController` |
| `ClearCache()` | HTTP POST | `ReportDisplayController` |

## 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `ReportDisplayViewModel` | 表冊主檔資料 | `IP_Web.Service.ReportBase/ViewModel/ReportDisplayViewModel.cs` |
| `ReportDisplayParameters` | 篩選條件 | `IP_Web.Service.ReportBase/PageParameter/ReportDisplayParameters.cs` |
| `IReportDisplayService` | 表冊 service 能力 | `IP_Web.Service.ReportBase/Interface/IReportDisplayService.cs` |

## 關聯 detail

| 功能 | 關聯鍵 |
|---|---|
| `ReportDisplayContact` | `REPORT_DISPLAY_KEY` |
| `ReportOperator` | `REPORT_DISPLAY_KEY` |

*最後更新：2026-07-09*
