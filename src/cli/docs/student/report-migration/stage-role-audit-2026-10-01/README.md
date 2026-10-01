# 學生七階段職責審查與修正

**26／26 Role／Helper 已完成，剩餘0。** 學生182個stage綁定；10條會計pipeline／70綁定及1條師生比校務pipeline／7綁定僅作control，從本輪起點33c80e8d到結案，Accounting、Accounting contracts、School、School contracts及Domain無變更。現有SeedPipeline泛型與介面保持可組合，Importer只委派原pipeline，沒有新增另一套編排引擎。

## 目前架構：全部通過

```mermaid
flowchart LR
 R[ReadSource Effect：來源I/O] --> V[Validate Pure：來源結構]
 V --> A[Apply Effect：來源粒度、解析及業務規則]
 A -.唯讀依既有SQL.-> Q[既有query port：依實際caller必要性]
 A --> S[Shape Pure：目標粒度、展列、衍生集合與容量]
 S --> P[Prepare Pure：技術鍵、audit與單一write plan]
 P --> C[Commit Effect：交易、完整materialization與寫入]
 C --> O[ProjectResult Pure：結果投影]
 classDef passed fill:#d1fae5,stroke:#059669
 class R,V,A,Q,S,P,C,O passed
```

| 原差異 | 結案結果 |
|---|---|
| EF01：20處readonly query stage標Pure | 均改Effect；fresh Roslyn query-in-Pure=0 |
| SH01：Rules過早target展列／映射 | 各family來源grain與target grain經code、contract及實際驗收核對，target責任歸Shape |
| SH02：Prepare內衍生summary | 歸Shape；Prepare僅技術projection及關聯 |
| HP01：額外helper／不明繞路 | 逐helper核caller、必要性與職責，單stage業務parser收private；確有多caller必要的結構helper／readonly port保留 |
| 掃描剩餘4個Shape wrapper | College與registration三份的合法1:1，均獨立審查PASS；wrapper數量不等於錯誤 |
| Capacity／序號／寫入與rollback | 各批compiled red、全JSON／schema／DB欄位、兩輪與實際負向驗證，修正另有證據 |

最後休學commit `2f2e44c73e2d90914b2dad2ef7dfc92c31c30fc0`：[完整證據](studb-suspension/)；CLI1528／Python174／fullbuild0warning0error、獨立finalPASS。[審查板](audit-board.md)列26項與各批commit；[final-role-facts.json](final-role-facts.json)列fresh Roslyn／所有stage接線與source hash。Roslyn三compilation0errors、37pipelines／259bindings；靜態scanner只輸出事實，語意與helper必要性由各批code／contract／測試／獨立review補證。

四OUT_OF_SCOPE與兩superseded不新增入口。正式CITY／HEIP等reference及SQL、助學HEDB来源仍deferred；使用者授權模擬保持NOT_RUN標記，正式SQL到位後新隔離DB同來源全欄重播。Linux完整legacy沿既有COE未跑；本輪不是production驗收或遠端CI聲明。

控制分類訂正：較早packet／review中的「會計11／77」誤標了非學生總數；精確分類是Accounting10／70＋School.TeacherTeachingRatio1／7。[final-role-facts.json](final-role-facts.json)與主線會計10條的typed接線比對完全一致。此為標籤更正，不改學生驗收或stage接線。

## 歷史批次證據

以下進度及「下一」為各批當時紀錄，目前以26／26審查板為準。

### EF01

20條Apply具readonly query能力卻標Pure：contract／QA／compiled26cases（20red6controls）先行，再唯一attribute修正；全20檔還原該attribute後exact full-source identity。metadata-only豁免詳design review；本批不宣稱重播JSON／DB。before-role-facts、effect-role-facts、effect-only-identity、effect-scan-comparison是歷史基線，不是目前待辦。

[StatStudent Normal／Graduate](stat-student/)：sourcegrain／Shape2/6、私有parser／QueryDTO、連續RptSeq／schema nullable；756CLI／84Python、真實兩輪141840／21欄／rollback。其餘14candidate及其它roles/helpers仍待審，本family不代全體PASS。

[Retention學16](retention/)：Rules学校／Shape五system、私有parser／QueryDTO、重複匯入PK與數值超界修正；786CLI／84Python、真實兩輪602／17欄／actualBulkrollback。Finalreview PASS，其餘24pipeline仍依SOP逐項。

[STAT休學／退學](stat-status/)：Rules來源粒度、Shape17／13明細及校級彙總、privateparser／QueryDTO、重複匯入及數值／nullable修正；844CLI／90Python／build0，兩輪696184／1091792，全欄及實際第二Bulk共同回滾。Finalreview PASS，commit097a2ca1a。目前4個pipeline完成，22待審，12wrapper候選待逐項；下一MOE學17／18／19。

[MOE學17／18／19](moe-assistant/)：Rules來源粒度、Shape2／5／12，stage私有parser、decimal上界／checked序號／nullable COUNT；CLI890／Python96／build0，六來源與两輪DB588／1470／40608、全13／16／15欄、SEQ、Bulk共同回滾及final review PASS。commit97897847b；目前7個完成、19待審、9wrapper候選，下一SIRD逐family。

[SIRD參與統計／國際合作／院系學位](sird-source/)：來源粒度／Shape4，College合法identity；privateparser／readonly QueryDTO／checked offset／三name限定NFKC，六sourcepins、全JSON／DB／schema逐欄／兩輪與actualBulk rollback／finalreview PASS。CLI963／Python109／build0；commit9c28cd398；目前10完成、16待審，下一論文／實習父子表。

後續oracle必須對repository pinned source identity（hash／sheet／range／header／transform／checksum），不接受工作目錄自述hash作唯一權威；lookup必須依各報表原SQL的排序／首列與blank fallback語意核對；原SQL無TOP1、ORDER或ACTIVE時不可自行加上；歷史DB損失例外必須限定原欄、原文、結果及次數，after不得沿用丟值例外。SIRD三P2及反例已修，詳oracle-review與test packet。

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

[學基庫休學](studb-suspension/)：27compiled15Assertred12controls、CLI1528/Python174/build0、wholeJSON631／兩輪1262全17欄／7actualnegative／獨立finalPASS；commit2f2e44c73，26完成、0待審。
