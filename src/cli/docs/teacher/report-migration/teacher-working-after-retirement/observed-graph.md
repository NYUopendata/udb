# 教14 Gate 3 Observed Graph

狀態：Gate 3 實作完成，待主 agent 審查；SQL 實際寫入及 rollback 實證屬 Gate 4。對照[鎖定 Expected Graph](expected-graph.md)。正式 `HEIP_114_PRODUCTION` 只作學校參照 SELECT，未寫入。

```mermaid
flowchart TD
  O[核定 114 平面原件] --> M[normalization-moe.json]
  M --> PY[normalize_excel.py]
  PY --> A[normalized.xlsx<br/>validation report<br/>manifest]
  A --> C[Program dispatch<br/>TeacherWorkingAfterRetirementCommand]
  C --> R[TeacherClassHourWorksheetReader<br/>ReadSource + SHA/原列驗證]
  R --> U[DapperUniversityQueryService<br/>現行校碼精確參照 SELECT]
  U --> B[TeacherWorkingAfterRetirementContractBoundary<br/>四計數/小計/重鍵/三職位]
  B --> P{target}
  P --> J[JSON preview<br/>100 校→300 列<br/>written 0]
  P --> W[SqlTeacherWorkingAfterRetirementPersistence<br/>交易內既存分類]
  W --> G[TeacherWorkingAfterRetirementTableGateway<br/>UPDLOCK/HOLDLOCK<br/>BulkInsert 明確欄名]
  G --> S[隔離 SQL 待 Gate 4 實證]
```

| Expected 節點 | 實作事實與限制 |
| --- | --- |
| ReadSource／Validate | `TeacherWorkingAfterRetirementImporter.ReadSource` 驗核定絕對路徑、四種 SHA、來源/報告 schema、9 欄、100 列及原列 2–101；讀取器只開 normalized XLSX |
| ApplyBusinessRules | `TeacherWorkingAfterRetirementContractBoundary` 檢查年度、校碼、四個非負 int32、小計和、現行校鍵及來源業務鍵重複 |
| ShapeTarget | 每來源列 `regular/vocational/research` 三筆，`MOE`、`serial_number=1`、`active=N`；JSON preview 實際 100→300 |
| PrepareWrite | 交易中以正式五欄鍵讀既存；同 `count` 忽略且不改既存資料，異值或既存重鍵整批拒絕 |
| Commit | `SqlAccountingDbContext` 的交易與 `SqlBulkCopy` 明確欄名 mapping；目標 `trx_user`、不填 identity；模擬持久化測試已過，真 SQL 待 Gate 4 |
| ProjectResult | JSON 有原列、9 個原值、三職位目標、逐筆狀態與合計；preview `written=0` |

未發現相對 Expected Graph 的架構偏移。正式參照來源與隔離 SQL 寫入環境在 Gate 4 分別記錄。
