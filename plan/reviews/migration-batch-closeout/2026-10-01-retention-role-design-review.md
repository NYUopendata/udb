# 學16就學穩定率：contract／QA 獨立設計審查

日期：2026-10-01。階段：implementation 前；production 尚未填充。本審查不修改 runtime。

## 結論

**PASS：可依 SOP 正式重跑可編譯的紅燈測試，再進行本批填充。** 無阻擋設計 finding。此結論僅核准 contract／QA 與修正方向，不代表架構 gate、完整 green 或資料庫驗收完成。

審查範圍：report contract 0.3.0、narrative、retention/contract-qa.md、before-source-facts.json、datatable-model-schema.json、RetentionStageRoleTests.cs 與既有 report tests；並對照現有七階段、numeric parser、period resolver、SQL persistence、17 欄 DDL 及 FrmStatStudentRetentionRateStatistics 路徑。

## 已確認的設計與修訂

- ApplyBusinessRules 保留每個 accepted source school 一筆 typed ruled row，包含零至五個有效 metrics；數值轉換、百分比政策與查詢仍屬此階段。ShapeTarget 負責來源優先的五學制展列、DNS／LEVEL／SYSTEM_ID／STUDB 與 target defaults。不能把 target row 換名當作 ruled DTO，或把 business numeric conversion 移入 Shape。
- 五個 rate 全空時仍先完成 required cells、year／school／period 流程，再產生一個零 metrics ruled school；Shape 產生零筆 target。空 rate 的成對無效 counts 忽略；合法零 rate 不可當空值刪除。Unknown school 的 required-cell-before-lookup、lookup-before-numeric 次序須維持。
- report-only numeric parser 收斂為 stage-private 實作；以 stage 可觀察行為承接原測試。HeaderMapBuilder 是 Reader presentation recognition 與 Validate 共用的純 header 結構映射，有既有 header contract 授權；不因 static／public 字樣判錯，亦不得擴充為 numeric／lookup／target 旁路。
- Period resolver 改依既有型式 QueryService 與 materialized readonly DTO；SQL 保持 YEAR／SEMESTER 的 QuerySingleOrDefault 語意，不加 ACTIVE、排序或政策。Trim、null／blank、missing、duplicate 與 DB failure 的 row／field attribution 必須在完整驗收保留。
- 非 identity RPT_SEQ PK 的重播衝突已有實際 baseline：第一輪 301 成功，第二輪 duplicate key (0) 失敗。沿用既有 transaction 的 SEQ_RPT allocated key，以 checked Int32 conversion 減一取得 RPT_SEQ，符合既有 Seed 能力；不新增 allocator／MAX repair／helper。JSON local index 保持，既有庫須先滿足 sequence 覆蓋 target keys 的 bootstrap precondition。
- 整數 decimal 超出 Int32 原本逸出 OverflowException；明訂 InvalidCount 是必要診斷修正。雙 count field、2147483648 與 2147483648.0、合法 2147483647.0 的案例已落地；不改 rate 的 fraction／percent／rounding 政策。

## QA 核准與仍需執行的關卡

已檢閱 baseline-compatible tests：source grain、public parser entry、query constructor、空 metrics、range 與五個 persistence sequence assertions。preflight log 顯示 25 tests 可編譯，13 assertion failures／12 controls pass；這是 preflight 證據，正式 SOP red 應在本核准後重跑記錄。不存在以 compile failure 充當 red 的情形。

QA 已列入 distinct controls：晚列 overflow 不得進 write、typed Shape 的 code／order／defaults、resolver error mapping，以及 0.87555→87.56、1→100、1%→1、63.454→63.45 與 scientific notation。填充與 fresh architecture gate 前後須落實這些已核准案例；不能以 constructor reflection 或全數 green 代替角色與業務行為的直接驗證。

五項 guardrails 的適用分類合理：header／147×18 values preservation、identifier／完整 source-derived reference coverage、isolated run-dir 適用；本表無 subtotal、無 companion table，兩項以理由標為 skip。17 欄的 nullability／order／length 與 DECIMAL(12,4) 應按 DDL／DataTable／model／actual DB 同時檢查。

