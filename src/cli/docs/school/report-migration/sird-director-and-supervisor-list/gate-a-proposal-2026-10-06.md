# 校13 Gate A：董事／監察人名單與任期

狀態：待 root 核可；本文件與來源調查尚非新 runtime 契約，不進 stub／實作。校12已獨立提交282c5f97e5、隔離庫exact容器exited保留，本組是新的scope。

## 來源與 grain

選114第三次兩份10欄flat原件，皆無merged/formula，第一實體sheet：

| 原件 | sheet | 來源列 | 四角色保留 | 排除角色列 | 學校 |
|---|---|---:|---:|---:|---:|
| 高教/第三次/校務類/114-高教校13.私立學校董事、監察人名單及其任期資訊.xlsx | 工作表1 | 623 | 623 | 0 | 42 |
| 技專/第三次/校務類/114-技專校13.私立學校董事、監察人名單及其任期資訊.xlsx | 工作表2 | 727 | 689 | 38 | 58 |

絕對路徑與SHA在[source facts](source-facts-2026-10-06.json)；全114年、100學校union。來源grain為一人一角色任期列，非校級aggregate；原件保source順序、不dedup、不依姓名合併。高教role董事519／監察人58／董事長42／公益監察人4。技專保董事570／董事長58／監察人59／公益監察人2；秘書32／其他3／顧問3共38列，必須先lookup/date/validation才排除。第一次、第二次與任期異常名單只列inventory，不與第三次合併。

採byte-copy及manifest雙SHA與bytes一致，分類以original完整path，高教→HEDB、技專→TVEDB、統計處→STAT獨立判斷last wins；專任／兼任只legacy未使用Regular不映射。選定全部13500資料cells均為文字`@`，20headers為文字General，XML numeric0。真NPOI2.7.0在zh-TW對13520cells逐一比對openpyxl全部一致，不以推測日期format替代formatter。

NPOI styled numeric獨立probe證明45946在General為45946、yyyy/mm/dd為2025/10/16、m/d/yy為10/16/25。核准profile先只接受文字及numeric General（不使用styled日期自動轉换）；styled numeric、formula、merged、任意sheet override須另外核可，不能因年份或header猜日期。來源不改、讀第一實體sheet、全空physicalrow停止、legacyblank超physicalcount停止保留。

## Legacy authority 與順序

`FrmSirdDirectorAndSupervisorList.cs` → `DirectorAndSupervisorReport.AddDataRow` → `CreateDirectorAndSupervisorCommandHandler` → `DirectorAndSupervisorValidation.Validate` → 保留四角色 → `BatchInsertDirectorAndSupervisorCommandHandler`。

1. 各cell文字Trim，學校碼PadLeft(4,'0')；Period只有讀到本屆屆數cell且空值時改`-`。提案要求10個表頭唯一、各必要cell存在，拒缺欄而不創造Period／日期／姓名。
2. 逐source row先查 `_university.Find(id)`預設current：legacyquery在SQL ACTIVE Y、join OPENDATA_B_SBRD_UNIVERSITY_MTL及兩個combo表，ORDER BY UNIVERSITY_ID；C#以ID精確相等、State?.ToUpper().Trim()==CURRENT、IsOld false取first。missing為null再取UniversityKey會失敗，提案為結構化ReferenceNotFound，不能默認空key。不得沿校12unfiltered Public，也不能沿shared query缺CURRENT的lookup。
3. 提案專用query以同legacy joined snapshot（含IsOld CASE）查回，C#同順序exact ID/current/old first匹配並保rawkey；不改shared v3或把current名單合併成其他政策。快照在effect stage首次查詢時讀一次，selected與38filtered rows都走lookup。
4. 職稱只轉董事長→Chairman、董事→Director、監察人→Controller、公益監察人→PublicController，其餘保raw，等validation後才filter；英文四canonical值也同legacy保留。性別只男→Male／女→Female，其餘raw。
5. 日期照原Date.cs及RegularExpressPattern.cs，優先exact五位數OADate，再ADregex擷取，再ROCregex命中硬Substring(0,3)/(3,2)/(5,2)，最後`至法人清算完結日止`。不得改成寬鬆DateTime.TryParse或修正ROC bug。探針直接編譯未改legacy兩檔：1140101→2025/01/01、114/01/01→2025//0/1/；99/1/1→FormatException、990101→ArgumentOutOfRangeException；2025/02/31保原無效曆日；2025/01/10 trailing→2025/01/10，2025/01/01 trailing→NoDate。原輸出／例外均須B測試。
6. Validate先`int.Parse(Year)+1911`組該年10/15anchor，可能丟例外；不要新增positive ROC year rule。CorporateName空有Errors但回傳被忽略，gender/date/range只Console diagnostics，不能改blocking。技專來源8個begin早於anchor-4year、6個anchor不在(begin,end]仍保留／或按role過濾，不因診斷拒絕。提案以單獨nonblocking diagnostics在outcome保存，不污染success Issues；Yearanchor/date例外仍failstop。整本source row先後lookup→date→validation→rolefilter，保持被filter列的失敗優先序。
7. legacy YEAR DataTable為int、ERD卻NVARCHAR12：保raw Year做anchor後，在target plan對retained rows以Int32 canonical decimal字串映射；不把來源年度規範成正整數、也不輸出leadingzeros。來源114沒有歧義。TRX_DATE每成功workbook一次local clock、serial1／HAVE_DATA Y／ACTIVE N／Robot1。

