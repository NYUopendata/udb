# 教8 raw 匯入 Observed Graph

靜態[掃描結果](observed-graph.json)對[已鎖 Expected Graph](expected-graph.md)為 `MATCH`。掃描定位 CLI 註冊、兩來源讀取與 manifest／原件字面核對、逐列拒絕結果保留、來源 master 解析後碰撞檢查、JSON 預覽、單次交易 callback，以及 SQL 查重→配號→BulkInsert→Commit 順序。

```text
第三次技專 584 原列 ──┐
                     ├─ 共用 Python → 平面 XLSX／manifest → ReadSource 雙份驗證
第三次高教 450 原列 ──┘                                 ↓
       ProcessRows：分類／人數逐列 ready 或 rejected，保留原格字面
       Prepare：只有 ready 列查 113 學期與來源學校 master 唯一鍵
       Batch：解析後自然鍵碰撞拒絕；rejected 列留待結果合併
       JSON preview：全原列 ready／rejected，無資料庫寫入
       SQL：單一交易查既存鍵 → 同鍵 ignored → 缺列 SEQ_RPT → BulkInsert → Commit
       ProjectResult：每原列狀態、原值、原列號、錯誤原因；故障僅待新增列 rolled_back
                               ↓
                    dbo.SIRD_EMPLOYMENT_COUNSELOR
```

`RPT_SEQ` 由資料庫 identity 配號；兩人數從字面精確轉 `int`。靜態掃描僅證明程式中的責任與路徑，執行效果須另以原件 oracle、JSON 與隔離 SQL 對帳、重匯及真故障 rollback 驗收。
