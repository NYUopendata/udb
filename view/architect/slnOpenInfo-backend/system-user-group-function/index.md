# System User Group Function

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/UserGroupFunctionController.cs`

## Context

- 此功能維護「使用者群組」對「系統功能」的授權對應。
- `UserGroupFunctionController` 繼承 `EditBaseController`，因此採用 partial modal 的新增、編輯、刪除互動模式。
- controller 會在表單前載入功能清單與群組清單供下拉選擇。

## 責任

- 顯示群組功能對應清單。
- 建立、修改、刪除 `SYS_B_USER_GROUP_FUNCTION` 關聯。
- 提供 UI 所需的可選功能與可選群組資料來源。

## 邊界

- 不負責建立功能主檔，功能主檔由 `SysFunctionController` 維護。
- 不負責建立使用者群組主檔，群組主檔由 `UserGroupController` 維護。
- controller 只取 `ACTIVE = Y` 的功能與群組供選單使用。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 基底顯示對應清單 |
| 讀取分頁清單 | `Read` | 基底讀取分頁後回 `_UserGroupFunctionList` |
| 新增對應 | `GET/POST AddNew` | 顯示 `UserGroupFunctionAddNew` |
| 編輯對應 | `GET/POST Edit` | 顯示 `_UserGroupFunctionEdit` |
| 刪除對應 | `GET/POST Delete` | 顯示 `_UserGroupFunctionDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 UserGroupFunction/Index] --> B[Service.GetAll 分頁]
  B --> C[顯示 _UserGroupFunctionList]
  C --> D{使用者操作}
  D -- 新增/編輯 --> E[BeforeAddorUpdate 載入 FunctionList / UserGroupList]
  E --> F[顯示表單]
  F --> G[AfterConfirm]
  G --> H[SetSystemValue]
  H --> I[Service Add / Update]
  D -- 刪除 --> J[Delete 確認]
  J --> K[Service Delete]
  I --> L{是否成功}
  K --> L
  L -- 是 --> C
  L -- 否 --> M[回 Partial 表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete` |
| `N2` | Request Validation | 分頁參數、主鍵存在性、anti-forgery |
| `N3` | Service Execution | `ContextManager.GetObjectSet`、`Service.Add / Update / Delete` |
| `N4` | Projection | PartialView、View、Json |
| `N5` | Follow-up | 成功回清單，失敗回 modal |

## Outcome

### 成功

- 可建立使用者群組與功能的授權關聯。
- 表單顯示時可選擇有效群組與有效功能。
- 成功提交後透過基底回傳成功結果並更新清單。

### 失敗

- `Edit/Delete` 缺少主鍵時回 `400`。
- 查無資料時回 `404`。
- service 失敗時回傳 partial form 讓前端留在編輯視窗。

### 例外

- `BeforeAddorUpdate` 直接用 `ContextManager.GetObjectSet` 讀資料，而不是透過 service 包裝，表示選單來源與主清單來源的責任切分不一致。
- controller 未限制同一群組是否重複綁定相同功能，是否重複取決於 service 或 DB constraint。

## Constraints

- 選單只載入 `ACTIVE = "Y"` 的 `SYS_B_FUNCTION` 與 `SYS_B_USER_GROUP`。
- `EditBaseController` 的 `Edit/Delete` 成功回傳 JSON，其中包含前端刷新 URL。
- 新增、修改、刪除都透過 `SetSystemValue` 補 key 與 audit 欄位。

## 業務邏輯

- `BeforeAddorUpdate` 會用 `ContextManager` 讀功能表與群組表，並放進 `ViewBag.FunctionList`、`ViewBag.UserGroupList`。
- `AfterConfirm` 沒有額外規則，因此主要約束來自 view model 欄位標註與 service。
- 此功能是 menu 授權樹的資料來源之一，會影響登入後可見的功能清單。

## 禁止

- 不可把這個功能當成 menu 結構維護；它只維護群組對功能的授權關聯。
- 不可假設下拉選單包含停用資料；controller 明確過濾 `ACTIVE=Y`。

## 條件

- `ISysUserGroupFunctionService` 必須可注入。
- `SYS_B_FUNCTION` 與 `SYS_B_USER_GROUP` 需有可用資料，否則新增表單下拉清單會是空的。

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
| `SysUserGroupFunctionViewModel` | 群組功能授權關聯 | `IP_Web.Service.System/Viewmodel/SysUserFunctionGroupViewModel.cs` |
| `SYS_B_FUNCTION` | 功能下拉選單來源 | `IP_Web.DataAccess.IP` |
| `SYS_B_USER_GROUP` | 群組下拉選單來源 | `IP_Web.DataAccess.IP` |

*最後更新：2026-07-08*
