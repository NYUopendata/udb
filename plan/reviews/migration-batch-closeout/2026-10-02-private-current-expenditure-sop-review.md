# SH01 PrivateCurrentExpenditure／財2-7 修正草案

狀態：VERIFIED；使用者已核准本張 ToEven，contract2.0、compiled red、架構、完整green、真實來源驗收與三輪QA已完成，程式與驗收commit `ad5b7a065486ab6ce074811b611bb0f31f16116b`。以下草案／proposed文字為歷史審查過程。基線為 `48ff43153`，前張程式 commit 為 `7bab1d788`。範圍限新 .NET accounting；正式資料庫零寫入、不 push，保留既有無關 dirty。

## 現況證據

- `PrivateCurrentExpenditurePipelineStages.cs`：Rules 直接建立十筆 target row，Shape 僅包裝；business result 與 target 共用 row 型別。
- `SqlPrivateCurrentExpenditurePersistence.cs`：雖配置 SEQ_RPT key，RPT_SEQ 仍使用每批從零開始的 write-plan index。
- `PrivateCurrentExpenditureDataTable.cs`：十五欄未指定 NOT NULL，九個字串欄未指定長度。
- `Docs/ERD/HEIP_114_PRODUCTION/tables/ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE.md`：RPT_SEQ 為非 identity PK；十五欄均 NOT NULL；NT 為 decimal(15,5)。此為既有文件化 schema，不是本次 live capture。
- `FrmAccountingPrivateCurrentExpenditure.cs` 第150至305行：十類百分比均使用兩參數 Math.Round，即 ToEven。CLI `PrivateCurrentExpenditureValueParser.ParsePercent` 明示 AwayFromZero。
- `verify_private_current_expenditure_mssql_acceptance.py`：既有 oracle 使用 ROUND_HALF_EVEN，但 RPT_SEQ 未加 expected_start，NT 查詢投影僅四位。

## Failure baseline

以 test skill 對目前工作樹執行，未修改程式：

- UnitTests：1268 passed、0 failed、0 skipped。
- FunctionalTests：209 passed、0 failed、0 skipped。
- 事件根目錄：`/tmp/udb-current-expenditure-baseline-unit`、`/tmp/udb-current-expenditure-baseline-functional`。
- 存在既有 compiler／analyzer warnings；上述結果不代表完整 solution、架構或真實 SQL 驗收通過。
- 重複匯入 PK 碰撞目前只有靜態根因證據，尚未以本張真實來源重現。

## 根因、契約與測試對應草案

- 階段職責：Rules 保留 N 筆來源粒度 readonly business record，含十組具名金額／百分比；Shape 純轉換為 10N 筆，立即 materialize。以兩校不同數值、完整十類與 Rules N→N／Shape N→10N trace 驗證。
- 配號：SQL adapter 在同一交易使用已配置 key 推導 checked Int32 的 RPT_SEQ；JSON 保留 batch-local index。以非零起點、邊界、兩輪不 reset 的真實 SQL 驗收，以及完整 rows／SEQ rollback 驗證；不修改 shared allocator。
- Schema：十五欄順序、CLR type、NOT NULL 與九字串長度符合 documented DDL。以 schema metadata、第二列長度超界先於 bulk，以及真實交易 rollback 驗證。
- Oracle：RPT_SEQ 納入非零 offset，NT 投影保留五位。以真實 XLSX fixture 的非零起點及第五位小數 red 驗證；保留獨立 ToEven oracle。
- 捨入：建議本張百分比恢復 legacy ToEven。正負 1.225 應為正負 1.22，正負 1.235 應為正負 1.24；金額不在 parser 四捨五入。使用者已於本回合回答「是」核准本張修正；不延伸財2-8。

TOTAL 保留來源第十組原值，不重算 detail sum。保留 required-cell、學校 lookup、year、每組 amount→percent 的錯誤優先序與來源列 issues 順序；任一來源列失敗不得部分提交。既有 header／command guard 測試重用，不建立重複案例。

## 高風險守則與驗收準備

- Header matrix：apply；W3 財2-7 使用共用 normalization mapping，須以實際 workbook 驗證 materialized 25 欄及來源 hash。尚未執行本次 normalization。
- Verification-only totals：skip；legacy 明確建立 TOTAL，故保留原值持久化。
- Companion summary：skip；本張既有契約只有單一 target，不新增 summary importer。
- Identifier parity：apply；沿用 UniversityCode 與 readonly QueryService predicate，真實驗收前逐碼核 reference coverage。
- Run-dir/config precedence：apply；後續建立本張專用 isolated DB、顯式 local override 與雙重 target guard，不 reset 財2-6 的容器或資料庫。
- Dependency inventory 尚待落實：SYS_B_UNIVERSITY／OPENDATA_B_SBRD_UNIVERSITY_MTL 為 lookup、SYS_SEQ 為 allocator、ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE 為 target；其餘 baseline table 須分別標為 readiness。DDL／seed provenance、reset policy 與 smoke query 均須在 bootstrap 前完成。
- Before DLL／JSON 必須於 runtime 修改前保存；兩輪 replay 中間不得 reset。完整逐欄、numeric sums、TRX_DATE、schema、rows／SEQ rollback 通過後才可驗收。

## 接續順序

已確認本張捨入決策，接續完成 contract／narrative／changelog 版本修訂與 contract／QA review；接續 compiled red、實作、fresh Roslyn 架構 gate、完整 green、真實來源驗收及 closeout。尚未通過的 gate 不沿用前張 PASS。SH01 整體仍未完成。

## Contract Round1／使用者決策與 QA packet

使用者已明示核准財2-7 恢復 ToEven。獨立 reviewer 初審要求金額文件移除四位、保留整列 required 優先序、TOTAL 原值、第二輪累積全表 oracle 與完整 rollback；已納入 2.0 proposed amendment。本張不借用財2-6 的簽核。

