# 教21-1 Gate 3 Observed Graph

狀態：Gate 3 已經主 agent 放行；Gate 4 使用者補充原字形保存裁定後，新增 SQL 目標 `nvarchar(150)` 前置檢查。對照 Gate 2 已鎖定的 [Expected Graph](expected-graph.md)；設計變更另見 [Unicode 紀錄](gate4-unicode-design-change.md)，未回寫 Gate 2 預期圖。

```text
核定原件（Python 前處理階段唯讀）
  → 各自 JSON mapping → 共用 workbook_normalization
  → 15 欄標準平面 Excel、manifest、含完整原列 sourceDataRows 的 report
  → public CLI teacher-reducing-teaching-hours import
  → 核定來源 SHA / mapping SHA / 平面與報告 SHA / 原列 checksum / 列號 / 欄位投影
  → 期間、校鍵 SELECT 參照；每來源列八原因與技職小計檢查
  → target raw shape（講師 lecturer；0 保留）
  ├→ JSON preview：33,664 TVEDB + 59,232 MOE 候選列；written=0
  └→ mssql persistence：先驗 department_name nvarchar(150)，交易內重驗參照、查現行與舊鍵完整組、分類忽略/新增/拒絕
       → BulkInsert 後 Commit；異常 Dispose rollback
驗證錯誤 → 原列完整有序儲存格與欄位/原值/原因；既存衝突附鍵和值
```

與 Expected Graph 的節點、來源及責任一致；Unicode schema guard 是後續核准裁定造成的新增節點。公開 CLI 只讀 Python 產物，不讀原件；原件到平面的獨立逐格 oracle、Unicode 隔離 SQL rollback／重試另見 [Gate 4 驗收](gate4-unicode-acceptance.md)。正式 view 與正式寫入尚未驗收。
