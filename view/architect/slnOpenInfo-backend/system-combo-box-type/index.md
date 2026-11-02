# System Combo Box Type

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/ComboBoxTypeController.cs`

## Context

- 此功能維護下拉式清單的「分類主檔」。
- `ComboBoxTypeController` 繼承 `MasterFormBaseController`，其基底再繼承 `EditFormBaseController`，因此同時具備篩選、分頁、完整頁面編輯與系統欄位補值行為。
- 此功能的明細子表是 `ComboBoxListController`。

## 責任

- 顯示選單分類清單。
- 依分類代碼篩選清單。
- 建立、修改、刪除分類主資料。

## 邊界

- 不維護分類下的個別選項值，該責任在 `ComboBoxListController`。
- controller 本身沒有額外商規檢查，主要依賴 view model 驗證與 service。
- `IsDetialEditForm = true`，表示此主檔會搭配 detail UI 使用，但本身仍是主表單。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 載入分類主檔與 filter form |
| 讀取分頁清單 | `Read` | 基底讀取分頁資料 |
| 依分類代碼篩選 | `Filter` | 用 `ComboBoxTypeParameterRequest.ComboBoxTypeId` 過濾 |
| 新增分類 | `GET/POST AddNew` | 使用完整頁 `ComboBoxTypeAddNew` |
| 編輯分類 | `GET/POST Edit` | 使用完整頁 `ComboBoxTypeEdit` |
| 刪除分類 | `GET/POST Delete` | 使用完整頁 `ComboBoxTypeDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 ComboBoxType/Index] --> B[Initial 載入預設分頁]
  B --> C[顯示 _ComboBoxTypeList]
  C --> D{使用者操作}
  D -- 篩選 --> E[FilterExecuting]
  E --> F[依 ComboBoxTypeId 過濾 DATA_TYPE]
  F --> C
  D -- 新增/編輯 --> G[完整頁表單]
  G --> H[AfterConfirm]
  H --> I[SetSystemValue]
  I --> J[Service Add / Update]
  D -- 刪除 --> K[Delete 完整頁]
  K --> L[Service Delete]
  J --> M{是否成功}
  L --> M
  M -- 是 --> C
  M -- 否 --> N[回原頁面]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / Filter / AddNew / Edit / Delete` |
| `N2` | Request Validation | 分頁驗證、篩選 JSON 解析、主鍵存在性 |
| `N3` | Service Execution | `Service.GetAll / Add / Update / Delete` |
| `N4` | Projection | View、PartialView、RedirectToAction |
| `N5` | Follow-up | 成功回清單，失敗留在完整頁 |

## Outcome

### 成功

- 可維護選單分類主檔與碼長、顯示設定等欄位。
- 可依 `DATA_TYPE` 篩選分類清單。

### 失敗

- 篩選參數格式錯誤時，基底 `Read` 可能回 `400 BadRequest`。
- `Edit/Delete` 缺主鍵回 `400`，找不到資料回 `404`。
- service 失敗時停留在完整頁編輯畫面。

### 例外

- `UsePartialEditPage = false`、`UsePartialDeletePage = false`，代表這個功能的編輯 / 刪除不是 modal，而是完整頁。
- `FilterExecuting` 直接反序列化參數，若傳入空字串以外的非 JSON 內容，行為取決於基底前置驗證。

## Constraints

- `BaseLayoutPage` 為空字串，沿用預設 view。
- `Initial` 會在 `FormModel.DataList` 為 null 時才補分頁資料。
- 新增 / 修改 / 刪除都透過 `EditFormBaseController.SetSystemValue` 補齊 system 欄位。

## 業務邏輯

- `FilterExecuting` 先拿全部資料，再依 `DATA_TYPE == ComboBoxTypeId` 過濾。
- `MasterFormBaseController` 本身沒有額外行為，核心流程仍由 `EditFormBaseController` 提供。
- 此主檔會決定下游 `ComboBoxList` 以哪個 `DATA_TYPE` 掛載項目。

## 禁止

- 不可把此功能當成選項值維護；它只維護分類主檔。
- 不可忽略完整頁模式；前端互動與 partial modal 類 controller 不同。

## 條件

- `ISysComboBoxTypeService`、`ISysSequenceService` 必須可注入。
- 篩選需提供可反序列化的 `ComboBoxTypeParameterRequest`。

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
| `SysComboBoxTypeViewModel` | 選單分類主資料 | `IP_Web.Service.System/Viewmodel/SysComboBoxTypeViewModel.cs` |
| `ComboBoxTypeParameterRequest` | 篩選條件 | `IP_Web.Service.System/PageParameter/ComboBoxTypeParameterRequest.cs` |

*最後更新：2026-07-08*
