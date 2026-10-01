# SIRD 學生助學措施匯入

Version: 0.1.0；2026-10-01；status: acceptance-complete。

正式114提供來源的年度欄為113，不以目錄114推成114年度。source是技專第三次校務類的原始flat明細，303列；result.xlsx為衍生檔不作本批SSOT。

七階段：ReadSource讀指定sheet → Validate表頭／空資料 → ApplyBusinessRules每source列解析、kind映射、校鍵／period鍵lookup，產出typed ruled row → ShapeTarget全male後全female（legacy順序）→ PrepareWrite一次建立plan → Commit單一transaction、SEQ_RPT配置、RPT_SEQ連續 → ProjectResult。

既有OpenXmlWorksheetReader可讀本flat格式；使用既有泛型reader/stage與interface組合，沒有新增execution engine或跨角色公開helper。新增該slice型別與QueryService實作屬既有設計可行解。

legacy A/E/B/F/C/D依exact名稱映射，其餘名稱原樣傳遞；例如「校內住宿優惠」不擅自改成D。總和C欄只供來源verification、不寫入target。有效數值維持int input語意；legacy數值欄為int field，單一cell parse失敗時保留0，其他cell仍繼續解析；新實作以TryParse明確表達既有預設語意並測試，不無聲修成strict fail-stop。

YEAR與學期可每列lookup；若未來不同period共存，須各列對應各自period，而非默用first row。此來源只有113/1。原legacy固定first-period屬已知缺陷；本批不得無聲增加mixed-period支援，Validate拒絕mixed-period並留下錯誤。

schema HEIP production-DDL，16欄；audit字段固定HAVE_DATA=Y、ACTIVE=N、Robot/1、runtime varchar(19)。來源blank／invalid numeric值依legacy預設0；空字串measure kinds原樣保留。

TVEDB303→606兩輪1212完整驗收與final第二人review PASS；[packet](../../student/report-migration/student-sird-assistances-for-student/acceptance-evidence.md)。HEDB真實來源尚未驗收，不能把本scope拓成雙來源完整closeout。主檔查詢維持legacy ACTIVE/year/semester無排序first key；多active keys的既有不確定性保留，無新增排序政策。
