# System Sys Step

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/SysStepController.cs`

## Context

- 此功能維護「站點 / 步驟」主檔。
- `SysStepController` 繼承 `MasterBaseController`，是標準主表維護，並作為 `SysStepUser` 的 master。
- 步驟資料包含 `CONTROLLER`、`ACTION`，代表它同時承載流程節點與路由映射資訊。

## 責任

- 顯示站點清單。
- 維護步驟主檔。
- 作為步驟對應使用者 detail 的上游主資料。

## 邊界

- 不維護步驟對應使用者。
- 不處理實際流程執行，只維護設定資料。
- controller 本身沒有額外驗證規則。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 載入步驟清單 |
| 讀取分頁清單 | `Read` | 回 `_SysStepList` |
| 新增步驟 | `GET/POST AddNew` | 顯示 `SysStepAddNew` |
| 編輯步驟 | `GET/POST Edit` | 顯示 `SysStepEdit` |
| 刪除步驟 | `GET/POST Delete` | 顯示 `SysStepDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 SysStep/Index] --> B[Initial]
  B --> C[Service.GetAll 分頁]
  C --> D[顯示 _SysStepList]
  D --> E{使用者操作}
  E -- 新增/編輯 --> F[顯示步驟表單]
  F --> G[AfterConfirm]
  G --> H[SetSystemValue]
  H --> I[Service Add / Update]
  E -- 刪除 --> J[Delete 確認]
  J --> K[Service Delete]
  I --> L{是否成功}
  K --> L
  L -- 是 --> D
  L -- 否 --> M[回原表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete` |
| `N2` | Request Validation | 分頁、主鍵、anti-forgery |
| `N3` | Service Execution | `Service.GetAll / Add / Update / Delete` |
| `N4` | Projection | View、RedirectToAction |
| `N5` | Follow-up | 成功回清單，失敗回表單 |

## Outcome

### 成功

- 可維護步驟代碼、名稱、類型、描述與對應 controller/action。
- 可作為下游 `SysStepUser` 的 master 基礎資料。

### 失敗

- `Edit/Delete` 缺主鍵回 `400`。
- 查無資料回 `404`。
- service 失敗時停留在原表單。

### 例外

- `AfterConfirm`、`BeforeAddorUpdate`、`Initial` 都是空殼實作，因此步驟代碼 / 路由是否唯一取決於下層。
- `FormName` 寫成「站點設定」，但 view model 屬性名稱以 `STEP_*` 命名，代表 UI 語意與資料層語意混用。

## Constraints

- `IsDetialEditForm = false`，表示此 controller 是主表，不是 detail partial。
- `MasterBaseController` 會自動補 `STEP_KEY`、序號與 audit 欄位。

## 業務邏輯

- 此功能幾乎完全依賴 `MasterBaseController` 提供 CRUD 流程。
- `SysStepViewModel` 中的 `CONTROLLER` 與 `ACTION` 欄位使這份設定同時扮演流程節點與畫面入口映射角色。

## 禁止

- 不可把它當成即時流程引擎；它只是設定資料。
- 不可跳過主表流程直接去維護 `SysStepUser`，否則缺少 master step。

## 條件

- `ISysStepService` 必須可注入。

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
| `SysStepViewModel` | 步驟主檔資料 | `IP_Web.Service.System/Viewmodel/SysStepViewModel.cs` |

*最後更新：2026-07-08*
