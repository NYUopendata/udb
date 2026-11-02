# Verification Qc Published Context

## Context

- 此功能處理出版品檢核。
- `QcPublishedController` 沒有繼承既有表單基底，而是直接用 `IPEntities`、`FormModel<SYS_B_UNIVERSITY>`、大量 SQL 與 DataTable 組頁面。
- 核心流程是以學校為單位，將待檢核資料複製到暫存表、檢核完成後再寫回正式表。

## 責任

- 顯示可進行出版品檢核的學校清單。
- 顯示學校詳細資料與相關出版品檢核輔助資訊。
- 啟動 / 完成出版品檢核暫存流程。

## 邊界

- controller 使用大量原始 SQL 與 `DataTable`，不走 repository / service 抽象。
- 只處理 `IMPORT_TYPE = FIRST`、`ACTIVE = N`、`TRX_DATE` 含 `2018` 的學校。
- 流程資料主要圍繞 `SYS_RPT_TEACHER_QUERY` 與 `SYS_RPT_TEACHER_QUERY_TEMP`。

## Outcome

### 成功

- 可列出出版品檢核對象學校。
- 可切入學校細節頁查看多組輔助資料。
- `BEGIN` 會把未檢核教師查詢資料複製到 TEMP；`COMPLETE` 會把完成檢核的 TEMP 狀態寫回正式表。

### 失敗

- `Edit` 缺主鍵回 `400`，查無學校時回 `404`。
- SQL / EF 執行失敗時會直接由例外浮出，controller 沒有包裝一致錯誤格式。

### 例外

- 學校條件寫死 `TRX_DATE.Contains("2018")`，具有強烈時間耦合。
- `AjaxCheck BEGIN` 直接組字串 SQL，若 `UNIVERSITY_ID` 來源不可信會有風險。
- controller 內含大量 `Select*` 原始 SQL helper，維護成本高且耦合資料庫結構。

## Constraints

- 清單固定以 `UNIVERSITY_ID` 排序。
- `PageSize` 常數為 `10`，另有 `PageSizeSelectList()` 可提供 `10/50/100`。
- `TYPE` 只支援 `BEGIN` 與 `COMPLETE`。

*最後更新：2026-07-09*
