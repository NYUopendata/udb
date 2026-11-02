# System Sys File

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/System/SysFileController.cs`

## Context

- 此功能維護附屬於某筆主資料的檔案清單。
- `SysFileController` 繼承 `DetailBaseController`，以 `DATA_KEY` 為 master key。
- 刪除檔案時除了刪資料列，還會實際刪實體檔案，必要時同步把簽章主檔的 `HAVE_FILE` 改成 `N`。

## 責任

- 顯示指定 `DATA_KEY` 的檔案清單。
- 維護 `SYS_B_FILE` detail 資料。
- 刪除檔案時協調檔案系統與簽章資料狀態。

## 邊界

- controller 沒有實作 `ReturnUrl`，存取該屬性會丟 `NotImplementedException`，但現有刪除流程未使用它。
- 不處理檔案上傳動作本身；目前 controller 程式只清楚呈現刪除流程。
- 簽章主檔更新寫死使用 `QaOpendataStatAuditSignatureService`，未經 DI。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示 detail 清單 | `Index` | 回 `_DetailIndex` |
| 讀取 detail 清單 | `Read` | 依 `DATA_KEY` 刷新 `_SysFileList` |
| 新增檔案資料 | `GET/POST AddNew` | 依 `DATA_KEY` 建 detail |
| 編輯檔案資料 | `GET/POST Edit` | 顯示 `_SysFileEdit` |
| 刪除檔案資料 | `GET/POST Delete` | `ServiceDeleteCommit` 先刪實體檔案 |

## 業務流程

```mermaid
flowchart TD
  A[從主資料進入 SysFile detail] --> B[Initial 設定 PrimaryKey]
  B --> C[顯示 _SysFileList]
  C --> D{使用者操作}
  D -- 新增/編輯 --> E[BeforeAddorUpdate 寫入 DATA_KEY]
  E --> F[顯示表單]
  F --> G[Service Add / Update]
  D -- 刪除 --> H[ServiceDeleteCommit]
  H --> I[讀取檔案資料]
  I --> J[FileOperation.FileDelete(FILE_PATH)]
  J --> K{實體檔案是否刪除成功}
  K -- 否 --> L[回失敗結果]
  K -- 是 --> M[Service.Delete 檔案資料列]
  M --> N{該 DATA_KEY 是否還有其他檔案}
  N -- 否 --> O[更新 AuditSignature HAVE_FILE = N]
  N -- 是 --> P[保留 HAVE_FILE]
  O --> Q[刷新 detail 清單]
  P --> Q
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete`，需帶 `DATA_KEY` |
| `N2` | Request Validation | 主鍵、anti-forgery、檔案存在性 |
| `N3` | Service Execution | `FileOperation.FileDelete`、`Service.Delete`、簽章狀態更新 |
| `N4` | Projection | `_DetailIndex`、PartialView、Json |
| `N5` | Follow-up | 成功刷新 detail 區塊，失敗停留 |

## Outcome

### 成功

- 可維護某筆主資料底下的檔案清單。
- 刪除成功時會同步刪除實體檔案。
- 若刪除後該 `DATA_KEY` 已沒有任何檔案，會把對應簽章資料的 `HAVE_FILE` 改成 `N`。

### 失敗

- `FileDelete(FILE_PATH)` 回 false 時，不會刪資料列。
- 缺主鍵或 detail 主鍵時回 `400`。
- 查無資料時回 `404`。

### 例外

- `ReturnUrl` 未實作，若未來某條 detail 流程改用它，會直接丟 `NotImplementedException`。
- `FileOperation.FileDelete` 遇到 `IOException` 直接回 false，不保留錯誤細節。
- 簽章更新服務直接 new `QaOpendataStatAuditSignatureService()`，依賴注入不一致。

## Constraints

- `GetMasterKey` 與 `MasterFieldExpression` 都以 `DATA_KEY` 做主從關聯。
- `BeforeAddorUpdate` 會建立新 `SysFileViewModel` 並寫入 `DATA_KEY`。
- 刪除流程只有在檔案實體存在且成功刪除時，才會往下刪資料列。

## 業務邏輯

- `ServiceDeleteCommit` 先用 `Service.GetSingle` 找出完整檔案資料，再根據 `FILE_PATH` 刪除實體檔案。
- 若同一 `DATA_KEY` 已無其他檔案，controller 會把對應 `AUDIT_SIGNATURE` 的 `HAVE_FILE` 改為 `N` 並更新 audit 欄位。
- `FileOperation.FileDelete` 只處理本機檔案系統刪除，不含雲端或外部儲存抽象。

## 禁止

- 不可把資料列刪除與檔案刪除分開視為兩件獨立小事；這裡的設計要求兩者協調。
- 不可忽略 `DATA_KEY` 主從關聯操作此 detail 功能。

## 條件

- `ISysFileService` 必須可注入。
- `FILE_PATH` 需指向目前主機可存取的檔案。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageIndex)` | HTTP GET | `DetailBaseController` |
| `Read(FormDataRequest Parameter)` | detail refresh | `DetailBaseController` |
| `AddNew(FormDataRequest Parameter)` / `AddNew(TViewModel obj)` | HTTP GET/POST | `DetailBaseController` |
| `Edit(FormDataRequest Parameter)` / `Edit(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `Delete(FormDataRequest Parameter)` / `DeleteConfirmed(FormModel<TViewModel> obj)` | HTTP GET/POST | `DetailBaseController` |
| `GetMasterKey(SysFileViewModel obj)` | 公開覆寫 | `SysFileController` |
| `MasterFieldExpression(string value)` | 公開覆寫 | `SysFileController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `SysFileViewModel` | 檔案資料 | `IP_Web.Service.System/Viewmodel/SysFileViewModel.cs` |
| `FileOperation.FileDelete(string)` | 實體檔案刪除 | `slnOpenInfo/Areas/Backend/Models/FileOperation.cs` |
| `ISysFileService` | 檔案 service 能力 | `IP_Web.Service.System/Interface/ISysFileService.cs` |

*最後更新：2026-07-08*
