# 教5 raw 匯入 Expected Graph

狀態：**契約設計預期；Behavior RED 已經主 agent 審查**。來源、數值與重匯政策依 [契約](contract-candidate.md)。正式表的 identity 與 unique 已唯讀查證；此圖定程式邊界，隔離 SQL 驗收另記。

```text
114 統計處單表摘要原件（唯讀）
  -> normalization.json -> 共用 Python
  -> 平面 XLSX + manifest + 轉換報告
  -> ReadSource: 核對來源／mapping／產物雜湊及原列追溯
  -> Validate: 精確八欄、完整列、114 年及同檔校碼唯一
  -> ApplyBusinessRules: 來源數值、AwayFromZero 比值 2 位
  -> ShapeTarget: STAT_UNIVERSITY_TEACHER_STUDENT_RATIO raw 投影
  -> PrepareWrite: 唯一學校鍵、預覽寫入計畫
  -> Commit: 單一交易檢查同年度／校／STAT 既存、SEQ_RPT、全批寫入；RPT_SEQ 由 DB IDENTITY 配號
  -> ProjectResult: 提交筆數與來源追溯
```

Python 僅處理來源格式，CLI 僅讀平面 XLSX／manifest。預覽不寫庫；拒絕與異常均不得留下部分資料。彙編教5僅作獨立對帳；報表 view 與 112／113 年不在本次圖內。
