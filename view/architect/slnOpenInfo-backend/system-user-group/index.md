# System User Group

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/UserGroupController.cs`

## Context

- 此功能維護後台使用者群組主檔。
- `UserGroupController` 繼承 `MasterBaseController`，公開行為除了 controller override 外，也包含基底提供的 `Index / Read / AddNew / Edit / Delete`。
- 此功能是 `UserGroupMatch` 與 `UserGroupFunction` 的上游主資料。

## 責任

- 顯示使用者群組清單。
- 提供群組新增、修改、刪除。
- 作為其他群組關聯功能的 master 資料入口。

## 邊界

- 不負責維護群組對應使用者。
- 不負責維護群組功能授權明細。
- controller 本身未增加額外驗證規則，主要沿用 view model 與 service 基本驗證。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 基底載入全部群組分頁 |
| 讀取分頁清單 | `Read` | 基底依分頁參數回 `_UserGroupList` |
| 新增群組 | `GET/POST AddNew` | 顯示 `UserGroupAddNew` 並提交新增 |
| 編輯群組 | `GET/POST Edit` | 顯示 `UserGroupEdit` 並提交更新 |
| 刪除群組 | `GET/POST Delete` | 顯示 `UserGroupDelete` 並提交刪除 |

## 業務流程

```mermaid
flowchart TD
  A[進入 UserGroup/Index] --> B[Initial]
  B --> C[Service.GetAll 分頁]
  C --> D[顯示 _UserGroupList]
  D --> E{使用者操作}
  E -- 新增 --> F[AddNew 表單]
  E -- 編輯 --> G[Edit 表單]
  E -- 刪除 --> H[Delete 確認]
  F --> I[AfterConfirm]
  G --> I
  H --> J[SetSystemValue Delete]
  I --> K[SetSystemValue Add/Modify]
  K --> L[Service Add/Update]
  J --> M[Service Delete]
  L --> N{是否成功}
  M --> N
  N -- 是 --> D
  N -- 否 --> O[回原表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete` |
| `N2` | Request Validation | 分頁驗證、主鍵存在性、anti-forgery |
| `N3` | Service Execution | `Service.GetAll / Add / Update / Delete` |
| `N4` | Projection | View、PartialView、RedirectToAction |
| `N5` | Follow-up | 成功回清單，失敗留在表單 |

## Outcome

### 成功

- 可新增、修改、刪除 `SYS_B_USER_GROUP` 主檔。
- 成功提交後會回到 `Index` 清單頁。

### 失敗

- `Edit/Delete` 缺少 `PrimaryKey` 時回 `400 BadRequest`。
- 查無資料時回 `404`。
- service 失敗時停留在原表單頁面。

### 例外

- `AfterConfirm`、`BeforeAddorUpdate`、`Initial` 目前沒有業務檢查，主要依賴下層 service 與資料註記。
- 群組若已被其他關聯功能使用，是否允許刪除取決於 service / DB 約束，不在 controller 中明示。

## Constraints

- `MasterBaseController` 會在新增 / 修改 / 刪除時自動補 `TRX_*`、`ACTIVE`、host 與 key。
- 預設分頁由基底控制，未提供時首頁從第 1 頁開始。
- `IsDetialEditForm = false`，表示此功能是一般主表單，不走 detail 模式。

## 業務邏輯

- 此 controller 只設定表單名稱與 view 名稱，流程幾乎完全由 `MasterBaseController` 驅動。
- `SetSystemValue` 會在新增時產生 `USER_GROUP_KEY`，並初始化序號與 audit 欄位。
- 清單資料直接來自 `Service.GetAll()`，未額外做 controller 層過濾。

## 禁止

- 不可把此功能視為群組授權維護；它只維護群組主資料。
- 不可繞過基底 `SetSystemValue` 直接寫入，否則 key 與 audit 欄位不完整。

## 條件

- `ISysUserGroupService` 必須可注入。
- 前端需提供 `PageNumber / PageSize / PrimaryKey` 等表單欄位。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `MasterBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `MasterBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `MasterBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `MasterBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `MasterBaseController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysUserGroupViewModel` | 使用者群組主資料 | `IP_Web.Service.System/Viewmodel/SysUserGroupViewModel.cs` |
| `FormDataRequest` / `FormModel<T>` | 主表單請求與投影 | `Infrastructure.WebExtension.Form` |

*最後更新：2026-07-08*