## Schema／交易提案（需核可的差異）

ERD `SIRD_DIRECTOR_AND_SUPERVISOR_LIST`18col、PK僅RPT_SEQ、NAME唯一nullable，實際三個int與其餘15個NVARCHAR；YEAR NVARCHAR12、PERIOD NVARCHAR3、姓名/法人/日期NVARCHAR100，長度核對以UTF16 byte metadata為準。正式identity無證據，不主張已驗。不得沿校12每批0-based寫nonidentity單PK。

建議採已核校8／9模式的離線nonidentity overlay：JSON17個plan欄不含runtime日期、含preview本地RptSeq；SQL配置shared SEQ_RPT keys後RPT_SEQ=hexkey−1，保0..Int32.Max及末key000080000000；下次NOW negative拒絕，不改sharedallocator。這是明示的RPT_SEQ target技術差異，不能稱legacy自增等價；正式identity之後另驗。另一選項是identity overlay，但目前ERD沒有identity權威，不建議默設。

MSSQL非preview→exact18col/name/type/byte-length/nullability/nonidentity/單PK（NVARCHAR不套CP950 varchar guard）→SEQ UPDLOCK long current/capacity→existingbusinesskeys與RPT_SEQ一致性及readiness→allocated exact contiguouslegalkeys→完整DataTable materialize→一次bulk／commit；不repair/reset。Persisted rows應滿足RPT_SEQ=decodedkey−1，NOW至少maxdecodedkey；invalid businesskey/不一致/序號落後拒絕；此範圍1..2147483648與terminal保持既有allocator。

把legacy SEQ獨立SaveChanges和bulk改成同transaction，真CHECK失敗則兩者全回滾。完整輸入行結構限制、結構化失敗、nonblocking diagnostics投影及技術流水號差異，皆先列契約，不偷偷改職稱filter或日期範圍。

## Pipeline／驗收入口

沿7roles：ReadSource Effect（manifest/physicalcells）、Validate Pure（完整結構）、ApplyBusinessRules Effect（逐row lookup/date/year diagnostic/filter）、ShapeTarget Pure（retained source-order）、PrepareWrite Pure（auditdefaults/17plan）、Commit Effect、ProjectResult Pure。新sliceB必須編譯stub＋有效assertionRED；無historicalremediation。契約／Expected在root A核可後才落地鎖定。

D另新loopback庫，由source實算100school synthetic current refs；不需RPTmaster，schema／PK／identity／Unicode前後。原件→bytecopy→JSON17→SQL18逐欄、source623/727及retained623/689與role/gender counts、每profile兩輪noreset、各晚列真CHECK rollback/retry、單batch clock、businesskey與rptseq，全舊rows/SEQ/sentinel不變。Root另寫独立source oracle；正式schema/reference/其他批次未驗。不push、不連正式DB。
