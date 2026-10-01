# STAT住宿角色審查

原泛型Seed七角色不擴充，兩profiles共用一個plan／transaction。

```mermaid
flowchart LR
 R[Read Effect：校8／校9] --> V[Validate Pure：結構／profile metadata]
 V --> A[Apply Effect：全profile期間pre-scan／原parse／lookup]
 A --> S[Shape Pure：一對一／目標percent round4與容量]
 S --> P[Prepare Pure：技術keys／audit單plan] --> C[Commit Effect：wide checked key−1／原transaction] --> O[Project Pure]
 A -.-> Q[既有readonly DTO／QueryService]
 classDef fixed fill:#d1fae5,stroke:#059669
 class V,A,S,P,C fixed
```

年度positive／跨profile rawyear＋sem業務檢查從Validate移Apply第一private方法、任何lookup前完成；structural-clean保period原集合/code/row/field。結構／profile metadata與period混錯，按Validate-first只回結構錯，明載contract0.3.0。Rules原CurrentCulture／NumberStyles TryParse、單欄fallback0、negative、未知county空字串、campusduplicate原樣；Shape承接目標Round4AwayFromZero＋signeddecimal10,4容量，Prepare純技術projection。原SQLTOP1/noORDER／county無ACTIVE、原DTO／query／Seed未改，無publichelper／alternateengine。私有技術ReportSequence只供原adapter，widekey−1checkedInt32/nonnegative/allDataTablebeforeBulk，legalkey1..2147483648，沒有MAXrepair。

校8原166＋校9原163＝329×17欄lexical、無presentation transforms；wholeJSON329/before及after各兩輪658，全部21schema/model/DataTable/probe／DBfields／8numeric totals／43county-gradebuckets／keys／SEQ658 PASS；source三小計987與ratio329 verification-only、不替代來源數值。JSON前後完整target/schema/SYS_SEQ unchanged。

36compiled=27Assertred＋9controls→fill→必要build0w0e及freshRoslyn3compile0err／學生26/182／會計11/77／wrapper4合法identity→獨立architecture/toolPASS→CLI1380／Python157／fullbuild0w0e→完整source/DB驗收。新增late第二profileShape超容量integration：InvalidPercent/sourceRow／ResidencePercent，零Prepare／Commit。

8actualnegative：BulkCHECK／missingSchool／missingMaster／unavailableCountyrename-finally-restore／真實allocator晚列overflow／InvalidYear／MixedProfile／晚profileShapecapacity；完整3hash unchanged。overflow用臨時NOW2147483647比對同fixturehash，finally還原658；完整school150/master1/combobox27（CITY22）精確restore，CHECK0。

Oracle只涵蓋已pin來源Invariant/en-US lexical profile（實際CLI CurrentCulture空名稱、dotdecimal/commagroup）；獨立decimal96bit/scale28/ties-even及int未量化fraction判定，18actual.NETprobe精確match＋6工具反例，保留rawsource/hashpins。runtime en-US/fr-FR不改；不冒稱通用文化oracle。CITY22僅已授權模擬reference，formal NOT_RUN；Linux完整legacy沿既有COE未跑，其他4學生pipeline本輪仍待審。

[QA](contract-qa.md)、[原來源pin](source-manifests.json)、[compiled red](compiled-red.json)、[acceptance](acceptance-facts.json)、[schema](schema-facts.json)、[validation](validation-facts.json)、[numericprobe](number-parse-probe.json)。[verify-acceptance.py](verify-acceptance.py)完整來源／JSON／2輪DB／schema／keys重播；[capture-db.py](capture-db.py)唯讀live snapshots。獨立stagedfinalreview另附，正式CITY待真實SQL新隔離庫same-source重播。
