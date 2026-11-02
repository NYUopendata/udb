# 教20-1 契約候選：11410 系所實際授課超過基本時數

狀態：**2026-11-02 使用者裁定「保持原字」；主 agent已逐關審查契約、追加RED／GREEN與Unicode隔離SQL，狀態114_UNICODE_ISOLATED_RAW_PASS_FORMAL_SCHEMA_PENDING。** [決策紀錄](decision-record.md)及[Unicode 設計變更／追加 RED 計畫](unicode-design-change-20261102.md)為本次修訂入口。先前 mapping、Gate 2 RED、Gate 3 GREEN 與原件→平面→JSON 核對保留原證據，不回填為 Unicode SQL 驗收。正式資料庫不得寫入。

相對舊 WinForms 程式的兩項明示變更：第一，講師 raw class 用正式既存／現行教19 CLI 的 `Lecturer`，舊 `ContractRank` 則產 `Instructor`；第二，重匯用現行 CLI 的完整四原因同值保留、整群缺列補入、異值／部分缺列整批拒絕及單一交易，而舊 `SqlBulkCopy` 無條件插入且抑制交易、吞掉 SQL 錯誤。前者維持正式 view 的職級語意，後者使正式既存資料可安全隔離重播；兩者都不得被描述為舊程式逐字／逐錯誤路徑等價。

## 核定來源與 raw 邊界

- 本輪只取 11410 技職司原始 `(1階)教19~教21(技職悅音)-回填.xlsx`／`教20-1` 第 8–5463 列，以及教育部第二次具名教20-1／`工作表3` 第 2–20498 列；來源 SHA、完整相對路徑和版本對照見[唯讀機器證據](formal-readonly-evidence.json)。技職司第 4–7 列為誤置模板，不是資料。11210、11310、教20-2、衍生 view、正式匯入及發布皆不在本輪 raw 實作與隔離驗收範圍。
- 每來源各有 JSON mapping，交由共用 Python 處理多層表頭或平面格式，輸出約定平面 Excel、轉換報告及 manifest。Python 鎖來源 SHA、資料邊界、原列號與原儲存格，逐列驗證來源必要欄；不得在前處理階段改校碼、職級、四原因數值或替代 CLI 聚合。原件唯讀；CLI 只接收經 mapping 正規化的約定格式。
- 技職司 5,456 來源列：年 113/114、學期 下/上、學校代碼／名稱、系碼／系名、聘書職級及四個非負整數原因欄。每列已有群組計數。正式參照的兩期鍵為 `113/2=00001F02B421`、`114/1=00002090C5F2`；來源檔的 `下/上` 對應 `2/1`。四列助教沿舊四職級範圍排除有效 raw。Python 平面／轉換報告只保留全部原列及結構追溯，不作職級業務排除；公開 CLI 的 JSON 成功回應（json 預覽及 mssql）須以 `excludedRows` 保留每一排除列的 `dataSource`、`sourceRowNumber`、完整 `originalCells` 及明確 `reason`。沒有排除時輸出空陣列；成功排除不列作錯誤 CSV。三列校碼 `1148` 的現行啟用參照有效，保留並展成 12 個原因列；其系碼原字 `退場學校` 不擅改。
- 教育部第二次 20,497 個別原列：年 113/114、學期 2/1、校碼／校名、系碼／系名、聘書職級；四原因為「是」或空白。CLI 把「是」計 1、空白計 0，按 `(年,期,校碼,校名,系碼,系名,聘書職級)` 彙為 8,749 群，每群四原因。原列即使同鍵重複也逐列保留追溯；兩版 `1.xlsx` 彙整表作獨立來源對照，已見 8,749×4 格差 0。113 下 `1195` 的 63 原列／13 群保留原碼；不得轉為 `1085` 或排除。
- 系名只去頭尾空白，Unicode 碼點必須從原件、平面、CLI JSON 到 SQL 讀回全程保留；不做內部空白替換、相容字替換或 Unicode 正規化。技職司七群尾空白因此與既存同鍵；兩群 `料`／`料` 在目前正式 `varchar` 轉碼後會相撞，不能按舊 schema 新增。Unicode 隔離目標使用 `nvarchar(150)` 並維持 `Chinese_Taiwan_Stroke_CI_AS`；本機探針已證實兩碼點在此 Unicode collation 不相等，依已核准嚴格群鍵新增八個原字原因列，既存八列保持不變，不能自動修復或忽略來源原字。
- 來源別固定為 `TVEDB` 與 `MOE`，由核准的來源 mapping 指定，不依來源檔名猜測。舊 `DataSource.FromString(FileName)` 用路徑 regex，技職司這份檔名未必含其 `技.*專` 規則，故字面仿舊檔名推斷可能落到預設 `MOE`；新 CLI 必須驗證來源身分及 manifest，不能讓同一來源誤入另一來源組。

