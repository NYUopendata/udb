# Report Base Set Report Import

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/ReportBaseSet/ReportImportController.cs`

## Context

- 此功能維護表冊匯入格式主檔。
- `ReportImportController` 繼承 `EditBaseController`，是標準匯入格式清單維護。
- 匯入格式資料包含代碼、名稱、描述與順序。

## 責任

- 顯示匯入格式清單。
- 維護匯入格式主資料。

## 邊界

- 不處理實際檔案匯入或 parser 執行。
- controller 沒有額外篩選條件或選單準備。
- 商規幾乎完全下放給 service / view model。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示匯入格式清單 | `Index` / `Read` | 載入全部匯入格式 |
| 新增匯入格式 | `GET/POST AddNew` | 顯示 `ReportImportAddNew` |
| 編輯匯入格式 | `GET/POST Edit` | 顯示 `_ReportImportEdit` |
| 刪除匯入格式 | `GET/POST Delete` | 顯示 `_ReportImportDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 ReportImport/Index] --> B[Initial]
  B --> C[Service.GetAll 分頁]
  C --> D[顯示 _ReportImportList]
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

- 可維護匯入格式主檔，供後續匯入流程引用。

### 失敗

- `Edit/Delete` 缺主鍵回 `400`。
- 查無資料回 `404`。
- service 失敗時回 partial 表單。

### 例外

- controller 不驗證 `REPORT_ID` 是否對應實際匯入實作。
- `Initial`、`BeforeAddorUpdate`、`AfterConfirm` 都是空殼。

## Constraints

- `REPORT_SEQ` 必須為正整數，來自 view model 註記。
- 沿用 `EditBaseController` modal 互動流程。

## 業務邏輯

- 這個功能只維護匯入格式 metadata，不執行匯入。
- `ReportImportViewModel` 是純定義型資料結構，讓下游匯入流程可依代碼與順序識別匯入格式。

## 禁止

- 不可把此功能當成實際匯入執行入口。
- 不可忽略格式順序欄位，因為它是呈現 / 契約的一部分。

## 條件

- `IReportImportService` 必須可注入。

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
| `ReportImportViewModel` | 匯入格式主檔 | `IP_Web.Service.ReportBase/ViewModel/ReportImportViewModel.cs` |
| `IReportImportService` | 匯入格式 service 能力 | `IP_Web.Service.ReportBase/Interface/IReportImportService.cs` |

*最後更新：2026-07-08*
