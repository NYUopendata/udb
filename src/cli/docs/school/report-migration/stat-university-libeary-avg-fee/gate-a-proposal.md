# 校6契約審查草案

僅指定11410統計處原件 `近三年學校購買圖書資料費及其每生平均經費.xlsx`，SHA `0b5dda57e20dbb29efed93f02ab89a28a44c55eecd81345983c47b8c902a3d2f`。第一工作表「工作表4」147列×15欄，147校，學年度全114；完整來源、headers與10數值欄合計見[source facts](source-facts.json)。112/113年度及綜合workbook排除。

Legacy權威為`FrmStatUniversityLibearyAvgFee.cs`與`Public.cs`，不是校5的item展開。每校輸出一列，SEQ配置來源列數，原件147→147。首sheet、row1、第一實體全Blank列終止，cell-tail規則及Trim/PadLeft4、original path高教→技專→統計處最後覆蓋相同；無current/active/nonold篩選、無去重，重跑append。

動態headers依逐列YEAR－2→CURRENT、－3→NEARLY_1、－4→NEARLY_2。因此來源物理110、111、112欄分別寫NEARLY_2、NEARLY_1、CURRENT，YEAR仍114。近3學年度圖書經費之平均直接取來源，不以購買經費/學生數重算，不重新平均三年。

原legacy逐實體cell處理：YEAR欄更新狀態，school欄lookup後continue；其他cell在動態header比對前會解析目前YEAR。因此YEAR尚未出現就遇到metadata或numeric會失敗，不能先全列找year而改順序。沒有出現的numeric cell與未匹配的動態header保留model預設0；explicit blank若匹配numeric則parse失敗。本slice擬保留以上default/physical-order語意，不搬校5的23項完整guard。只對base YEAR/學校代碼header缺漏、重複、空batch及unsupported source shape做明示fail-closed guard；動態header不同不自行猜年份。

數值parser固定zh-TW並使用legacy明列styles AllowParentheses|AllowThousands|AllowDecimalPoint|AllowLeadingSign。7費用decimal後AwayFromZero 0位；3學生count用同styles int.Parse（`1.0`可，`1.5`不可），負數／括號保留。Trim只處理外圍，不加AllowTrailingSign/Exponent/Currency。numeric(18,0)越界於write前structured error；不能交DB默默裁切。

原件1617個numeric全部General整數，10欄皆無fractional，max243667823，無missing/blank/formula/merge。NPOI 2.7 zh-TW對全部numeric與G15顯示無差異（`/tmp/udb-school6-evidence/npoi-display.json`）；本輪來源numeric profile擬限已驗General Int32整數，與text cell decimal業務parse區分，不延伸宣稱任意double小數皆等價。RED以text cell涵蓋decimal .5/負half/千分位/括號及count .0規則。

查詢擬直接reuse校5 `IStatUniversityLibearyQueryService`及Dapper implementation，無變更既有shared v3。該port已精確parameterized Public RIGHT('00'+CAST(ID AS VARCHAR),4)、首筆key Trim、missing空、不加任何status條件。duplicate無ORDER BY不保證首筆。Graph明示existing port dependency，不新增重複query。D/E仍在校6新庫重新驗inactive/old/missing/duplicate。

ERD2026-02-12為21欄：YEAR int、7個nullable NUMERIC(18,0)、3學生數int NOT NULL、其他audit/keys NOT NULL，PK RPT_SEQ。identity未知，僅離線RPT_SEQ IDENTITY overlay。SQL schema guard核columns/types/precision18/scale0/nullability/PK/identity，SEQ＋bulk同transaction。JSON為零起RPT_SEQ與空business key，readonly reference query但零DB寫入。

七stage沿用existing executor，ReadSource materialize該query及每來源列clock yyyy/MM/dd HH:mm:ss；Rules動態映射/round、Shape一對一、Prepare21欄pure、Commit effect。AtomicSEQ、clock/reference預先materialize、manifest byte-copy與structured errors是明示核准候選差異。Gate B完整RED snapshot後才fill；D另提new loopback DB；E一JSON、兩輪no-reset與此來源真CHECK rollback/retry、原件逐21欄/10合計、root獨立review。