## 目標值與必要驗證

- 目標 `dbo.sird_regular_teacher_teaching_hours_greater_then_rules` 的每個有效來源群展為四個 `reasons=1/2/3/4` 的 raw 列，分別代表課程修讀人數多、校外實習／課程安排、畢業專題／論文、其他。正式欄位是 `count int NOT NULL`；所有計數須非負整數，教育部旗標加總亦須在 SQL int 範圍。舊 DataTable 的 `hours decimal` 是欄位／型別落差，不作新 CLI schema。
- `serial_number=1`、新列 `ACTIVE=N`、`trx_user=Robot`、`trx_user_serial_key=1` 延續舊匯入值；`trx_date` 依舊匯入取得之交易時點表示為正式 `varchar(19)`。來源資料的學校與年期必須解析為正式有效參照，缺少或重複的現行參照整批拒絕；校名屬來源追溯，不用來改寫學校主檔。系名長度按 Unicode 目標 `nvarchar(150)` 的 150 個 UTF-16 code unit 容量驗證；寫入交易內、任何 bulk 前須查實際 schema，要求 `department_name` 為 `nvarchar(150)`（metadata `max_length=300`）且維持 `Chinese_Taiwan_Stroke_CI_AS`。舊 `varchar(150)`、縮短欄位、缺欄或不符 collation 必須明確拒絕，零 bulk、零 commit；CLI 不執行 DDL。現行正式欄位仍是 `varchar(150)`，所以本輪不能宣稱正式 schema 已相容。正式表 `rpt_seq` 為 identity，唯一鍵為 `(serial_number,period_key,data_source,university_key,isced_id,department_name,class,reasons)`；無 default、FK、check，應用層須補足驗證。
- 來源四個有效職級為教授、副教授、助理教授、講師；助教沿舊範圍排除。raw 職級依序為 `Prof`、`Associate Prof`、`Assistant Prof`、`Lecturer`，與目前教19 CLI、正式既存及教20-1 view 對齊。舊 `ContractRank.TransferToId` 把講師轉為 `Instructor`，會與正式 `Lecturer` 形成不同自然鍵且 view 顯示 `-`；本契約明列此字面修正，不稱舊程式輸出完全相等。來源的「講師」原字保留追溯。
- 正式既存 113 下／114 上 `MOE` 34,996 與 `TVEDB` 21,796 原因列，皆 `ACTIVE=Y`。舊教20-1 服務一般檢視篩 `Y`、稽核篩 `N`；按舊 `ACTIVE=N` 新增的缺列不會直接出現在一般檢視，正式發布狀態須另案處理。`MOE` 校碼 `0007` 的 408 既存原因列／102 群掛 `IS_OLD=Y` 舊校鍵，來源按現行校碼可解析另一個 `IS_OLD=N` key；重匯判斷須先做業務校碼與舊鍵檢查，不能只依 SQL 唯一鍵。

## 舊 bulk 寫入與重匯衝突

舊 `BatchInsertRegularTeacherTeachingHoursGreaterThanRulesCommandHandler` 把四原因列交給 `Agent_Conn.ExecuteSqlBulkInsert`；該方法使用 `TransactionScopeOption.Suppress`、`SqlBulkCopy BatchSize=5000`，沒有先查既存或去重，也沒有顯式整批 SQL 交易，`SqlException` 被攔下但未上拋。這是**舊程式觀察到的行為**，不能當成新 CLI 已安全支援重匯的證據。正式唯一鍵會與同鍵列衝突；批次錯誤時舊路徑可能留下部分寫入，不能照抄到可驗收 CLI。

依核准的 `Lecturer`、排除助教及只 trim 系名唯讀試算：14,201 有效來源群共 56,804 原因列；與正式已有 14,183 群／56,732 列同**邏輯**鍵且四值全同，來源另有 18 群／72 列（`1148` 12、`1195` 52、保留字形 8），正式另有 15 群／60 列（`1085` 52、字形 8）。`0007` 舊／現行校鍵使「同邏輯鍵」不能直接等同 SQL 唯一鍵衝突；需在隔離庫以完整正式鍵及校碼另核。

