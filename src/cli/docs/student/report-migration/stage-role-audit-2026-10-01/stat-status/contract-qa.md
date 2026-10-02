# STAT休／退學 family contract與QA（填充前）

範圍：既有兩Seed report，STAT-P2 raw3來源情境（學13單期／學14雙期）且同源各detail＋university兩表。依各contract0.2.0及sharedSOP1.19.0。既有泛型businessDTO/Shape collection/persistenceport即可達成，無新engine與額外workflow。

| root cause | contract action | test action |
|---|---|---|
| Apply target17／13、Shape wrapper | one source ruledcounts；Shape明細 | 可編譯baseline direct Rules assert1；typedShape全17/13tokens/zeros/order |
| Prepare group/sum summary | Shape batch owns兩target集合 | baseline reflection batch.UniversityRows與Prepare不同summaryfixture；填後Shape2deptsame/differentgroup ordinalsum，Prepare exactprovidedsummary |
| publicreportonly parser | stageprivate | compiled technicalabsenceguard；oldnormalizationtest改validstageinputs |
| directperiodSQL | readonlyQueryServiceDTO | compiled constructor dependencyguard；null/blank/trim/queryerrors row/field；actualduplicate noWrite |
| detail與summary RPT_SEQ每run0 | adapterexistingSEQcheckedkey−1 | 兩tableallocatedoffsetkeys與plan index不同red；zero/overflow noanyBulk；real2runs及secondBulkrollback |
| DDLnullable不同於model/table | 4detailnullable／1summarynullable | reflectionNullabilityInfo red，不compileerror；nullableDBNull/17?實際22/19、21/18欄對齐、businesscounts仍required |
| subtotal sum溢位 | Int64比對originalmismatch | validInt32fields sum超界應對應原Mismatch而非Unexpected／wrap；late-row noWrite |
| university sum不能放targetint | Shape Int64／range issue | samegroup2deptintcounts sum超界SummaryCountOutOfRange beforePrepare，independent targetshape constraints |

GWT：accepted來源requiredcells→year/sem/school→全部counts/subtotal→period→dept/text/gender（dropoutClass），lookup/parse order不前移；unknownschool仍requiredblank報錯而nonblank壞numeric略過；subtotalinvalid先於missingperiod；department NFKC、1R04、zero factors、Normal真StudentTotal不當verificationtotal刪。SuspensionDefaultSemester2、dropout本次source113/1及113/2/class/droptokens忠實。

AAA：formalred只用baseline已有型別及context，新增typedmodel專屬Shape cases在填充測試套件具體補足；no reflection privatebusiness方法。shape/prepare各別測，禁止把groupby copy留在Prepare再假Shape。所有scopefill後freshRoslyn 26/182→independentgate才fullgreen。

五guardrails：materializedheader apply（suspend5rows widths25/28，dropout5rows23/26/28，逐rawmatrix）；verificationtotals apply（suspendtotal／dropouttotal及雙subtotal只verify）；derivedcompanion apply（相同pipeline從detailderive，禁止standalone）；identifier/text apply（UniversityCode alnum／DeptNFKC／SQLvarchar）；run-dir apply（isolated2DB、SQLCMD-v explicitDB及config）。

Acceptance dependency inventory：兩isolatedDB IPWEB_STAT_SUSPEND_ROLES_20261001與IPWEB_STAT_DROPOUT_ROLES_20261001，各detail/summary productionDDL／SYS_SEQ／150來源衍生SYS_B_UNIVERSITY與113/1、113/2 SYS_B_PERIOD；slicecontract renderer/run-dir，only各DBreset不動其它batch。BeforecurrentDLL fullsourceJSON＋firstMssqlsuccess/secondPKred（baseline須fullcoverage再fill）；after orderedwholeplanexact、independent sourcecounts／subtotal／summarygroup oracle、兩輪全部columns/numeric/keys/seq、secondBulkCHECKfail時detailfirstBulk及sequence亦rollback、duplicateperiodzeroWrite。FormalreferenceNOT_RUN。

AuditTool：schema-probe optional --factory-method（defaultCreate）只反射existingCreateDetail/CreateUniversity(emptytypedarray)；不建importer／port。factorydefault compatibility與4model actual schema alignment必須另驗；不稱runtimeengine。

獨立review補強：signedcount保持合法negative、summary上下界都驗；cancellation（兩筆中間sum超int但最後落合法範圍）control，避免改成逐步checkedint或nonnegative。Dropouttotal Max+Max搭負wrap總值原int會誤通，應long比較DropOutTotalMismatch；suspend及兩reason subtotals也用long，legalcancellation保持。SummaryCountOutOfRange需>Max及<Min兩方向cases，atShape failstop。

Commit不能有deferred第二集合到第一Bulk之後才驗key：兩個DataTable完整materialize成功後才第一Bulk，scope明載 before-any-Bulk；detailvalid＋university後列key0/overflow時fakecontext.BulkTables empty／Commit false，加三case（university count2 lastkeybad）。ActualDB另在第二Bulk CHECK失敗證第一Bulkdetail及兩次SEQ配置共同rollback（此與beforeBulknumericguard不同）。

初次fixture149漏1195／dropoutperiod種錯，before INCOMPLETE已記review-process；本次150source-derivedpool／113/1及113/2actualperiod resetisolated2DB後完整重播，兩profilesourceSHA不變、before與aftersamefixture，不改runtimefilter。
