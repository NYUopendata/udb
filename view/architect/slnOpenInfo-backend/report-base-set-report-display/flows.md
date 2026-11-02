# Report Base Set Report Display Flows

## 功能

| 行為 | 入口 | 說明 |
|---|---|---|
| 顯示表冊清單 | `Index` / `Read` | 載入表冊主表 |
| 多條件篩選 | `Filter` | 以 `ReportDisplayParameters` 過濾 |
| 新增 / 編輯 / 刪除表冊 | `AddNew / Edit / Delete` | 使用完整頁面 |
| 清除單筆快取 | `RemoveCache` | 移除指定 `REPORT_ID` 快取 |
| 清除全部快取 | `POST ClearCache` | 清空 `MemoryCache.Cache` |

## 業務流程

```mermaid
flowchart TD
  A[進入 ReportDisplay/Index] --> B[Initial 建立群組/月份/狀態選單]
  B --> C[載入表冊分頁]
  C --> D[顯示 _ReportDisplayList]
  D --> E{使用者操作}
  E -- 篩選 --> F[FilterExecuting]
  F --> G[依群組/收集時間/狀態過濾]
  G --> D
  E -- 新增/編輯 --> H[BeforeAddorUpdate 載入 ReportGroup]
  H --> I[顯示完整頁表單]
  I --> J[Service Add / Update]
  E -- 刪除 --> K[Service Delete]
  E -- RemoveCache --> L[用 REPORT_ID 移除單筆快取]
  E -- ClearCache --> M[ClearAll]
  J --> N[回清單]
  K --> N
  L --> N
  M --> O[_MessageBox]
```

## 節點卡對照

| node_id | node_name | 說明 |
|---|---|---|
| `N1` | Entry | `Index / Read / Filter / AddNew / Edit / Delete / RemoveCache / ClearCache` |
| `N2` | Request Validation | 分頁、filter 參數、主鍵、快取鍵 |
| `N3` | Service Execution | `Service.GetAll / Add / Update / Delete`、`MemoryCache.Remove/ClearAll` |
| `N4` | Projection | View、RedirectToAction、Json、_MessageBox |
| `N5` | Follow-up | 成功回清單或顯示清除結果 |

*最後更新：2026-07-09*
