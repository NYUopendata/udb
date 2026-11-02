# Report Base Set Report Display Contact

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/ReportBaseSet/ReportDisplayContactController.cs`

## Context

- 此功能維護某份表冊的聯絡窗口明細。
- `ReportDisplayContactController` 繼承 `DetailBaseController`，master 為 `ReportDisplay`。
- 每筆聯絡窗口資料直接掛在 `REPORT_DISPLAY_KEY` 下。

## 責任

- 顯示指定表冊的聯絡窗口清單。
- 維護表冊聯絡窗口 detail。

## 邊界

- 不維護表冊主檔。
- 不做額外選單或外部資料準備，表單內容直接由 view model 承載。
- `ReturnUrl` 固定回 `ReportDisplay/Index`。

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示 detail 清單 | `Index` | 回 `_DetailIndex` |
| 讀取 detail 清單 | `Read` | 依 `REPORT_DISPLAY_KEY` 刷新 `_ReportContactList` |
| 新增聯絡窗口 | `GET/POST AddNew` | 預先寫入 `REPORT_DISPLAY_KEY` |
| 編輯聯絡窗口 | `GET/POST Edit` | 顯示 `_ReportContactEdit` |
| 刪除聯絡窗口 | `GET/POST Delete` | 顯示 `_ReportContactDelete` |

## 業務流程

```mermaid
flowchart TD
  A[從 ReportDisplay 進入 detail] --> B[Initial 設定 PrimaryKey]
  B --> C[顯示 _ReportContactList]
  C --> D{使用者操作}
  D -- 新增/編輯 --> E[BeforeAddorUpdate]
  E --> F[建立新 Entity 並寫 REPORT_DISPLAY_KEY]
  F --> G[顯示表單]
  G --> H[Service Add / Update]
  D -- 刪除 --> I[Service Delete]
  H --> J[刷新 detail 清單]
  I --> J
```

### 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete`，需帶表冊 master key |
| `N2` | Request Validation | 主鍵、anti-forgery |
| `N3` | Service Execution | `Service.Add / Update / Delete` |
| `N4` | Projection | `_DetailIndex`、PartialView、Json |
| `N5` | Follow-up | 成功刷新 detail 區塊 |

## Outcome

### 成功

- 可維護每份表冊下的聯絡窗口清單。

### 失敗

- 缺主鍵或 detail 主鍵時回 `400`。
- 查無資料回 `404`。
- service 失敗時回 partial 表單。

### 例外

- `REPORT_ID / REPORT_NAME / REPORT_DESC` 同時出現在聯絡窗口 view model 中，代表此 detail 同步承載部分主表顯示欄位。
- controller 沒有任何防重複或排序規則檢查。

## Constraints

- `MasterControllerName = ReportDisplay`。
- `GetMasterKey` 與 `MasterFieldExpression` 都以 `REPORT_DISPLAY_KEY` 關聯。

## 業務邏輯

- `BeforeAddorUpdate` 會建立新的 `ReportDisplayContactViewModel` 並把 `REPORT_DISPLAY_KEY` 綁到當前 master。
- 其餘新增 / 編輯 / 刪除流程完全仰賴 `DetailBaseController`。

## 禁止

- 不可缺少表冊 master key 就維護聯絡窗口。
- 不可把此 detail 當成表冊主檔替代編輯入口。

## 條件

- `IReportDisplayContactService` 必須可注入。

## Structure

### 行為介面（public)

| 介面 | 類型 | 來源 |
|---|---|---|
| `Index(int? PageIndex)` | HTTP GET | `DetailBaseController` |
| `Read(FormDataRequest Parameter)` | detail refresh | `DetailBaseController` |
| `AddNew / Edit / Delete` | detail CRUD | `DetailBaseController` |
| `GetMasterKey(ReportDisplayContactViewModel obj)` | 公開覆寫 | `ReportDisplayContactController` |
| `MasterFieldExpression(string value)` | 公開覆寫 | `ReportDisplayContactController` |

### 資料結構（public)

| 結構 | 角色 | 來源 |
|---|---|---|
| `ReportDisplayContactViewModel` | 表冊聯絡窗口資料 | `IP_Web.Service.ReportBase/ViewModel/ReportDisplayContactViewModel.cs` |
| `IReportDisplayContactService` | 聯絡窗口 service 能力 | `IP_Web.Service.ReportBase/Interface/IReportDisplayCantactService.cs` |

*最後更新：2026-07-08*
