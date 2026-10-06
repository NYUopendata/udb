# SIRD 學生助學措施匯入

現行契約 0.4 及核准差異見[修訂契約](../../school/report-migration/sird-assistances-for-student/correction-contract-2026-10-06.md)；來源 A／非 A 分流、系所學制明細聚合、HEDB／TVEDB sector、D alias、正式 identity／unique constraint 與重複拒絕是現行行為。[本次四來源驗收](../../school/report-migration/sird-assistances-for-student/correction-acceptance-2026-10-06.md)取代舊三來源 nonidentity append 結論。

以下 0.2／0.3 敘述均為歷史資料，不作目前行為契約。
Version: 0.2.0；2026-10-01；status: acceptance-complete。

正式114提供來源的年度欄為113，不以目錄114推成114年度。source是技專第三次校務類的原始flat明細，303列；result.xlsx為衍生檔不作本批SSOT。

七階段：ReadSource讀指定sheet → Validate表頭／空資料 → ApplyBusinessRules每source列解析、kind映射、校鍵／period鍵lookup，產出typed ruled row → ShapeTarget全male後全female（legacy順序）→ PrepareWrite一次建立plan → Commit單一transaction、SEQ_RPT配置、RPT_SEQ連續 → ProjectResult。

既有OpenXmlWorksheetReader可讀本flat格式；使用既有泛型reader/stage與interface組合，沒有新增execution engine或跨角色公開helper。新增該slice型別與QueryService實作屬既有設計可行解。

legacy A/E/B/F/C/D依exact名稱映射，其餘名稱原樣傳遞；例如「校內住宿優惠」不擅自改成D。總和C欄只供來源verification、不寫入target。有效數值維持int input語意；legacy數值欄為int field，單一cell parse失敗時保留0，其他cell仍繼續解析；新實作以TryParse明確表達既有預設語意並測試，不無聲修成strict fail-stop。

YEAR與學期可每列lookup；若未來不同period共存，須各列對應各自period，而非默用first row。此來源只有113/1。原legacy固定first-period屬已知缺陷；本批不得無聲增加mixed-period支援，ApplyBusinessRules在任何lookup之前拒絕mixed-period並留下錯誤。

schema HEIP production-DDL，16欄；audit字段固定HAVE_DATA=Y、ACTIVE=N、Robot/1、runtime varchar(19)。來源blank／invalid numeric值依legacy預設0；空字串measure kinds原樣保留。

TVEDB303→606兩輪1212完整驗收與final第二人review PASS；[packet](../../student/report-migration/student-sird-assistances-for-student/acceptance-evidence.md)。HEDB真實來源尚未驗收，不能把本scope拓成雙來源完整closeout。主檔查詢維持legacy ACTIVE/year/semester無排序first key；多active keys的既有不確定性保留，無新增排序政策。


2026-10-02角色修訂：Validate只檢查表頭、空資料與必要cell位置；年度正值、學期正規化及單一期間判斷是業務規則，移至Apply最前私有函式。結構完整時，保持所有列InvalidPeriod／MixedPeriod原code、row、field、aggregation；遇到錯誤不先查詢或進Shape。原generic Seed／七stage及readonly QueryService維持，沒有新public helper；Shape男女展列、Prepare技術欄位與numeric逐欄fallback完全不改。

Commit原SEQ_RPT同transaction keys轉RPT_SEQ：先Int64減1，再checked Int32及非負guard；key1..2147483648合法，key0／超上界在完整DataTable建立時首次Bulk前失敗。既有NOW_VALUE須大於target MAX RPT_SEQ，本批隔離空表SEQ0，正式接續需事先對照；沒有MAX query／自動修復。兩輪真實303×2來源與完整16欄、schema、SEQ及實際Bulk／missing校／missingMaster／lookup unavailable回滾，重新驗收後才關閉本輪。

七階段fail-stop例外：同一來源同時有period業務錯誤及MissingCell，Validate只回結構錯誤、不執行Rules、不跨stage合併period錯誤；舊Validate會混合收集兩者。本批明示改成結構先停止，未增加多階段聚合引擎。
