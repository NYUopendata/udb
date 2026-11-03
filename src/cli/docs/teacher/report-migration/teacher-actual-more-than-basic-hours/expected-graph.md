# 教20-1 Expected Graph

狀態：依[鎖定契約](contract-candidate.md)建立，供 Gate 2 RED 與後續 Observed Graph 對照；主 agent 審查後鎖定。此圖是預期邊界，不是已實作聲明。

```text
11410 技職司原始教20-1（第 8–5463 列）／教育部第二次工作表3（第 2–20498 列）
  → 各來源 JSON mapping
  → 共用 Python 正規化，保留原值與原列號
  → 各來源平面 Excel + validation report + manifest
  → 公開 CLI teacher-actual-more-than-basic-hours import
  → 來源 SHA／mapping／產物 SHA／原列追溯與表頭、列界驗證
  → 113/2、114/1；四原因非負整數或「是」／空白驗證
  → 技職預聚合群不可重複；MOE 個別列同七欄鍵聚合
  → 排除助教；只 trim 系名邊界；講師 Lecturer；保留 1195 與來源字形
  → 唯一期間與唯一現行學校參照（含 1148、1195）
  → 每有效群展四個原因 1–4 的 raw 模型，count int
  ├→ JSON 預覽：摘要及問題清單，零寫入
  └→ 隔離 SQL 單交易
       → 現行／舊鍵及完整四原因既存群比對
       → 完整同值保留既存 ACTIVE／identity；完整缺群才新增 ACTIVE=N
       → 異值、部分缺原因、雙鍵或 SQL 故障整批回滾
所有拒絕 → 原列號、來源、欄位、原儲存格及原因的問題清單
```

七階段職責、來源與值規則以[契約](contract-candidate.md)為準。技職 5,456 原列與 MOE 20,497 原列先形成 14,201 有效群、56,804 個原因列；來源至平面逐格比對見[Gate 2 機器證據](evidence/gate2-original-flat-parity.json)。正式庫只讀，正式匯入及 view 發布不屬於本輪驗收。
