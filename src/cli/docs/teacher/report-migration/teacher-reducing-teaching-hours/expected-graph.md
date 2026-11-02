# 教21-1 Expected Graph（Gate 2 待主 agent 鎖定）

依[Gate 1 契約](contract-candidate.md)建立的預期邊界；此圖不是已實作聲明。

```text
TVEDB 原始教21-1／MOE 第二次 2.xlsx（唯讀）
  → 各自 JSON mapping
  → 共用 Python 正規化
  → 15 欄平面 Excel、完整原列轉換報告、manifest
  → public CLI teacher-reducing-teaching-hours import
  → 核定來源 SHA／mapping／產物／原列追溯／標準表頭驗證
  → 113/2、114/1、校碼、系所、職級、八原因及 decimal(10,2) 驗證
  → SYS_RPT_MST 唯一有效期間、SYS_B_UNIVERSITY 唯一現行學校鍵
  → 一原列展八個 reasons raw（講師 lecturer，0 仍寫）
  ├→ JSON 預覽：不開寫入交易，零 SQL 寫入
  └→ 隔離 SQL 單交易
       → 依正式唯一鍵及學校碼檢查現行／舊鍵八原因組
       → 完整同值忽略保留既存；缺組新增 ACTIVE=N
       → 異值、缺原因、雙鍵、歧義或 SQL 故障整批 rollback
所有來源拒絕 → 完整原列、欄位、原因、衝突鍵的問題清單
```

技職 4,208 原列展 33,664 raw 候選列；MOE 7,404 原列展 59,232 raw 候選列。教21-2 是同源校級 view，不另匯；正式庫僅 SELECT，view 輸出未驗收。七階段職責及具體重匯政策以契約為準。
