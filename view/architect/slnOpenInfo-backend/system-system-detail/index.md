# System System Detail

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/SystemDetailController.cs`

## Context

- 此功能維護「整合學制設定」主檔。
- `SystemDetailController` 繼承 `EditFormBaseController`，具備 filter、分頁、完整 CRUD 與系統欄位補值流程。
- 畫面會依大學體制與學位等級做篩選，並在初始化時準備對應下拉資料。

## 責任

- 顯示整合學制清單。
- 依 `UNIVERSITY_TYPE` 與 `LevelList` 篩選學制。
- 維護 `SYS_SYSTEM_DET` 主檔資料。

## 邊界

- 不處理學校基本資料；那是 `UniversityMtlController` 的責任。
- 不處理字典資料維護；等級字典來自 `ISysComboBoxListService`。
- controller 不含額外商規驗證，主要依 view model 與 service 約束。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 載入清單與 filter form |
| 讀取分頁清單 | `Read` | 回 `_SystemDetailList` |
| 依體制 / 等級篩選 | `Filter` | 以 `SystemDetailParameterRequest` 過濾 |
| 新增學制 | `GET/POST AddNew` | 顯示 `SystemDetailAddNew` |
| 編輯學制 | `GET/POST Edit` | 顯示 `_SystemDetailEdit` |
| 刪除學制 | `GET/POST Delete` | 顯示 `_SystemDetailDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 SystemDetail/Index] --> B[Initial 建立體制與等級選單]
  B --> C[載入學制分頁]
  C --> D[顯示 _SystemDetailList]
  D --> E{使用者操作}
  E -- 篩選 --> F[FilterExecuting]
  F --> G[依 UNIVERSITY_TYPE 與 LevelList 過濾]
  G --> D
  E -- 新增/編輯 --> H[顯示學制表單]
  H --> I[AfterConfirm]
  I --> J[SetSystemValue]
  J --> K[Service Add / Update]
  E -- 刪除 --> L[Delete 確認]
  L --> M[Service Delete]
  K --> N{是否成功}
  M --> N
  N -- 是 --> D
  N -- 否 --> O[回原表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / Filter / AddNew / Edit / Delete` |
| `N2` | Request Validation | 分頁、篩選 JSON、主鍵、anti-forgery |
| `N3` | Service Execution | `ISysComboBoxListService.GetDataTypeList`、`Service.GetAll / Add / Update / Delete` |
| `N4` | Projection | View、PartialView、RedirectToAction |
| `N5` | Follow-up | 成功回清單，失敗留表單 |

## Outcome

### 成功

- 可維護學制代碼、名稱、日夜間、學位等級與排序。
- 畫面會提供體制與等級的篩選 / 編輯資料來源。

### 失敗

- 篩選參數格式不正確時，處理結果取決於基底 filter 驗證。
- `Edit/Delete` 缺主鍵回 `400`，查無資料回 `404`。
- service 失敗時停留在原表單。

### 例外

- `ViewBag.UniversityTypeList` 是 controller 內硬編碼 `Reg/Tec`，而不是動態字典。
- `LevelList` 來自 `GetDataTypeList("Level")`，若字典缺資料，篩選與編輯的等級選單會不完整。

## Constraints

- `BaseLayoutPage` 為空字串，沿用預設頁面。
- 篩選僅支援 `UniversityType` 與 `LevelList`。
- `Initial` 只在 `DataList` 為 null 時補預設分頁。

## 業務邏輯

- `FilterExecuting` 先取全量資料，再依 `UNIVERSITY_TYPE` 與 `DATA_ID` 是否落在 `LevelList` 內做過濾。
- `Initial` 準備 `UniversityTypeList` 與 `LevelList`，其中後者仰賴 `ISysComboBoxListService`。
- 此功能維護的是整合映射用的學制資料，不是使用者前台直接輸入的實際學籍資料。

## 禁止

- 不可把這個功能視為學校主檔維護；它只管理學制映射。
- 不可假設體制清單自動與資料庫同步；部分選項是硬編碼。

## 條件

- `ISysSystemDetailService`、`ISysSequenceService`、`ISysComboBoxListService` 必須可注入。
- 篩選需提供可反序列化的 `SystemDetailParameterRequest`。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `FilterFormBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `FilterFormBaseController` |
| `Filter(string parameters)` | HTTP POST | `FilterFormBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel model)` | HTTP GET/POST | `EditFormBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> model)` | HTTP GET/POST | `EditFormBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> model)` | HTTP GET/POST | `EditFormBaseController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysSystemDetailViewModel` | 整合學制資料 | `IP_Web.Service.System/Viewmodel/SysSystemDetailViewModel.cs` |
| `SystemDetailParameterRequest` | 篩選條件 | `IP_Web.Service.System/PageParameter/SystemDetailParameterRequest.cs` |
| `ISysComboBoxListService.GetDataTypeList(string)` | 等級字典能力 | `IP_Web.Service.System/Interface/ISysComboBoxListService.cs` |

*最後更新：2026-07-08*