GWT：兩校合法來源應保留十組原值與既有順序；任一來源列失敗不能提交；相同来源重複匯入各有獨立 SQL key，後列失敗時配號與全部資料共同回復。

- C01 technical：Rules 回兩個來源 business records，二十個具名 decimal 逐值核。
- C02 business：Shape 回二十完整 records，識別、年度、十類、金額、百分比逐欄一致；TOTAL 刻意不等 detail sum。
- C03 observable：七階段 trace，Rules 2→2，Shape 2→20。
- C04 error：TotalPercent 空、year 與前組 amount 非法；MissingCellValue 優先、lookup 零次。
- C05 error：lookup 拋兩個 issues 且 year 非法；完整保留 lookup issues。
- C06a error：year 與 amount 同時非法，year 優先。
- C06b error：同組 amount／percent 同時非法，amount 優先。
- C06c error：前組 percent／後組 amount 非法，前組 percent 優先。
- C06d error：跨來源列 issues 保持來源序，後合法列 lookup 仍執行。
- C07 atomicity：前合法後非法，persistence 零次。
- C08 sequence：非零 hex key 減一；同 context allocator，無第二次配置。
- C09 boundary：hex 80000000→Int32.MaxValue；零及下一值失敗；第二列無效 key 時零 bulk／commit。
- C10 schema：十五欄 name/order/CLR/NOTNULL、九字串長度，合法邊界可 materialize。
- C11 materialization：第二列 university key 十三字元，零 bulk／commit、context dispose。
- C12 acceptance：本張真實來源兩輪不 reset，第二輪 expected 為首輪加第二輪 offset 的累積全表；比較十四欄、三 numeric sums、keys／SEQ、JSON、TRX_DATE、完整 schema 及 RPT_SEQ 非 identity PK。
- C13 transaction：真實 SQL late materialization 及 late PK collision，前後完整 ordered rows JSON／SEQ 相等。
- C14 oracle：獨立 XLSX、非零 start 與 NT 第五位 projection，保留 HALF_EVEN。
- C15 numeric：±1.225→±1.22、±1.235→±1.24，amount 第五位原值保留。

預期架構：Importer→既有 Seed 七 binding→Rules（readonly QueryService、來源粒度）→Pure Shape（十類展開且立即 materialize）→Prepare（technical plan）→Commit port→SQL 同交易 key 配置／完整 DataTable→Bulk→commit。不得新增替代 executor 或共用 helper；移除因搬移而無 caller 的 Rules expansion spec／raw field switch。架構掃描後先獨立 review，才進完整 green。

## Contract Round2

獨立 reviewer：PO／Architecture／QA PASS，C01-C15 覆蓋前輪要求。修正 tenth 拼字，sequence start 明示 caller-supplied nonnegative/default zero；C10 以 DataModel constructor 與十五欄 documented DDL 逐項核 CLR／nullability，字串長度和兩 decimal SQL type 由 persistence2.0 約束。

## Contract Round3

獨立 reviewer PASS，可進 compiled red；runtime 尚無修改。Before 真實102列→1020列，第一輪十四欄 parity 通過，第二輪失敗且 rows／SEQ 均維持1020。

## Compiled red 與填充

.NET unit 10 failed／1279 passed，functional 1 failed／210 passed；Python 正式 red 2 failed／4 controls passed。Python 初次因 interpreter 缺 pytest／openpyxl 未能收集測試，改用既有 Agent venv 與 user site 後取得上述 assertion red，環境失敗不算 red。其後填充五個 runtime 檔與 oracle 的 offset／NT projection；before DLL 仍凍結於 .local/before-bin。Fresh Roslyn before／after 各零 errors、七 binding 不變；等待獨立架構 gate。

## 架構 gate 與 QA Round1

Fresh Roslyn 零 errors，七 binding／executor definition 不變，Rules 一 business constructor、Shape 十 target constructors；獨立 reviewer PASS，修正文案每來源十次。完整 solution1684 passed／0failed／1skip（既有 formal lookup），本張兩個真實 SQL rollback 均Passed。兩輪102→1020→2040／SEQ2040，十四欄／三 sums／schema／日期／PK／JSON全符。

QA Round1 要求 C14 加強可觀察第五位：原 SQL 字串 guard 保留為 technical guard，另加入 XLSX1.23456→read_database_rows→compare 的相等，以及1.23455不等與 numeric sum mismatch 案例。Runtime 不變，僅重跑 Python 全套，不重複 .NET／Roslyn。原始來源 hash 再核未變。SOP 五項守則已重審，新增精度 corpus 注意事項記入本系列 effectiveness，不擴張共用 SOP。未出現持續未解 CI／驗收異常。

## QA Round2

獨立 reviewer PASS，C14已關；Python238 passed，native TRX1684 passed／0failed／1skip。驗收文件與snapshot／documented ERD／真實驗收界線一致。coding session validate、worklog render receipt與handoff lineage成功；SOP第25步要求handoff，依既有使用者完整SOP指示將handoff-needed設true，不改git facts。待最後staged review後commit。

## QA Round3／提交 gate

獨立 reviewer PASS；30 staged 檔案限本批，無 .local／原始workbook／reference rows／SQL dump／DLL／literal credential。diffcheck PASS，core.hooksPath未設定，預設pre-commit不存在。最後刷新VERIFIED，依coding commit流程提交；commit後以真實hash更新同lineage handoff／worklog。

程式與驗收已提交 `ad5b7a065486ab6ce074811b611bb0f31f16116b`；postcommit session重新收集git facts，worklog/handoff以同一validated bundle與receipt刷新。既有dirty保留，未push。
