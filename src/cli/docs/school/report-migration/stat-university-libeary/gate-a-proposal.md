# 校5契約審查草案

狀態：待 root Gate A，尚未建立 runtime/stub/驗收庫。

本輪僅涵蓋 [source-facts.json](source-facts.json) 的114學年度統計處原件，SHA256 `67cb1e77706bf4e5896e10f47fff3fae9376927b3d22ab35de85e92c046d3fc9`。第一工作表147列、28欄、23個數值項目，產生3,381列；147個不同學校碼、所有year=114。3,528個numeric皆General整數；NPOI 2.7 zh-TW整數顯示逐格核對無差異，最大count=13,951,165。沒有merge、formula、missing cell或blank cell。112/113年度與綜合workbook的校5sheet不在本輪驗收，亦不宣稱資料發布完成。

權威：`ImportExcel/OpenData/School/FrmStatUniversityLibeary.cs`、`ImportExcel/Public.cs`。Trim後學校碼PadLeft(4,0)，不截斷長碼。只第一sheet、首列標頭、第一個實體全Blank列終止；present cell依實體順序處理，cell blank且zero-based column > physical cell count終止。23個header→MIDEA見facts，非字典重排；每列同YEAR/UNIVERSITY_KEY展開。數值使用zh-TW Int32 integer parse（負數保留；小數、千分位、空白、溢位失敗）；不current filter、不去重；每次SQL重跑append。來源依original full path的高教→技專→統計處依序判斷，最後命中覆蓋，皆未命中為空字串。

參照採slice獨立parameterized query，保留Public：`RIGHT('00'+CAST(UNIVERSITY_ID AS VARCHAR),4)`比對，不加ACTIVE/IS_OLD/current條件、首筆key Trim，缺項空字串。重複match無ORDER BY，首筆本身不穩定；不自行加入排序或ambiguous拒絕。不得套shared v3的active/nonold/QuerySingle規則。離線reference全部標synthetic，SQL測試要含inactive/old及duplicate/missing，證明沒有偷偷過濾。

序號legacy先配置「首筆項目數 × 來源列數」，再遍歷各列實際item，異質缺格可能配多或配少。擬將本輪profile限為23個完整項目的每列：header必須含所有23項+year+school ID、每列必要cell皆存在（無補0），缺格/空batch/異質項目數於配置前structured error；這是明示的fail-closed技術變更，不能宣稱保留異質輸入的legacy成功／例外副作用。相同完整來源首筆23×147等於actual3381。

schema依歷史ERD2026-02-12：13欄、YEAR/COUNT/int、MIDEA varchar100 nullable、COUNT nullable，其餘NOT NULL、PK(RPT_SEQ)。沒有現行identity權威，採RPT_SEQ DB-owned identity離線overlay；不改其他欄型別/nullability。SQL先guard columns/type/length/nullability/PK/identity。SEQ_RPT與bulk同transaction為核准候選技術差異，業務key為hex12，失敗須rollback SEQ與rows，identity空號可接受。JSON欄位序相同、RPT_SEQ零起placeholder及空key，不配置SEQ/不写DB。

七stage沿用TrackedPipelineExecutor；ReadSource materialize slice key lookup及每列每item clock；Validate/Rules/Shape/Prepare/ProjectResult pure，Commit effect。原legacy每item GetSysDateTime，擬ReadSource每個已識別item分別capture local yyyy/MM/dd HH:mm:ss，不能每學校只取一次後宣稱等價。YEAR依int schema使用Int32 parse；不以首列year覆蓋其他列。

來源先byte-copy＋manifest original/output SHA/path且拒絕symlink，保留physical cells；只接受驗證過的General Int32 numeric，unsupported format/formula/merge有structured error。舊吞例外改明示失敗。純階段不查DB、clock或I/O。

Gate B涵蓋23映射與順序、PadLeft/long ID、data source覆蓋、firstsheet/blank終止、每項clock、Int32錯誤/負數、缺格/異質批次guard、no dedup/no current、SQL query原義、13欄/defaults/schema/transaction、manifest與JSON。有效RED保留stub/test snapshot和SHA、build、discovery、完整log/exit/TRX，root review後才fill。Gate D另外送全新loopback container/database bootstrap；Gate E原件JSON及SQL逐13欄/23count合計、兩輪no-reset及真CHECK rollback/retry/root獨立oracle。
