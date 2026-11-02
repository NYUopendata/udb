# Verification Qc Published Error

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/Verification/QcPublishedErrorController.cs`

## Context

- 此功能維護某所學校的出版品錯誤項目。
- controller 沒有繼承基底表單控制器，而是手動用 `IPEntities` 做 partial CRUD。
- 錯誤名稱與欄位名稱都來自 `SSYS_COMBOBOX_LIST` 字典。

## 責任

- 顯示學校的出版品錯誤列表。
- 新增、編輯、刪除 `SYS_PAPER_ERROR_LIST`。
- 提供錯誤欄位與錯誤代碼的下拉選單。

## 邊界

- 不處理出版品主檢核流程，只維護錯誤項目。
- 以 `UNIVERSITY_KEY` 為主關聯，不跟單筆教師或出版品資料綁定。
- 使用 partial `_Index/_List/_Create/_Edit/_Delete` 作為 UI 片段。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示錯誤索引 | `Index(UNIVERSITY_KEY)` | 顯示錯誤清單與對應名稱轉換 |
| 顯示純清單片段 | `List(UNIVERSITY_KEY)` | ChildActionOnly partial |
| 顯示新增表單 | `Create(UNIVERSITY_KEY)` | 準備 dropdown |
| 送出新增 | `POST Create(...)` | 建立新錯誤資料 |
| 顯示編輯表單 | `Edit(ERROR_KEY)` | 載入既有資料與 dropdown |
| 送出編輯 | `POST Edit(...)` | 更新錯誤資料 |
| 顯示刪除確認 | `Delete(ERROR_KEY)` | 回 `_Delete` |
| 刪除 | `POST DeleteConfirmed(ERROR_KEY)` | 刪除後回索引 URL |

## 業務流程

```mermaid
flowchart TD
  A[進入 QcPublishedError/Index] --> B[依 UNIVERSITY_KEY 查錯誤清單]
  B --> C[把 ERROR_KIND / ERROR_ID 轉名稱]
  C --> D[顯示 _Index]
  D --> E{使用者操作}
  E -- Create/Edit --> F[載入 CHECK_PAPER / PAPER_ERROR 字典]
  F --> G[顯示表單]
  G --> H[Create 或 Edit 提交]
  H --> I[寫入 audit 欄位與序號]
  I --> J[SaveChanges]
  E -- Delete --> K[刪除 ERROR_KEY]
  K --> L[回該校錯誤索引 URL]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / List / Create / Edit / Delete` |
| `N2` | Request Validation | `UNIVERSITY_KEY`、`ERROR_KEY`、ModelState |
| `N3` | Service Execution | 直接 EF CRUD、字典載入、名稱轉換 |
| `N4` | Projection | PartialView、Json |
| `N5` | Follow-up | 成功回索引 URL，失敗留在 partial 表單 |

## Outcome

### 成功

- 可維護某校的出版品錯誤項目。
- `Index` 會把錯誤欄位與錯誤代碼轉成可讀名稱後顯示。

### 失敗

- `Edit/Delete` 缺主鍵回 `400`。
- 查無資料回 `404`。
- `ModelState` 無效時回 partial 表單。

### 例外

- `Index` 先把 joined 結果轉匿名型別，再手動轉回 `SYS_PAPER_ERROR_LIST`，其中 `ERROR_KIND` / `ERROR_ID` 被覆寫成名稱，和實際儲存代碼不同。
- `DeleteConfirmed` 中多做了一次 `errors = db.SYS_PAPER_ERROR_LIST...ToList()` 但沒有使用。
- controller 自行 new `SysSequenceService()`，依賴注入不一致。

## Constraints

- `ERROR_KIND` 字典來源固定為 `CHECK_PAPER`。
- `ERROR_ID` 字典來源固定為 `PAPER_ERROR`。
- 新增 / 編輯都會更新 `TRX_DATE`、`TRX_USER_KEY`、`TRX_USER_SERIAL_KEY`。

## 業務邏輯

- `Create` / `Edit` 顯示前都會準備兩組下拉：錯誤欄位與錯誤代碼。
- 新增時會自動產生 `ERROR_KEY`、初始化序號與 audit 欄位。
- 編輯時直接以傳入模型覆蓋 DB 實體並標成 `Modified`。

## 禁止

- 不可把 `ERROR_ID` / `ERROR_KIND` 顯示名稱當成實際儲存值；索引顯示有做名稱轉換。
- 不可缺少 `UNIVERSITY_KEY` 就建立錯誤項目。

## 條件

- `IPEntities` 與 `SSYS_COMBOBOX_LIST` 字典資料必須可用。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(string UNIVERSITY_KEY)` | HTTP action | `QcPublishedErrorController` |
| `List(string UNIVERSITY_KEY)` | ChildActionOnly | `QcPublishedErrorController` |
| `Create(string UNIVERSITY_KEY)` / `Create(SYS_PAPER_ERROR_LIST ErrorList)` | HTTP GET/POST | `QcPublishedErrorController` |
| `Edit(string ERROR_KEY)` / `Edit(SYS_PAPER_ERROR_LIST ErrorList)` | HTTP GET/POST | `QcPublishedErrorController` |
| `Delete(string ERROR_KEY)` / `DeleteConfirmed(string ERROR_KEY)` | HTTP GET/POST | `QcPublishedErrorController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SYS_PAPER_ERROR_LIST` | 出版品錯誤資料 | `IP_Web.DataAccess.IP` |
| `SSYS_COMBOBOX_LIST` | 錯誤欄位 / 代碼字典 | `IP_Web.DataAccess.IP` |

*最後更新：2026-07-08*
