# 學生七階段職責審查與修正

範圍：26條學生pipeline／182接線；會計11條僅control；四OUT_OF_SCOPE與兩superseded不新增入口。使用現有Seed泛型／介面，逐角色實際call／construction審查。

## 第一批 EF01：Effect宣告

20條Apply具readonly query能力卻標Pure。contract／QA先review、具名26cases先20red6controls，再唯一attribute修正；freshRoslyn semantic0errors、26/182不變、全部querycalls與constructors不變、query-in-Pure20→0。全20檔還原該attribute後exact full-source identity，CLI／Domain及freshcallgraph沒有metadata reader。metadata-only豁免review見design review附錄；既有JSON/DB只歷史保留，本批不宣稱重播。

## 尚未關閉

SH01/SH02：原16wrapper是候選（StatStudent、Retention、STAT休退學及MOE已修，餘4wrapper已核合法1:1（College及registration3）），不是全FAIL；對照grain／default／parentcollection／derivedsummary逐family修正。HP01：額外helper逐一審必要性與職責，static/public不能單獨判錯也不能證明已授權。最後STUDB休學slice仍需完整review，其餘25pipeline已完成本輪。正式CITY/HEIP／建置SQL與助學HEDB來源驗收仍為既有deferred事項，不由架構batch升格。

```mermaid
flowchart LR
 R[ReadSource Effect] --> V[Validate Pure] --> A[Apply Effect：parse／lookup／business]
 A --> S[Shape Pure：target粒度／展列／衍生集合]
 S --> P[Prepare Pure：keys／audit／singleplan] --> C[Commit Effect：persistence port] --> O[Project Pure]
 A -.-> X[已修正20處 Pure 宣告]
 A -.-> Y[待逐family：過早target展列]
 P -.-> Z[待逐family：衍生summary]
 classDef fixed fill:#d1fae5,stroke:#059669
 classDef pending fill:#fee2e2,stroke:#dc2626
 class X fixed
 class Y,Z pending
```

Evidence：before-role-facts.json、effect-role-facts.json、effect-only-identity.json、effect-scan-comparison.json。scan腳本collect-role-facts.py輸出事實，不裁定business semantics；deferred／interface路徑需code／compiledtests補證。

## 已完成 family

[StatStudent Normal／Graduate](stat-student/)：sourcegrain／Shape2/6、私有parser／QueryDTO、連續RptSeq／schema nullable；756CLI／84Python、真實兩輪141840／21欄／rollback。其餘14candidate及其它roles/helpers仍待審，本family不代全體PASS。

[Retention學16](retention/)：Rules学校／Shape五system、私有parser／QueryDTO、重複匯入PK與數值超界修正；786CLI／84Python、真實兩輪602／17欄／actualBulkrollback。Finalreview PASS，其餘24pipeline仍依SOP逐項。

[STAT休學／退學](stat-status/)：Rules來源粒度、Shape17／13明細及校級彙總、privateparser／QueryDTO、重複匯入及數值／nullable修正；844CLI／90Python／build0，兩輪696184／1091792，全欄及實際第二Bulk共同回滾。Finalreview PASS，commit097a2ca1a。目前4個pipeline完成，22待審，12wrapper候選待逐項；下一MOE學17／18／19。

[MOE學17／18／19](moe-assistant/)：Rules來源粒度、Shape2／5／12，stage私有parser、decimal上界／checked序號／nullable COUNT；CLI890／Python96／build0，六來源與两輪DB588／1470／40608、全13／16／15欄、SEQ、Bulk共同回滾及final review PASS。commit97897847b；目前7個完成、19待審、9wrapper候選，下一SIRD逐family。

[SIRD參與統計／國際合作／院系學位](sird-source/)：來源粒度／Shape4，College合法identity；privateparser／readonly QueryDTO／checked offset／三name限定NFKC，六sourcepins、全JSON／DB／schema逐欄／兩輪與actualBulk rollback／finalreview PASS。CLI963／Python109／build0；commit9c28cd398；目前10完成、16待審，下一論文／實習父子表。

後續oracle必須對repository pinned source identity（hash／sheet／range／header／transform／checksum），不接受工作目錄自述hash作唯一權威；lookup先依原SQLTOP1排序再判blank/fallback；歷史DB損失例外必須限定原欄、原文、結果及次數，after不得沿用丟值例外。SIRD三P2及反例已修，詳oracle-review與test packet。

