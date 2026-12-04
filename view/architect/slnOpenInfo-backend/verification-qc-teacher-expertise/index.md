# Verification Qc Teacher Expertise

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/Verification/QcTeacherExpertiseController.cs`

## Context

- 此功能是教師學術專長檢核主表。
- `QcTeacherExpertiseController` 繼承 `MasterFormBaseController`，採完整頁編輯模式，並搭配 `QcTExpertiseError` 作為 detail 錯誤維護。
- 清單會依檢核人員目前被派到的學校與自身帳號過濾。

## 責任

- 顯示當前檢核人員待檢核的教師專長資料。
- 提供狀態篩選。
- 執行單筆正確確認與整校完成驗證。

## 邊界

- 不直接維護錯誤明細，錯誤項目交由 `QcTExpertiseErrorController`。
- `AddNew/Edit/Delete` 雖存在於基底，但主要業務動作其實是 `AjaxCorrect` 與 `ValidateFinished`。
- 主表只看 `CHECK_STATUS = N` 的待檢核資料。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示檢核清單 | `Index` / `Read` | 依當前檢核人員可檢學校載入資料 |
| 狀態 / token 篩選 | `Filter` | 以 `QcTeacherExpertiseParameters` 篩選 |
| 單筆標記正確 | `AjaxCorrect(qcTeacherKey, page)` | 呼叫 `ExpertiseValidated` |
| 驗證學校完成 | `ValidateFinished(universityKey, page)` | 呼叫 `ValidateFinished` |

## 業務流程

```mermaid
flowchart TD
  A[進入 QcTeacherExpertise/Index] --> B[GetValidateUniversityKey(userKey)]
  B --> C{是否有被派檢學校}
  C -- 有 --> D[載入該校且 TrxUser=當前使用者 且 CHECK_STATUS=N]
  C -- 無 --> E[載入 UNIVERSITY_KEY=N 的空結果集]
  D --> F[顯示 _QcTeacherExpertiseList]
  E --> F
  F --> G{使用者操作}
  G -- Filter --> H[依 token / status 過濾]
  H --> F
  G -- AjaxCorrect --> I[建立 TeacherExpertiseValidatedCommand]
  I --> J[_qcTeacherExpertiseService.ExpertiseValidated]
  J --> K[回 Json isok]
  G -- ValidateFinished --> L[建立 ValidateFinishedCommand]
  L --> M[_qcTeacherExpertiseService.ValidateFinished]
  M --> N{是否成功}
  N -- 否 --> O[_MessageBox]
  N -- 是 --> P[重新計算 token 並回 Json]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / Filter / AjaxCorrect / ValidateFinished` |
| `N2` | Request Validation | token、status、當前使用者、學校完成條件 |
| `N3` | Service Execution | `GetValidateUniversityKey`、`ExpertiseValidated`、`ValidateFinished` |
| `N4` | Projection | View、PartialView、Json |
| `N5` | Follow-up | 成功刷新 token / 分頁，失敗回 message box |

## Outcome

### 成功

- 檢核人員可看到自己被派到學校的待檢資料。
- `AjaxCorrect` 可標記單筆教師專長已正確檢核。
- `ValidateFinished` 可對整所學校做完成驗證並回傳最新 token。

### 失敗

- `ValidateFinished` 失敗時回 `_MessageBox`。
- 若沒有被派到任何學校，清單會落在 `UNIVERSITY_KEY = "N"` 的空結果。

### 例外

- `GetValidateUniversityKey` 是以 `SQCM_UNIVERSITY` 與 `SWIP_ENTITY.ENTITY_STATUS = QC` 交集找學校，規則高度依賴前段派工資料。
- `FilterExecuting` 先以 `TrxUser == 當前使用者` 限定資料，再依 token / status 過濾；不支援更廣泛的查詢。
- `UsePartialEditPage = false`、`UsePartialDeletePage = false`，但此功能主要並不以編輯 / 刪除為核心動作。

## Constraints

- `CheckStatus` 選單只提供 `N`、`Y`。
- 清單初始固定只看 `CHECK_STATUS = N`。
- `ValidateFinished` 成功後回傳的 `token` 會重新計算，供前端刷新當前可檢學校。

## 業務邏輯

- `GetValidateUniversityKey` 透過 `QC_TEACHER_EXPERTISE`、`SQCM_UNIVERSITY`、`SWIP_ENTITY` 交集，找出當前檢核人員正在 `QC` 階段的學校。
- `AjaxCorrect` 建立 `TeacherExpertiseValidatedCommand`，由 service 決定如何把單筆資料標記為已驗證。
- `ValidateFinished` 建立 `ValidateFinishedCommand` 檢查整校是否符合完成條件，失敗則以 `_MessageBox` 呈現。

## 禁止

- 不可把 `CHECK_STATUS = Y` 單純解讀成無錯誤；也可能是有錯誤但已檢核，需搭配 detail 錯誤表判讀。
- 不可繞過派工 / step 流程直接指定任意學校給檢核人員。

## 條件

- `IQcTeacherExpertiseService`、`ISysSequenceService` 必須可注入。
- 前段 `SWIP_ENTITY` 與 `SQCM_UNIVERSITY` 的派工資料需完整，否則檢核清單可能為空。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `FilterFormBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `FilterFormBaseController` |
| `Filter(string parameters)` | HTTP POST | `FilterFormBaseController` |
| `AjaxCorrect(string qcTeacherKey, int page)` | HTTP action | `QcTeacherExpertiseController` |
| `ValidateFinished(string universityKey, int page)` | HTTP action | `QcTeacherExpertiseController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `QcTeacherExpertiseViewModel` | 教師專長檢核主表 | `IP_Web.Service.ReportVerification/ViewModel/QcTeacherExpertiseViewModel.cs` |
| `QcTeacherExpertiseParameters` | 篩選參數 | `IP_Web.Service.ReportVerification/Parameters/QcTeacherExpertiseParameters.cs` |
| `TeacherExpertiseValidatedCommand` | 單筆正確檢核命令 | `IP_Web.Service.ReportVerification/Commands/TeacherExpertiseValidatedCommand.cs` |
| `ValidateFinishedCommand` | 整校完成驗證命令 | `IP_Web.Service.ReportVerification/Commands/ValidateFinishedCommand.cs` |

*最後更新：2026-07-08*