完成條件仍是 fresh Roslyn 確認 Rules 不造 target、Shape 不 parse／query、resolver 只達 readonly query port、七階段仍由既有 Seed 編排；然後完整 CLI／Python／build、147→301 的 before／after ordered JSON parity、獨立來源 oracle、兩輪 602 筆全 17 欄／學制 buckets／keys／SEQ，以及真實 Bulk failure 的 target＋sequence 同交易 rollback。Duplicate period 必須 fail-stop 且零寫入。

## 來源與限制

current_role_reaudit_source 已明載 raw SHA 6434406762e7f257e6093d3894eec4740f015616625488b7032327d4ae2bae17、current normalized SHA、profile、data checksum 與 reference tier；舊 source.provenance 明確保留為歷史快照。before-source-facts 記錄 independent OpenXML tokens 的 147×18 exact preservation，避免 openpyxl float 字串化誤判。若 before／after 消費不同 normalized 檔案，最終 facts 必須分別 pin 實際 hash，並以相同完整 cell matrix／checksum 證明等價，不把 workbook binary hash 混同。

149 school reference 是使用者授權的 source-derived fixture，正式 reference acceptance 仍為 **NOT_RUN**。本次保持已核准 CLI 的倍率、空值與 lookup 政策；不能將既有 CLI 與 legacy 的已記錄差異，改宣稱為全部 legacy 等價。後續正式 SQL 到位仍需新庫、相同來源及 actual reference snapshot 的獨立重播。

## 填充後 architecture gate（2026-10-01）

**PASS：可繼續完整 green／build 與實際來源 acceptance。這不是 final acceptance verdict。**

獨立核對 `/tmp/student-retention-role-raw.json` 與 `/tmp/student-retention-role-facts.json`：fresh Roslyn 26 student pipelines／182 role bindings，三個 compilation 均 0 errors，diagnostics 空；raw graph hash 與本 slice stage source hash 均與目前檔案一致。僅 lexical flags 不足以判定角色，以下結論亦經實際程式與 contract 比對。

- 七個 generic bindings 仍使用既有 TrackedPipelineDefinition／TrackedPipelineExecutor；未新增自行編排、shared Seed mutation 或 public business helper。
- Effect Rules 建立 RawRow、typed SystemMetrics 與 RuledRow，沒有 target Row construction。每 accepted school 只追加一次 ruled row，五個 metrics 保持原判定及解析次序，空 metrics school 仍保留。Shape 為 Pure，負責 fixed system-kind→DNS／LEVEL／SYSTEM_ID 映射及 STUDB projection，沒有 numeric parsing／lookup；明確建立 target Row。
- PrepareWrite 保持 technical plan、JSON local index、temporary key／serial／audit defaults；不展學制、不查詢、不解析。Commit 只呼叫既有 persistence port 一次。SQL adapter 使用同一 context 的 SEQ_RPT，checked allocated hex key→Int32−1，所有 rows 在 DataTable materialization 前受 bounds 檢查，再 Bulk／Commit；未增加 query／MAX repair。
- CLI composition root 已接 QueryService→resolver→stage；QueryService 僅 materialize readonly DTO，原 SELECT literal／YEAR／SEMESTER predicate、QuerySingleOrDefault、parameters 與連線釋放語意保留。Resolver 承接原 trim／missing／unavailable error mapping。
- 舊 numeric parser 與 stage-private methods 獨立逐字比較：除 public→private 與唯一新增 `decimalValue <= int.MaxValue` guard 外一致；倍率／rounding／空值／format 政策未改。原 public parser 型別移除，沒有另一個入口替代。
- HeaderMapBuilder 保留既有 Reader／Validate 的純結構用途，必要性與 contract authority 同設計審查；不能把 Roslyn 的 publicBusinessHelpers 標籤直接当作違規判定。17 欄 DataModel／DataTable 本輪無 diff，schema 修正未擴張。

正式 red 已在本設計 PASS 後成功編譯（unit 13 failures／12 controls、functional 1 failure／5 controls、integration 2 controls）；與 preflight 分開紀錄。完整 green、raw／normalized／JSON／DB oracle、602-row two-run parity 與 actual failed-Bulk joint rollback 尚未於此 gate 簽核，須完成後再作獨立 staged closeout review。
