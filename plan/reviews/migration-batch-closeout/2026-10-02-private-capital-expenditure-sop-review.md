# SH01 PrivateCapitalExpenditure／財2-8 修訂草案

狀態：VERIFIED；使用者明示「開始」核准本張全範圍，契約／QA、架構、完整green、來源驗收與獨立closeout review均PASS。以下保留各階段審查紀錄。基線 revision `bd19bf1312495aae3655747703a0172728c7e585`，分支 `refactor/accounting`。僅新 .NET accounting，正式資料庫零寫入、不 push。程式與驗收提交參照見同目錄本批 second-agent-review 與本張 handoff。

## 現況與修改前基線

- PipelineStages：Rules 直接展開七類 target records，Shape 僅包裝；business result 與 target 共用 row 型別。
- SQL persistence：RPT_SEQ 使用每批從零開始的 write-plan index；已配置的 SEQ_RPT key 尚未用於 RPT_SEQ。
- DataTable：十四欄未指定 NOT NULL，字串欄未指定長度。
- `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE.md`：RPT_SEQ 為非 identity PK，十四欄 NOT NULL，NT decimal(15,5)。來源為既有文件化 schema，非本次 live capture。
- Legacy `FrmAccountingPrivateCapitalExpenditure.cs`：七類含 TOTAL 原值；RPT_SEQ 為每批 DataTable AutoIncrement。無百分比或 ToEven 決策。
- 現有 import contract 寫 scale 4，但 parser 實際不捨入；oracle SQL 把 NT 投影成 decimal(38,4)，且 RPT_SEQ 未納入 expected_start。
- test skill 基線：UnitTests 1289 passed、FunctionalTests 211 passed，皆 0 failed／0 skipped。存在既有 compiler／analyzer warnings；不代表完整 solution 或 SQL acceptance 已通過。
- 基線事件與 runner 輸出：`/tmp/udb-capital-expenditure-baseline-unit`、`/tmp/udb-capital-expenditure-baseline-functional` 及同名 `.log`。
- 原始 workbook SHA-256：`4afde92c00242274c0fecb009f433f42ee45aed645855a77e5fa0bc14d831e63`。Before DLL 與本張 normalization 產物保留 `src/cli/.local/accounting-sh01-private-capital-expenditure/`，不得提交。
- 本張重新 normalization 成功：102 來源列，data checksum `5d28e9ffb9d25e7d199f0c18a6a19b717979794fda33ad736a9dd4cff335b4a1`；尚未進行本張 source-to-DB 驗收。

## 根因、契約修訂與測試對應

- 階段職責：Rules 保持 N 筆 readonly 來源 business records，含七個具名 decimal；Pure Shape 依 EQUIPMENT、LIBEARY、INTANGIBLE、LAND、BUILDING、OTHER、TOTAL 展開 7N 筆，立即 materialize。兩校不同數值逐欄核對，trace Rules N→N／Shape N→7N。
- 錯誤順序：保留整列 required（Year、UniversityId、七金額）→ university normalize/lookup → year → 七金額 parse。驗證後欄空白優先於前欄非法金額、lookup 優先於 year、多列 issues 按來源順序、失敗時 persistence 零次。
- TOTAL 與數值：TOTAL 保留來源原值，LIBEARY 保留既有 token；使用 TOTAL 不等於前六類總和及正負第五位金額的案例，不新增 rounding。
- 配號：SQL adapter 同交易內依已配置 hex key 減一，檢查非負與 checked Int32；JSON／write plan 保留每批 index。這是修正重複匯入 PK 的刻意行為變更，不能稱完全 legacy 等價。驗證非零起點、zero／非法 key、Int32 邊界、第二列失敗時 bulk／commit 零次。不變更 shared allocator，該服務容量另批追蹤。
- Schema：十四欄順序、CLR type、NOT NULL、九個字串長度須符合 documented DDL；驗證空表 schema、合法邊界、第二列超長或 null 在 bulk 前失敗。NT SQL precision/scale 另以實際 DB schema 核對。
- Oracle：RPT_SEQ 加 expected_start，NT 查詢保留第五位。用實際 XLSX fixture、非零起點及第五位相等／一末位不同的可觀察案例驗證，不只检查 SQL 字串。
- Acceptance：本張獨立容器／DB；同來源兩輪不 reset，第二輪核累積全表、十三欄值、兩個 numeric sums、keys／SEQ、JSON、TRX_DATE 與完整 schema。真實 SQL late materialization／late bulk failure 比較前後完整 rows 與 SEQ，證明共同 rollback。

## 高風險守則

- Materialized header matrix：apply；來源兩列 header 經共用 normalization 成十二欄，核 source hash、matrix 與 data checksum。
- Verification-only totals：skip；legacy 與 target 明確持久化 TOTAL，保留原值。
- Companion summary：skip；本張單一 target，無另建 summary 的依據。
- Identifier parity：apply；沿用 UniversityCode 與既有 QueryService predicate，验收前逐碼核 reference coverage。
- Run-dir/config precedence：apply；明示 local override、固定 loopback target 並核 DB_NAME。不得重用或 reset 前張資料庫。

## 獨立設計審查

第二 agent 只讀審查認為方向可行，要求明示配號為刻意偏差、保留全列 required 優先序、LIBEARY／TOTAL 語意、NT 第五位及非零 offset 反例；上述草案已納入。此結論不是使用者核准、contract gate、QA gate 或完成驗收。

## 接續步驟

