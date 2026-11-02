# Verification Qc Published

> 功能入口：`slnOpenInfo/Areas/Backend/Controllers/Verification/QcPublishedController.cs`
> 模式：`多檔`

## Overview

- 這個 controller 沒有沿用既有 CRUD 基底，而是直接混合：
  - `IPEntities`
  - `FormModel<SYS_B_UNIVERSITY>`
  - 大量原始 SQL
  - `DataTable`
  - 暫存表 `SYS_RPT_TEACHER_QUERY_TEMP`

## 檔案導引

| 檔案 | 內容 |
|---|---|
| [context.md](./context.md) | context、責任、邊界、outcome、constraints |
| [flows.md](./flows.md) | 清單、明細、BEGIN/COMPLETE 檢核流程 |
| [structure.md](./structure.md) | public 介面、資料結構、查詢 helper |
| [rules.md](./rules.md) | 業務邏輯、禁止、條件、已知例外 |

*最後更新：2026-07-09*
