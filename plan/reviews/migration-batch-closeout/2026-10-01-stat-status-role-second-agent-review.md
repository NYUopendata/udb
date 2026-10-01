# STAT 休／退學 family：獨立 final closeout review

日期：2026-10-01。依 migration-batch-closeout／shared SOP 1.19.0，審查本批 staged runtime、兩份 contract 0.2.0、tests、readonly tools 與 canonical evidence。只寫 review，不修改 runtime、不重建 DB、不 commit。

## Findings／verdict

**PASS。無未解決 finding，無阻擋本 family closeout 項目。** 可 selective stage 最終 review 後提交本批。之前兩個 oracle P2（missing SQL column 被跳過、varchar／nvarchar 未精確區分）均已修正並有獨立 regression PASS；trace wording 歧義也已對齊 runtime。

此 verdict 不代表其餘22個 pipeline 已通過職責審查，也不代表正式 reference 或 production acceptance 完成。

## Code／legacy／architecture

- 原七個 generic Seed bindings／TrackedPipelineExecutor 仍唯一編排，SeedPipeline 無改動；沒有新增 engine、workflow、自行編排或公開業務 helper。Effect Rules 保留原 required-cell／school／numeric／subtotal／period／text 順序，accepted department／gender 一筆 ruled DTO，typed counts 用 ReadOnlyDictionary；不造 detail target。
- Pure Shape 持有17／13個 target measure specs，獨立逐行與 before 比對順序、factor／status／defaults一致；保留 Normal StudentTotal、zero factors，不展 verification totals。University summary 從 details按原 grouping dimensions及 ordinal keys形成，未將 department／Class誤加 group key。Prepare只投影兩個已完成集合，加 local indexes／temporary keys／serial／audit。
- 原 report-only numeric parser 收斂 stage-private；除已核准 long subtotal arithmetic 外，conversion／normalization method bodies保留。Signed Int32 literal政策不變，合法negative與Max＋Max−Max cancellation controls覆蓋；summary long sum驗上下Int32 bounds，超界在Shape報SummaryCountOutOfRange、fail-stop。這些算術／診斷修正為明示 correctness changes，不宣稱與原wrap／Overflow失敗等價。
- Period QueryService materialize readonly DTO，原C# raw string runtime SQL literal、YEAR／SEMESTER predicate、QuerySingleOrDefault語意與resolver trim／missing／unavailable attribution一致；CLI composition接線正确。HeaderMapBuilder保留Reader／Validate純結構辨識，有既有contract必要性，未變numeric／lookup／target旁路。
- SQL兩adapter在同一context取得兩段SEQ_RPT keys，checked key→Int32−1；兩份DataTable完成materialization與bounds驗證後才第一Bulk，之後兩Bulk／一次Commit。後列universitybadkey反例證明沒有deferred第二集合造成先寫detail。未增加MAXrepair／新allocator。DBRPT_SEQrepeat修正與JSONlocalindexes不變均已明載。
- Nullable只对齊infra：detail DEPARTMENT_ID／COUNT／CLASS／IDENTITY_STATUS及university COUNT；business counts仍required int。四份canonicalDDL與DataModel／DataTable／actual DB逐欄name、order、exactSQLtype、CLR、nullability、byte length一致；schema-probe選existing factories，defaultCreate control保持，沒有runtime新增能力。
- Fresh semantic26pipelines／182bindings、三compilation0errors、diagnostics空；兩slice source hashes與目前stage檔一致。Wrapper14→12僅剩餘候選事實，不用標籤直接裁決其他family。

## 獨立 acceptance 重跑

Reviewer確認final staged `verify-acceptance.py` bytes與working file一致，獨立重跑兩profile最終oracle，均exit0；未使用runtimeparser／Shape產生預期值，未寫DB。另獨立執行六個Pythonoracle regressions全PASS，覆蓋same-countmissing＋unexpected replacement、missingnullablecolumn、wrongvalue及UnicodeSQLtype swap。

| profile | source rows | 每輪detail／summary | 兩輪DBdetail／summary | SEQ_RPT |
|---|---:|---:|---:|---:|
| suspension | 18986 | 322762／25330 | 645524／50660 | 696184 |
| dropout | 38989 | 506857／39039 | 1013714／78078 | 1091792 |

兩份raw／normalized28欄 lexical matrix exact、rawSHA／normalizedSHA／dataChecksum pin完整，150實際reference snapshot涵蓋148來源校、missing=[]。Before／after orderedwholeplan（含table names、dryRun、mode）exact；來源獨立展列、verification totals、university groups／counts與四表所有rows、allocated business keys／RPT_SEQ offsets／SEQ均PASS。實際clock的TRX_DATE只驗格式；固定clock值另有單元驗證，不把此欄宣稱為source-derived timestamp exact。

Reviewer獨立比對負向前後的完整detail／universityexports及SEQmetadatahash，兩profile均exact。Actualoutcomes明確是university target的CK_ROLE_SECOND_BULK_FAIL錯誤；第一detailBulk與兩次SEQ配置共同rollback，不僅rowcount不變。Duplicateperiod分別18986／19447個PeriodLookupUnavailable，無Prepare／Commit。再以安全env注入憑證唯讀查live DB，兩庫rowcounts／SEQ與上表一致，測試duplicateperiod及CHECKconstraint殘留均0。

## Governance／驗證範圍

Contract／QA批准→55 compiledred（32 assertion failures／23controls）→fill→fresh architecture獨立PASS→完整CLI844／Python90／build0errors→actualacceptance→本finalreview，順序與records一致。Expandedfocused75unit／12functional承接typedShape、Prepare、resolver、DBNull、signedbounds／cancellation／late-rowzeroWrite；沒有以compilefailure冒充red。Reviewer核buildlog與cachedwhitespacecheck，主agent提供原SQL／secret hook PASS證據；temp／raw／normalized／credentials未stage。

150fixture補1195、原兩欄schoollist被忽略、初始periodseed錯誤及oracle mandatory-schema-arg工具缺漏，均透明記為incomplete／tooling gate，補後重播，未改runtimefilter硬塞驗收。舊provenance與currentsource分級，未混同歷史驗收數字。

Formalreference **NOT_RUN**：現為使用者授權source-derived school／periodfixture與本地隔離庫；正式SQL到位須新庫同source及actualkeys重播。Existing-data deployment須滿足sequencecoverageprecondition，不自動修舊key。Linuxlegacyfullnet48與remoteCI未執行，依已核准scope記錄；不宣稱rootfullsolution或remoteproduction驗收。其他family及CITY／HEIP／HEDB待項維持open。
