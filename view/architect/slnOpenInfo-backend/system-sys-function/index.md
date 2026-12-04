# System Sys Function

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/SysFunctionController.cs`

## Context

- 此功能維護系統功能節點主檔，內容包括功能名稱、節點類型、父子層級、控制器與 action 名稱。
- `SysFunctionController` 繼承 `EditBaseController`，以清單 + partial modal 的模式操作。
- 這些資料會成為登入後 menu 建構與群組授權對應的基礎資料。

## 責任

- 顯示功能節點清單。
- 建立、修改、刪除 `SYS_B_FUNCTION`。
- 提供 `ROOT_TYPE`、`FUNCTION_TYPE`、父階功能清單等表單選項。

## 邊界

- 不維護群組授權對應，該責任在 `UserGroupFunctionController`。
- 不直接建立 menu 樹；menu 樹是在登入後由 `CreateMenu` 根據功能資料組成。
- controller 只查詢 `ROOT_TYPE == "Root"` 的功能當作父階候選。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 基底載入功能節點分頁 |
| 讀取分頁清單 | `Read` | 回 `_FunctionList` |
| 新增功能 | `GET/POST AddNew` | 顯示 `FunctionAddNew` |
| 編輯功能 | `GET/POST Edit` | 顯示 `_FunctionEdit` |
| 刪除功能 | `GET/POST Delete` | 顯示 `_FunctionDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 SysFunction/Index] --> B[Service.GetAll 分頁]
  B --> C[顯示 _FunctionList]
  C --> D{使用者操作}
  D -- 新增/編輯 --> E[BeforeAddorUpdate]
  E --> F[查詢 ROOT_TYPE / FUNCTION_TYPE / Root 功能]
  F --> G[顯示表單]
  G --> H[AfterConfirm]
  H --> I[SetSystemValue]
  I --> J[Service Add / Update]
  D -- 刪除 --> K[Service Delete]
  J --> L{是否成功}
  K --> L
  L -- 是 --> C
  L -- 否 --> M[回 partial 表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete` |
| `N2` | Request Validation | 分頁驗證、主鍵存在性、anti-forgery |
| `N3` | Service Execution | `SysComboBoxListService.Query`、`Service.Query`、`Add / Update / Delete` |
| `N4` | Projection | View、PartialView、Json |
| `N5` | Follow-up | 成功回清單，失敗留 modal |

## Outcome

### 成功

- 可維護功能節點主檔，包括 controller/action 與父子階層欄位。
- 表單可選擇根節點類型、功能類型與父階功能。

### 失敗

- `Edit/Delete` 缺主鍵時回 `400`。
- 查無資料時回 `404`。
- service 失敗時回 partial 表單，不會切回清單。

### 例外

- `BeforeAddorUpdate` 直接 new `SysComboBoxListService()`，沒有經過 DI，表示這個依賴注入模式與其他 controller 不一致。
- 父階功能選單只載入 `ROOT_TYPE == "Root"` 的功能，不含其他類型節點。

## Constraints

- `ROOT_TYPE` 與 `FUNCTION_TYPE` 選項來自 `SysComboBoxListService.Query(...)`。
- 父階功能選單來自 `Service.Query(x => x.ROOT_TYPE == "Root")`。
- 所有提交仍由 `EditBaseController.SetSystemValue` 負責補齊 system 欄位。

## 業務邏輯

- `BeforeAddorUpdate` 讀取三組表單資料：根節點類型、功能類型、父階功能。
- `AfterConfirm` 目前不含額外商規，只保留新增 / 修改分支骨架。
- 功能資料之後會被 `CreateMenuItem` 用來組出 menu 樹，因此 `CONTROLLER`、`ACTION`、`FATHER_FUNCTION_KEY` 都是關鍵欄位。

## 禁止

- 不可把此功能當成權限配置本身；它維護的是「可授權的功能節點」。
- 不可假設所有功能都能當父節點；目前實作只把 `ROOT_TYPE == Root` 的資料放進父階選單。

## 條件

- `ISysFunctionService` 必須可注入。
- `SysComboBoxListService` 必須能查到 `ROOT_TYPE` 與 `FUNCTION_TYPE` 字典資料。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `EditBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `EditBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `EditBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `EditBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `EditBaseController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysFunctionViewModel` | 功能節點主資料 | `IP_Web.Service.System/Viewmodel/SysFunctionViewModel.cs` |
| `SYS_B_FUNCTION` | 功能實體 | `IP_Web.DataAccess.IP` |
| `SysComboBoxListService` | 字典資料查詢來源 | `IP_Web.Service.System` |

*最後更新：2026-07-08*
