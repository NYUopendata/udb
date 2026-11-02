# Verification Qa Opendata Stat Audit Signature Structure

## 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `MasterBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `MasterBaseController` |
| `AddNew / Edit / Delete` | 主表 CRUD | `MasterBaseController` |
| `FileUpload()` | HTTP POST | `QaOpendataStatAuditSignatureController` |

## 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `QaOpendataStatAuditSignatureViewModel` | 核章簽名主表 | `IP_Web.Service.ReportVerification/ViewModel/QaOpendataStatAuditSignatureViewModel.cs` |
| `SysFileViewModel` | 上傳後的檔案 metadata | `IP_Web.Service.System/Viewmodel/SysFileViewModel.cs` |

## 關聯元件

| 元件 | 角色 |
|---|---|
| `IQaOpendataStatAuditSignatureService` | 主表 CRUD |
| `IQaOpenDataCurrentStatusService` | FinishStatus 檢查 |
| `IUniversityMtlService` | 可選學校來源 |
| `ISysFileService` | 檔案 metadata 寫入 |

*最後更新：2026-07-09*
