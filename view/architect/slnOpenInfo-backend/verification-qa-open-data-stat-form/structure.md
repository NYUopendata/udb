# Verification Qa Open Data Stat Form Structure

## 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `MasterBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `MasterBaseController` |
| `AddNew / Edit / Delete` | 主表 CRUD | `MasterBaseController` |
| `Preview(FormDataRequest Parameter)` | HTTP action | `QaOpenDataStatFormController` |
| `Close(FormDataRequest Parameter)` | HTTP POST | `QaOpenDataStatFormController` |
| `Commit(FormDataRequest Parameter)` | HTTP POST | `QaOpenDataStatFormController` |
| `Download(string user, string fileType)` | HTTP action | `QaOpenDataStatFormController` |
| `ProxyReportRead(string reportId, string filterParameters)` | HTTP action | `QaOpenDataStatFormController` |

## 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `QaOpenDataStatFormAuditViewModel` | 檢核作業主表 | `IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatFormAuditViewModel.cs` |
| `QaOpenDataStatAuditResultViewModel` | Commit 時建立的結果明細 | `IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditResultlViewModel.cs` |
| `AuditResultViewModel` | 預覽投影 | `IP_Web.Service.ReportVerification/ViewModel/AuditResultViewModel.cs` |

## 關聯 service

| 元件 | 角色 |
|---|---|
| `IQaOpenDataStatFormAuditService` | 主表 processing 清單、主表 CRUD |
| `IQaOpenDataCurrentStatusService` | 大學端 current status 重算 |
| `IQaOpenDataStatAuditResultService` | Commit 時新增結果 |
| `ISysUserService` | 下載用使用者查詢 |
| `IUniversityMtlService` | 下載用學校查詢 |
| `ISysSequenceService` | 建 key、取得系統時間 |

*最後更新：2026-07-09*
