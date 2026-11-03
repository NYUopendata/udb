# 教17 Gate 3 Observed Graph 與契約對照

狀態：Gate 3 主審通過，Gate 4 真 SQL 證據另見[驗收紀錄](gate4-isolated-replay-record.md)。對照[鎖定 Expected Graph](expected-graph.md)，不修改其預期節點。

```text
核定原件 → normalization-moe.json → 共用 normalize_excel.py
  → 平面 XLSX + report + manifest
  → Program 教17 dispatch → TeacherAcademicResearchAdjustmentCommand
  → TeacherAcademicResearchAdjustmentImporter.ReadSource
  → TeacherAcademicResearchAdjustmentContractBoundary.ReconcileSources/Shape
  → IUniversityQueryService + ITeacherClassHourReportMasterQuery（SELECT）
  ├→ target=json：200 筆可追溯預覽，existingConflictCheck=not_run，written=0
  └→ target=mssql：SqlTeacherAcademicResearchAdjustmentPersistence.Commit
       → gateway 交易讀舊鍵／既存業務鍵 → 同值忽略／異值拒絕／缺列 BulkInsert
       → Commit 或 Dispose rollback
所有輸入／參照／交易拒絕 → TeacherAcademicResearchAdjustmentIssue → CSV
```

| Expected 節點 | Observed 位置與結果 |
| --- | --- |
| 正規化 | `normalization-moe.json` + 共用 Python；200 列、1,800 格原值零差，SHA 與原列追溯見 Gate 2 |
| CLI boundary | `TeacherAcademicResearchAdjustmentImporter.ReadSource` 校驗核定來源、mapping、報告、manifest、XLSX、列數與原列；錯誤導出 CSV |
| 業務驗證 | `Importer` 查唯一有效期間與現行校鍵，與 `ContractBoundary.Shape/ReconcileSources` 的 113 下／114 上、三欄枚舉、旗標一致性及來源重鍵問題合併；缺參照時仍累積該列可判定的格錯誤。Gate 4 真 CLI 缺校參照兼錯旗標案例已驗 |
| 目標模型 | 一來源列一 raw；`部分完成→partially_finished`；200 筆真 CLI JSON 預覽與獨立原件 oracle 零差 |
| JSON | `transactionStatus=preview`、`existingConflictCheck=not_run`、`committable=false`、`written=0`；零交易寫入 |
| SQL | `TeacherAcademicResearchAdjustmentWriteStages` 交易中先查舊鍵，再按不含 adjustment 的業務鍵判同值／異值／新增；新列 N，真故障時 context Dispose rollback。實際 SQL 行為待 Gate 4 隔離庫驗證 |
| 拒絕 | `TeacherAcademicResearchAdjustmentCommand` 先驗問題 CSV 可寫，再驗來源／manifest／config 路徑；固定七欄、原列／原值／衝突鍵／既存值，整批 exit2。一般例外按 source／manifest／database 分類。真 CLI mapping 篡改、五個路徑負例及 Gate 4 各隔離 SQL 案已驗 exit2 與 CSV；命令語法錯誤 exit64 |

Observed 沒有讀原始 Excel 或公告的 CLI 回退路徑。目標 schema 11 個非 identity 欄由 `TeacherAcademicResearchAdjustmentTableGateway.CreateDataTable` 明確對應；主鍵 identity 由 SQL 配發。正式資料庫仍只用 `json` 目標做期間及學校參照 SELECT，未呼叫 SQL 寫入階段。Gate 4 本機隔離 SQL 的真交易、回滾及重試證據見[驗收紀錄](gate4-isolated-replay-record.md)。
