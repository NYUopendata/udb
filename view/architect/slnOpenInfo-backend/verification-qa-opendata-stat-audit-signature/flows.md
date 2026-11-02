# Verification Qa Opendata Stat Audit Signature Flows

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示簽章清單 | `Index` / `Read` | 依角色載入 processing 資料 |
| 新增 / 編輯 / 刪除簽章主表 | `AddNew / Edit / Delete` | 走主表 CRUD |
| 上傳簽名檔 | `POST FileUpload` | 儲存檔案並建立 `SYS_B_FILE` |

## 主流程

```mermaid
flowchart TD
  A[進入 QaOpendataStatAuditSignature/Index] --> B{是否為大學端}
  B -- 是 --> C[只載入 OPENDATA_UNIVERSITY_KEY = 當前學校 且 Processing]
  B -- 否 --> D[載入所有 ACTIVE=Y 且 Processing]
  C --> E[CheckFinishStatus]
  D --> E
  E --> F[顯示 _QaOpendataStatAuditSignatureList]
```

## 檔案上傳流程

```mermaid
flowchart TD
  F[清單頁] --> G{使用者操作}
  G -- 新增/編輯 --> H[BeforeAddorUpdate]
  H --> I[準備期數與可選學校]
  G -- FileUpload --> J[檢查檔名重複 / 檔案數 / 容量]
  J --> K[建立 Uploads 目錄]
  K --> L[SaveAs 檔案]
  L --> M[AddNewFile]
  M --> N[更新主表 HAVE_FILE=Y]
  N --> O[新增 SysFile 記錄]
  O --> P[回上傳成功 JSON]
```

## 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / AddNew / Edit / Delete / FileUpload` |
| `N2` | Request Validation | 檔名重複、檔案數量、容量、FinishStatus |
| `N3` | Service Execution | `CheckFinishStatus`、`Update signature`、`Add SysFile` |
| `N4` | Projection | View、Json |
| `N5` | Follow-up | 成功建立檔案與主表狀態，失敗回錯誤訊息 |

*最後更新：2026-07-09*
