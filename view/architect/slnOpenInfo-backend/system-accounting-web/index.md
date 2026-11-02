# System Accounting Web

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/AccountingWebController.cs`

## Context

- 此功能維護「會計處網址設定」。
- `AccountingWebController` 繼承 `EditBaseController`，但另外覆寫了一個自訂 `Filter(string PrimaryKey)`，不走一般 JSON filter contract。
- 查詢資料會跨 HEIP 的 `ACCOUNTING_WEB_ADDRESS / SYS_B_UNIVERSITY` 與 IP 的 `SBRD_UNIVERSITY_MTL` 組合。

## 責任

- 顯示會計處網址清單。
- 依學校名稱篩選清單。
- 新增 / 修改 / 刪除會計處網址資料。
- 新增前嘗試把輸入的學校名稱對應到學校主檔資料。

## 邊界

- 不處理一般 filter form JSON 規格，而是用單一 `PrimaryKey` 字串做查詢。
- controller 本身不提供 dropdown 初始化資料。
- `AddAccountingWebUniversity` 只做名稱模糊匹配，不保證唯一對應。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 載入網址清單 |
| 讀取分頁清單 | `Read` | 回 `_AccountingWebList` |
| 依學校名稱篩選 | `POST Filter(string PrimaryKey)` | 呼叫 `_accountingWebService.Filter` |
| 新增網址 | `GET/POST AddNew` | `AfterConfirm` 先做學校對應補值 |
| 編輯網址 | `GET/POST Edit` | 顯示 `_AccountingWebEdit` |
| 刪除網址 | `GET/POST Delete` | 顯示 `_AccountingWebDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 AccountingWeb/Index] --> B[Initial 初始化 ValueList]
  B --> C[Service.GetAll 跨 HEIP/IP 組合清單]
  C --> D[顯示 _AccountingWebList]
  D --> E{使用者操作}
  E -- 篩選 --> F[Filter(PrimaryKey)]
  F --> G[_accountingWebService.Filter 依學校名稱 contains]
  G --> D
  E -- 新增 --> H[AfterConfirm AddNew]
  H --> I[AddAccountingWebUniversity 以校名模糊查 UniversityMtl]
  I --> J[回填 UNIVERSITY_KEY / DATA_SOURCE / HAVE_DATA]
  J --> K[SetSystemValue]
  K --> L[Service Add]
  E -- 編輯/刪除 --> M[Service Update / Delete]
  L --> N{是否成功}
  M --> N
  N -- 是 --> D
  N -- 否 --> O[回原 partial 表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / Filter / AddNew / Edit / Delete` |
| `N2` | Request Validation | 分頁、主鍵、anti-forgery、自訂 filter 參數 |
| `N3` | Service Execution | `GetAll` 跨庫 join、`Filter`、`AddAccountingWebUniversity` |
| `N4` | Projection | View、PartialView、Json |
| `N5` | Follow-up | 成功回清單，失敗留表單 |

## Outcome

### 成功

- 可維護學校對應的會計處網址。
- 篩選可依學校名稱快速縮小清單。
- 新增時若找到相符學校，會自動補上 `UNIVERSITY_KEY`、`DATA_SOURCE=ACCOUNTING`、`HAVE_DATA=Y`。

### 失敗

- service 失敗時回 partial 表單。
- 自訂 `Filter` 若查不到資料，只會回空清單，不會報錯。

### 例外

- `AddAccountingWebUniversity` 以 `Contains(obj.UNIVERSITY_NAME)` 模糊比對校名，若命中多筆，controller 只會在 `foreach` 中反覆覆寫輸入物件，最終保留最後一筆。
- `Initial` 只寫入 `FormModel.ValueList["UniversityName"] = ""`，未建立真正的 filter metadata。
- `GetAll` 依賴 HEIP 與 IP 雙資料來源同時存在有效對應，任何一側缺資料都會影響清單結果。

## Constraints

- 自訂 `Filter` 固定回第一頁、每頁 10 筆。
- `AccountingWebService.GetAll()` 只取 `ACTIVE = Y` 資料。
- `AfterConfirm` 只有新增時會補學校對應欄位。

## 業務邏輯

- `AccountingWebService.GetAll()` 先取 HEIP 端網址表與學校表，再 join IP 端 `SBRD_UNIVERSITY_MTL` 取得校名與體制資料。
- `AddAccountingWebUniversity()` 會從啟用中的 `UniversityMtl` 用中文校名模糊匹配建立補值資料。
- controller 的自訂 `Filter` 不使用 `AccoutingWebParameterRequest.UNIVERSITY_ID`，目前只把 `PrimaryKey` 寫進 `UNIVERSITY_NAME` 查詢。

## 禁止

- 不可把新增學校名稱的對應視為唯一且穩定；目前只是模糊匹配。
- 不可假設此功能使用統一的 filter form JSON 契約；它是自訂簡化版本。

## 條件

- `IAccountingWebService` 必須可注入。
- HEIP 與 IP 的學校資料需能成功對應，清單才完整。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `EditBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `EditBaseController` |
| `Filter(string PrimaryKey)` | HTTP POST | `AccountingWebController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `EditBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `EditBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `EditBaseController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `AccountingWebViewModel` | 會計處網址資料 | `IP_Web.Service.System/Viewmodel/AccountingWebViewModel.cs` |
| `AccoutingWebParameterRequest` | service 篩選條件 | `IP_Web.Service.System/PageParameter/AccoutingWebParameterRequest.cs` |
| `IAccountingWebService` | 跨庫網址 service 能力 | `IP_Web.Service.System/Interface/IAccountingWebService.cs` |

*最後更新：2026-07-08*
