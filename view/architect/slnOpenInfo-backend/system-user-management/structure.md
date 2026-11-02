# System User Management Structure

## 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `FilterFormBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `FilterFormBaseController` |
| `Filter(string parameters)` | HTTP POST | `FilterFormBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel model)` | HTTP GET/POST | `EditFormBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> model)` | HTTP GET/POST | `EditFormBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> model)` | HTTP GET/POST | `EditFormBaseController` |
| `PermissionReset(string UserId)` | HTTP POST | `UserController` |
| `SendMail(string UserId)` | HTTP POST | `UserController` |
| `SendAlarmNotify(string UserId)` | HTTP POST | `UserController` |

## 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysUserViewModel` | 使用者主資料 | `IP_Web.Service.System/Viewmodel/SysUserViewModel.cs` |
| `SysUserGroupMatchViewModel` | 使用者與群組對應 | `IP_Web.Service.System/Viewmodel/SysUserGroupMatchViewModel.cs` |
| `UserParameterRequest` | 使用者篩選條件 | `IP_Web.Service.System.PageParameter` |
| `FormDataRequest` / `FormModel<T>` | 表單與 modal 基底契約 | `Infrastructure.WebExtension.Form` |

## 相關基底與 service

| 元件 | 角色 |
|---|---|
| `FilterFormBaseController` | 清單、分頁、Filter 入口 |
| `EditFormBaseController` | CRUD、system value 補值、完整頁 / partial 頁切換 |
| `ISysUserService` | 使用者主表、密碼、重置、寄信 |
| `ISysUserGroupService` | 群組下拉來源 |
| `ISysUserGroupMatchService` | 群組對應 join 與篩選來源 |

*最後更新：2026-07-09*
