# 教15 Expected Graph

狀態：2026-10-12 依[鎖定契約](contract-candidate.md)建立，Gate 2 RED 審查前之預期；不得以後續實作偏移改寫本圖。

```mermaid
flowchart LR
    A[核定原始 Excel 唯讀] --> B[教15 JSON mapping]
    B --> C[共用 Python 正規化]
    C --> D[平面 Excel + 報告 + manifest]
    D --> E[CLI 教15輸入契約驗證]
    E --> F[來源列與六欄數值驗證]
    F --> G[唯一現行校參照與六筆展開]
    G --> H{target}
    H -->|json| I[逐列預覽，既存衝突未查，零寫入]
    H -->|mssql| J[隔離 SQL 交易：舊鍵衝突／既存鍵／原子新增]
    F --> K[問題 CSV，整批拒絕]
    J --> K
```

| 節點 | 輸入與保證 |
| --- | --- |
| 正規化 | `工作表1` 第 1 列表頭、第 2–148 列原件，11 欄同值、原列追溯、SHA 可核 |
| CLI boundary | 僅接收核定 mapping 的 normalized XLSX、manifest、轉換報告；錯格式或篡改拒絕 |
| 業務驗證 | 114、來源重鍵、校碼參照、六欄非負 int32；問題帶原列／校碼／欄名／原值／原因 |
| 目標模型 | 147 校×6＝882 筆，`fired`／`rehired`／`new` × `Y`／`N`，零保留，現行校鍵 |
| JSON | 不寫入；`existingConflictCheck=not_run`、`committable=false` |
| SQL | 交易中先擋同碼舊鍵，再處理同值忽略／異值拒絕／新增 N；故障回滾，可重試 |
| 驗收 | 原始 Excel 獨立 oracle→平面→CLI JSON→本機隔離 SQL 逐列逐欄對帳，正式庫 SELECT only |
