# StatStudent Normal／Graduate 獨立 closeout review

日期：2026-10-01。依 migration-batch-closeout 核目前34條selective staged paths與本批runtime、contract1.2.2、QA／red／architecture gates、source與DB evidence。只review，不修改runtime。

**Final verdict：PASS。無阻擋 findings。** 此PASS限共用StatStudent兩mode，本輪其他25學生pipeline的role／helper仍PENDING。

## 架構與實作

Apply每accepted source系所保留一RuledRow＋typed男女counts，Normal一組／Graduate三組；解析、subtotal驗證、UniversityCode、school／period lookup與原skip次序保留。Shape獨自形成source-major／group-major／Male→Female的2／6 target rows，包括零值、status／gender tokens、STAT／Grade0／County-。Prepare只做單plan／index／temporary key／audit，Commit既有port與transaction。不是flat target改名或copy來偽造boundary。

既有Seed七泛型role足以承接，無新engine／orchestrator。report-only ValueParser移Apply私有；Period QueryService＋materialized readonly DTO保留SQLliteral／parameters與QuerySingleOrDefault語意，resolver只做Trim與report-context error mapping。null／blank／padding／DB／duplicate與skip先後都有controls。HeaderMapBuilder保留有兩個presentation／structural consumers的必要性及既有aliases契約授權，無rowvalue／query／target能力，不能概括當業務旁路。

發現原非identity PK的跨mode／重跑缺陷後先amend／review／red再修：MSSQL RPT_SEQ用同transaction allocated SEQ_RPT hex key checked int-minus1、rejectnegative；JSON index不變，shared allocator／schema不改。原DLLNormal19284成功後GraduatePK0失敗、target與SEQ回滾19284有實證。DBcontinuous序號是明示correctness差異，未誤稱與舊batch-local DB序號全等價。checked上下限／zero／negative控制與實際Bulk rollback有覆蓋。

SC01只把infra DataModel STATUS／COUNT改nullable以對齊DDL／DataTable，CLASS已nullable；上游counts仍strict非負int、Shape status仍有效token。reflection有效red後fill，DBNull materialization control保持21欄。generic schema-probe只讀既有model／table型別，沒有加入runtime路徑。

## 獨立核對與驗收

Reviewer已核契約與QA先review、roles5red＋2controls、sequence5有效assertionred、schema2reflectionred，以及各次fresh架構gate先於fullgreen。fixture的編譯失敗不當red，漏校baseline與錯DB／duplicate fixture失敗都有記錄並重驗，沒有改runtime掩蓋。

final Roslyn26／182、semantic0errors與stage／rawgraphpins有效；Apply不造target、Shape造target且不parse／lookup、PeriodSQLexact、privateparser與Seed不變。已核完整CLI756（477／46／187／37／9）、Python84、build0 errors與SQL／secret hook檢查PASS，cached diffcheck通過。Linuxroot net48 hook沿SOP／COE例外，不宣稱legacyfullsolution或remoteCI。

Reviewer獨立核before plan及reference hashes；Normal與Graduate after的完整writePlan與before exact相同。另檢閱來源oracle並以read-only方式重跑對actualDB的完整驗證、禁止覆寫既有facts：真實normalized9642→19284、8606→51636，兩profiles重播兩轮141840，全部有序21欄值、keys1..141840、RptSeq0..141839、SEQ141840通過。獨立再將production DDL、model／DataTable probe及actualDB schema21欄逐項比較，name／type／length／nullability／order全PASS。

source numeric桶Normal男女523821／533540；Graduate男女124182／134498、Minor985／2005、DoubleMajor841／1430；完整逐列count相等也證明DB sums不變，來源零值505／33580保持。JSON省略Class僅按既有WhenWritingNull規則對應null，DBClass仍逐欄核null，沒有忽略必要欄位。

actualBulk CHECK失敗前後rows／SEQ／maxRptSeq均141840／141840／141839；actual duplicate period使Graduate8606個LookupUnavailable、零target／SEQ副作用。JSON before／after亦無DB副作用。149校source-derived snapshot完整覆蓋147Normal／148Graduate；原漏90target baseline只保留不合格歷史，不用來簽完整。

## 剩餘範圍

本次TierA是normalized來源到actualDB與actualsnapshot keys的驗證；source-derivedreference seed不提升為正式reference真實性。正式SQL／CITY／SYS_HEIP與缺HEDB来源仍依既有deferred事項新庫重播。既有int allocator的有限範圍保持，不能宣稱無限序號容量。

其餘25pipeline的SH／HP／query必要性仍依audit board逐family review；SOP1.19新增同表、nullable、coverage與驗收環境guards合理，不將此單slice PASS擴成全部學生架構已完成。
