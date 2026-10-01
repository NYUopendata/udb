# Registration3：獨立填充後 architecture gate

日期：2026-10-02。**PASS；無阻擋 finding。** 這是 full green／after acceptance 前的 architecture gate，未簽最終驗收。只讀 production／tests／Roslyn／before 證據，沒有改實作或資料庫。

- 原泛型 Seed 是唯一七角色編排；runtime diff 限三 Registration families 與 System nullable persistence 修正，沒有改 Seed engine、accounting、reader 或重新造 DTO 以掩蓋 identity。三 Shape 保留 accepted source→target 1:1，同一 business Rows reference 合理；沒有 numeric／lookup／新增 defaults。
- 三 public ValueParser 已刪，原 parser 實際移入各 Apply private 方法，Apply 的現有呼叫直接可達。Year／semester／UniversityCode／required text／optional text／publication priority 保留。Count 新增 decimalValue≤Int32.MaxValue 的 structured InvalidCount；percent 在原 round2／round4 AwayFromZero 後檢查999999.9999容量。Dept/System numeric-only decoder 與三欄 FEATURES post-conversion UTF-16 長度屬已批准例外，named entities 與原 quote doubling／raw max 保留，未加 NFKC。
- 三 report-owned readonly PeriodKeyDto／QueryService port 位於 Queries，沒有 Query→Student business type 反向依賴。原 `SELECT PERIOD_KEY FROM SYS_B_PERIOD WHERE YEAR = @Year AND SEMESTER = @Semester`、string params、QuerySingleOrDefault 原樣；沒有 TOP1／ACTIVE／ORDER。Resolver 只 trim DTO.Key、映射 NotFound／Unavailable 與原 row／Semester，OOM 不吞，compatibility connectionFactory constructor 只建立 QueryService，不再執行 SQL。
- Prepare 無 parse／lookup／重 round；只投影已型別業務值、local JSON index／placeholder／audit。Write adapter 只在 Commit 使用既有 transaction 的 SEQ_RPT allocated key：Convert.ToInt64(hex)−1、checked Int32、負值 guard。合法 key2147483648→Int32.MaxValue，key0／overflow 以及 later row materialization error 均在 DataTable.Create 完整枚舉、Bulk 前失敗，沒有新增 MAX repair／allocator/helper。
- System model FOREIGN_REGISTER_COUNT int?／DataTable DBNull 對齊既有 nullable DDL，Rules blank0 不變；其它 schema 不改。HeaderMap 是 reader presentation recognition 與 Validate aliases 的必要共用純結構能力，不視為 business parser 旁路。

Fresh `/tmp/student-registration-role-20261002/after-execution-raw.json` SHA256 與 after-role-facts.rawGraphSha256 相符；canonical scoped3 pipeline nodes 是完整26圖的 exact 子集。3 compilations0errors、26 student pipelines／182 bindings、queryInPureRules0、wrapper4保持（合法 College＋三 Registration）。本批 Rules 只可達 university／period ports，Shape／Prepare queryCalls 空，無 publicBusinessHelper。Deferred lexical／interface dispatch 限制已用實際 resolver/query/adapter source 閱讀補足，未以 annotation 或類名單獨通過。

Formal compiled red133=53 assertion failures＋80 controls 有 packet case outcomes／TRX hash；新 tests 經 Rules／Shape／Prepare／adapter 實際入口，既有有效 numeric／error order controls 不以 private reflection 或不存在型別 compile failure 代 red。核到非localkey101、key0精確 InvalidOperationException、overflow精確 OverflowException、合法上界／late row零Bulk，以及 nullable materialization。Focused155 PASS／essential build0w0e 依保留 log；完整套件尚待本 gate 後執行。

後續必須相同 source 全 ordered JSON／DB兩輪22／20／17 schema-all-fields、SEQUENCE keys、actual Bulk rollback、duplicate period／missing refs原 skip/fail policy及完整 snapshot。Formal references NOT_RUN，不能把 before actual PK failure 當修復成功。
