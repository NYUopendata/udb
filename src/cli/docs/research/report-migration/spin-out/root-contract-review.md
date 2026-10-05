# 研6 Contract 獨立審查

日期：2026-10-05。審查者：root；執行者：research6_migration。

審查基準：候選 1.0.0，SHA-256 `b64fd792e79224b7fe263ae648d2680881f158eabdad7474da5e13a0afdf69c4`。結論：PASS_WITH_DISCLOSED_LIMITS，可鎖版並進入骨架、有效 RED 與 Expected Graph 審查；尚未授權填充業務實作。

root 獨立核對 Legacy Form、command handler、主從 entity、repository、UniversityQueryService、UniversityInfo、Count、Currency、AcademicYear、DataSource、兩表 ERD 及 SOP 1.19/1.20 差異；另直接重讀17份原始 Excel，核對 SHA、首張 sheet、十欄及596來源列，兩金額皆整數。獨立七個數值欄合計證據位於 `/tmp/research6-root-source-audit.json`。

首輪發現已修正：從表為9欄而非10欄；header 驗證在 Validate，不能宣稱一律早於 ReadSource 的唯讀查詢。修正版採主14／從9欄，列出精確型別、長度、精度與 nullability；provenance／unsupported cell 在 query 前拒絕，header 在 Validate 拒絕，皆不得寫入。

本輪使用者授權自主收斂 Contract、隔離驗收及區分正式／模擬參照，據此接受下列限定方案：

- 保留 Legacy 全 active snapshot、FirstOrDefault、old／非 CURRENT、來源 grain、固定113補零、四明細順序與 deterministic business id；不套其他表冊查詢或 SYS_SEQ 配號。
- 以兩表 ERD 的 `trx_user` 為目標欄，值仍為 Robot。此為針對 Legacy `TRX_USER_KEY` 衝突的明示修正，不聲稱正式 DB 已核实。
- 查無學校提前整批失敗；金額不隱含捨入，超 decimal(15,2) 範圍或非零第三位小數提前拒絕。後者是明示行為限制，不能宣稱所有 Legacy 輸入等價；17份實來源不受影響。
- Count 轉換失敗保留0與負值保留，增加定位非阻斷警告；晚期失敗仍須保留已產生警告。
- 驗收使用明示 source-derived 模擬校群與缺校、old／非 CURRENT、重複 join fixture。兩表不同 identity 起點／增量及 CP950 為離線假設，正式 schema／reference 仍為 NOT_VERIFIED／NOT_RUN。

後續必要證據：Expected 於填充前鎖定；Observed fresh semantic scan；全17來源兩輪不重設、source／zero-fill分開及全欄／筆數／數值合計；第二表真失敗使兩表回滾及 retry；既有列及 reference／SYS_SEQ保持；原 Excel 不變。
