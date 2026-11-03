# 教5 raw 匯入 Observed Graph

狀態：114 單表摘要的本機隔離驗收已通過；正式庫只查 schema metadata，未寫入。可重跑的 [source scan](oracle/scan_observed.py) 從 `Program` 註冊、CLI 目標政策、Importer 七階段實際呼叫及 SQL 查重／序號／插入／提交順序擷取行號與檔案 SHA；[機器結果](observed-graph.json)對照 [Expected Graph](expected-graph.md) 為 `MATCH`。

```text
114 單表摘要原件（唯讀）
  -> normalization.json -> 共用 Python -> 平面 XLSX／report／manifest
  -> ReadSource: TeacherStudentRatioReadSourceStage（固定原件及 mapping SHA、原件與平面逐列、checksum）
  -> Validate: TeacherStudentRatioImporter.Validate（8 欄、147 列、原列號）
  -> ApplyBusinessRules: TeacherStudentRatioApplyBusinessRulesStage（114、數值、原件生師比）
  -> ShapeTarget: TeacherStudentRatioTargetRow（raw 欄；不重算 view）
  -> PrepareWrite: TeacherStudentRatioPrepareWriteStage（來源主檔唯一校鍵）
  -> Commit: JSON 建立全新預覽檔；SQL 查重 -> SEQ_RPT -> BulkInsert -> Commit
  -> ProjectResult: 實際 SQL 提交筆數、來源 SHA 與工作表
```

SQL 寫入的 `RPT_SEQ` 由正式 metadata 已查證的 IDENTITY 配號；業務 key 由同交易的 `SEQ_RPT` 配號。`PersistenceTargetPolicy` 在進入來源讀取和資料庫查詢前檢查環境允許的目標。隔離庫實際故障、重試和重匯結果見 [驗收紀錄](acceptance-record.json)。

掃描只確認列出的靜態呼叫順序及註冊文字，不證明執行分支、資料流或交易效果；後者另由 unit 與隔離 SQL 驗收檢查。

限制：此圖及隔離驗收不表示正式庫資料匯入、112／113 年度或衍生 view 已完成。
