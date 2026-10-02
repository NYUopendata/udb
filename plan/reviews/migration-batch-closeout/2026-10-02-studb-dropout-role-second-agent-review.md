# STUDB 退學角色批次 final review

Verdict：**PASS；0 findings**。獨立只讀 review，未修改 runtime、未匯入或變更資料庫。本結論限本批，不代表全學生或正式 reference 驗收完成。

- 核對 staged 25 檔與 prompt 清單、index／工作檔 bytes、cached whitespace、SQL／secret safehook，以及 validation-facts 所列 log SHA，均一致。Runtime 僅兩檔最小修正；七階段由既有 Seed 編排，Year 規則先於 lookup、Shape 真正 flatten 八 counts 並檢查三個 target 容量、Prepare 技術投影、Commit 完整 DataTable 先於 Bulk。共用唯讀 HEIP query、CLI 已批准 positive-year input 契約及原 signed numeric 政策保持。
- 獨立重跑 canonical `verify-acceptance.py --phase both` 與四個 Python adversarial cases：PASS。真實 633×13 lexical／來源與使用者裁定 pins、before／after 全 JSON、兩輪 1266 筆全部 17 欄、DDL／model／DataTable／probe、八 numeric buckets、1899 subtotal 驗證及序號皆通過。
- 以 canonical capture 工具另取唯讀 live snapshot，target／schema／完整 SYS_SEQ 三 hash 與 after exact；149 校與八 HEIP 完整資料 exact。HEIP ID 長度恢復為 nvarchar(12)，target CHECK 為 0；SEQ_RPT NOW_VALUE=1266 > MAX(RPT_SEQ)=1265。獨立快照保留於 `/tmp/studb-dropout-independent-final-live`。
- 核對七個實際負向 outcomes／stage prefixes 與 rollback 證據；晚列 allocator overflow 的臨時 baseline／current 三快照 exact，finally restored 三快照與正常 after exact。lateInvalidInteger 使用兩列 fixture，其餘來源數以實際 outcome 為準。Missing degree 的 633 筆 JSON 全保留空 ID、成功且零 DB effects；未新增拒絕政策。
- 全套 CLI 1473／Python 166／full build 0 warnings、0 errors 的既有證據與 hash 已核；未重跑整套 .NET。沿用獨立 design／architecture gate、22 compiled red（11 assertion failures／11 controls）的紀錄。

限制：149 校為 source-derived、八 HEIP 為使用者授權 simulation；正式 reference 驗收 **NOT_RUN**。Linux legacy 全方案執行限制維持；本批保留 YEAR113、原 literal 表頭誤植採退學與 broken alternate 被 canonical 承接之使用者裁定，不宣稱 alternate 等價。正式建置 SQL／reference 到位後，須於新隔離庫以相同來源重播。

Canonical 證據：`src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/studb-dropout/` 的 acceptance／schema／validation facts、source-manifest、review-process；工作證據 `/tmp/student-studb-dropout-role-20261002`。
