# 教19 Observed Graph（Gate 3）

```text
核定技職司原始教19／教育部第二次工作表2（唯讀）
  → 兩份已鎖 SHA 的 JSON mapping
  → 共用 Python 正規化（Gate 2）
  → 各來源平面 Excel、manifest、validation report
  → Program → teacher-basic-teach-hours import
  → 命令先驗 UTF-8 問題 CSV 路徑可寫
  → Importer：核定原件／mapping／平面／report SHA、固定原件資料 checksum 與實際平面格子重算、表頭、來源列與轉換規則
  → 期間與現行校參照 SELECT → Boundary：期間、校碼、四時數、來源重鍵
  → 每原列展 Prof／Associate Prof／Assistant Prof／Lecturer 四列
  ├→ json：原列＋四 raw 候選；existingConflictCheck=not_run；committable=false；written=0
  └→ mssql：SqlAccountingDbContext 單一交易
       → 交易內重查期間及現行校參照並加鎖
       → ReadExisting 以期間、來源及校碼查現行與舊校鍵，加鎖
       → 完整四職級同值忽略；0007 完整同值舊鍵保留
       → 異值、缺職級、雙鍵或非 0007 舊鍵整批拒絕
       → 只將新四列以 ACTIVE=N bulk insert → Commit
       → 例外時 context.Dispose rollback；問題 CSV 保留完整來源 8／10 欄
```

與 [Expected Graph](expected-graph.md) 對照：七段實際路徑都有對應；參照在預覽前先解析、在 SQL 交易內再驗當次鍵與唯一性。Gate 3 僅執行 JSON 預覽與替身交易測試，未執行真 SQL 寫入；其等價性與資料庫 rollback／retry 留待 Gate 4。
