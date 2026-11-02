# Verification Qa Open Data Current Status

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/Verification/QaOpenDataCurrentStatusController.cs`

## Context

- 此功能提供「資訊公開數據檢核作業進度一覽」。
- `QaOpenDataCurrentStatusController` 繼承 `MasterBaseController`，但它實際上不是 CRUD 主表，而是進度檢視加上提醒通知。
- 主要特殊動作是 `SendUndoNotify`，會先累加通知次數，再送出未完成提醒。

## 責任

- 顯示各校資訊公開檢核進度。
- 發送未完成提醒通知。
- 建立或更新稽核通知次數紀錄。

## 邊界

- 不提供新增 / 刪除 / 一般編輯流程；`AddNewForm`、`DeleteForm` 都是空字串。
- `AfterConfirm`、`BeforeAddorUpdate` 都未實作，表示 controller 不走一般 CRUD 邏輯。
- 提醒寄送本身委派給 `IQaOpenDataCurrentStatusService.SendUndoReportNotify`。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示進度清單 | `Index` / `Read` | 由 `MasterBaseController` 載入清單 |
| 查看明細 | `Edit` | `EditForm = _QaOpenDataCurrentStatusDetial` |
| 發送未完成提醒 | `POST SendUndoNotify` | 先記錄通知次數，再呼叫 service 寄送 |

## 業務流程

```mermaid
flowchart TD
  A[進入 QaOpenDataCurrentStatus/Index] --> B[顯示進度清單]
  B --> C{使用者操作}
  C -- 查看明細 --> D[_QaOpenDataCurrentStatusDetial]
  C -- SendUndoNotify --> E[AddAuditNotifyTimes]
  E --> F{該校本學年是否已有通知紀錄}
  F -- 有 --> G[更新 NOTIFY_COUNT 與 audit 欄位]
  F -- 無 --> H[建立新的 AuditNotify 資料]
  G --> I[SendUndoReportNotify]
  H --> I
  I --> J{是否成功}
  J -- 是 --> K[回 messageUrl / 刷新清單]
  J -- 否 --> L[_MessageBox]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / Edit / SendUndoNotify` |
| `N2` | Request Validation | `UniversityId`、既有通知紀錄、目前期數 |
| `N3` | Service Execution | `AddAuditNotifyTimes`、`SendUndoReportNotify` |
| `N4` | Projection | View、PartialView、Json |
| `N5` | Follow-up | 成功刷新清單，失敗回 message box |

## Outcome

### 成功

- 可顯示學校檢核完成 / 未完成狀態。
- 發送提醒時會同步累加或建立通知次數紀錄。

### 失敗

- `SendUndoNotify` 若累加通知次數或寄送通知失敗，會回 `_MessageBox` 流程。
- controller 未實作 `AfterConfirm / BeforeAddorUpdate`，若誤走一般 CRUD 路徑會拋 `NotImplementedException`。

### 例外

- `SendUndoNotify` 的結果判斷仍使用 `result != null || result.InnerResults.Count > 0`，只要 `result` 非 null 就會進入 JSON message 流程。
- `AddAuditNotifyTimes` 會直接 new `SysSequenceService`、`SysPeriodService`、`QaOpenDataStatAuditNotifyService`，依賴注入不一致。
- 查找既有通知紀錄時是以 `UNIVERSTIY_KEY` 與 `YEAR` 為主條件，再以 `PERIOD_KEY` 取單筆，代表同學年多學期的對待方式固定。

## Constraints

- 新增通知紀錄時 `ITEM_TYPE` 固定為 `OpenDataAudit`。
- `NOTIFY_COUNT` 每次提醒都要累加。
- 通知紀錄的 `TRX_DATE`、`LOCAL_HOST_IP`、`LOCAL_HOST_NAME` 都來自當前 request。

## 業務邏輯

- `AddAuditNotifyTimes` 先用 `STAT_UNIVERSITY_ID` 找目前進度資料，再決定更新既有紀錄或新增一筆新的 audit notify。
- 既有紀錄更新時只加 `AUDIT_NOTIFY_SERIAL_KEY`、`NOTIFY_COUNT` 與 audit 欄位；新增時會補 `PERIOD_KEY`、`SECTION`、`TRX_USER_KEY` 等初值。
- `SendUndoReportNotify` 只在通知次數紀錄沒有失敗結果時才執行。

## 禁止

- 不可把這個功能當成一般 master CRUD；它主要是進度檢視與提醒通知。
- 不可跳過通知次數紀錄直接送提醒，否則 audit trail 不完整。

## 條件

- `IQaOpenDataCurrentStatusService` 必須可注入。
- 發送提醒前需要有對應的學校進度資料與可解析的期數資料。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `MasterBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `MasterBaseController` |
| `Edit(FormDataRequest Parameter)` | HTTP GET | `MasterBaseController` |
| `SendUndoNotify(string UniversityId)` | HTTP POST | `QaOpenDataCurrentStatusController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `QaOpenDataCurrentStatusViewModel` | 學校當前檢核狀態 | `IP_Web.Service.ReportVerification/ViewModel/QaOpenDataCurrentStatusViewModel.cs` |
| `QaOpenDataStatAuditNotifyViewModel` | 通知次數紀錄 | `IP_Web.Service.ReportVerification/ViewModel/QaOpenDataStatAuditNotifyViewModel.cs` |

*最後更新：2026-07-08*
