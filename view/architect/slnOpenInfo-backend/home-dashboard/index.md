# Home Dashboard

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/HomeController.cs`

## Context

- 此功能是 backend 登入後首頁。
- 若當前使用者屬於學校角色，首頁會顯示該校開放資料檢核完成 / 未完成數量。
- 同一 controller 也提供操作手冊下載。

## 責任

- 顯示首頁通知摘要。
- 依使用者所屬學校載入 `QaOpenDataCurrentStatus` 的統計資料。
- 提供靜態操作手冊下載路徑封裝。

## 邊界

- 不負責產生統計值，只負責查詢與投影。
- 不驗證檔案是否實體存在；`OperationManualDownload` 只組出下載結果。
- 非學校角色不補抓統計資料。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示首頁 | `GET Index` | 依角色決定是否讀取檢核通知 |
| 下載操作手冊 | `GET OperationManualDownload` | 依 `FileName`、`FileType` 組出 `ExcelResult` |

## 業務流程

```mermaid
flowchart TD
  A[進入 Backend/Home/Index] --> B{User.IsUniversity}
  B -- 否 --> C[建立空白 VerifyNotificatoinViewModel]
  B -- 是 --> D[取得 UserGroupUniversity]
  D --> E[查詢 QaOpenDataCurrentStatus]
  E --> F[寫入完成 / 未完成數]
  C --> G[回傳首頁 View]
  F --> G
  H[進入 OperationManualDownload] --> I{FileName 是否空白}
  I -- 是 --> J[回 Index View]
  I -- 否 --> K[組合 Download/staticFile/OperationManual 路徑]
  K --> L[回傳 ExcelResult]
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index`, `OperationManualDownload` |
| `N2` | Request Validation | 判斷 `User.IsUniversity`、`FileName` 是否空白 |
| `N3` | Service Execution | `GetUserGroupUniversity`, `GetAll(...).FirstOrDefault()` |
| `N4` | Projection | `View(verifyNotification)`, `ExcelResult` |
| `N5` | Follow-up | 首頁通知或下載檔案 |

## Outcome

### 成功

- 學校角色首頁可看到 `FinlishedCount` 與 `UnFinlishedCount`。
- 非學校角色首頁仍可正常載入，只是不帶學校統計。
- 合法檔名請求會得到一個指向 `Download\staticFile\OperationManual\{FileName}.{FileType}` 的檔案結果。

### 失敗

- 未提供 `FileName` 時不下載檔案，直接回首頁 view。
- 若查不到 `QaOpenDataCurrentStatus`，目前 controller 沒有 null 防護，首頁可能在存取計數時出錯。

### 例外

- `VerifyNotificatoinViewModel` 的日期字串是固定字面值，不隨資料庫或期別調整。
- `ContentType` 直接等於 `FileType`，若呼叫端傳入非 MIME 值，回應標頭可能不正確。

## Constraints

- `Index` 依賴 `CreateMenu` action filter。
- 學校判定邏輯來自 `User.IsUniversity()` extension 與使用者群組映射。
- 手冊下載路徑固定落在 `Download\\staticFile\\OperationManual\\`。

## 業務邏輯

- `User.IsUniversity()` 為 true 時，先取 `User.GetUserGroupUniversity()`，再查 `IQaOpenDataCurrentStatusService.GetAll` 的第一筆資料。
- `VerifyNotificatoinViewModel` 只承載完成數、未完成數與三個固定日期提示。
- `OperationManualDownload` 不做授權以外的檔名白名單檢查，完全依輸入字串組檔名。

## 禁止

- 不可把首頁統計當成全域總量；它只取目前使用者學校的第一筆狀態。
- 不可假設下載方法會驗證副檔名或磁碟存在性。

## 條件

- `IQaOpenDataCurrentStatusService` 必須可供 controller 注入。
- 使用者若要看到統計，需能從 claim 解析出對應 `UNIVERSITY_KEY`。
- 下載檔案需提供 `FileName`，建議同時提供正確 `FileType`。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index()` | HTTP GET | `HomeController` |
| `OperationManualDownload(string FileName, string FileType)` | HTTP GET | `HomeController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `VerifyNotificatoinViewModel` | 首頁通知模型 | `slnOpenInfo/Areas/Backend/Models/VerifyNotificatoinViewModel.cs` |
| `QaOpenDataCurrentStatusViewModel` | 學校開放資料現況 | `IP_Web.Service.ReportVerification/ViewModel/QaOpenDataCurrentStatusViewModel.cs` |
| `ExcelResult` | 檔案下載投影 | `OpenData.Models` |

*最後更新：2026-07-08*
