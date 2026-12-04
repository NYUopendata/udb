# Verification Qa Open Data Stat Audit Result

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataStatAuditResultController.cs`

## Context

- 此功能維護某份資訊公開檢核表單底下的「檢核結果」明細。
- `QaOpenDataStatAuditResultController` 繼承 `DetailBaseController`，master 是 `QaOpenDataStatForm`。
- 大學端使用者新增資料時，會強制把 `UNIVERSITY_KEY` 綁成當前登入學校，並檢查是否已有相同資料。

## 責任

- 顯示某張檢核表單的檢核結果明細。
- 建立、修改、刪除檢核結果。
- 大學端新增結果後，同步重算學校 audit current status。

## 邊界

- 不維護檢核表單主檔。
- 不處理通知寄送。
- 初始清單在大學端只顯示當前登入者自己建立的結果。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示 detail 清單 | `Index` | 回 `_DetailIndex` |
| 讀取 detail 清單 | `Read` | 依 `QA_OPENDATA_STAT_KEY` 刷新 `_QaOpenDataStatAuditResultList` |
| 新增檢核結果 | `GET/POST AddNew` | 新增後可能觸發 current status 重算 |
| 編輯檢核結果 | `GET/POST Edit` | 顯示 `_QaOpenDataStatAuditResultEdit` |
| 刪除檢核結果 | `GET/POST Delete` | 顯示 `_QaOpenDataStatAuditResultDelete` |

## 業務流程

```mermaid
flowchart TD
  A[從 QaOpenDataStatForm 進入 detail] --> B[Initial 設定 PrimaryKey]
  B --> C{是否為大學端使用者}
  C -- 是 --> D[只載入 TRX_USER_KEY = 當前使用者 的結果]
  C -- 否 --> E[載入全部結果]
  D --> F[顯示 _QaOpenDataStatAuditResultList]
  E --> F
  F --> G{使用者操作}
  G -- 新增 --> H[AfterConfirm]
  H --> I{是否已有相同資料}
  I -- 是 --> J[警告並阻止新增]
  I -- 否 --> K[補 UNIVERSITY_KEY]
  K --> L[Service Add]
  L --> M{是否為大學端}
  M -- 是 --> N[GetUniversityAuditCurrentStatus]
  M -- 否 --> O[直接完成]
  G -- 編輯/刪除 --> P[Service Update / Delete]
  N --> Q[必要時 RedirectToMasterForm]
  O --> Q
  P --> Q
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete`，需帶 form master key |
| `N2` | Request Validation | 主鍵、anti-forgery、是否重複資料 |
| `N3` | Service Execution | `HasSameData`、`Service.Add / Update / Delete`、`GetUniversityAuditCurrentStatus` |
| `N4` | Projection | `_DetailIndex`、PartialView、Json |
| `N5` | Follow-up | 大學端成功時可能回 master 表單 |

## Outcome

### 成功

- 可維護檢核表單底下的檢核結果。
- 大學端新增成功後會重新計算該校 audit current status。

### 失敗

- 有相同資料時，新增被阻止並回 warning 結果。
- 缺主鍵或 detail 主鍵時回 `400`。
- 查無資料時回 `404`。

### 例外

- `HasSameData` 只在新增時檢查，修改流程沒有相同檢查。
- 大學端 `Initial` 直接覆寫 `FormModel.DataList` 為「當前使用者資料」，非大學端則回到基底預設行為。
- `ServiceAddNewCommit` 會把 `addRestult` 直接改寫成 `_qaOpenDataCurrentStatusService.GetUniversityAuditCurrentStatus(...)` 的結果，前面的新增結果可能被覆蓋。

## Constraints

- `MasterControllerName = QaOpenDataStatForm`。
- `GetMasterKey` 與 `MasterFieldExpression` 都以 `QA_OPENDATA_STAT_KEY` 為主從關聯。
- 大學端新增時 `UNIVERSITY_KEY` 只能是 `User.GetUserGroupUniversity()`。

## 業務邏輯

- `AfterConfirm` 在新增時先視登入角色決定是否補學校 key，再呼叫 `IQaOpenDataStatAuditResultService.HasSameData(obj)` 防重複。
- `ServiceAddNewCommit` 新增成功後，若是大學端使用者，會再呼叫 `_qaOpenDataCurrentStatusService.GetUniversityAuditCurrentStatus(UniversityKey)`。
- `Initial` 在大學端只讀取 `TRX_USER_KEY = 當前使用者` 的結果，縮小可見範圍。

## 禁止

- 不可把大學端提交資料視為可重複多筆；controller 明確阻止相同資料重複新增。
- 不可缺少 master key 就操作 detail。

## 條件

- `IQaOpenDataStatAuditResultService`、`IQaOpenDataCurrentStatusService` 必須可注入。
- 大學端使用者需能從 claim 解析出所屬 `UNIVERSITY_KEY`。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageIndex)` | HTTP GET | `DetailBaseController` |
| `Read(FormDataRequest Parameter)` | detail refresh | `DetailBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `DetailBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `GetMasterKey(QaOpenDataStatAuditResultViewModel obj)` | 公開覆寫 | `QaOpenDataStatAuditResultController` |
| `MasterFieldExpression(string value)` | 公開覆寫 | `QaOpenDataStatAuditResultController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `QaOpenDataStatAuditResultViewModel` | 檢核結果明細 | `IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditResultlViewModel.cs` |
| `IQaOpenDataStatAuditResultService.HasSameData(...)` | 防重複檢查 | `IP_Web.Service.ReportVerification/Interface/IQaOpenDataStatAuditResultService.cs` |

*最後更新：2026-07-08*
