# 教7 raw 匯入 Observed Graph

狀態：**靜態程式路徑與主 agent 審查的 Expected Graph 相符**。[掃描程式](oracle/scan_observed.py)記錄註冊、七階段責任及 SQL 查重／序號／寫入／提交順序；[掃描結果](observed-graph.json)為 `MATCH`。執行效果由[隔離驗收](acceptance-record.json)證明。

```text
技專第三次 167 列 ──┐
                   ├─ 共用 Python → 各自平面 XLSX + manifest
高教第三次 145 列 ──┘
  → ReadSource：兩來源各自驗 SHA、mapping、原件與平面逐格、checksum
  → Validate：兩份九欄、列數、113 年、授權、數量與來源內碰撞
  → ApplyBusinessRules：升等方式 Trim 後代碼映射；未知非空值 Unknown
  → ShapeTarget：312 原列各 A + 三 B，含零值，共 1,248 raw 列
  → PrepareWrite：來源 master 唯一學校鍵，再按實際 UNIVERSITY_KEY 檢查批內碰撞，組 JSON 預覽
  → Commit：單一交易排他鎖查自然鍵 → 僅缺少列取 SEQ_RPT → BulkInsert → Commit
  → ProjectResult：新增、忽略、既存 COUNT 差異及兩來源合計
```

`TeacherPromotionBatchBoundary.ExpandBoth` 在呼叫寫入前合併並驗證兩來源；`TeacherPromotionContractBoundary.Expand` 同時承擔 Validate、ApplyBusinessRules 和 ShapeTarget。高教升等方式尾端空白保留於平面與 JSON 的 `OriginalPromotionType`，只在映射時 trim。`RPT_SEQ` 由資料庫 identity 配號。CLI 的 `PersistenceTargetPolicy` 在來源讀取與資料庫查詢前檢查 SQL 目標權限。

靜態掃描只定位程式責任與呼叫順序；它本身不證明執行分支或交易效果。原件獨立 oracle、預置資料部分重匯及真 SQL 故障回滾的結果另載於驗收紀錄。
