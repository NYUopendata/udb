# 統計處學生住宿

Version: 0.5.0；2026-10-06；校8固定格式，校9歷史入口待補。

校8 Grade=N 必須先以 `school-normalization.headers.json` 的 `school-stat-accommodation-status-all-114` 經共用 `normalize_excel.py` 轉換，再由 CLI 讀固定20欄及必填manifest。`--all-file` 搭配 `--all-manifest`；單檔 `--file --grade N` 搭配 `--manifest`。原工作表「校8 」尾端空白、五列表頭與14個合併範圍皆由JSON鎖定；資料合併、公式、未核准數值格式及非有限值拒絕。數值保原OOXML有限lexeme，不做浮點重格式化；原表頭及資料格raw值、型別、格式與每列去向完整保留。CLI不判讀原始表頭或格式，僅驗固定欄、來源追溯及完整ledger，再執行既有業務。

本次僅校8：166來源列對166target，保校區明細、既有數值解析與round4、縣市／大學／報期reference查詢及SEQ語意。校9 Grade=1仍走歷史讀取入口，獨立migration待下批；combined同時使用時只校8強制對應的all-manifest，校9manifest不得挪用。歷史兩表329列驗收不可代替本次校8獨立驗收。

以下為歷史業務與驗收記錄；原格式讀取描述以以上0.5契約為準。

使用者明示住宿採STAT來源，原SIRD路徑不遷移。校8全體166列GRADE=N，校9一年級163列GRADE=1；source為114/年度資料，本批SEMESTER=1由source profile明示metadata（此來源的對接決策，不是所有STAT通則），不擅自插入或改寫Excel資料值。Legacy原匯入檔需flat semester，raw校8/9無此欄；本contract明載年度STAT profile對接，來源依據已補：統計處提供的兩份flat校務xlsx所有329列均114/1，移除學期／排列欄位後逐cell與raw校8／校9完全一致；source-facts保存hash與fullprojection。review後才實作。

每來源為校區／縣市明細，即使UNIVERSITY_ID重複，不能按校去重或補總計；329來源一對一329target。數值六男女住宿量、申請人数有號Int32 TryParse（括號、千分位、decimal-point、leading-sign），失敗單欄0；percent為source percent number，保持66.7而非0.667，不重算/替代formula。DECIMAL10,4落庫round4。

COUNTY：legacy去除digits/hyphens後trim，讀SSYS_COMBOBOX_LIST CITY exact DATA_NAME、首筆DATA_ID、不加ACTIVE/order。查無維持空字串；DB不可用則失敗。使用者於2026-10-01明示正式對照與建置SQL尚未提供，授權模擬。CITY只在驗收庫使用明示SIMCITY代碼；正式QueryService不含模擬分支。透過既有bootstrap的shared-contract輸入載入fixture，無需新增helper或pipeline擴充。真實來源逐欄驗收與正式代碼驗收分開記錄，後者NOT_RUN。後續提供SQL，在新隔離庫重建並重播相同來源；代碼依真實reference snapshot比對，七個數量／比例保持原始值，不對舊模擬資料直接改key。

SourceSpec list由ReadSource讀normalized files；Validate判profile metadata enum/header/required cell positions；Apply最前檢查positive year與跨profile單一period，再one typed ruled/source；Shape flatten one target/source及目標round4；Prepare僅technical combined plan；Commit single port transaction；Project summary。可單檔或兩profile組合，使用原Seed泛型／interface設計，无額外dispatcher/publicbusinesshelper。QueryService返回readonly DTO；DataModel21欄與XLSX/business分離。

文件化偏差：明示STAT annual semester1/profile grade代替filename inference；缺period key fail-stop；RPT_SEQ依現行productionDDL由SEQ_RPT推導。保持unknowncounty legacy empty語意，不藉port新增county代碼政策。

Source329→兩輪658／21欄／43buckets／schema與numeric PASS，review P2正式coverage已修並複審關閉，final PASS。本scope為授權simulated reference，正式代碼NOT_RUN。


2026-10-02角色修訂：Validate保留Grade N/1與Semester1/2作SourceFile metadata枚舉結構，年度cell正值及跨profile單一期間屬資料業務、移Apply最前private pre-scan；結構完整時保持原period issues順序/code/row/field。混合結構／profile error及業務error按Validate-first fail-stop，只回結構/profile錯，不另造跨stage聚合engine。

Rules仍精確保存CurrentCulture與原NumberStyles TryParse後的來源percent（invalid或decimal overflow本來fallback0、負值保留）；Shape才形成decimal10,4的target表示，round4 AwayFromZero後檢查正負999999.9999容量。合法百分比可負或大於100，不重算formula；合法parse卻round後超schema容量為InvalidPercent/ResidencePercent/source row，在Prepare之前停止。Prepare不再round或做業務決策。

寫入原transaction已分配SEQ_RPT；Int64減1再checked Int32/nonnegative，key1..2147483648合法；所有DataTable列完成後Bulk，key0/overflow零write。NOW_VALUE需>既有target MAX RPT_SEQ，本批isolated空targetSEQ0，未加MAX查詢或repair。相同校8/9 source329的before/after全21欄/schema/JSON與兩輪658、actualBulk/lookup/allocatedboundary驗收後才關閉。CITY22僅已授權模擬fixture，formal NOT_RUN維持。
