# Verification Qc Published Flows

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示學校清單 | `Index` | 載入出版品檢核對象學校 |
| 分頁讀取 | `Read` | 重新載入學校清單 |
| 顯示學校明細 | `Edit` | 載入日期、區域、管理者、學院、單位等 SQL 明細 |
| 啟動 / 完成檢核 | `AjaxCheck(UNIVERSITY_ID, Page, TYPE)` | `BEGIN` 複製至 temp；`COMPLETE` 寫回正式表 |

## 主流程

```mermaid
flowchart TD
  A[進入 QcPublished/Index] --> B[載入符合條件學校清單]
  B --> C[顯示 _PublishedList]
  C --> D{使用者操作}
  D -- 編輯學校 --> E[Edit]
  E --> F[查詢 DATE / AREA / UniManager / COL / UNIDET]
  F --> G[顯示 PublishedEdit]
```

## 檢核狀態轉移

```mermaid
flowchart TD
  D[清單頁] --> H{AjaxCheck TYPE}
  H -- BEGIN --> I[把 SYS_RPT_TEACHER_QUERY 未檢核資料 INSERT 到 TEMP]
  H -- COMPLETE --> J[找 TEMP 中已檢核資料]
  J --> K[把正式表 CHECK_STATUS 改為 Y]
  K --> L[刪除 TEMP 資料]
  I --> M[回 Json isok]
  L --> M
```

## 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / Edit / AjaxCheck` |
| `N2` | Request Validation | `PrimaryKey`、`TYPE=BEGIN/COMPLETE`、分頁參數 |
| `N3` | Service Execution | EF 查詢、原始 SQL、TEMP 與正式表同步 |
| `N4` | Projection | View、PartialView、Json |
| `N5` | Follow-up | 啟動暫存、完成寫回、顯示學校細節 |

*最後更新：2026-07-09*
