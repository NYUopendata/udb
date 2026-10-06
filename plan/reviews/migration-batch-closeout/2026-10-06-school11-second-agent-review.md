# 校11獨立審查結果

PASS。school_normalization實作、root獨立覆核。

- 29source snapshots/evidence SHA核實；28 C# assertion RED＋2既有guard controls PASS，Python13既有controls PASS，fill後全部GREEN。四profile reader不再有v2或generic raw呼叫。
- 原件同名不同sheet造成初次混profile exit3，保留原失敗，改明示獨立non-A JSON config；共用Python無runtime擴充，主config還原。固定14欄包含來源追溯，系所/學制/總和完整原格保存，filter/group/措施alias留CLI。
- Root直接openpyxl重讀原件與預讀相同，另XML核全部header/data raw/type。逐7703原列驗source-reconciliation原值/排除理由/group/男女targetOrdinal，包含系所尾端空白完整保留。Root初次對照誤用trim造成技專1599列差異，改為原值精確比較後通過，未改來源或實作輸出。
- 高教374→374組→748，人數266736/MOE813217123/自籌3407452065；技專7329扣A1876，5453細節→336組→672，人數64316/MOE289970349/自籌980185240。13business欄及順序對JSON/SQL相符。
- 两JSON fullstate不變；CHECK故障/duplicate拒絕/新舊mixed的rows/SEQ全回滾；全A no-op完整state不變。281→1701/SEQ1701，校10既有資料保留，identity4263含失敗gap。
- Root核seed僅原件缺6校、SQL補齊NOT NULL欄；原未核初稿未執行。apply前後target/SEQ/identity全同、refs只新增6且舊refs不變。屬synthetic type/kind，不宣稱正式属性。
- TRX3261 passed＋1既有未執行，Python680 testcase（652＋28subtests）全PASS，含原件loss controls；freshgraph33types/7bindings/763calls/errors0。Root另重跑verify-only確認runtime/assembly不變。

以既有正式schema快照的隔離庫驗收，正式DB未連線、reference為synthetic。校3正式Issue327仍pending。下一張校12。
