# 教16 Gate 3 Observed Graph

狀態：CLI 實作及唯讀 JSON 預覽已觀察；隔離 SQL 寫入與 rollback 尚待 Gate 4。對照[Expected Graph](expected-graph.md)與[鎖定契約](contract-candidate.md)。

```mermaid
flowchart TD
  O[114 核定平面原件<br/>147×24] --> M[normalization-moe.json]
  M --> PY[normalize_excel.py]
  PY --> A[normalized XLSX<br/>manifest + validation report]
  A --> C[TeacherPartTimeNotRehireReasonsCommand]
  C --> V[Importer.ReadSource<br/>來源、mapping、平面、報告 SHA<br/>表頭與第2–148列]
  V --> B[Boundary.ReconcileSources<br/>唯一現行校鍵、19數字與總計<br/>來源重鍵收集]
  B --> S[Shape 147→2646<br/>reasons 1–18]
  S --> D{target}
  D --> J[JSON preview<br/>not_run、committable=false<br/>written=0]
  D --> P[SqlPersistence.Commit<br/>同交易查同校碼舊鍵<br/>再比對既存業務鍵]
  P --> W[SqlBulkCopy 指定正式10欄<br/>新列 ACTIVE=N]
  V --> E[本機 UTF-8 CSV<br/>五欄問題清單]
  B --> E
  P --> E
  W --> R[Commit / Dispose rollback]
```

| 界線 | 已觀察事實與限制 |
| --- | --- |
| Python／manifest | 147 列，第 2–148 列一對一，24 表頭；七項轉換檢查通過，原件對平面 3,528 格零差 |
| CLI 命令 | 只接 normalized XLSX、manifest、config、明確 `--error-output` 與 json/mssql target；錯誤輸出本機 CSV；真 CLI JSON 已執行 |
| Validate／業務 | 四種來源／產物雜湊、原列、19 數字、總計、唯一現行校鍵與來源重鍵皆有目標測試；錯誤逐列收集 |
| JSON preview | 真 CLI 以正式庫現行學校參照 SELECT 產生 2,646 筆；`0007` 為現行鍵 `00001820B2E6`；`existingConflictCheck=not_run`、`committable=false`、`written=0`；正式既存舊鍵 18 筆已知，不把預覽稱為可提交 |
| SQL PrepareWrite | 代碼在交易內先查同校碼同年度同來源舊鍵，衝突列舊鍵／現行鍵／筆數後整批拒絕；再以正式唯一鍵判同值忽略／異值拒絕。此階段只有單元替身測試，尚未實際隔離 SQL 重播 |
| SQL Commit | 使用共用 `SqlAccountingDbContext` 的明確欄位 bulk insert，正式 `trx_user`、無 `rpt_seq`，新列 N；故障依 context Dispose rollback。真 SQL rollback／retry 待 Gate 4 |

相對 Expected Graph，實作邊界與資料流一致；已核定的 JSON 預覽分支在既存檢查前，不判可提交。校鍵讀取是正式參照 SELECT；正式目標表僅由 Gate 1 oracle SELECT，Gate 3 沒有對正式資料執行匯入或修改。
