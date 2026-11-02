# 財2-8 提交前獨立審查

結論：PASS；未發現阻擋本張 scoped commit 的缺陷。此結論適用於本次審查的 28 個 staged 檔案及其驗收證據，不代表整體 Accounting 已完成，也不代表已建立 commit。

## Findings

無阻擋 finding。Rules 的全列 required、university normalize／lookup、year、七金額解析順序未變；每列第一個 AccountingImportException 的全部 issues 依來源順序累積。Shape 僅將來源 business record 展開七筆 target records 並立即 materialize；TOTAL 原值及 LIBEARY token 保留。

SQL adapter 使用同一 context 的既有配號結果，將 hex key 減一後檢查非負 Int32；完整 constrained DataTable 建立後才 bulk／commit。十四欄 NOT NULL 與九個字串長度符合 documented DDL。沒有新增替代 executor 或 shared helper。中間 trace 與 SQL RPT_SEQ 為已核准的刻意差異，JSON 仍保留 batch index。

## 審查證據

- 已讀本張 staged runtime、contract、測試、oracle、bootstrap／replay、schema／acceptance facts 與交接文件；`git diff --cached --check` 通過。
- 已核對 `.local` native TRX：五份 solution 結果合計 1705 passed、0 failed；唯一 NotExecuted 為既有 `CurrentUniversityLookupSqlTests.Formal_key_and_current_school_boundaries_hold_in_a_rolled_back_transaction`。另外最後一份 rollback TRX 為本張兩項測試全部 passed。
- before／after 本地 replay JSON 與正式 acceptance-facts 對應內容完全一致；normalized workbook 實際 SHA-256 與 facts 一致。
- Before 第二輪失敗時 rows／SEQ 仍為 714；After 兩輪無 reset，1428 列／SEQ 1428、十三欄逐值與兩 sums 均通過；JSON 僅排除 artifactPath 後相同。
- SQL schema facts 明示十四欄順序／型別／容量／NOT NULL、NT decimal(15,5)、RPT_SEQ 非 identity 主鍵；TRX_DATE 每列皆合法。
- 102 個 source codes 均存在 reference；1148、1195、1R04 的 ACTIVE=Y、IS_OLD=N、無 CURRENT，既有 lookup 應回空 key。三碼首輪各七筆、累積各十四筆符合既有行為；未補 seed 或放寬 predicate。
- 邊界測試涵蓋七金額與非加總 TOTAL、正負第五位、錯誤優先序、多列失敗不 persistence、Int32 最大／超界／zero／非法 hex、後列 materialization 失敗、完整空表 schema 與長度上界。Python oracle fixture 可觀察非零 offset 及第五位末位差異。
- 真 SQL rollback 測試使用固定 loopback／專用 DB，late materialization 與第二列 PK collision 均比較完整 ordered rows 及 SEQ 的前後相等；碰撞替身仍先執行真實 allocator。
- staged 清單未含 `.local`、workbook、reference payload、SQL、credential、DLL 或其他既有 dirty；後續只應納入本張 review 文件與必要狀態更新。

## 剩餘限制

- Shared allocator 的既有 Int32 容量仍屬後續工作；fake key 上界測試僅證明 adapter 投影。
- Reference 使用既有 formal snapshot，target schema 使用 documented ERD；本輪沒有重新擷取正式 schema／資料。PASS 不擴張為正式庫當前 schema 證明。
- Fresh Roslyn facts 支持七 bindings 與角色邊界，不能替代執行次數或交易證據；本張另有測試與 replay 補證。
- Python 242 passed 與 CLI build PASS 採本張執行紀錄；本 reviewer 未重跑整套 build／測試，也未另行連線或重播資料庫。
- 此時 worklog／handoff 為提交前 pending；主 agent 應於 scoped commit 後以真實 hash／status 更新，不可用本 review PASS 代替提交成功證據。FinancialSituation 與其他 audit-board 後續項目不在本張完成範圍。
