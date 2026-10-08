# 教6 raw 匯入 Expected Graph

狀態：**Gate 2 已經主 agent 審查鎖定**。業務行為依 [Gate 1 契約](contract-candidate.md)；實際程式邊界與驗收另見 [Observed Graph](observed-graph.md)及[驗收紀錄](acceptance-record.json)。

```text
114 統計處教6單表工作表2（唯讀）
  -> normalization.json -> 共用 Python
  -> 同欄序平面 XLSX + manifest + 轉換報告
  -> ReadSource: 核對核定原件、mapping、產物雜湊與原列號
  -> Validate: 精確 12 欄、147 筆、114 年、完整值、同檔校碼唯一
  -> ApplyBusinessRules: 四年人數與三個原件百分比數值；1R10 四格 0
  -> ShapeTarget: STAT_REGULAR_TEACHER_GROWTH_RATE raw 投影與固定欄位
  -> PrepareWrite: 來源 master 唯一校鍵、預覽寫入計畫
  -> Commit: 單一交易檢查 (YEAR, DATA_SOURCE, UNIVERSITY_KEY, REGULAR)
             既存鍵、SEQ_RPT 配號、全批寫入；RPT_SEQ 由 DB IDENTITY 配號
  -> ProjectResult: 提交筆數與來源列追溯
```

Python 只處理來源格式，CLI 只接收平面 XLSX／manifest。比率不依人數重算；原件 OOXML 的少數數值文字含浮點表示尾數，平面產物逐格保留，寫入 `decimal(10,4)` 後與核定單表兩位百分比一致。JSON 預覽不寫庫；拒絕及異常不得留下部分資料。整包 `教6` 僅對照；衍生 view、112／113 年及正式發布不在此圖範圍。
