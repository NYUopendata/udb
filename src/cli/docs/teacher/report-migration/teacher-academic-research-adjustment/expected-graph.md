# 教17 Expected Graph

狀態：2026-10-12 依[已核定業務契約](contract-candidate.md)建立，供 Gate 2 RED 與 Gate 3 Observed Graph 比對；主 agent 審查後鎖定，不以實作結果改寫。

```text
核定原始 Excel（唯讀）
  → 教17 JSON mapping
  → 共用 Python 正規化
  → 平面 Excel + 轉換報告 + manifest
  → CLI 教17輸入契約驗證
  → 兩期／枚舉／來源重鍵／現行參照驗證
  → 一原列對一 raw 模型
  ├→ JSON 預覽（既存衝突未查，零寫入）
  └→ 隔離 SQL 單一交易
       → 舊校鍵／既存業務鍵與三欄同值比較
       → 忽略或新增 ACTIVE=N；失敗完整回滾
所有拒絕 → 固定欄位問題 CSV + 整批零寫入
```

| 節點 | 輸入與保證 |
| --- | --- |
| 正規化 | `工作表1` 第 1 列九欄表頭、第 2–201 列原件；200 筆同值、原列追溯與 SHA 可核 |
| CLI boundary | 只接收核定 mapping 的 normalized XLSX、manifest、轉換報告；錯版本、雜湊或來源列拒絕 |
| 業務驗證 | 113/下與 114/上；三欄 enum 與一致性；來源重鍵；期間與現行校參照 |
| 目標模型 | 200 原列→200 raw 列；`是/否→Y/N`、`調高/調低/-→h/l/-`、`全部完成/部分完成/-→finished/partially_finished/-` |
| JSON | 不寫入；`existingConflictCheck=not_run`、`committable=false`、`written=0` |
| SQL | 交易中先查舊鍵與既存業務鍵，再同值忽略、異值拒絕、缺列新增 `N`；故障回滾可重試 |
| 拒絕 | CSV 包含原列、欄名、原值、原因、衝突鍵、既存值；清單不可寫亦拒絕 |
| 驗收 | 原始 Excel 獨立 oracle→平面→CLI JSON→本機隔離 SQL 逐列逐欄對帳；正式庫 SELECT only |
