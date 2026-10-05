# 校12學雜費減免Gate A候選

此為校12 `MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION`，不是校1-2學雜費標準。尚無既有CLI或契約，本文件待root裁定後才落正式contract／Expected及B stub；目前沒有實作。

## 來源與粒度

[source facts](source-facts-2026-10-06.json) 已唯讀核完整Excel／XML numeric parity：

| Profile | 第一工作表 | 來源 | 期間 | 目標 |
| --- | --- | --- | --- | --- |
| HEDB | 工作表2 | 教育部／高教司校12-學雜費減免人數數據.xlsx，144列9欄 | 113/1及113/2各72列 | 720列 |
| TVEDB | 工作表1 | 教育部／技職司校12-技專學雜費減免人數數據.xlsx，146列11欄 | 113/1及113/2各73列 | 730列 |

兩來源都是73校、學校／年度／學期grain無重複。高教1195只上期、1085只下期，保持原碼與各自period，不合併或補另一學期；技專唯一numeric學校碼1291為General、已4碼，不補碼。1450個count全Int32 numeric General，無blank/formula/merged；高教五項總數12436/11310/29223/2201/20181，技專20134/20268/31096/8671/12439。

高教第二個sheet工作表1為285列性別／金額明細，獨立按原period/school彙算五count與第一sheet144列全部一致；只作來源佐證，不於runtime重算／匯入。技專原始資料與第二階段兩份(2階)檔第一sheet是學校清單，校12sheet含多列表頭和146subtotal公式，排除runtime；原始資料檔146列的識別及五count逐欄與既有flat一致，既有flat上／下→1／2不是本輪新轉換。

Normalization提案：standalone byte-copy manifest，保原整本檔案、第一sheet與所有實體cell／順序，禁止原件/output/manifest覆寫或symlink。CLI要求manifest與兩SHA及byte-identical核實；只第一worksheet、不開第二sheet選項。不做本輪aggregate、header改名、補零或period推導。

## Legacy行為與候選契約

Initial以完整原件path依次高教→HEDB、技專→TVEDB、統計處→STAT、會計處→ACCOUNTING。教育部只設定未使用YearType=MOE，不覆写DataSource。因此本輪HEDB與TVEDB，不沿校10MOE。

五項按來源實體cell順序映射，不按字典排序：低收入戶學生人數→Low-Income；中低收入戶學生人數→Middle-low-Income；身心障礙學生及身心障礙人士子女人數→Disability；特殊境遇家庭之子女人數→SpecialSituation；原住民學生人數→Native。來源列順序優先、每列依其cell順序展列。signed Int32 int.Parse語意，負值保留；blank、千分字串、小數、非數值、overflow皆fail-stop，不沿校10/11逐格TryParse0。

本輪僅完整五kind profiles，缺任一kind header或實體cell明確拒絕，不猜或補零。這比legacy缺cell時可能只加部分kind、卻按firstrow kind數配置SEQ更嚴格，是待核範圍限制；不宣稱支援任意缺欄來源。重複header、缺年度／學期／學校碼及全空資料亦拒絕。保全空physical row終止與legacy blank-cell超過physical-count時中止cell scan；若因此缺五kind則結構拒絕。

Year/Semester保原trim字串，不上／下轉換、不新增positive year或單期限制。legacy Execute對distinct raw year+semester各查master；本輪同workbook混113/1+2合法，逐row沿原period鍵，整本仍只有一plan/transaction。Public.GetUniversityKey是RIGHT('00'+CAST(ID AS VARCHAR),4)=原trim碼、無ACTIVE/OLD/CURRENT條件、無排序首筆、key.Trim、missing空字串；不套shared v3／UniversityCode padding。Public.GetRptMstKey是ACTIVE Y/year/semester、無排序首筆、missing空字串，原return不Trim。以sheet-specific parameterized query port保持，lookup例外結構化fail-stop。

## 七階段候選

沿既有TrackedPipelineExecutor；不新增執行引擎。

