# StatStudent Normal／Graduate role Contract／QA review

日期：2026-10-01。範圍：兩份contract 1.2.0 amendment與audit/stat-student/contract-qa；只review，不修改runtime。

**Contract／QA verdict：PASS，可正式 valid-red。** 必要相容性controls已在QA packet補明，typed CountKind與Shape-only persisted status已明載。不需要新增engine或跨stage public業務helper。填充前仍須取得下述完整且覆蓋一致的before baseline；此PASS不把缺校的初次baseline簽完整。

## 填充前必要QA

- **保留skip與lookup／parse的先後順序。** 現行Graduate先讀必填cell、year／semester／school lookup，再period lookup與department／dns／level，才判level=7 skip；numeric parse在此之後。應加入level7＋missing period仍`PeriodLookupNotFound`的control，以及有效period＋bad numeric仍skip的control，避免把filter提前而吞掉既有lookup錯誤。unknown school同樣保留讀必填欄→school lookup→skip→後續parse的原本順序；不因source-grain重構而提前解析原本會skip的nonblank壞數值。
- **Period adapter語意具體覆蓋。** null／blank DTO key→`PeriodLookupNotFound`；padding key→Trim；query service DB exception與`QuerySingleOrDefault` duplicate→`PeriodLookupUnavailable`，保留SourceRowNumber與Semester field。SQL仍只有SYS_B_PERIOD的YEAR／SEMESTER等值條件與原參數，不能新增TOP、ORDER BY、ACTIVE或改first/list結果政策。可用adapter unit exception cases與semantic SQL guard核對，完整來源DB驗收另提供真實provider證據。

## 已核准的職責方向

Apply每個accepted source row只形成一個RuledRow，包含已解析／驗證／lookup的department business values及Normal一組或Graduate三組男女counts。保留subtotal驗證、UniversityCode、period／school語意與seven-year filter。分類應是typed business kind，不把persisted status／gender token或Grade0／County-預設藏入rules DTO。

Shape依source-major／group-major／Male→Female展2／6個target rows，保留全部零值；在這裡決定Normal／Graduate／MinorGraduate／DoubleMajorGraduate tokens、STAT、Grade0與County-及真正target欄位projection。Prepare只把target做single write-plan、index／temporary key／audit映射。既有21欄write plan與最終數值／row order不變；中間Apply output与Shape input改accepted source count是事前明載的合理observable trace變更。

report-only ValueParser只在此rules stage使用，沒有其他production consumer或直接parser tests，收為stage私有parsing能力有依據。target constants應歸Shape而非繼續留在rules parser。technical反例用reflection檢查舊public入口與constructor／dependency，先成功編譯再red，不以刪型別造成compile-error冒充red。

Period resolver把Dapper查詢搬到QueryService/interface＋materialized readonly DTO，resolver保留report-specific error mapping，符合既有SOP的query／business邊界；不得用這次搬移新增共用lookup engine或未授權cache。QueryService不parse workbook、不認識source row，也不產target。

## QA與驗收界線

Rules unit直接檢驗source-grain與typed pairs、filter／lookup／subtotal／numeric錯誤；Shape直接用已ruled不同校／department／groups的fixture驗完整2／6序列與零值，避免用Importer通過掩蓋錯stage。舊target assertions移Shape後仍保留Apply業務guard；integration核中間trace正確、late-row fail-stop／single plan／一次Commit。

兩真實profiles before JSON必須在runtime填充前完成並pin raw／normalized／request／reference snapshot。after比較完整有序write-plan所有欄位、無numeric tolerance；JSON DB／SEQ無副作用。改動有資料角色與query adapter，不能套EF01 metadata-only豁免。

freshRoslyn先核Apply不構造target、Shape不parse／lookup、resolver僅依QueryService／DTO及SQL原樣；再fullgreen／build與隔離DB21欄、numeric桶／key／SEQ、two-runs與actual failed-Bulk joint rollback。使用sqlcmd須明確DB_NAME並驗證實際DB_NAME()，防驗错庫；derived companion仍是既有view，不新增raw importer。正式reference與既有缺source狀態不升格。

此review不代表SH01／HP01／QR01已實作或完整closeout；需要後續valid-red、填充、freshscan與真實acceptance的第二人final review。

