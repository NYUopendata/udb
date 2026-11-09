# 當次技專來源匯入

年度由來源欄位決定。教4-1可使用 `teacher-class-hour-tvedb-current` 正規化設定；教7、教13可用單一來源命令：

```text
teacher-promotion import --source tvedb --file normalized.xlsx --manifest manifest.json --config normalization.json --target json --output preview.json
teacher-part-time-hourly-fare import --source tvedb --file normalized.xlsx --manifest manifest.json --config normalization.json --target json --output preview.json
```

確認預覽後改用 `--target mssql`，並移除 `--output`。原件、正規化檔、設定檔雜湊與逐格對應必須一致。格式轉接檔須另保留真正原件雜湊、欄位與資料列對應及經使用者同意的值轉換紀錄。教13日期接受有效民國或西元日期，落庫保留民國格式。

研6、研7的 `spin-out-current`、`cooperative-current` 設定只匯入來源列出的學校，不沿用舊批次額外補入113年學校的行為。缺值的意義須先確認，不能直接假設為零。

校13、校14、校15可使用正式庫的 `RPT_SEQ IDENTITY` 欄位，識別值由SQL Server產生；離線測試用nonidentity表仍保留原有檢查。所有欄位型別、長度、主鍵及交易檢查維持有效。

依2026-11-04裁定，所有CLI的 `SEQ_RPT` 統一使用 `IP_114_PRODUCTION.dbo.SYS_SEQ`。序號預檢、加鎖、讀取及更新都在目標連線的同一交易內執行；IP庫必須與匯入目標位於同一SQL Server，寫入失敗時一起回滾。庫、序號或權限缺失時明確失敗，不回退到目標庫，也不自行調高序號。

配號不再讀取 `ConnectionStrings:ReportSequence`、`IPWEB_ACCOUNTING_IMPORT_REPORTSEQUENCE_CONNECTION_STRING` 或Ulist回退設定，無須Python注入配號連線。Ulist仍負責既有報表期間查詢。隔離測試只在程式組裝時明示自有測試庫，不提供CLI覆寫選項。完整行為及驗收範圍見 [SEQ_RPT統一配號來源](contracts/narratives/report-sequence-ip-20261104.md)。
