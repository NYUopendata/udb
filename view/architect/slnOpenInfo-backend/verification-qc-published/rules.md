# Verification Qc Published Rules

## 業務邏輯

- `Index` / `Read` 都以同一組學校條件查詢清單。
- `Edit` 會載入多個 `Select*` helper 的 SQL 結果，彙整學校出版品檢核所需背景資料。
- `AjaxCheck COMPLETE` 會逐筆把 TEMP 的 `CHECK_STATUS=Y` 寫回正式表，並刪除 TEMP。

## 禁止

- 不可把 TEMP 與正式表混為單一資料集；此流程明確分成暫存檢核與完成寫回兩段。
- 不可忽略 controller 中的硬編碼年度 / 匯入條件。

## 條件

- `IPEntities` 需可直接存取所有相關資料表與 view。
- `SYS_RPT_TEACHER_QUERY` 與 `SYS_RPT_TEACHER_QUERY_TEMP` 需保持欄位對應一致。

*最後更新：2026-07-09*