Focused複審：packet已補level7 missing-period／valid-period bad-numeric、unknown-school missing-required／bad-numeric的原先順序，以及period null／blank／padding／duplicate／DB-error映射與sourceRow／field。這些舊行為通過的案例明確標compatibility controls，不冒稱red。

初次Graduate baseline的147校seed少涵蓋來源148校，少90target rows；packet已記不合格，改來源衍生完整school seed後重跑before、另記actual reference coverage。before／after必須使用同一完整seed／request／source，不能把漏校baseline與完整seed after比較，也不能改runtime unknownschool-skip來彌補驗收fixture問題。此baseline gate必須在填充前完成。

## RPT_SEQ 非 identity PK 的 correctness 修正方案

填充後發現原SQL persistence使用每個write plan的local RptSeq，production DDL卻是非identity PK(RPT_SEQ)；Normal／Graduate共用同表，第二批會碰撞。reviewer直接核SQL persistence與ERD，確認此缺陷存在，原contract「placeholder或production可能identity」不足以描述已知實際schema。

**方案批准：沿用同一transaction已取得的SEQ_RPT business key，其正整數值減1作MSSQL RPT_SEQ。** 不新增sequence、helper、query或engine。這與近期reviewed slices一致，allocator既有UPDLOCK／ROWLOCK及context transaction提供key序列化；相較private ReadNext MAX+offset，不需要额外target讀取，也避免MAX讀取與並行writer的競態。Prepare／JSON仍保留local deterministic index，不搬sequence配置出Commit。

兩份contract需先amend：明示真實非identity PK與legacy localreset collision、JSON不變／MSSQL continuous的唯一新增correctness差異。before／after全部numeric／business fields與JSON plan保持exact；DB RptSeq只按新allocator規則驗證，不能同時宣稱DB與舊local-reset行為全等價。此修正應另記root cause與有效red，不混成無observable change的role-only修正。

QA要求：原beforeDLL在隔離真實DDL的Normal成功後，Graduate遇PK失敗，target與SEQ共同rollback；修正後Normal→Graduate→Normal→Graduate全部成功，驗21欄／各mode counts與numeric buckets、unique business keys、全局continuous RptSeq及SEQ，並實際強制Bulk失敗共同rollback。包含先Graduate再Normal的相容性可由對應unit／integration補充；兩mode不得各自重置索引。

新庫bootstrap初始SEQ須與既有target max一致或不小於已使用key範圍；舊資料max超過allocator狀態時列migration gate，不以MAX query自動修資料。既有shared allocator用int，仍有有限範圍；report內checked hex-minus1與非負RptSeq guard可避免silent wrap並在同transaction失敗回滾，不藉此批擴改shared allocator或宣稱無限容量。

本附錄批准設計選擇與必要QA；實際contract amendment／red evidence仍須核對後才能填這項SQL persistence修正，freshRoslyn與fullgreen應在最終runtime變更後重跑。

### Focused amendment／QA verdict

**Contract／QA PASS，可正式執行SQL persistence的有效red後填充。** 兩份contract 1.2.1已取代conditional-identity敘述，明載allocated SEQ_RPT key checked int-minus1／rejectnegative、JSONlocalindex、唯一新增DBcontinuous差異、same-transaction rollback與bootstrap不自動MAX repair。reviewer核`before-db-failure.json`及原DLL真實DBlog：Normal9642→19284成功，Graduate8606在PK value0失敗／prepared0，actual DB／SEQ保持19284，屬實際缺陷證據，不是缺seed或錯DB。

key101→RptSeq100而plan index0的新增unit assertion能直接捕捉原SQL mapping錯誤，應在未改SQL runtime前成功編譯再red。checked／negative拒絕是本次contract明載守則，應另author allocated key0、0x80000000／0x80000001無Bulk／無Commit，以及合法int上限的control，防新實作默默wrap；不擴改shared allocator。這些檢查納入最終green與review，不能只宣告有bounds而未測。

Full before JSON兩profiles以同一149校reference取得19284／51636的完整baseline，後續after需pin同一source／request／reference並驗fullwriteplan；先前漏90target的baseline只保留失敗歷史。新的SQL差異在DBcontinuity規則驗證，不改numeric或JSON比較規則。兩contract旧acceptance sign-off仍只代表舊單次驗收，不能引用來取代本次重複匯入／rollback gate。

