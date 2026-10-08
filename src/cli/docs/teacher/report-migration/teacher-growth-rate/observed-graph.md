# 教6 raw 匯入 Observed Graph

狀態：**七階段靜態呼叫順序與鎖定 Expected Graph 相符；隔離執行另見驗收紀錄**。[source scan](oracle/scan_observed.py) 對 Program 註冊、目標政策、Importer 七階段與 SQL 查重／序號／插入／提交順序擷取行號及 SHA-256；[機器結果](observed-graph.json)為 `MATCH`。

```text
114 教6單表（唯讀）
  -> normalization.json -> 共用 Python -> 平面 XLSX／report／manifest
  -> ReadSource: TeacherGrowthRateContractBoundary（來源、mapping、產物雜湊；原件與平面逐格、checksum）
  -> Validate: TeacherGrowthRateImporter.Validate（12 欄、147 列、原列號、必填欄）
  -> ApplyBusinessRules: TeacherGrowthRateContractBoundary（114、四年人數、三個原件百分比）
  -> ShapeTarget: TeacherGrowthRateTargetRow（raw 欄與固定值）
  -> PrepareWrite: TeacherGrowthRatePrepareWriteStage（來源主檔唯一校鍵）
  -> Commit: JSON 建立新預覽檔；SQL TABLOCKX 查重 -> SEQ_RPT -> BulkInsert -> Commit
  -> ProjectResult: 實際 SQL 提交筆數、來源 SHA 與工作表
```

SQL `RPT_SEQ` 由資料庫 identity 配號，`TEACHER_GROWTH_RATE_KEY` 由同交易 `SEQ_RPT` 配號；正式索引不含獨立自然鍵唯一約束，因此查重在交易內以排他表鎖序列化。`PersistenceTargetPolicy` 在讀來源與資料庫查詢前檢查目標權限。靜態掃描只證明列出的程式順序，不證明執行分支或交易效果；[驗收紀錄](acceptance-record.json)另記本機隔離 SQL 實際結果。
