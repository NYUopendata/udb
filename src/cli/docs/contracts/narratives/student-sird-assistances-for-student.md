# SIRD 學生助學措施匯入

現行契約0.6：校10兩A與校11兩non-A均使用共用 `normalize_excel.py`＋JSON mapping→固定14文字欄→CLI。所有target須SourceProfile及shared manifest/config/source/output雜湊、完整原格ledger；v2與原表heuristic／fallback全部停止接受。校10用 `school-normalization.headers.json`，校11用 `school-assistances-non-a-normalization.headers.json` 明示來源，避免技職司A與技專資料庫non-A原檔同名而工作表不同的規格衝突。

校11高教工作表1的374列→748筆；技專工作表2的7329原列中1876筆A由CLI排除，其餘5453筆按校、年度學期、來源及措施類別聚合336組→672筆。Python只映射表頭，不做alias／filter／aggregate。系所、學制及來源經費總和雖未映入DB，仍保留全部原值及not-selected-column原因；驗收對帳逐原列記排除理由或group與男女輸出序號。SourceRowCount使用全部原列，不以保留列或聚合組數取代。

原件113/1不由目錄推年。技職缺學期以JSON `constantColumns`明示1，逐列derived原因profile-metadata，與physical presence分開；缺經費欄在JSON `absentColumns`與每列missingColumns記source-column-absent，Python留空，CLI沿既有Int32解析失敗0。數值保有限原XML lexeme、格式0/49及技職3明列；全部原格與不匯入的設立別／學校類別保原值及去向。

使用者裁定A／非A來源分流、正式無系所／學制欄、明細按正式grain加總仍在CLI，先出現順序與Male後Female不變。16欄identity／五欄unique政策不变；首次成功、第二次重複整批拒絕，不能宣稱append雙成功。原件expected獨立讀sourcePath，非舊normalized-output projector。每profile真CHECK rollback→retry成功→duplicate拒絕，另synthetic新校9999先於既有key的混合批完整rollback；此fixture不改原件。

新隔離DB保舊庫完整不變。舊庫歷史identity4259與live4911不同，原guard FAIL與快照保留；完整1701列及SEQ與歷史相同，identity差異原因未確認、不reset。root核准live4911作基線後，前後全state相同。正式DB未連線；正式shape採既有唯讀快照，reference仍模擬。

校10／校11各自驗收見[校10](../../school/report-migration/sird-assistances-for-student/school10-normalization/README.md)與[校11](../../school/report-migration/sird-assistances-for-student/school11-normalization/README.md)。0.4修訂中業務與schema規則仍有效，其v2與裸JSON入口已由本版取代；歷史驗收不可代替本輪原件與SQL證據。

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
