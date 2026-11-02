# System University Mtl

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/UniversityMtlController.cs`

## Context

- 此功能維護學校基本資料主檔。
- `UniversityMtlController` 繼承 `EditFormBaseController`，支援多條件篩選、分頁與完整 CRUD。
- 畫面會準備學校體制、公私立與經營狀況等篩選選單。

## 責任

- 顯示學校主檔清單。
- 依體制、公私立、經營狀況、統計處代碼篩選。
- 維護 `SBRD_UNIVERSITY_MTL` 基本資料。

## 邊界

- 不維護整合學制對照，該責任在 `SystemDetailController`。
- controller 僅使用 `Service.GetAll()`，未直接使用 `IUniversityMtlService` 的其他查詢能力。
- 不處理校名異動流程，只維護資料欄位本身。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 載入學校資料與 filter form |
| 讀取分頁清單 | `Read` | 回 `_UniversityMtlList` |
| 多條件篩選 | `Filter` | 以 `UniversityMtlParameterRequest` 過濾 |
| 新增學校 | `GET/POST AddNew` | 顯示 `UniversityMtlAddNew` |
| 編輯學校 | `GET/POST Edit` | 顯示 `_UniversityMtlEdit` |
| 刪除學校 | `GET/POST Delete` | 顯示 `_UniversityMtlDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 UniversityMtl/Index] --> B[Initial 建立篩選選單]
  B --> C[載入學校分頁]
  C --> D[顯示 _UniversityMtlList]
  D --> E{使用者操作}
  E -- 篩選 --> F[FilterExecuting]
  F --> G[依體制/公私立/狀態/統計處代碼過濾]
  G --> D
  E -- 新增/編輯 --> H[顯示學校表單]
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
| `N3` | Service Execution | `SystemComboBoxList.GetUniversityTypeList`、`Service.GetAll / Add / Update / Delete` |
| `N4` | Projection | View、PartialView、RedirectToAction |
| `N5` | Follow-up | 成功回清單，失敗留表單 |

## Outcome

### 成功

- 可維護學校代碼、中英文名稱、體制、公私立與狀態等欄位。
- 畫面提供多條件篩選學校資料。

### 失敗

- 篩選參數格式不正確時，處理結果取決於基底 filter 驗證。
- `Edit/Delete` 缺主鍵回 `400`，查無資料回 `404`。
- service 失敗時回原表單。

### 例外

- `UniversityTypeList` 來自 `SystemComboBoxList.GetUniversityTypeList()`，其內部會 new `SysComboBoxListService()`，不是走 DI。
- `BuildTypeList` 與 `UniversityStateList` 在 controller 內硬編碼，不是動態配置。
- controller 沒使用 `IUniversityMtlService` 提供的 `GetCurrentUniversityList`、`GetPrivateUniversityList` 等較高階查詢能力。

## Constraints

- 篩選條件包含 `UniversityType[]`、`BuildType`、`UniversityState`、`StatUniversityId`。
- `Initial` 只在 `DataList` 為 null 時補預設分頁。
- 站內顯示的學校體制值實際會被限制在 `Reg/Tech/Rel` 等字典清單。

## 業務邏輯

- `FilterExecuting` 先取全量學校，再依條件逐步縮小。
- `SystemComboBoxList.GetUniversityTypeList()` 會從 `UNIVERSITY_TYPE` 字典中只保留 `Reg/Tech/Rel`。
- `UniversityMtlViewModel` 保留 `UNIVERSITY_VERSION`、`UNIVERSITY_GROUP_KEY` 等變更追蹤欄位，但 controller 沒對版本邏輯做額外控制。

## 禁止

- 不可把這裡的刪除理解成歷史保留；是否硬刪除或軟刪除取決於 service。
- 不可假設所有學校查詢都走專用 service 方法；此 controller 目前只走 `GetAll()`。

## 條件

- `IUniversityMtlService`、`ISysSequenceService` 必須可注入。
- 篩選需提供可反序列化的 `UniversityMtlParameterRequest`。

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
| `UniversityMtlViewModel` | 學校主檔資料 | `IP_Web.Service.System/Viewmodel/UniversityMtlViewModel.cs` |
| `UniversityMtlParameterRequest` | 篩選條件 | `IP_Web.Service.System/PageParameter/UniversityMtlParameterRequest.cs` |
| `IUniversityMtlService` | 學校主檔 service 能力 | `IP_Web.Service.System/Interface/IUniversityMtlService.cs` |

*最後更新：2026-07-08*
