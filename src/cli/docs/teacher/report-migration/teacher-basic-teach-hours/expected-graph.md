# 教19 Expected Graph

狀態：依[鎖定契約](contract-candidate.md)建立，供 Gate 2 RED 與後續 Observed Graph 對照；主 agent 審查後鎖定。此圖是預期邊界，不是已實作聲明。

```text
技職司原始教19／教育部第二次工作表2（唯讀）
  → 各自 JSON mapping
  → 共用 Python 正規化
  → 各來源平面 Excel + 轉換報告 + manifest
  → 公開 CLI teacher-basic-teach-hours import
  → 來源 SHA／mapping／產物／原列追溯與約定格式驗證
  → 113/2、114/1、四時數／精度／來源重鍵驗證
  → 唯一期間與唯一現行學校參照
  → 一原列展四職級 raw 模型（講師 Lecturer）
  ├→ JSON 預覽：既存衝突未查，不可提交，零寫入
  └→ 隔離 SQL 單交易
       → 現行／舊鍵及既存完整四職級比對
       → 同值忽略並保留舊值，缺列新增 ACTIVE=N
       → 異值、缺筆、雙鍵或故障整批回滾
所有拒絕 → 附來源原列與原因的問題清單
```

七階段職責與欄位、來源、數值規則均以[契約](contract-candidate.md)為準。技職 147 原列→588 raw 列，教育部 149 原列→596 raw 列；正式庫 SELECT only，正式匯入與 view 驗收不在本輪。
