# System Sys Step User

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/SysStepUserController.cs`

## Context

- 此功能維護步驟與使用者的對應明細。
- `SysStepUserController` 繼承 `DetailBaseController`，附屬於 `SysStep` 主檔。
- 新增候選使用者的選擇邏輯，與 `UserGroupMatch` 很接近，都是用全域差集而非僅當前 master 差集。

## 責任

- 顯示指定 `STEP_KEY` 的對應使用者清單。
- 維護步驟對應使用者資料。
- 提供可被選入步驟的候選使用者清單。

## 邊界

- 不維護步驟主檔。
- 不維護使用者主檔。
- controller 未為 `USER_TYPE` 準備獨立選單資料，相關值來源不在此層明示。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示 detail 清單 | `Index` | 回 `_DetailIndex` |
| 讀取 detail 清單 | `Read` | 依 `STEP_KEY` 刷新 `_SysStepUserList` |
| 新增對應 | `GET/POST AddNew` | 顯示 `_SysStepUserAddNew` |
| 編輯對應 | `GET/POST Edit` | 顯示 `_SysStepUserEdit` |
| 刪除對應 | `GET/POST Delete` | 顯示 `_SysStepUserDelete` |

## 業務流程

```mermaid
flowchart TD
  A[從 SysStep 進入 detail] --> B[Initial 設定 PrimaryKey]
  B --> C[依 STEP_KEY 顯示對應清單]
  C --> D[顯示 _SysStepUserList]
  D --> E{使用者操作}
  E -- 新增/編輯 --> F[BeforeAddorUpdate]
  F --> G[計算全域未被任何步驟使用的候選使用者]
  G --> H[顯示表單]
  H --> I[GetMasterKey / SetSystemValue]
  I --> J[Service Add / Update]
  E -- 刪除 --> K[Service Delete]
  J --> L{是否成功}
  K --> L
  L -- 是 --> M[刷新 detail 清單]
  L -- 否 --> N[回 partial 表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete`，需帶 step master key |
| `N2` | Request Validation | 主鍵、anti-forgery、master/detail 路由 |
| `N3` | Service Execution | 候選使用者差集查詢、`Service.Add / Update / Delete` |
| `N4` | Projection | `_DetailIndex`、PartialView、Json |
| `N5` | Follow-up | 成功刷新 detail 區塊 |

## Outcome

### 成功

- 可在特定步驟下配置對應使用者。
- 成功提交後回傳前端刷新 detail 區塊所需 JSON。

### 失敗

- 缺少 `PrimaryKey` 或 detail 主鍵時回 `400`。
- 查無資料回 `404`。
- service 失敗時回 partial 表單。

### 例外

- `BeforeAddorUpdate` 的差集邏輯是全域排除已出現在任一步驟的人員，因此同一位使用者無法同時被多個步驟使用，這是程式事實，不一定是明文規格。
- `ReturnUrl` 指向本 controller 的 `Index`，不像其他 detail 類型直接回 master `Index`。

## Constraints

- `MasterControllerName = "SysStep"`。
- `GetMasterKey` 與 `MasterFieldExpression` 都以 `STEP_KEY` 做主從關聯。
- 使用者候選來源只取 `ACTIVE = Y` 的 `SYS_B_USER`。

## 業務邏輯

- `BeforeAddorUpdate` 建立新 `SysStepUserViewModel`，並把 `STEP_KEY` 設為 `Parameter.MasterPrimaryKey`。
- 候選人差集來自 `SYS_B_USER` 減去所有 `SBRM_STEP_USER` 已綁定的 `USER_KEY`。
- `SysStepUserViewModel` 中 `USER_TYPE` 是必填，但 controller 未提供選項來源，意味著畫面或其他層要負責供值。

## 禁止

- 不可把候選人列表理解成「此步驟尚未使用的人」；它是「全域尚未被任何步驟使用的人」。
- 不可缺少 `STEP_KEY` 就操作此 detail 功能。

## 條件

- `ISysStepUserService` 必須可注入。
- 前端需正確傳遞 master key。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageIndex)` | HTTP GET | `DetailBaseController` |
| `Read(FormDataRequest Parameter)` | detail refresh | `DetailBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `DetailBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `GetMasterKey(SysStepUserViewModel obj)` | 公開覆寫 | `SysStepUserController` |
| `MasterFieldExpression(string value)` | 公開覆寫 | `SysStepUserController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysStepUserViewModel` | 步驟與使用者對應資料 | `IP_Web.Service.System/Viewmodel/SysStepUserViewModel.cs` |
| `SBRM_STEP_USER` | 步驟使用者實體 | `IP_Web.DataAccess.IP` |
| `SYS_B_USER` | 候選使用者來源 | `IP_Web.DataAccess.IP` |

*最後更新：2026-07-08*
