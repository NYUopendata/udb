# System Swip Entity

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/SwipEntityController.cs`

## Context

- 此功能維護學校 DIP / 檢核資料實體設定。
- `SwipEntityController` 繼承 `MasterBaseController`，但除了標準 CRUD 外，還有一個額外 `Close` 動作。
- 表單初始化會組合大學、期數、QC 步驟、作業階段與資料狀態等選單。

## 責任

- 顯示 DIP 實體清單。
- 維護 `SWIP_ENTITY` 主檔。
- 提供 `Close` 動作，委派 `IQcTeacherExpertiseService.ValidateFinished` 做完成檢查。

## 邊界

- controller 自身不直接呼叫 `ISwipEntityService.ValidateFinished(...)`，而是改走 `IQcTeacherExpertiseService.ValidateFinished(command)`。
- 不直接執行 QC 流程，只維護實體與啟動 / 完成狀態。
- 表單候選大學只取 `SYS_B_UNIVERSITY.ACTIVE = N` 的資料，這是程式事實而非直覺命名。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 載入 DIP 實體清單 |
| 讀取分頁清單 | `Read` | 回 `_SwipEntityList` |
| 新增實體 | `GET/POST AddNew` | 顯示 `SwipEntityAddNew` |
| 編輯實體 | `GET/POST Edit` | 顯示 `SwipEntityEdit` |
| 刪除實體 | `GET/POST Delete` | 顯示 `SwipEntityDelete` |
| 關閉 / 驗證完成 | `Close(FormDataRequest Parameter)` | 建立 `ValidateFinishedCommand` 後送驗證服務 |

## 業務流程

```mermaid
flowchart TD
  A[進入 SwipEntity/Index] --> B[Initial]
  B --> C[Service.GetAll 分頁]
  C --> D[顯示 _SwipEntityList]
  D --> E{使用者操作}
  E -- 新增/編輯 --> F[BeforeAddorUpdate]
  F --> G[載入 ENTITY / STEP / Stage / Status 選單]
  G --> H[顯示表單]
  H --> I[AfterConfirm]
  I --> J[SetSystemValue]
  J --> K[Service Add / Update]
  E -- 刪除 --> L[Service Delete]
  E -- Close --> M[建立 ValidateFinishedCommand]
  M --> N[_qcTeacherExpertise.ValidateFinished]
  N --> O{是否成功}
  K --> P{是否成功}
  L --> P
  O -- 否 --> Q[回 _MessageBox]
  O -- 是 --> D
  P -- 是 --> D
  P -- 否 --> R[回原表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete / Close` |
| `N2` | Request Validation | 主鍵、anti-forgery、Close 參數 |
| `N3` | Service Execution | 選單差集查詢、`Service.Add / Update / Delete`、`ValidateFinished` |
| `N4` | Projection | View、PartialView、RedirectToAction |
| `N5` | Follow-up | 成功回清單，驗證失敗回訊息盒 |

## Outcome

### 成功

- 可維護 DIP 實體與其步驟、狀態、階段等設定。
- `Close` 成功時導回 `Index`，代表完成檢核驗證通過。

### 失敗

- service 失敗時回原表單。
- `Close` 驗證失敗時回 `_MessageBox` partial，不進行 redirect。

### 例外

- `ENTITY` 候選集是 `SYS_B_UNIVERSITY.ACTIVE = N` 與當前期數 join 後，再扣掉已存在於 `SWIP_ENTITY` 的學校，這個條件組合非常特定。
- 雖然 `ISwipEntityService` 也宣告 `ValidateFinished(...)`，controller 實際沒有使用它。
- `Close` 使用的是 `Request.Url.Host` 與 `Request.UserHostAddress` 建 command，而不是從 service 端自行取環境資訊。

## Constraints

- `comboStage` 固定為 `Ulist / OpenData`。
- `comboEntityStatus` 固定為 `QC / Finished`。
- `STEP` 只載入 `STEP_TYPE = QC` 的啟用步驟。

## 業務邏輯

- `BeforeAddorUpdate` 會建立 `ENTITY` 候選差集、QC 步驟、作業階段與實體狀態選單。
- `Close` 先組 `ValidateFinishedCommand(entityKey, userKey, ip, host)`，再委派 `_qcTeacherExpertise.ValidateFinished(command)`。
- `SwipEntityViewModel.ImportType` 會把 `FIRST/SECOND` 轉成人類可讀的「第一次匯入 / 第二次匯入」。

## 禁止

- 不可把 `Close` 視為單純狀態切換；它會先做完成驗證。
- 不可假設候選大學來源就是所有啟用大學；實作條件比這更窄。

## 條件

- `ISwipEntityService` 與 `IQcTeacherExpertiseService` 必須可注入。
- 需先有可用的期數、大學資料與 QC 步驟，新增表單才有完整候選資料。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `MasterBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `MasterBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `MasterBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `MasterBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `MasterBaseController` |
| `Close(FormDataRequest Parameter)` | HTTP action | `SwipEntityController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SwipEntityViewModel` | DIP 實體資料 | `IP_Web.Service.System/Viewmodel/SwipEntityViewModel.cs` |
| `ValidateFinishedCommand` | 完成驗證命令 | `IP_Web.Service.ReportVerification/Commands/ValidateFinishedCommand.cs` |
| `ISwipEntityService` | DIP 實體 service 能力 | `IP_Web.Service.System/Interface/ISwipEntityService.cs` |

*最後更新：2026-07-08*
