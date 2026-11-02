# Report Base Set Report Operator

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/ReportBaseSet/ReportOperatorController.cs`

## Context

- 此功能維護表冊相關操作者明細。
- `ReportOperatorController` 繼承 `DetailBaseController`，master 為 `ReportDisplay`。
- 表單會準備啟用中的使用者群組作為操作者選單來源。

## 責任

- 顯示指定表冊的操作者清單。
- 維護操作者明細。
- 準備使用者群組下拉資料。

## 邊界

- 不維護表冊主檔。
- 不直接維護使用者群組主檔。
- `IReportOperatorService.IsReportAuditOperator(...)` 雖為公開能力，但此 controller 目前未直接使用。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示 detail 清單 | `Index` | 回 `_DetailIndex` |
| 讀取 detail 清單 | `Read` | 依 `REPORT_DISPLAY_KEY` 刷新 `_ReportOperatorList` |
| 新增操作者 | `GET/POST AddNew` | 準備 `UserGroup` 下拉並綁 master key |
| 編輯操作者 | `GET/POST Edit` | 顯示 `_ReportOperatorEdit` |
| 刪除操作者 | `GET/POST Delete` | 顯示 `_ReportOperatorDelete` |

## 業務流程

```mermaid
flowchart TD
  A[從 ReportDisplay 進入 detail] --> B[Initial 設定 PrimaryKey]
  B --> C[顯示 _ReportOperatorList]
  C --> D{使用者操作}
  D -- 新增/編輯 --> E[BeforeAddorUpdate]
  E --> F[綁 REPORT_DISPLAY_KEY 並載入啟用 UserGroup]
  F --> G[顯示表單]
  G --> H[Service Add / Update]
  D -- 刪除 --> I[Service Delete]
  H --> J[刷新 detail 清單]
  I --> J
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete`，需帶表冊 master key |
| `N2` | Request Validation | 主鍵、anti-forgery、使用者群組可用性 |
| `N3` | Service Execution | `Service.Add / Update / Delete`、`_sysUserGroupService.Query` |
| `N4` | Projection | `_DetailIndex`、PartialView、Json |
| `N5` | Follow-up | 成功刷新 detail 區塊 |

## Outcome

### 成功

- 可維護每份表冊的操作者設定。
- 表單可選擇啟用中的使用者群組。

### 失敗

- 缺主鍵或 detail 主鍵時回 `400`。
- 查無資料回 `404`。
- service 失敗時回 partial 表單。

### 例外

- `BeforeAddorUpdate` 會優先用 `Parameter.PrimaryKey`，否則才用 `Parameter.MasterPrimaryKey`，表示同一表單可能從不同路徑進入。
- `UserGroup` 下拉直接取所有 `ACTIVE = Y` 群組，沒有依表冊類型或報表群組進一步縮限。

## Constraints

- `MasterControllerName = ReportDisplay`。
- `GetMasterKey` 與 `MasterFieldExpression` 都以 `REPORT_DISPLAY_KEY` 關聯。
- `ViewBag.UserGroup` 只載入啟用中的使用者群組。

## 業務邏輯

- `BeforeAddorUpdate` 會建立新 `ReportOperatorViewModel`，並根據不同入口把 `REPORT_DISPLAY_KEY` 綁到當前 master。
- 操作者資料本身同時保留 `OPERATOR_*` 與 `USER_*` 欄位，代表可能同時投影群組與實際使用者資訊。

## 禁止

- 不可把 detail 維護與使用者群組主檔維護混為一談。
- 不可缺少表冊 master key 就維護操作者。

## 條件

- `IReportOperatorService`、`ISysUserGroupService` 必須可注入。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageIndex)` | HTTP GET | `DetailBaseController` |
| `Read(FormDataRequest Parameter)` | detail refresh | `DetailBaseController` |
| `AddNew / Edit / Delete` | detail CRUD | `DetailBaseController` |
| `GetMasterKey(ReportOperatorViewModel obj)` | 公開覆寫 | `ReportOperatorController` |
| `MasterFieldExpression(string value)` | 公開覆寫 | `ReportOperatorController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `ReportOperatorViewModel` | 表冊操作者資料 | `IP_Web.Service.ReportBase/ViewModel/ReportOperatorViewModel.cs` |
| `IReportOperatorService` | 操作者 service 能力 | `IP_Web.Service.ReportBase/Interface/IReportOperatorService.cs` |

*最後更新：2026-07-08*
