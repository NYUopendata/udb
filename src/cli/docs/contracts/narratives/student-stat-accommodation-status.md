# 統計處學生住宿

Version: 0.6.0；2026-10-06；校8與校9皆固定格式。

校8 Grade=N、校9 Grade=1都必須先經共用 `normalize_excel.py` 與 `school-normalization.headers.json` 的各自114 profile轉換，再由CLI讀固定20欄及必填manifest。`--all-file`搭配`--all-manifest`、`--freshman-file`搭配`--freshman-manifest`；單檔`--file --grade N|1`搭配`--manifest`。兩manifest不可互套，CLI已移除住宿資料的原表header heuristic/fallback。五列表頭、header merges與有限原XML數值lexeme由JSON/Python處理，原實體格raw值、型別、format、每列去向完整保留。CLI只驗固定契約与provenance，再做既有業務。

校8核准166列，校9核准163列；兩批獨立由原始Excel expected對照JSON與SQL雙輪、rollback/retry。combined仍保持一plan／一commit，後來源錯誤在lookup/commit前停止，Integration完整驗證。校9本批不增加combined SQL重播，既有transaction實作未修改。業務保校區明細、數值TryParse fallback、percent round4、縣市／大學／報期query與SEQ；來源subtotal完整留ledger但不另存target。

以下為歷史業務與驗收記錄；原格式讀取描述以以上0.6契約為準。

使用者明示住宿採STAT來源，原SIRD路徑不遷移。校8全體166列GRADE=N，校9一年級163列GRADE=1；source為114/年度資料，本批SEMESTER=1由source profile明示metadata（此來源的對接決策，不是所有STAT通則），不擅自插入或改寫Excel資料值。Legacy原匯入檔需flat semester，raw校8/9無此欄；本contract明載年度STAT profile對接，來源依據已補：統計處提供的兩份flat校務xlsx所有329列均114/1，移除學期／排列欄位後逐cell與raw校8／校9完全一致；source-facts保存hash與fullprojection。review後才實作。

每來源為校區／縣市明細，即使UNIVERSITY_ID重複，不能按校去重或補總計；329來源一對一329target。數值六男女住宿量、申請人数有號Int32 TryParse（括號、千分位、decimal-point、leading-sign），失敗單欄0；percent為source percent number，保持66.7而非0.667，不重算/替代formula。DECIMAL10,4落庫round4。

COUNTY：legacy去除digits/hyphens後trim，讀SSYS_COMBOBOX_LIST CITY exact DATA_NAME、首筆DATA_ID、不加ACTIVE/order。查無維持空字串；DB不可用則失敗。使用者於2026-10-01明示正式對照與建置SQL尚未提供，授權模擬。CITY只在驗收庫使用明示SIMCITY代碼；正式QueryService不含模擬分支。透過既有bootstrap的shared-contract輸入載入fixture，無需新增helper或pipeline擴充。真實來源逐欄驗收與正式代碼驗收分開記錄，後者NOT_RUN。後續提供SQL，在新隔離庫重建並重播相同來源；代碼依真實reference snapshot比對，七個數量／比例保持原始值，不對舊模擬資料直接改key。

SourceSpec list由ReadSource讀normalized files；Validate判profile metadata enum/header/required cell positions；Apply最前檢查positive year與跨profile單一period，再one typed ruled/source；Shape flatten one target/source及目標round4；Prepare僅technical combined plan；Commit single port transaction；Project summary。可單檔或兩profile組合，使用原Seed泛型／interface設計，无額外dispatcher/publicbusinesshelper。QueryService返回readonly DTO；DataModel21欄與XLSX/business分離。

文件化偏差：明示STAT annual semester1/profile grade代替filename inference；缺period key fail-stop；RPT_SEQ依現行productionDDL由SEQ_RPT推導。保持unknowncounty legacy empty語意，不藉port新增county代碼政策。

Source329→兩輪658／21欄／43buckets／schema與numeric PASS，review P2正式coverage已修並複審關閉，final PASS。本scope為授權simulated reference，正式代碼NOT_RUN。


2026-10-02角色修訂：Validate保留Grade N/1與Semester1/2作SourceFile metadata枚舉結構，年度cell正值及跨profile單一期間屬資料業務、移Apply最前private pre-scan；結構完整時保持原period issues順序/code/row/field。混合結構／profile error及業務error按Validate-first fail-stop，只回結構/profile錯，不另造跨stage聚合engine。

Rules仍精確保存CurrentCulture與原NumberStyles TryParse後的來源percent（invalid或decimal overflow本來fallback0、負值保留）；Shape才形成decimal10,4的target表示，round4 AwayFromZero後檢查正負999999.9999容量。合法百分比可負或大於100，不重算formula；合法parse卻round後超schema容量為InvalidPercent/ResidencePercent/source row，在Prepare之前停止。Prepare不再round或做業務決策。

寫入原transaction已分配SEQ_RPT；Int64減1再checked Int32/nonnegative，key1..2147483648合法；所有DataTable列完成後Bulk，key0/overflow零write。NOW_VALUE需>既有target MAX RPT_SEQ，本批isolated空targetSEQ0，未加MAX查詢或repair。相同校8/9 source329的before/after全21欄/schema/JSON與兩輪658、actualBulk/lookup/allocatedboundary驗收後才關閉。CITY22僅已授權模擬fixture，formal NOT_RUN維持。
