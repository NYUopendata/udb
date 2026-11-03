# 教20-1 Observed Graph（Gate 3）

狀態：實作結構與單元／架構測試觀察，待主 agent 複核。此圖不表示原件端到端、隔離 SQL 或正式資料寫入已驗收。

```text
Program.cs
  → teacher-actual-more-than-basic-hours
  → TeacherActualMoreThanBasicHoursCommand.Run
      → 約定 --file/--manifest/--config/--target/--error-output，拒絕缺路徑與錯副檔名
      → 可注入 importer；預設 TeacherActualMoreThanBasicHoursImporter.Import
          → Reader.Read 平面 Excel（核定工作表）
          → 原件 SHA、mapping SHA、manifest/report/flat SHA、資料格 checksum、表頭與原列界
          → 來源年期精確參照與現行校碼參照
          → 技職預聚合單列／MOE 七欄鍵原列聚合，排除助教
          → ShapeGroup：四非負 int 原因／是-空白計數、系名邊界 trim、講師 Lecturer
          → 同正式自然群重複拒絕
          ├→ target=json：含原列、四原因、預覽狀態；零資料庫寫入
          └→ target=mssql：SqlTeacherActualMoreThanBasicHoursPersistence.Commit
                → SqlAccountingDbContext 單交易
                → 交易內鎖定期間／學校唯一參照並比對來源年期
                → 讀既存：同校碼與 IS_OLD 標記
                → 四原因完整同值保留；整群缺失新增；異值／部分／雙鍵拒絕
                → BulkInsert 正式 count int、reasons 1–4、ACTIVE=N、Robot
                → Commit；異常時 DbContext.Dispose rollback
驗證錯誤 → 附完整原列的 CSV 問題清單
```

對照 [Expected Graph](expected-graph.md)：節點與價值語意在程式結構中都有對應。Gate 3 只以可編譯程式與單元／架構檢查證明路徑可達；原件→JSON 數值、正式既存快照、隔離 SQL 唯一鍵／回滾／重試、view 可見性仍待 Gate 4 獨立驗收。正式資料庫未寫入。
