# Verification Qc T Expertise Error

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/Verification/QcTExpertiseErrorController.cs`

## Context

- 此功能維護單一教師的學術專長錯誤項目明細。
- `QcTExpertiseErrorController` 繼承 `DetailBaseController`，master 為 `QcTeacherExpertise`。
- 新增或刪除錯誤時，會同步更新教師主檢核資料的 `CHECK_STATUS`。

## 責任

- 顯示某位教師的學術專長錯誤清單。
- 維護 `QCT_EXPERTISE_ERROR` 明細。
- 在錯誤新增 / 清空時，同步切換教師主檔檢核狀態。

## 邊界

- 不維護教師主檢核主表內容本身，只做狀態聯動。
- 錯誤欄位與代碼都來自字典，不在此 controller 定義。
- `IQcTExpertiseErrorService.AddError(...)` 雖存在，但 controller 直接走 `Service.Add`。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示 detail 清單 | `Index` | 回 `_DetailIndex` |
| 讀取 detail 清單 | `Read` | 依 `TEACHER_KEY` 刷新 `_QcTExpertiseErrorList` |
| 新增錯誤 | `GET/POST AddNew` | 新增後把教師 `CHECK_STATUS` 設 `Y` |
| 編輯錯誤 | `GET/POST Edit` | 顯示 `_QcTExpertiseErrorEdit` |
| 刪除錯誤 | `GET/POST Delete` | 刪除最後一筆錯誤時把教師 `CHECK_STATUS` 改回 `N` |

## 業務流程

```mermaid
flowchart TD
  A[從 QcTeacherExpertise 進入 detail] --> B[Initial 設定 PrimaryKey]
  B --> C[顯示 _QcTExpertiseErrorList]
  C --> D{使用者操作}
  D -- 新增/編輯 --> E[BeforeAddorUpdate]
  E --> F[載入 CHECK_COLUMN / SKILL_ERROR_CODE 字典]
  F --> G[顯示表單]
  G --> H[Service Add / Update]
  H --> I[新增時同步更新 QcTeacherExpertise CHECK_STATUS=Y]
  D -- 刪除 --> J[Service Delete]
  J --> K{該教師是否還有其他錯誤}
  K -- 否 --> L[更新 QcTeacherExpertise CHECK_STATUS=N]
  K -- 是 --> M[保留狀態]
  L --> N[刷新 detail 清單]
  M --> N
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete`，需帶教師 master key |
| `N2` | Request Validation | 主鍵、anti-forgery、字典載入 |
| `N3` | Service Execution | `Service.Add / Update / Delete`、教師檢核狀態聯動 |
| `N4` | Projection | `_DetailIndex`、PartialView、Json |
| `N5` | Follow-up | 成功刷新 detail，並同步主表狀態 |

## Outcome

### 成功

- 可維護教師學術專長錯誤明細。
- 新增第一筆錯誤後教師主表會標成已檢核 `Y`。
- 刪除最後一筆錯誤後教師主表會回到未檢核 `N`。

### 失敗

- 缺主鍵或 detail 主鍵時回 `400`。
- 查無資料回 `404`。
- service 失敗時回 partial 表單。

### 例外

- 新增時把 `CHECK_STATUS = Y` 視為「已檢核且有錯誤」，而不是「完全正確」。
- 刪除時若還有其他錯誤，不會回復教師狀態。
- `ServiceDeleteCommit` 更新教師狀態時沒有補 `TRX_DATE`，與新增流程不一致。

## Constraints

- `MasterControllerName = QcTeacherExpertise`。
- `GetMasterKey` 與 `MasterFieldExpression` 都以 `TEACHER_KEY` 做關聯。
- `ERROR_COLUMN` 字典來源 `CHECK_COLUMN`，`ERROR_ID` 字典來源 `SKILL_ERROR_CODE`。

## 業務邏輯

- `BeforeAddorUpdate` 會建立新 `QcTExpertiseErrorViewModel` 並寫入 `TEACHER_KEY`。
- `ServiceAddNewCommit` 新增錯誤後，會抓教師主表資料並將 `CHECK_STATUS` 設為 `Y`。
- `ServiceDeleteCommit` 刪除後，若該教師已無任何錯誤資料，才將主表 `CHECK_STATUS` 設回 `N`。

## 禁止

- 不可只改 detail 不同步教師主表狀態；這個 controller 的核心價值之一就是狀態聯動。
- 不可缺少教師 master key 就維護錯誤明細。

## 條件

- `IQcTExpertiseErrorService`、`IQcTeacherExpertiseService`、`ISysSequenceService` 必須可注入。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageIndex)` | HTTP GET | `DetailBaseController` |
| `Read(FormDataRequest Parameter)` | detail refresh | `DetailBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `DetailBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `GetMasterKey(QcTExpertiseErrorViewModel obj)` | 公開覆寫 | `QcTExpertiseErrorController` |
| `MasterFieldExpression(string value)` | 公開覆寫 | `QcTExpertiseErrorController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `QcTExpertiseErrorViewModel` | 教師專長錯誤明細 | `IP_Web.Service.ReportVerification/ViewModel/QcTExpertiseErrorViewModel.cs` |
| `TeacherExpertiseValidatedCommand` | 教師檢核命令相關上下文 | `IP_Web.Service.ReportVerification/Commands/TeacherExpertiseValidatedCommand.cs` |

*最後更新：2026-07-08*
