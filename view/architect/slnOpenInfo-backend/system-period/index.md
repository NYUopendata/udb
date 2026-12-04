# System Period

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/PeriodController.cs`

## Context

- 此功能維護學年度與學期的期數主檔。
- `PeriodController` 繼承 `EditBaseController`，採清單 + partial modal 的一般維護模式。
- controller 本身不做自訂篩選與下拉資料準備。

## 責任

- 顯示期數清單。
- 建立、修改、刪除 `SYS_B_PERIOD`。

## 邊界

- 不處理期數切換衍生流程或開關邏輯。
- 不做查詢條件過濾，清單直接來自全部期數資料。
- `AfterConfirm` 保留 Add/Modify 分支，但目前未加入業務檢查。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示清單頁 | `Index` | 基底分頁載入全部期數 |
| 讀取分頁清單 | `Read` | 回 `_PeriodList` |
| 新增期數 | `GET/POST AddNew` | 顯示 `PeriodAddNew` |
| 編輯期數 | `GET/POST Edit` | 顯示 `_PeriodEdit` |
| 刪除期數 | `GET/POST Delete` | 顯示 `_PeriodDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 Period/Index] --> B[Initial]
  B --> C[Service.GetAll 分頁]
  C --> D[顯示 _PeriodList]
  D --> E{使用者操作}
  E -- 新增/編輯 --> F[顯示表單]
  F --> G[AfterConfirm]
  G --> H[SetSystemValue]
  H --> I[Service Add / Update]
  E -- 刪除 --> J[Delete 確認]
  J --> K[Service Delete]
  I --> L{是否成功}
  K --> L
  L -- 是 --> D
  L -- 否 --> M[回 partial 表單]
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

- 可維護 `YEAR` 與 `SEMESTER` 組成的期數資料。
- 成功提交後回傳刷新清單所需資訊。

### 失敗

- `Edit/Delete` 缺主鍵時回 `400`。
- 查無資料時回 `404`。
- service 失敗時回 partial 編輯表單。

### 例外

- controller 未檢查年度 / 學期是否重複，唯一性若存在則應由下層 service 或資料庫約束保證。
- `Initial`、`BeforeAddorUpdate` 都是空殼實作，畫面準備幾乎全靠基底與 view model。

## Constraints

- 使用 `EditBaseController` 的 modal 互動模式。
- `SetSystemValue` 會在新增 / 修改 / 刪除時補 audit 與 key 欄位。
- `SysPeriodViewModel` 限制 `YEAR`、`SEMESTER` 必填。

## 業務邏輯

- 此功能目前是最薄的一層 controller：設定表單名稱後，核心流程完全仰賴基底 controller 與 service。
- 期數資料通常會被其他模組用來代表作業學年與學期，但這個 controller 不處理下游聯動。

## 禁止

- 不可把期數清單誤解為目前生效期數；controller 只做 CRUD，不決策當前期間。
- 不可繞過 view model 驗證直接送入無效 `YEAR` / `SEMESTER`。

## 條件

- `ISysPeriodService` 必須可注入。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageNumber)` | HTTP GET | `EditBaseController` |
| `Read(FormDataRequest Parameter)` | HTTP POST | `EditBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `EditBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `EditBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `EditBaseController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysPeriodViewModel` | 期數主資料 | `IP_Web.Service.System/Viewmodel/SysPeriodViewModel.cs` |

*最後更新：2026-07-08*