[碩博士論文](thesis/)：Rules13具名metrics／Shape主1+明細13／Prepare技術連結，private parser／readonly QueryDTO、decimal容量／checked offsets／兩DataTables先完成。CLI996／Python116／build0；兩source全JSON exact，兩輪主9232／明細120016／SEQ129248、16／7欄、13桶／父子及實際第二Bulk共同回滾／final review PASS。commit2efed104a；目前11完成、15待審，下一學20／21實習父子表。

多表commit必須在第一次Bulk前完成所有DataTables materialization，或提供不會在後續materialization失敗的具體證據；只有model lists已建完不足以證明此邊界。論文late-detail-length compiled反例與actual第二Bulk rollback分別驗證技術建表與交易邊界。

[學20／21實習](internship/)：Rules原stablebusinessId＋具名metrics／Shape主1+8及主1+10+5／Prepare technicalparentId，privateparser／readonly QueryDTO、工時capacity／5checkedoffset/allDataTablespreBulk及學20structuredmapping，學21唯一科系名targetNFKC保原Id。96 compiled25red71controls→freshRoslyn0errors→獨立架構→CLI1058／Python125／build0→四source兩輪215010全欄／actual第二第三Bulk與missreference rollback→finalreview PASS。commitb79782099；13完成、13待審。下一進修交換／雙聯／就學／延畢四SIRD；正式referencedeferred不變。

[進修交換／雙聯／就學／延畢](sird-existing/)：原Rules grain及Shape2/2/4/10保留，privateparser／readonly QueryDTO、前三目標mapping移Shape、四checkedoffset與兩COUNT schema對齊；Study科系44限定NFKC。133compiled26red107controls、freshRoslyn0errors、CLI1191/Python138/build0；八來源兩輪448312全schema/欄位，16actualBulk/missingrefs與完整45systemsnapshot restore、finalreview PASS。commitf10f9a836；17完成、9待審，下一registration三份，其1:1 Shape逐語意核准。

[註冊率三份](registration/)：合法identity Shape、private parser／readonly Period DTO、容量及重複匯入PK修正。133compiled53red80controls、freshRoslyn0errors、CLI1324／Python146／build0、兩輪17742全22/20/17欄與schema／9actualnegative完整hash rollback、finalreview PASS。commit39b829983；20完成、6待審，下一助學。

[助學](assistance/)：原privateparser／readonlyquery／Shape男女已符合，period移Rules與checked序號修正；19compiled13Assertred6controls、freshRoslyn0errors、CLI1343/Python151/build0、兩輪1212全16欄／7actualnegative及formalreviewPASS。commit261525888；21完成、5待審，下一住宿。正式ref與HEDBdeferred不變。

[住宿](accommodation/)：年度/跨profile期間移Rules、percent表示/容量收Shape、Prepare純projection及checked序號；36compiled27Assertred9controls、freshRoslyn0err、CLI1380/Python157/build0、兩輪658全21欄/8actualnegative/獨立finalPASS。commit8ca4b59f6；22完成、4待審，下一境外生。正式CITY／HEIP及助學HEDBdeferred不變。

[境外生](foreign/)：private Rules原grain、Shape15/8/10及target映射/round2/caps、Prepare技術、原TOP1noORDER／checked序號；64compiled46Assertred18controls、freshRoslyn0err、CLI1447/Python162/build0、wholeJSON488766／兩輪977532全25欄／8actualnegative／獨立finalPASS。commitd4264e80c；23完成、3待審，下一STUDB退學。fixture三profile包裝非runtime擴充，formalreferences保持NOT_RUN。

[學基庫退學](studb-dropout/)：Rules year、Shape真1:1八counts/caps、原sharedreadonlyHEIP、checked序號；22compiled11Assertred11controls、freshRoslyn0err、CLI1473/Python166/build0、wholeJSON633／兩輪1266全17欄／7actualnegative／獨立finalPASS。commita6377a653；24完成、2待審，下一在學生統計。正式reference保持NOT_RUN。

[學基庫在學生](studb-student/)：Rules sourceheader counts、Shape fixedcodes/8列/caps、原readonlyschool與TypeDescriptor、checked序號；25compiled19Assertred6controls、freshRoslyn0err、CLI1501/Python170/build0、wholeJSON1176／兩輪2352全13欄／7actualnegative／獨立finalPASS。commit022ff3481；25完成、1待審，下一休學。Degreefixed不需lookup，正式Schoolreference保持NOT_RUN。
