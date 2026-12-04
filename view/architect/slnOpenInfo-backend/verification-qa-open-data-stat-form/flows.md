# Verification Qa Open Data Stat Form Flows

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示檢核作業清單 | `Index` / `Read` | 依使用者角色載入 processing audit form |
| 新增 / 編輯 / 刪除主表 | `AddNew / Edit / Delete` | 使用主表表單 |
| 預覽檢核結果 | `Preview` | 組 `AuditResultViewModel` 後回預覽 partial |
| 批次關閉 | `POST Close` | 將多筆 `CHECK_STATUS` 改為 `Finished` |
| 批次提交檢核完成 | `POST Commit` | 為每筆勾選資料新增一筆 `已檢核` audit result |
| 下載學校檔案 | `Download` | 依使用者與檔案格式傳回本機檔案 |
| 代理前台報表讀取 | `ProxyReportRead` | 回含 iframeUrl 的 partial |

## 主流程

```mermaid
flowchart TD
  A[進入 QaOpenDataStatForm/Index] --> B{是否為大學端}
  B -- 是 --> C[GetProcessingAuditForm(userKey) 並只留 First 階段]
  B -- 否 --> D[GetProcessingAuditForm(userKey) 可含 filterParameters]
  C --> E[顯示 _QaOpenDataStatFormList]
  D --> E
```

## 作業動作流程

```mermaid
flowchart TD
  E[清單頁] --> F{使用者操作}
  F -- Preview --> G[若大學端先重算 UniversityAuditCurrentStatus]
  G --> H[建立 AuditResultViewModel]
  H --> I[_QaOpenDataStatFormPreview]
  F -- Commit --> J{是否有勾選資料}
  J -- 否 --> K[警告請勾選一筆資料列]
  J -- 是 --> L[逐筆新增 ERROR_ID=已檢核 的 audit result]
  L --> M[回 JSON messageUrl]
  F -- Close --> N[逐筆把 CHECK_STATUS 改為 Finished]
  N --> O[回 JSON]
  F -- Download --> P[檢查 user 與 User.Identity.Name 是否一致]
  P --> Q[找使用者 / 找學校 / 檢查副檔名 / 傳檔]
  F -- ProxyReportRead --> R[組 iframeUrl]
```

## 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete / Preview / Commit / Close / Download / ProxyReportRead` |
| `N2` | Request Validation | 使用者角色、勾選主鍵、下載參數、檔案類型 |
| `N3` | Service Execution | `GetProcessingAuditForm`、`Add audit result`、`Update CHECK_STATUS`、`DefinitionFindAssembly` |
| `N4` | Projection | View、PartialView、Json、File |
| `N5` | Follow-up | 成功回清單 / 預覽 / 下載，失敗回 message box 或文字訊息 |

*最後更新：2026-07-09*
