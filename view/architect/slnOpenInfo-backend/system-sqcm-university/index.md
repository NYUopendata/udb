# System Sqcm University

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/SqcmUniversityController.cs`

## Context

- 此功能維護學校檢測資料設定，採 master/detail 模式。
- `SqcmUniversityController` 繼承 `DetailBaseController`，以 `UNIVERSITY_KEY` 作為 master key。
- 新增時會額外補 `QC_DATE`，並為畫面準備檢核步驟、檢核人員、檢核類型與檢核欄位資料。

## 責任

- 顯示指定學校的檢測資料清單。
- 維護 `SQCM_UNIVERSITY` 檢測資料。
- 提供檢測表單所需的步驟、檢測人員與檢測字典選項。

## 邊界

- 不維護學校主檔。
- 不執行檢測作業本身，只維護設定 / 紀錄資料。
- `MasterControllerName` 與 `ReturnUrl` 都指向 `SqcmUniversity` 自身，不是外部 master controller。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示 detail 清單 | `Index` | 回 `_DetailIndex` |
| 讀取 detail 清單 | `Read` | 依 `UNIVERSITY_KEY` 刷新 `_SqcmUniversityList` |
| 新增檢測資料 | `GET/POST AddNew` | `ServiceAddNewCommit` 會先補 `QC_DATE` |
| 編輯檢測資料 | `GET/POST Edit` | 顯示 `_SqcmUniversityEdit` |
| 刪除檢測資料 | `GET/POST Delete` | 顯示 `_SqcmUniversityDelete` |

## 業務流程

```mermaid
flowchart TD
  A[進入 SqcmUniversity detail] --> B[Initial 解析 PrimaryKey]
  B --> C[依 UNIVERSITY_KEY 顯示清單]
  C --> D[顯示 _SqcmUniversityList]
  D --> E{使用者操作}
  E -- 新增/編輯 --> F[BeforeAddorUpdate]
  F --> G[載入 QC step / QC user / CHECK_COLUMN / QC_TYPE]
  G --> H[顯示表單]
  H --> I[AddNew 時補 QC_DATE]
  I --> J[SetSystemValue]
  J --> K[Service Add / Update]
  E -- 刪除 --> L[Service Delete]
  K --> M{是否成功}
  L --> M
  M -- 是 --> N[刷新 detail 清單]
  M -- 否 --> O[回 partial 表單]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete`，需帶學校 master key |
| `N2` | Request Validation | 主鍵、anti-forgery、master/detail 路由 |
| `N3` | Service Execution | QC step/user 查詢、`ServiceAddNewCommit` 補 `QC_DATE` |
| `N4` | Projection | `_DetailIndex`、PartialView、Json |
| `N5` | Follow-up | 成功刷新 detail 區塊 |

## Outcome

### 成功

- 可在某個學校下維護多筆檢測資料。
- 新增時會自動寫入當下 `QC_DATE`。
- 表單可選擇檢測欄位、檢測類型、檢核步驟與檢核人員。

### 失敗

- 缺少主鍵或 detail 主鍵時回 `400`。
- 查無資料時回 `404`。
- service 失敗時回 partial 表單。

### 例外

- `BeforeAddorUpdate` 取 `QC_USER` 的來源是 `QC` 類步驟與 `SBRM_STEP_USER` 的 join 結果，若步驟沒先維護對應人員，檢核人員下拉會是空的。
- `ServiceAddNewCommit` 內原本預留了額外更新教師專長檢測資料的註解流程，但目前未執行。
- `MasterControllerName` 設成 `SqcmUniversity` 自身，表示這個 detail 模式的 master 導向設計與其他 detail controller 不完全一致。

## Constraints

- `QC_DATE` 在新增時由 `ISysSeqService.GetSysDateTime()` 補值。
- `CHECK_COLUMN`、`QC_TYPE` 字典都只取 `ACTIVE = Y` 的 `SSYS_COMBOBOX_LIST`。
- `QC` 類步驟只取 `STEP_TYPE = "QC"` 的 `SBRM_STEP`。

## 業務邏輯

- `BeforeAddorUpdate` 會建立 `STEP`、`QC_USER`、`CHECK_COLUMN`、`QC_TYPE` 四組下拉資料。
- `QC_USER` 是 `QC` 步驟與 `SBRM_STEP_USER`、`SYS_B_USER` 的 join 結果，表示檢測人員來源受到步驟設定影響。
- 新增流程不是單純 `Service.Add`，而是透過 `ServiceAddNewCommit` 先寫 `QC_DATE` 再提交。

## 禁止

- 不可把這裡的人員選單當成所有啟用使用者；它只包含 QC 步驟已對應的人員。
- 不可省略學校 master key 操作此功能。

## 條件

- `ISqcmUniversityService` 必須可注入。
- 需先有可用的 QC 步驟、步驟使用者與字典資料，表單選單才完整。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageIndex)` | HTTP GET | `DetailBaseController` |
| `Read(FormDataRequest Parameter)` | detail refresh | `DetailBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `DetailBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `GetMasterKey(SqcmUniversityViewModel obj)` | 公開覆寫 | `SqcmUniversityController` |
| `MasterFieldExpression(string value)` | 公開覆寫 | `SqcmUniversityController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SqcmUniversityViewModel` | 學校檢測資料 | `IP_Web.Service.System/Viewmodel/SqcmUniversityViewModel.cs` |
| `SBRM_STEP` / `SBRM_STEP_USER` / `SSYS_COMBOBOX_LIST` | 表單下拉來源 | `IP_Web.DataAccess.IP` |

*最後更新：2026-07-08*
