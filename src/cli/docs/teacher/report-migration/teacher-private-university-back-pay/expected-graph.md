# 教18 Expected Graph

狀態：依[Gate 1 契約](contract-candidate.md)預先建立；Gate 2 RED 與 Gate 3 Observed Graph 的比較基準，主 agent 審核後鎖定。

```text
核定原始 Excel（唯讀）
  → 教18 JSON mapping
  → 共用 Python 正規化
  → 平面 Excel + 轉換報告 + manifest
  → CLI 教18來源／雜湊／原列契約驗證
  → 114 年／旗標／欄長／來源重鍵／唯一現行學校參照驗證
  → 一原列對一 raw 模型
  ├→ JSON 預覽（既存衝突未查，零寫入）
  └→ 隔離 SQL 單一交易
       → 同校舊鍵／既存業務鍵與五欄同值比較
       → 同值忽略或缺列新增 ACTIVE=N；故障完整回滾
所有拒絕 → 每問題附完整原始十欄的 XLSX 問題資料列 + 整批零寫入
```

| 節點 | 輸入與保證 |
| --- | --- |
| 正規化 | `工作表1` 第 1 列十欄表頭、第 2–101 列原件；100 筆同值、原列追溯與 SHA 可核 |
| CLI boundary | 只接收核定 mapping 的 normalized XLSX、manifest、報告；錯版本、雜湊或來源列拒絕 |
| 業務驗證 | 114 年、`是/否→Y/N`、四個 `-` 原值、空白／非法／過長拒絕、來源重鍵、唯一現行校參照 |
| 目標模型 | 100 原列→100 raw 列；`MOE`、`serial_number=1`、新列 `ACTIVE=N` |
| JSON | 不寫入；既存衝突若未查須標不能提交、寫入零筆 |
| SQL | 交易中先查同校舊鍵與既存業務鍵，再同值忽略、異值拒絕、缺列新增；故障回滾可重試 |
| 拒絕 | XLSX 一問題一列，完整原始十欄、原列號、問題欄／原因／衝突鍵／既存值；無原列問題的原始欄留空 |
| 驗收 | 原始 Excel 獨立 oracle→平面→CLI JSON→本機隔離 SQL 逐列逐欄對帳；正式庫 SELECT only |