**重匯契約：沿用目前教19 CLI 的同值保留／缺群補入規則。** 以 `(serial_number,period,source,校碼,系碼,trim 後系名,class)` 作邏輯群鍵，每群必有原因 1–4 各一筆。技職司預聚合來源列不可重群；MOE 20,497 個別原列容許同鍵重複，須先按已鎖七欄鍵聚合，再確認每群四原因各唯一，不得在原列階段誤拒重複。交易內查現行及舊校鍵：既存完整四原因且逐值相同時保留其 `ACTIVE`、稽核與 identity，不重插；群組完全缺失時新增四原因 `ACTIVE=N`；既存只缺部分原因、任一異值、同校碼兩種校鍵並存或參照歧義則整批拒絕。`0007` 的 102 來源群對正式舊鍵 102 群／408 列須逐群四原因同值而保留舊鍵，不可用現行鍵另新增；舊鍵異值、少原因或雙鍵並存拒絕。這是[教19 CLI 契約](../teacher-basic-teach-hours/contract-candidate.md)的同型政策，與舊教20-1 `SqlBulkCopy` 的無條件插入、交易抑制及吞錯行為不同，差異必須在 RED／隔離驗收中揭露。

以正式快照保留既存並明示只將隔離目標系名型別改為 Unicode 做隔離驗收，預期 56,732 個嚴格原字群鍵原因列可保留既存，另外 72 個原因列可補入：`1148` 12、`1195` 52、字形差異 8。既存 56,792 列全部保持，首次匯入後候選總數為 56,864；其中保留來源本輪不再同鍵的 `1085` 52 列與舊字形八列。這是保留既存及新增來源原字的既定語意，不把兩組字形視為同值、不改寫既存系名。`0007` 舊鍵、正式既存 `ACTIVE=Y` 與新列 `ACTIVE=N` 必須檢查全行不變與 view 可見性；重跑同來源預期零寫入。這些數值原為唯讀來源／正式對照預期，現已由[2026-11-02隔離驗收](gate4-unicode-acceptance-20261102.md)逐列核對通過；仍不能宣稱正式匯入完成。若使用舊 `Instructor`，前述預期失效。

講師 raw class 與現有 CLI 重匯政策已明列；主 agent 複核 Gate 1 文件後才可鎖 Expected Graph 與取得有效 Behavior RED。不得在測試或寫入階段為求綠燈隱性改動。

## 七階段職責與驗收候選

1. `LoadInput`：只讀核准的平面 Excel、轉換報告、manifest，鎖來源與 mapping 雜湊、列界、原列追溯，拒絕原始多層格式直接進 CLI。
2. `ValidateMetadata`：核對來源別、年度／期別、欄位位置與固定表頭、來源數量和 manifest；驗證預覽操作零 DB 寫入。
3. `ParseRows`：解析非空必要欄，技職四整數與教育部「是」／空白；保留原儲存格、原列號及任何排除列的完整內容。
4. `ApplyBusinessRules`：只 trim 系名邊界，按舊四職級排除助教，教育部個別列按核准七欄鍵聚合，保留 `1195`，確認每個有效來源群恰有四原因。
5. `ResolveReferences`：以正式 period／university 參照解析鍵，核對現行與舊校碼關係、`1148` 及 `1195`，不改學校主檔。
6. `ValidateBatch`：驗 Unicode 欄長、int 範圍、非負、來源內／DB 既存邏輯與自然鍵衝突；同值保留、完整缺群補入、異值／不完整／雙鍵整批拒絕，產生不含原件個資的摘要預覽。
7. `WriteTransaction`：交易內先驗 Unicode 目標 schema，再核參照與既存，單一交易新增所有准入原因列，故障時 rollback；不對正式庫執行。驗收須含原件→平面→CLI JSON→隔離 SQL 每原列去向與每群四原因逐值、空庫首次、保留既存重匯、異值、舊校鍵、助教排除、`1148`／`1195`／字形八列、真 SQL 故障 rollback 與 retry。

Gate 2 的 JSON mapping 與 RED 測試須從已裁定的本契約形成；正式 schema／參照快照與本機隔離驗收分開標示。
