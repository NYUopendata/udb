# System User Group Match

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/UserGroupMatchController.cs`

## Context

- 此功能維護「使用者」對「使用者群組」的對應明細。
- `UserGroupMatchController` 繼承 `DetailBaseController`，因此它是典型 master/detail 子表單。
- 上游 master 是 `UserGroupController`，回跳目標也指向 `UserGroup/Index`。

## 責任

- 依指定 `USER_GROUP_KEY` 顯示對應使用者清單。
- 在某個群組下新增、修改、刪除使用者對應。
- 提供「尚未出現在任何群組對應中的啟用使用者」下拉清單。

## 邊界

- 不維護使用者主資料。
- 不維護群組主資料。
- controller 的新增候選使用者邏輯是「目前未出現在任何群組 match 中的啟用使用者」，不是「未出現在當前群組中的使用者」。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示 detail 清單 | `Index` | 回 `_DetailIndex` |
| 讀取 detail 清單 | `Read` | 依 `PrimaryKey` 顯示 `_UserGroupMatchList` |
| 新增對應 | `GET/POST AddNew` | 顯示 `_UserGroupMatchAddNew` |
| 編輯對應 | `GET/POST Edit` | 顯示 `_UserGroupMatchEdit` |
| 刪除對應 | `GET/POST Delete` | 顯示 `_UserGroupMatchDelete` |

## 業務流程

```mermaid
flowchart TD
  A[從 UserGroup 進入對應明細] --> B[Initial 寫入 PrimaryKey]
  B --> C[依 USER_GROUP_KEY 讀 detail 清單]
  C --> D[顯示 _UserGroupMatchList]
  D --> E{使用者操作}
  E -- 新增/編輯 --> F[BeforeAddorUpdate]
  F --> G[計算可選使用者差集]
  G --> H[顯示表單]
  H --> I[GetMasterKey / SetSystemValue]
  I --> J[Service Add / Update]
  E -- 刪除 --> K[Service Delete]
  J --> L{是否成功}
  K --> L
  L -- 是 --> M[回 detail 清單或 master]
  L -- 否 --> N[回原 partial 表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete`，且帶 master key |
| `N2` | Request Validation | 主鍵存在性、anti-forgery、master/detail 路由 |
| `N3` | Service Execution | 差集查詢、`Service.Add / Update / Delete` |
| `N4` | Projection | `_DetailIndex`、PartialView、Json |
| `N5` | Follow-up | 成功刷新 detail 區塊或回 master |

## Outcome

### 成功

- 依 `USER_GROUP_KEY` 維護群組內使用者名單。
- 成功新增 / 修改 / 刪除後會回傳 JSON，供前端刷新 detail 區塊。

### 失敗

- `Edit/Delete` 缺少主鍵時回 `400`。
- 查無 detail 資料時回 `404`。
- `AfterConfirm` 失敗時不提交，改回傳 message box 流程。

### 例外

- `BeforeAddorUpdate` 的差集邏輯排除所有已出現在任一群組 match 的使用者，因此同一位使用者無法同時加入多個群組，這是程式事實，不一定是業務需求明文。
- `ReturnUrl` 指向 `UserGroup/Index`，但 `RedirectToMasterForm` 預設是否啟用要看前端或後續流程設定。

## Constraints

- `MasterControllerName = "UserGroup"`，代表此 detail 功能附屬於群組主檔。
- `GetMasterKey` 回傳 `USER_GROUP_KEY`，`MasterFieldExpression` 也以此欄位過濾。
- `DetailBaseController` 成功時以 JSON 回傳 `target = _UserGroupMatchListreplacetarget` 類型的前端刷新資訊。

## 業務邏輯

- `Initial` 會從 `Request["PrimaryKey"]` 或 `RouteData` 寫入 `ViewData["PrimaryKey"]`。
- `BeforeAddorUpdate` 先取所有啟用使用者，再扣掉已在任一 `SYS_B_USER_GROUP_MATCH` 中的使用者，形成新增候選集。
- 新增 / 修改 / 刪除都會用 `SetSystemValue` 補 `TRX_*` 與 key / serial。

## 禁止

- 不可把新增候選集理解成「同群組內未重複」；實作上是「全域未被任何群組使用」。
- 不可忽略 master key；沒有 `USER_GROUP_KEY` 就無法正確操作 detail 資料。

## 條件

- `ISysUserGroupMatchService` 必須可注入。
- 前端需帶入 `PrimaryKey = USER_GROUP_KEY`。
- `SYS_B_USER` 與 `SYS_B_USER_GROUP_MATCH` 需可讀取以計算差集。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageIndex)` | HTTP GET | `DetailBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP GET-like action | `DetailBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `DetailBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `GetMasterKey(SysUserGroupMatchViewModel obj)` | 公開覆寫 | `UserGroupMatchController` |
| `MasterFieldExpression(string value)` | 公開覆寫 | `UserGroupMatchController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysUserGroupMatchViewModel` | 使用者與群組對應 | `IP_Web.Service.System/Viewmodel/SysUserGroupMatchViewModel.cs` |
| `SYS_B_USER` | 候選使用者來源 | `IP_Web.DataAccess.IP` |
| `SYS_B_USER_GROUP_MATCH` | 既有對應來源 | `IP_Web.DataAccess.IP` |

*最後更新：2026-07-08*
