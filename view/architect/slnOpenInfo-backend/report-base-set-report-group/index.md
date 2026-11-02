# Report Base Set Report Group

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/ReportBaseSet/ReportGroupController.cs`

## Context

- 此功能維護表冊群組主檔。
- `ReportGroupController` 繼承 `EditBaseController`，是標準清單 + partial modal CRUD。
- 群組主檔會被 `ReportDisplay` 作為表冊分類來源。

## 責任

- 顯示表冊群組清單。
- 維護群組分類、代碼、名稱、描述與順序。

## 邊界

- 不直接維護表冊主檔。
- controller 本身沒有額外下拉資料或篩選規則。
- `IReportGroupService.GetReportGroupList(...)` 未在此 controller 中直接使用。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示群組清單 | `Index` / `Read` | 載入全部群組 |
| 新增群組 | `GET/POST AddNew` | 顯示 `ReportGroupAddNew` |
| 編輯群組 | `GET/POST Edit` | 顯示 `_ReportGroupEdit` |
| 刪除群組 | `GET/POST Delete` | 顯示 `_ReportGroupDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 ReportGroup/Index] --> B[Initial]
  B --> C[Service.GetAll 分頁]
  C --> D[顯示 _ReportGroupList]
  D --> E{使用者操作}
  E -- 新增/編輯 --> F[顯示表單]
  F --> G[AfterConfirm]
  G --> H[SetSystemValue]
  H --> I[Service Add / Update]
  E -- 刪除 --> J[Service Delete]
  I --> K[回清單]
  J --> K
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete` |
| `N2` | Request Validation | 分頁、主鍵、anti-forgery |
| `N3` | Service Execution | `Service.GetAll / Add / Update / Delete` |
| `N4` | Projection | View、PartialView、Json |
| `N5` | Follow-up | 成功回清單，失敗回表單 |

## Outcome

### 成功

- 可維護表冊群組主檔，供下游表冊主表使用。

### 失敗

- `Edit/Delete` 缺主鍵回 `400`。
- 查無資料回 `404`。
- service 失敗時回 partial 表單。

### 例外

- `Initial`、`BeforeAddorUpdate`、`AfterConfirm` 都是空殼，代表商規完全下放。
- `GROUP_TYPE`、`GROUP_ID`、`GROUP_NAME` 是否唯一並未在 controller 層檢查。

## Constraints

- 沿用 `EditBaseController` modal 互動模式。
- 群組順序 `GROUP_SEQ` 需為正整數，約束來自 view model。

## 業務邏輯

- 此功能幾乎完全由 `EditBaseController` 驅動。
- `ReportGroupViewModel` 的欄位直接決定下游 `ReportDisplay` 的群組選單文字與排序來源。

## 禁止

- 不可把群組刪除當成無副作用，因為下游表冊主檔仍可能引用它。
- 不可繞過 view model 驗證直接輸入無效順序值。

## 條件

- `IReportGroupService` 必須可注入。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `EditBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `EditBaseController` |
| `AddNew / Edit / Delete` | 主表 CRUD | `EditBaseController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `ReportGroupViewModel` | 表冊群組主檔 | `IP_Web.Service.ReportBase/ViewModel/ReportGroupViewModel.cs` |
| `IReportGroupService` | 群組 service 能力 | `IP_Web.Service.ReportBase/Interface/IReportGroupService.cs` |

*最後更新：2026-07-08*
