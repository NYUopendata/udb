# 研1 各類計畫經費匯入

版本1.4.0；研1已完成最新來源正式快照隔離驗收，本次 review 修正通過測試，文件修訂待 PR 審核。完整設計與QA：[review packet](../../research/report-migration/research-1-design-review.md)。機器定義：[contract](../research-industry-cooperative-research-project.contract.yaml)。[本次查證與驗證紀錄](../../research/report-migration/formal-replay/2026-10-06-industry-review-fixes.md)。

1.4修訂（2026-11-03）：補齊 Legacy 負值診斷等價性。依既有四捨五入後金額判斷，每個負值桶各輸出一筆 `NegativeAmount`，保留原值並繼續匯入；負值不是拒收條件。診斷包含manifest綁定來源路徑、宣告的工作表／來源列、實際normalized路徑／工作表／列號、校碼校名、年度、欄位、解析前值、四捨五入後金額、fund/project，以及完整normalized標頭與資料列。來源列映射僅標為manifest-declared，不冒充已獨立比對原始儲存格；若來源先經格式轉接，此處指轉接檔，不能冒稱最初原件；沒有映射時明示unavailable，不推造原始列號。診斷同時保留於CLI outcome與JSON write plan，供錯誤資料列匯出；後續Shape／Prepare／Commit失敗仍應輸出已檢出的負值紀錄，各次匯入狀態互相隔離。此修復不變更12桶值、SQL schema、配號、交易或負值入庫政策。測試與限制見 [負值診斷修正驗收](../../research/report-migration/2026-11-03-industry-negative-diagnostics.md)。

1.3修訂（2026-10-06）：正式環境唯讀確認15欄、RPT_SEQ IDENTITY(1,1)、NT decimal(12,0)與varchar CP950；查證不執行匯入或配號。SQL adapter 必須在 SEQ_RPT 配號前驗證15欄順序、名稱、型別、長度、precision／scale、nullable、identity、computed及文字codepage，不符以TargetSchemaMismatch拒絕，配號與bulk皆不可發生。PrepareWrite所有列的RPT_SEQ固定0，真實identity只由DB產生。JSON結果的PreparedRowCount保留列數、CommittedRowCount固定0、HasDatabaseSideEffects=false。舊版離線假設與歷史驗收紀錄不回寫。

測試計畫：先重現JSON committed筆數及多列placeholder錯誤；schema錯誤逐項驗證在配號與bulk前停止。隔離SQL驗證非identity與decimal漂移均拒絕且SYS_SEQ／target不變；合法schema由DB產生非1起點identity、業務key獨立配置；晚期bulk失敗須整批回滾，重試允許identity缺號。正式端點僅查metadata，所有寫入案例只用loopback的case-owned測試庫。

Commit入口補充（PR #326）：MSSQL adapter 僅接受 plan.DryRun=false、request.DryRun=false 且 request.Target=Mssql；任一不符，須在建立 context／交易之前回報 PersistenceTargetMismatch。測試計畫涵蓋兩個 DryRun 旗標與 Json／Mssql target 的全部組合：七種不合法組合不得建立 context、配號、bulk 或 commit，合法組合沿用成功寫入測試。此為可回退的入口防護修補，文件補充待 PR 審核。

1.2修訂：root核准既有--manifest為必要來源binding；ReadSource先驗manifest、原始sourcePath/sourceSha256及目前outputSha256，再lookup。來源分類僅用manifest原始完整path，因此父目錄來源token亦保留；不從normalizedprefix捏造分類。原檔不可讀必須fail，目前未授權portable artifact fallback。

1.1修訂：ReadSource在讀取與必要header防護後，經shared QueryService materialize readonly lookup snapshot；Rules純粹消費snapshot。Root在填充前核准query提早與lookup錯誤可能先於numeric錯誤的架構差異，不宣稱legacy異常順序等價；下方v1.0的Rules lookup敘述由本條取代。

一來源列十二具名metrics，在Rules完成解析與school lookup，由Shape展開十二桶；總經費T/N也實際寫入。負數保留，decimal依CurrentCulture解析千分位、括號、leading sign，AwayFromZero至整數，不接受空numeric或exponent。Legacy DataFormatter僅宣告未使用，實際cell.ToString後Trim；年度字串送SQL int，空字串為0，其餘需signed Int32。第一個實體all-blank row終止，文字空白不等於CellType.Blank，不靜默跳过含文字的壞資料。

來源分類為三個獨立if：高教HEDB、技專TVEDB、統計處STAT，後匹配覆蓋前者，皆未匹配為空字串。Normalization固定前綴由各source profile鎖定，須保留原來源的分類，不把未知檔名加上高教前綴冒充來源。

學校使用 [shared.university_lookup 3.0](../shared-university-lookup.contract.yaml) 的來源master／active／non-old QueryService，不以呈現端CURRENT狀態限制來源key；這是使用者授權相對legacy unfiltered GetUniversity的刻意差異。missing仍寫'-'，歧義不first-wins。[2026-10-05正式快照隔離驗收](../../research/report-migration/formal-replay/2026-10-05-acceptance.md)已使用正式參照回放最新113來源；早期simulated keys驗收仍只代表其原範圍，不代表正式寫入。

DB identity與SEQ_RPT業務key分離。ERD未記identity的歷史限制已由正式唯讀metadata補證；執行時仍須驗證目標schema，不能只依歷史證據放行。JSON與MSSQL是同一report port的兩個provider；SQL所有配號與bulk同交易。正式環境未執行寫入或部署。
