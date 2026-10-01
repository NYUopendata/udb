# 四條既有 SIRD：獨立 contract／QA design gate

日期：2026-10-02。範圍：ContinuingEducationAndExchangeStudentsStatistics、JointDualDegreeStudentsStatistics、StudySituationStatistics、DelayGraduationStatistics。依 migration-batch-closeout／shared SOP，唯讀審 current pipeline／stages／parser／resolver／contracts／legacy／DDL、八來源 before 與測試草稿；未修改 runtime／tests／DB、未 commit。

## Findings／verdict

**Design／QA PASS，可將草稿加入 repo、正式執行可編譯 assertion red，之後填充。** 原提出的具體契約／QA缺口已關閉；尚未簽實作、fresh architecture 或 after／negative final acceptance。Formal references NOT_RUN。

目前四條 Shape 已真正展2／2／4／10、Apply來源粒度1→1，沒有wrapper需要假修。既有泛型Seed七stage是可行設計，保留source Row／Batch／stage interface與編排；不重造Ruled DTO、sharedhelper或engine。Report-only public numericparser僅本報表Stages使用，收各Apply-private、target tokens歸Shape具有明確能力邊界。HeaderMap有reader／Validate結構辨識兩consumers，保留有必要性；內部stageerror／trace adapter不當額外business engine。

## 最小 target 型別演化

沿既有immutable Batch record加init target properties：Continuing與Joint加IscedId／ExternalDepartmentId，Study只補ExternalDepartmentId；Delay既有targetmapping保持。Shape建立報表target語意：Continuing ISCED=dept、External=""；Joint二者=dept；Study既有ISCED=dept、External="-"。Prepare直接honor Shape值，只配置RptSeq／temporarykeys／serial／audit technicalplan。這些新增property承載原先Prepare才推導的target能力，不是copyRow／rename消除wrapper。

草稿已覆蓋Prepare honoring shaped字段，尤其Study既有IscedId刻意不同於DepartmentId，且External指定不同值，改DepartmentId後不得重新推導。需要保留2來源／2學校、各counts互異的完整tuple與zero／source-major tokens：Exchange／Joint男女paired；Study四Interscholastic／Minor／DoubleMajor／Coures與STUDEY_KIND legacytypo；Delay factor1..10，其中Other7／TeacherEducation8／Sick9／Personal10。原counts parse順序與target因子順序不混淆。

## Query／numeric／error policy

各report-owned readonly EducationSystemDto／ReportMasterKeyDto與既有QueryService模式，resolver負責success判定／trim／structuredrow-fieldissues；Queries不可引用Student ResolvedEduSystem，透過DTO回邊界。保留同connection code-first、Code／Name Trim、原三句SQL literal／aliases／TOP1／ORDER、SYSDET無ACTIVE；code null／blankkey才name fallback，codeSQLthrow→Unavailable不fallback，OOM不吞；成功只驗Key，不能套前批實習KeyANDId政策。Master原YEAR／SEMESTER／ACTIVE='Y' TOP1 ORDER，首blankkey不跳過後valid，null／blank／padding與SQLthrow／OOM保留。

保留各原numeric policies：全非負Int32、comma removal；Study／Delay空count0，Exchange／Joint rawrequired空值fail，無新decimal／truncate支援。Year／semester／date10類／degree8類／learnChinese dash政策維持；Delay未知status InvalidStatus，Study／Delay未知genderliteral passthrough，原QA混合語句已修。

草稿具體errorpriority包含四missingSchool＋badCount；Exchange／Joint ReadRaw requiredNationName早於lookup；Study／Delay GetValue不先全欄required；DelayDepartmentName missing早於education lookup。不得因private收斂或搬targetfield改既有第一row／field。Continue原WinForms全Male再全Female，而既有currentcontract已採source-major paired；Joint unknowndegreehardfail也為既有narrative明示差異。維持current批准政策且不宣稱orderedlegacy全等價。

## Schema／Commit

四RptSeq offset只加checked，維持原MAXSQL／SEQ_RPT business allocator／singleDataTable／原transaction與Bulk／Commit。單DataTable完整建立後Bulk自然可攔lateoffset或latecolumnmaterialization；合法Int32Max、lateoverflow、lateDataTablefailure零Bulk／Commit必測，actualBulkfailure需四表與SEQ全snapshotjointrollback。無必要新增allocator或跨表引擎。

Schema準確24／26／19／21欄：Study production COUNT nullable、DataTable true、model int不符，僅infra改int?並驗DBNullmaterialization，business仍int／blank0；Delay productionCOUNT NOTNULL、modelint而DataTable AllowDBNull=true，只flag改false，businessblank0不變。其餘slice契約已改schema unchanged，Continuing nullable合作名已正確；不放寬source policy或改DDL。

## Before來源與限定文字修正

獨立重跑repo portable oracle `--workdir /tmp/student-sird-four-role-20261002 --before-only` exit0，輸出 `/tmp/sird-four-independent-design-before.json` 與提供before-oracle.json exact。八raw／normalized pinnedhashes／OpenXML lexical matrix、ordered完整JSONwriteplan、全DBcolumns／keys／順序／SEQ均通過：Exchange9878+1826→23408；Joint3535+912→8894；Study11538+4473→64044；Delay6730+6051→127810，合計224156／SEQ224156。

四before mandatory schema probes與canonicalDDL全欄核，before只兩精確已知infra deviations：Study modelCOUNT nullable=false、Delay DataTableCOUNT nullable=true；不是以model猜SQLtype。After oracle必不保留這兩例外。

獨立核canonical44個textloss pins唯一(kind,rptSeq,column)，全為Study.DEPARTMENT_NAME、source≠actual且FormKC(source)=actual。只有Study Shape DepartmentName NFKC有before證據；四contract target_names已精準限定，其他三slice／College／NVARCHAR合作名不normalize。Rules原文、source／normalized lexical、非指定target fields保持；afterwholeplan差異及DBexact須由來源逐欄建立，不能沿用beforecodepageloss容差。這是已證明VARCHARstorage損失的最小投影修正，不新增跨report文字policy。

## 後续 gate

正式compiledred須有有效assertionfailure與controls，不能用新型別不存在的compilefailure當red；再fill→freshsemantic calls／construction＋independentarchitecture→fullCLI／Python／build→八來源JSON零DBsideeffect／兩輪四表schema與全欄keysSEQ→actualBulk、missingSchool／education／master structuredfailstop＋fullsnapshots與reference restore→stagedindependentfinalcloseout。Testdraft目前只/tmp，production未改，本review不宣稱已跑red或after。

Formalreference資料未供應，使用者授權source-derivedunion與originalSYSDETfixture不等於正式環境驗收；同PK只在完整內容相同時去重，正式驗收NOT_RUN，日後新SQL／新隔離庫same來源重播。其餘學生pipeline與會計不在本批PASS範圍。