## 實作後架構 gate review

**Architecture gate：PASS，可進fullgreen與真實acceptance。** 此判定不是fullcloseout PASS。

Reviewer核最終fresh Roslyn facts與實檔：26／182、無semantic diagnostics，stage SHA與final raw graph SHA有效。Apply僅形成source-grain RuledRow／typed GenderCounts，無StatStudentStatisticsRow construction；Shape才形成target Row，沒有numeric parser或lookup；Prepare只造write plan／write rows。原Seed七泛型role接線與executor保持，現有設計足以承接兩mode，不需要新engine或orchestrator。

report-only ValueParser已收為Apply stage私有methods；Shape私有Target只做target欄位projection與status／gender/defaults。Query resolver改依IStatStudentStatisticsPeriodQueryService，QueryService返回materialized record DTO、保留原QuerySingleOrDefault SQL／parameters，resolver保留source-context error mapping，沒有SQL／workbook／target能力互相混入。

SQL persistence唯一新增序號責任仍在Commit的既有adapter：同context分配SEQ_RPT後checked long-hex→int-minus1、拒絕negative，再Bulk／Commit。無target MAX helper或額外allocator。正式sequence approved-red log確認5個有效assertion failures；先前params fixture compile失敗沒有被算red。最終bounded conversion與實際交易結果仍待fullgreen／acceptance證明。

### HeaderMapBuilder disposition：保留

直接核其TryBuild、ContainsAllRequiredHeaders、CountKnownHeaders及私有Internal：只將header aliases／required fields映射為index、辨識Normal／Graduate presentation profile與structural issues，不讀data cells、不numeric parse、不lookup、不造target／write plan。WorksheetReader需要header recognizer定位presentation，Validate需要同一aliases驗結構；保留單一結構規則避免兩份header定義漂移，具有真實跨consumer必要性。

既有兩contract的header_aliases、required columns與mode-selection行為已授權此能力，現在helper disposition補明其範圍與理由即可保留既有public static API，不必為了形式改private或增新generic helper。這不是跨role業務parser旁路；未來若加入rowvalue parsing／lookup／target建構或stage編排，須重新審授權與邊界，不能引用本次保留判定概括放行。

## DataModel nullable schema alignment 方案

Reviewer直接核production DDL：STATUS VARCHAR(35)、COUNT INT沒有NOT NULL；DataTable也用OptionalString／OptionalColumn且AllowDBNull=true，原DataModel卻為string／int。**批准只將infra DataModel的STATUS改string?、COUNT改int?以忠實schema。** CLASS本来已nullable，其他欄位不放寬。

此修正不改來源optional政策：Apply numeric仍strict非負int、target counts仍int、Shape status仍有效非空token；由target映入infra nullable container時仍傳原值，不能把invalid／blank改成null。contract 1.2.2先明載此scope與production alignment，兩個reflection nullability assertions成功編譯後有效red，再填充與重新freshscan／fullgreen／21欄probe及source parity。上方stage gate PASS不代表新增schema修正或本批fullcloseout已完成。

Focused SC01 Contract／QA **PASS，可正式red後fill。** 已核兩份contract 1.2.2的schema_alignment block與QA packet：authority為production DDL／existing DataTable，僅改persistence STATUS／COUNT nullable，CLASS已正確，上游strict政策與columnorder／DB schema不改。兩個theory cases先assert DataTable AllowDBNull，再以NullabilityInfoContext觀察實際model property，能成功編譯並辨識原nonnullable缺口；不是透過改schema來迎合model。任意具名model／DataTable的schema-probe擴充限read-only驗證工具，不介入runtime或pipeline編排；最終仍須全21欄而非只這兩欄的probe／DDL／actualDB比對。

SC01填充後focused architecture gate **PASS，可續fullgreen／真實acceptance**。已核正式schema-red兩reflection failures、model diff僅STATUS string?／COUNT int?、DBNull materialization control涵蓋STATUS／COUNT／CLASS。最後`student-stat-role-schema-raw.json`／stage SHA pins有效，26／182、semantic diagnostics空、PeriodSQLexact與private-parser移除不變；SC01沒有改stage grain、target construction、Seed或Commit能力位置。本判定仍不是fullcloseout。