本張設計範圍已核准，先完成本張 dependency inventory、修改前真實來源重播與根因證據，再修訂 import／persistence YAML、narratives、changelog，完成 contract 與 QA review；其後依序 compiled red、填充、fresh Roslyn 架構審查、完整 green、schema／真實來源兩輪／rollback 驗收、第二 agent closeout review、scoped commit、更新 worklog／handoff。不得借用前張 PASS，也不開始 FinancialSituation。

## Contract／QA packet（使用者核准後）

Import／persistence 2.0 proposed amendment 已先於 red 與 runtime 修改。GWT：兩校合法來源保留七類原值；任何來源失敗不提交；重複匯入各有獨立 SQL keys，後列失敗整筆交易回復。

- C01 technical：Rules 兩個 business records，七個具名 decimal 與來源識別逐值核對。
- C02 business：Shape 十四個完整 records、七類順序與刻意不等 detail sum 的 TOTAL；包含正負第五位及零。
- C03 observable：public trace Rules 2→2、Shape 2→14。
- C04 error：後欄 required 空值優先於前欄非法金額及年度，lookup 零次。
- C05 error：lookup 多 issues 全保留並優先於 year；year 優先於 amount；前金額優先於後金額。
- C06 error：多列 issues 依來源順序，後合法列仍查詢；前合法後非法 persistence 零次。
- C07 sequence：非零 allocated key 減一、同 context、無第二次配號；JSON batch index 不變。
- C08 boundary：key 000080000000→Int32.MaxValue，下一值／zero／非法 hex 失敗；第二列失敗 bulk／commit 零次。
- C09 schema：空表十四欄 name/order/CLR/NOT NULL 與九字串長度，對應 nonnullable DataModel；合法字串上界通過。
- C10 materialization：第二列 university key 超長或 null，零 bulk／commit、context dispose。
- C11 oracle：真 XLSX fixture／非零起點／第五位相等與末位不同，另保留 SQL projection technical guard。
- C12 acceptance：102 來源列兩輪不 reset，第二輪累積全表十三欄、兩 sums、SEQ、JSON、TRX_DATE、schema、非 identity PK；來源每碼核 reference coverage。
- C13 rollback：真實 SQL late materialization 及 late PK collision，完整 ordered rows 與 SEQ 前後一致。

既有 header／command guard 測試重用，不新增同義案例。預期架構為 Importer→既有 Seed 七 bindings→Effect Rules 來源粒度→Pure Shape 七類展開且立即 materialize→Prepare technical plan→Commit port→SQL 配號／完整 constrained DataTable→bulk→commit。不得新增替代 executor 或共用 helper。架構審查通過後才進完整 green。

## 修改前真實來源重播

固定本張隔離 DB 已由共用 operation bootstrap 成功；JSON 不寫庫。102 列→714 列首輪十三欄／兩 sums parity PASS，第二輪失敗，rows／SEQ 維持714。Before DLL／JSON 已凍結，raw hash 未變。Fresh Roslyn baseline semantic diagnostics 為零。此結果重現重複匯入問題，不是修正後驗收。

## Contract／QA gate

獨立 capital_review：PASS，可進 compiled red。已修正 seventh_target_row 與文件狀態；此 gate 不代表 runtime 或驗收通過。

## Compiled red 與填充

.NET本張 unit 10 failed／12 passed、functional 1 failed／4 passed；Python本張2 failed／2 passed。均為可編譯且因缺少本張功能失敗；先前缺 pytest 的環境錯誤不計 red。其後填充來源 business record、Rules／Shape、SQL key projection、DataTable 與 oracle；未修改 parser 或 lookup。Before DLL 保留原樣。接續 fresh Roslyn 與獨立架構 gate，尚未進完整 green。

## 架構 gate

獨立 capital_review PASS：Rules 來源粒度／原錯誤序、Shape 七類立即 materialize、同交易 SQL 配號與 DataTable 先完整列舉均符合2.0設計；七 bindings／executor Definition 不變，無新增替代入口。Fresh Roslyn 零 errors；可進完整 green 與來源驗收，尚未closeout。

## 完整 green 與來源驗收

Full solution1705 passed／0failed／1skip（既有CurrentUniversityLookupSqlTests未設連線），Python242passed。本張兩個真實SQL rollback均Passed，最終兩輪1428列後另行重驗兩項PASS。Before102→714、第二輪失敗；After102→714→1428／SEQ1428，十三欄／兩sums／JSON／schema／日期／主鍵全符。

新增reference coverage把current key非空誤當reference存在，已由獨立review確認更正：102碼皆有reference；三碼缺CURRENT因此依既有resolver回空key。逐碼原因、每輪七列／累積十四列均有證據，不更動runtime／query／seed。重新兩輪PASS。此為验收器判準修正，不是放寬來源完整性。

SOP五項守則重新審視，七面向effectiveness及source reference／predicate／key分層注意事項已保留本張文件；無新增全域guardrail。無持續未解CI／驗收異常。接續獨立closeout review及scoped commit，不開始下一張。

## 提交 gate

獨立 closeout reviewer PASS、無阻擋finding，已核 native TRX、兩輪replay／facts、normalized hash、schema與rollback。30檔僅本張runtime／tests／契約／驗收／review／交接；既有dirty不stage，無原始資料、local config或credential。diffcheck PASS；core.hooksPath未設定且預設pre-commit不存在。coding session validate／worklog receipt／handoff lineage成功；以coding正式commit鏈提交，之後更新真hash。

程式與驗收已提交 `95e692ac7b70fa6014f28844f98c5a50176d07f6`；postcommit重新收集git facts，以同一validated bundle／receipt刷新worklog與handoff。既有dirty維持原狀，未push。