- ReadSource Effect：驗manifest／兩SHA／byte-copy、原path分類、第一sheet實體cell/display讀取；numeric僅支援已驗General格式，不把numeric解析錯誤改零。
- Validate Pure：獨立檢header uniqueness、年度／學期／學校碼與完整五kind的實體位置、非空資料；不做period業務限制。
- ApplyBusinessRules Effect：先逐cell嚴格Int32解析所有rows，再經readonly query port做原學校lookup及distinct period lookup，產每source row一typed ruled row及ordered五kind。此明示Effect候選，避免把lookup藏在Pure role；與legacy交錯lookup/parse的混合錯誤優先序有差異：先結構、再所有count、再reference，須root核可。
- ShapeTarget Pure：每source列的ordered五kind展五target，不重新parse、lookup或排序。
- PrepareWrite Pure：一workbook一plan、RPT_SEQ本批0起、JSON placeholder key與audit預設；JSON12plan欄，不含runtime TRX_DATE。
- Commit Effect：JSON無DB寫；SQL同transaction guard→SEQ配置→完整DataTable→一次bulk/commit。每output row injected local clock產yyyy/MM/dd HH:mm:ss，保持legacy逐輸出列GetSysDateTime模式。
- ProjectResult Pure：成功／錯誤、筆數、stage traces，不做業務或SQL。

## Schema、序號與交易候選

ERD13欄，仅COUNT nullable，KIND varchar50，其餘varchar長度照ERD；PK為(RPT_SEQ, FEES_EXEMPTION_KEY, FEES_EXEMPTION_SERIAL_KEY)三欄。legacy DataTable.AutoIncrement每批RPT_SEQ=0..N-1；本輪非identity離線profile照此，連續匯入允许重複RPT_SEQ、以新業務key區分，不沿校10/11hex−1。正式identity未查證；原SqlBulkCopy KeepNulls沒有KeepIdentity，無法由程式確定正式metadata。

adapter guard候選：explicit MSSQL/nonpreview→同transaction驗13欄type/length/nullability/nonidentity/三欄PK與CP950→UPDLOCK讀SEQ_RPT→existing allocator Int32 domain/capacity→同目標業務key完整性/readiness→配置數、配置值→完整DataTable→Bulk/Commit。不得用MAX(RPT_SEQ)判global seq，也不自動修復SYS_SEQ。

已存FEES_EXEMPTION_KEY需12hex且解碼為1..2147483648；不可解析、0、超界明確停止。NOW_VALUE需大於等於此table現存businesskey數值MAX（空表0），否則下一配置可能撞key，拒絕，不跳到MAX。配置結果需12hex、數量與plan相同、批內唯一、連續值恰為checked長整數current+1..current+count，且不與舊key重疊。既有allocator NOW合法0..2147483647，long容量current+count≤2147483648；允許末key000080000000，原int++後NOW=-2147483648，下批SequenceExhausted，保allocator不改。RPT_SEQ本批索引不参与global sequence推算。

Legacy GetsysKey原獨立SaveChanges與Bulk不在同transaction；新寫入SEQ與資料一體rollback是明示修正。legacy firstrow-kindcount allocation改以實際完整plan rowcount，核准完整五kind來源本來同值。JSON查詢僅指新loopback references、不得寫SQL。

## 後續Gate候選

A核可後先contract與Expected鎖定；B新的可編譯stub／完整test IDs/SHA/build0/discovery0/log/exit/TRX有效assertion RED。此為新slice，不拿校10/11歷史補救替代。

C全suite與真Roslyn對鎖定七stage。D新loopback庫與synthetic146校union及兩period113/1、113/2（union實數待render再次核對），只00/01/02/03/90。nonidentity三欄PK明示，預置獨立sentinel businesskey1/NOW1；兩來源各JSON零寫入、720/730兩輪no-reset，確認每batchRPT_SEQ都從0而businesskey持續；各profile在第二period晚列真CHECK失敗驗整本第一period也rollback，再retry。source所有欄／JSON12／SQL13（含perrow clock）及五kind/period sums、schema/PK/refs/sentinel需root獨立覆核後再scoped commit。不push、不正式連線。
