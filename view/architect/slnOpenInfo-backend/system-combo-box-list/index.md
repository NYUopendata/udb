# System Combo Box List

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/ComboBoxListController.cs`

## Context

- 此功能維護某個選單分類底下的「下拉選單項目」。
- `ComboBoxListController` 繼承 `DetailBaseController`，屬於 `ComboBoxType` 的 master/detail 子表。
- 所有操作都綁定 `PrimaryKey = DATA_TYPE`。

## 責任

- 顯示指定 `DATA_TYPE` 下的選單項目。
- 在指定分類下新增、修改、刪除選單項目。
- 保存 master key 與回跳關係，讓前端能在 detail 區塊刷新。

## 邊界

- 不維護分類主檔欄位。
- 不做額外篩選 UI，只依 master key 過濾。
- controller 雖注入 `_sysComboBoxListService`，實際程式目前未直接使用私有欄位。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示 detail 清單 | `Index` | 回 `_DetailIndex` |
| 讀取 detail 清單 | `Read` | 基底依 `PrimaryKey` 刷新 `_ComboBoxList` |
| 新增項目 | `GET/POST AddNew` | 預先把 `Entity.DATA_TYPE` 設為 master key |
| 編輯項目 | `GET/POST Edit` | 顯示 `_ComboBoxListEdit` |
| 刪除項目 | `GET/POST Delete` | 顯示 `_ComboBoxListDelete` |

## 業務流程

```mermaid
flowchart TD
  A[從 ComboBoxType 進入 detail] --> B[Initial 解析 PrimaryKey]
  B --> C[依 DATA_TYPE 載入項目清單]
  C --> D[顯示 _ComboBoxList]
  D --> E{使用者操作}
  E -- 新增 --> F[BeforeAddorUpdate 寫入 Entity.DATA_TYPE]
  F --> G[顯示 _ComboBoxAddNew]
  G --> H[SetSystemValue]
  H --> I[Service Add]
  E -- 編輯/刪除 --> J[讀取既有項目]
  J --> K[Service Update / Delete]
  I --> L{是否成功}
  K --> L
  L -- 是 --> M[回 detail 清單]
  L -- 否 --> N[回 partial 表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete`，且依賴 master key |
| `N2` | Request Validation | `PrimaryKey` 存在、anti-forgery |
| `N3` | Service Execution | `Service.Add / Update / Delete` |
| `N4` | Projection | `_DetailIndex`、PartialView、Json |
| `N5` | Follow-up | 成功刷新 detail 清單 |

## Outcome

### 成功

- 可在指定 `DATA_TYPE` 底下維護選項值。
- 成功提交後前端可用 JSON 返回的 `url/target/messageUrl` 刷新 detail 區塊。

### 失敗

- 缺少 `PrimaryKey` 或 detail 主鍵時回 `400`。
- 查無資料時回 `404`。
- service 失敗時停留在 partial 表單。

### 例外

- `Initial` 會嘗試從 `RouteData`、`QueryString`、`FormModel.MasterPrimaryKey` 三個來源找 `PrimaryKey`，表示 master key 傳遞路徑不只一種。
- `_sysComboBoxListService` 雖注入但未使用，顯示 controller 保留了未整理依賴。

## Constraints

- `MasterControllerName = "ComboBoxType"`。
- `GetMasterKey` 與 `MasterFieldExpression` 都以 `DATA_TYPE` 為主從關聯欄位。
- `RptType = "Verification"` 是此 detail 表單的固定 metadata。

## 業務邏輯

- `BeforeAddorUpdate` 會建立新的 `SysComboBoxListViewModel`，並把 `DATA_TYPE` 設成當前 master key。
- detail 清單與提交成功後的回刷都靠 `DetailBaseController` 處理。
- `SysComboBoxListViewModel` 含 `DATA_ID / DATA_NAME / SORTING_CODE / DEFAULT_VALUE` 等可被 UI 維護的公開欄位。

## 禁止

- 不可脫離 `DATA_TYPE` 單獨操作此功能，否則無法界定資料所屬分類。
- 不可把它當成跨分類搜尋功能；目前只有依 master key 綁定的 detail 維護。

## 條件

- `ISysComboBoxListService` 必須可注入。
- 前端需正確傳遞 `PrimaryKey = DATA_TYPE`。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageIndex)` | HTTP GET | `DetailBaseController` |
| `Read(FormDataRequest Parameter)` | detail refresh | `DetailBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `DetailBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `GetMasterKey(SysComboBoxListViewModel obj)` | 公開覆寫 | `ComboBoxListController` |
| `MasterFieldExpression(string value)` | 公開覆寫 | `ComboBoxListController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysComboBoxListViewModel` | 選單項目資料 | `IP_Web.Service.System/Viewmodel/SysComboBoxListViewModel.cs` |
| `ISysComboBoxListService.GetDataTypeList(string DataType)` | service 公開能力 | `IP_Web.Service.System/Interface/ISysComboBoxListService.cs` |

*最後更新：2026-07-08*
