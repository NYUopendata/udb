# SIRD 來源職責：contract／QA 與 root cause

26 pipelines剩19待審，本批Participation、Cooperation、College三條。Failure baseline：前兩條Rules造target分類四列、Shape包裝；三額外public parser僅Rules真正需要；學制/master resolver直接Dapper，需還原既有QueryService邊界。三offset加法unchecked；Participation ISCED_ID及College中英文學位nullableDDL與model不符；Cooperation超Int32decimal轉換throw Overflow變Unexpected。

| 項目 | 預期與必要性 | QA |
|---|---|---|
| Participation | Rules1 source→1typed含四counts，Shape4 Competition/Thesis ARTICLES/Thesis PUBLISHING/InternationalConference | compiledsourcegrainred、無targettoken，兩校及HEDB/TVEDBsource-major/zeros/全部tuple |
| Cooperation | Rules1 source→1typed四counts，Shape4 Partner/DualDegree/ExchangeProgrammeCount/Amount | 順序、兩校、zero、nation與counts全核 |
| College | 原1:1兩性欄在同列；identity Shape合法，禁止造pseudo男女列或無必要DTOcopy | 既有1:1／shortname全空白／dash／code-first controls；reflection無publicparser |
| Parser | 原conversionmethod收Rules-private；GeneratedRegexpartial保原pattern | 原正常/invalid校碼/年/負counts/status/provenance；school缺與numeric錯維持原priority |
| QueryService | QueryService在原單connection保留code-first／blankkey fallback lookup策略，resolver處trim及structuredissues，adapter回報表owned readonly EducationSystemDto／master KeyDto，由resolver轉既有ResolvedEduSystem；不新增query能力 | 原TOP1、LTRIM/RTRIM、ORDER、code-first／blankcode／emptykeyfallback／NotFound／Unavailable與OOM不吞 |
| MAX offset | 原SQL／allocation／transaction不變，checked在DataTable完成前攔lateoverflow | 三報表末列overflow零Bulk/Commit，合法Int32Maxcontrols |
| Nullable | 只infra nullable align原DDL與DataTable，來源business仍required | NullabilityInfoContext先red、DBNull controls，schema逐欄 |
| Cooperation bounds | 原非負decimal向零截斷；截斷後超Int32Max→原row/field InvalidCount | 2147483647.999接受Max；2147483648／.1 structuredred；負值／合法42.9→42 |

保留HeaderMapBuilder：ReadSource header辨識与Validate必要共享純結構；無static blanketban。Resolvers現有interface保留，constructor compatibility入口組report-owned QueryService、可注入readonlyport測試；無新engine／runtime mock。College identity不為消除掃描wrapper指標做無語意copy。會計control不改。

Acceptance先完整before JSON／原DB，再fill；fresh Roslyn gate後fullsuite，六pinned source raw lexical／normalized matrix、orderedwholeplanbeforeafter exact、19／14／19schema全欄、兩run原key／SEQ、actualBulkfail target與SEQ共同rollback、school缺reference fail-stop。Fixture按使用者授權source-derived；正式reference NOT_RUN，正式SQL到位新庫同source重播。

Query QA明訂：code成功不查name、blankCode略code、emptykey／notfoundcode才fallbackname；兩lookup皆missing各來源structuredNotFound，SQL／portthrow映Unavailable，OOM不吞。College沒有SEQallocator，SEQ0在兩輪與Bulk負向保持；合法Int32Max必須可Bulk／Commit，末列加1超界才fail且零Bulk。三contract value_policy限定validvalues、predicates、order與原MAXtransaction，明示bounds／checked／nullable為本amendment核准修正。

新增baseline failure：College實際VARCHAR codepage在DepartmentName／DegreeChineseName compatibility ideographs及DegreeEnglishName NBSP→?，資料損失需要既有NFKCguard。這是accepted behavior change，不宣稱beforeafter完全相等。先red三欄各數／理／NBSP正例；unrelatedtext不變；其餘欄（identifier及shortname等）不normalize；NFKC後原dash與school/errororder保持。Oracle before wholeplan精確raw，after只三欄trim/dash後NFKC，其餘字串與值exact；rawnormalizedmatrix仍lexicalexact。ActualSQL對目前sourcecodepoint及VARCHAR codepage查核，after全欄必須精確source-derived期望（合法source問號保留，不允codepage替換丟資料），不宣稱所有Unicode可保存。

Typed DTO注意：既有ResolvedEduSystem实际定義在Student resolver檔，直接供Queries回傳會造成反向依賴。沿原QueryService pattern使用報表owned readonly EducationSystemDto，resolver逐欄trim後構成既有ResolvedEduSystem；SQL aliases、欄位與查詢策略完全不變，不搬共用既有type或擴張domain。
