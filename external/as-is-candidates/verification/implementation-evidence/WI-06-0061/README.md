# WI-06-0061：舊表學校檢核讀取（尚未提交）

實際 DI 的 LegacyConsolidatedSql 模式已接 FORM_UNIVERSITY、FORM、RESULT_LOG 與學校核章範圍資料，回應現行 GET reportChecks API。業務狀態投影沿用既有 Application；這輪未宣稱寫入、核章或全生命週期接線完成。

## schema 必要性

沿用 SIGNATURE 的期程／學校／第一階段唯一範圍，不新增表。新增 APPLICABILITY_REVISION、EXPECTED_REPORT_COUNT、APPLICABILITY_SOURCE_REVISION、APPLICABILITY_ESTABLISHED_AT_UTC，分別保存適用集合版本、來源預期分母、來源版本與建立時間。FORM_UNIVERSITY 僅有已存在的成員資料，不能由其 COUNT 自證沒有漏匯；故來源證據與實際成員數需分開。四欄全部為空表示舊資料尚未建立可信證據，不回填猜測值。既有學校範圍 UK 供查找，不新增 FK。後續寫入必須在同交易維護來源證據與成員。

## 驗證

- `dotnet build src/verification/Verification.Sql.slnx --no-restore -m:1 --verbosity quiet`：PASS（build.log）。
- `python3 external/as-is-candidates/verification/local-db/legacy-school-scope-upgrade.py`：APPLIED；重跑 ALREADY_APPLIED，見 migration*.log。限定既有固定本機容器。
- `python3 src/verification/tools/run_consolidated_sql_tests.py`：修正 fixture 後 PASS（consolidated.log）。實際 API DI、合成 SQL 資料，身分／授權來源為測試替身。驗證已完成檢核 GET 與適用集合預期分母不符時 503；不代表正式 IdentityServer 接合或實際驗收。
- 初次失敗：fixture 使用產品帳號進行資料準備／清理，DELETE 稽核表與期程被拒絕。原始測試與 runner 保存於 problem-tests，失敗日誌為 consolidated-before-fixture-fix.log。改由既有 guarded Python runner 使用隔離環境管理連線建立及清理自己生成的 fixture；API 保留原產品帳號，未授權刪除稽核。
- 清理後查詢 fixture-roster-v1 核章範圍殘留為零。正式資料庫未存取。
- 完整 Infrastructure CSR：FAIL，見 infra-analyzers.log 與 analyzer-diagnostics.json。新 reader 未出現 CSR 診斷，但不能據此將完整掃描標為通過。SQL 測試完整 CTR 已執行但失敗，詳下方接續紀錄。

## 下一步

修復完整 Infrastructure 掃描診斷，保留業務責任與 I/O 邊界，避免僅機械改 static 或增加轉呼叫包裝。完成本輪測試 CTR 與必要回歸，重新核對 state、變更及 coding atomic commit。WI-06 維持 PARTIAL；本輪 IN_PROGRESS，不能提交失敗檢查或宣稱 ACCEPTED。

## 接續修正：初始化持久化責任

`SqlInitialSchoolAssignmentRepository` 移除通用 `SqlBoundary(Func<Task<T>>)`，由入口直接擁有連線／交易及取消與 SQL 可用性例外處理。移除會修改外傳 SqlCommand 的 Identity／Put helper 與 Command 工廠，參數在命令擁有者內明確設定；SQL 讀寫為 Repository 的實例操作。初始化資料採具名 payload 保存序列化欄位，保留冪等 payload 的 Parent 欄位與雜湊契約。沒有新增資料表、服務或調整業務規則。

- `assignment-build.log`：最終建置 PASS。
- `assignment-sql-runner.py`／`assignment-sql.log`：固定本機容器的初始化與相依 SQL／HTTP 情境 PASS，涵蓋重送、並行、截止、來源過期、交易失敗與回滾。此 runner 沿用既有場景，未增加排列組合測試或修改其判準。
- `infra-analyzers-after-assignment.log`：完整 Infrastructure CSR 仍 FAIL，但初始化 Repository 與新增 legacy reader 均無診斷。其他檔案清單見 remaining-infrastructure-diagnostics.json。
- `sql-test-analyzers.log`：完整 SQL 測試 CTR FAIL；新 LegacyConsolidatedHttpTests.SchoolCheck.cs 無診斷。完整問題定位見 sql-test-diagnostics.json；這份清單不是通過證明。後續修改問題測試前仍須保存原始碼。

此輪提交門檻仍未解除。下一步先修正核章上傳 journal 的 callback／SQL helper 副作用責任，接續處理其他診斷與既有測試的業務目的拆分；不得停用規則或把局部結果冒充完整通過。

## 接續修正：核章 journal 與問題測試

Prepare、Find、RecordStorage 移除 Guard 委派包裝，連線、交易、取消及可用性錯誤轉換直接由入口負責；移除會修改呼叫者 SqlCommand 的 Scope／Put。保留交易鎖定順序、提交點、稽核與 manifest 比對，不改業務完成條件。

`SignatureUploadJournalTests.Storage.cs` 原碼已保存於 problem-tests。同一測試混合「重送仍保留原事件」與「拒絕重綁執行識別」兩個目的，現各自建立獨立前置，再執行單一動作並斷言；原場景的稽核不可改寫條件仍保留。其他有問題的儲存測試尚未拆分，不宣稱整檔通過 CTR。

- journal-build.log：PASS。
- journal-sql-runner.py／journal-sql.log：journal、UploadApplication、UploadHttp 回歸 PASS，包含檔案失敗、取消、重送、資料庫稽核失敗與恢復。
- infra-analyzers-after-journal.log：完整 CSR 仍 FAIL；Guard／Scope／Put 診斷已移除，journal 仍有 Load／Decode／Plan 診斷待解。
- sql-test-analyzers-after-journal.log：完整 CTR 仍 FAIL；本次拆分的兩個 observation 情境無診斷，其餘清單見 remaining-sql-tests-after-journal.json。

下一步接續 journal 的交易內存取與 manifest 解碼責任，並拆分已保存原碼的儲存失敗／恢復測試。提交仍受完整檢查失敗阻擋；無外部授權缺口，不將 goal 標為 blocked。

## 接續修正：儲存失敗與恢復案例

Storage 測試檔剩餘的「失敗斷言後重試再斷言」已分開。每一個測試只觀察失敗保留狀態或恢復結果；前置準備與結果讀取皆在斷言前完成。暫存目錄、故障 trigger 由範圍內 fixture 負責清理，沒有放寬產品權限，也沒有將 SQL 查詢包進 assert helper。

問題特徵及新舊案例映射見 problem-tests/storage-case-analysis.json。原碼與起始 HEAD 逐位元相符。保留必要斷言：部分檔案、錯誤檔識別、稽核內容、原檔案 ID、取消紀錄、未提交核章與學校狀態。

- storage-scenarios-build.log：PASS。
- storage-scenarios-sql.log：journal 與 UploadApplication／UploadHttp 回歸 PASS。
- sql-test-analyzers-after-storage-split.log：完整 SQL 測試 CTR 仍 FAIL；SignatureUploadJournalTests.Storage.cs 已無診斷。未宣稱其他測試或完整 analyzer 通過。

本輪仍為 IN_PROGRESS／COMMIT_BLOCKED。接續 journal Load／Decode／Plan 的責任修正及其他 analyzer 診斷，提交前仍需滿足完整檢查。

## 接續修正：manifest 存取邊界與故障測試恢復

新增內部 `SqlSignatureUploadManifestStore`，持有呼叫端提供的連線／交易，負責 manifest 預約、讀取、完整性解碼與 storage observation。它不開新連線、不提交交易；journal、提交、原生證據驗證、刪除與歷史讀取入口共用此邊界。原先 Journal 的對外 static 交易 helper 已移除，JSON 設定為實例內部狀態，完整性與所有權檢查仍在同一存取元件。這是 Infrastructure 存取職責，未新增 aggregate 或資料表。

第一次擴大回歸先遇到既有 v10 故障測試破壞測試 schema 的問題，並非產品 manifest 回歸已證實失敗。原測試漏刪 v18 表，留下不符合 v10 指紋的混合結構；來源與問題分析保存於 problem-tests/migration-fixture-analysis.json。恢復工具只在固定本機 DB、無其他執行請求、v10 紀錄與殘留表為空時操作，交易內核對完整指紋相同才提交。沒有改寫可信指紋、停用防護或清除未知資料。

測試降版現先檢查全部目標表為空，再以交易刪除已知後續結構與版本紀錄；回歸已再次涵蓋故障及恢復。

- manifest-build.log：PASS。
- manifest-sql.log／manifest-failure-detail.log：初次環境 FAIL，原樣保存。
- recovery-test-v10.log：精確回復可信 v10 結構。
- manifest-sql-after-recovery.log：journal、上傳、提交、撤回競爭、刪檔、歷史內容、損毀拒絕與 v10 升版故障恢復回歸 PASS。
- recovery-final-state.json：已回到 v18，無故障 trigger、無殘留 manifest。
- infra-analyzers-after-manifest.log：完整 Infrastructure CSR 仍 FAIL；SqlSignatureUploadJournal 與 SqlSignatureUploadManifestStore 無診斷。其他元件未修復，不能提交或宣稱全專案通過。

下一步依剩餘診斷修復 SQL 存取 helper 與問題測試。此輪仍 IN_PROGRESS／COMMIT_BLOCKED，沒有 push。

## 接續修正：上傳請求紀錄

SqlSignatureUploadRequestJournal 已移除共用 Put，SQL 參數在所屬命令內綁定；每個交易只建立一個 manifest 存取實例。JSON 設定由 journal 實例持有，binding 解碼與 payload 編碼使用相同設定；requestId、欄位順序、雜湊及到期後保留紀錄的規則未變。

原 RequestBinding 測試完整保存，且與起始 HEAD 位元相符。已將過期重送、過期摘要衝突、損毀回執拒絕分開；非法 UUIDv4 與學校不存在也分開。問題特徵與剩餘案例見 problem-tests/request-binding-case-analysis.json。

- request-binding-build.log：最終建置 PASS。
- request-binding-sql.log：最終 journal、上傳 Application／HTTP 回歸 PASS。
- infra-analyzers-after-request.log：完整 Infrastructure CSR 仍 FAIL；RequestJournal 無診斷。
- sql-test-analyzers-after-request.log：完整 SQL 測試 CTR 仍 FAIL；本次拆分情境無診斷，原有並行／部分檔案恢復、payload 迴圈等仍待拆分。

本輪不提交，下一步修復同檔其餘混合目的測試並繼續 Infrastructure 診斷。此結論不代表 WI-06 或整體遷移已驗收。

## 接續修正：並行預約與部分檔案重試

RequestBinding 的並行預約與檔案恢復已拆開。並行案例確認一方建立、一方取得既有組別，且資料庫只保留一組；恢復案例保留原組別與原檔案 ID、兩份內容、磁碟檔案數、學校狀態與無核章完成證據的判準。固定兩檔直接操作，不把原測試迴圈搬進 helper。

request-concurrency-build.log 與 request-concurrency-sql.log 為 PASS。sql-test-analyzers-after-concurrency.log 的完整 CTR 仍 FAIL；本次兩個情境沒有診斷。payload 迴圈、身分範圍與缺省 requestId 混合、寫入失敗與重試混合仍待處理，不能稱整檔完成。

## 接續修正：RequestBinding 剩餘目的拆分

相同 requestId 在不同 issuer／subject／school 的隔離、無 requestId 的新預約、跨 subject 不可讀已分開。內容衝突保留原有欄位資料，每次測試僅送出一個異動請求；大小寫正規化另驗證。資料庫失敗的原子回滾與解除故障後的建立也各自驗證；既有冪等重送情境已涵蓋恢復後建立之紀錄的共用重送規則，不再於恢復案例重複串接。

原碼仍保留，problem-tests/request-binding-case-analysis.json 已回填全部舊案例特徵與替代目的。沒有刪除安全邊界、停用規則或新增欄位排列組合。

- request-scope-build.log：PASS。
- request-scope-sql.log：journal、上傳 Application／HTTP 回歸 PASS。
- sql-test-analyzers-after-binding-split.log：完整 SQL CTR 仍 FAIL；RequestBinding.cs 已無診斷。其他測試及 Infrastructure 問題尚未修復，提交仍被 gate 阻擋。

## 接續修正：實體檔案存取

LocalSignatureFileStore 不再使用接受任意路徑的 static PublishOnce helper；發布動作直接在 SaveAsync 的原例外／清理範圍內執行。EntryExists 改以儲存識別取得本 store 的 blob 路徑，不再接受外部任意路徑。Windows 無覆寫 Move 與 POSIX 原子 hard-link 的行為保持；暫存檔清理、已存在內容比對與衝突錯誤未改。原生 link 的 static extern 是 P/Invoke 必要宣告，未為掃描另加包裝。

- file-store-tests.log：檔案儲存、重送、衝突、並行、損毀、取消、符號連結、刪除的實際暫存目錄回歸 PASS。
- file-store-build.log：PASS。
- file-store-deletion-sql.log：沿用 WI-06-0060 固定本機 SQL runner，核章單檔刪除、清理失敗重試、重傳、截止及歷史拒絕刪除內容情境 PASS。
- infra-analyzers-after-file-store.log：完整 Infrastructure CSR 仍 FAIL；LocalSignatureFileStore 無診斷。最新剩餘定位見 remaining-infrastructure-after-file-store.json。

未修改既有檔案測試判準，未新增測試排列。下一步處理其餘 SQL 查詢與命令 helper 的責任，提交門檻尚未通過。

## 接續修正：檢核歷史與解鎖讀取

SqlCheckResponseReadRepository 移除回傳可修改 SqlCommand 的通用 Command helper，每個 root／check／history 查詢自行建立並綁定它需要的參數。SqlUnlockGrantReadRepository 移除會修改外傳命令的 Scope helper，root 與 grant 查詢就地綁定範圍。保留相同期程／學校／檢核條件、鎖定順序、歷史分頁界線與可用性例外語意；未新增服務或介面。

read-scope-build.log 為 PASS；read-scope-sql-runner.py／read-scope-sql.log 驗證歷史 SQL 與 HTTP、解鎖 GET／LIST、撤權、逾時、取消、損毀與隔離情境，結果 PASS。既有測試判準未修改，未增加測試排列。

infra-analyzers-after-read-scope.log 的完整 Infrastructure CSR 仍 FAIL；本次兩個 Repository 均無診斷，最新剩餘清單為 remaining-infrastructure-after-read-scope.json。這是本輪子進展，不表示全部功能或 gate 已完成。

## 接續修正：單筆檢核讀取

SqlReportCheckReadRepository 的學校根資料只供 ReadAsync 使用，現由該交易直接取得 requirement／applicability revision，不再經 Root helper 與只作中轉的 SchoolRoot record。Check、Applicability、Response 查詢各自持有 SqlCommand 與參數，不透過通用命令工廠回傳可修改物件。SQL 查詢範圍與順序、全校成員計數、未知資料與取消／可用性錯誤處理不變。

check-read-build.log 為 PASS。check-read-sql-runner.py／check-read-sql.log 涵蓋檢核 GET／LIST 與 HTTP、摘要完整性及檢核寫入 HTTP，結果 PASS；原有測試判準未修改。

infra-analyzers-after-check-read.log 的完整 Infrastructure CSR 仍 FAIL；本次 Reader 無診斷。其他檔案定位保存於 remaining-infrastructure-after-check-read.json。內部共用查詢入口仍存在，不宣稱所有 static 或所有查詢協作已移除。

## 接續修正：檢核清單

SqlReportCheckListRepository 直接在讀取交易內取得學校版本，各個 SQL 查詢自行綁定參數，移除通用 Command 與 Root 中轉。Checks／Membership／Responses 是 Repository 的存取操作；排序資料與回覆指標改用具名內部資料結構及明確對映，避免匿名物件初始化隱藏於 callback。排序雜湊的 Period／Revision／orders 及每筆欄位名稱、順序保留（orders 使用顯式序列化名稱）；沒有新增服務、資料表或業務規則。

check-list-build.log 為 PASS。check-list-sql-runner.py／check-list-sql.log 驗證真實 SQL 與 HTTP 清單、授權子集合、完整學校分母、來源不足拒絕、游標失效、外部目錄前釋放鎖、逾時／取消及寫入競爭，結果 PASS；未修改既有測試判準。

infra-analyzers-after-check-list.log 的完整 Infrastructure CSR 仍 FAIL，但本次清單 Repository 無診斷。其餘定位見 remaining-infrastructure-after-check-list.json，仍不能提交或宣稱完整 gate 通過。

## 接續修正：摘要查詢參數與回覆指標

移除 Command 工廠，各 SQL 就地綁定學校與期程；回覆指標採具名記錄及明確建構，保持 OPENJSON 欄位與交易鎖定順序。未修改 schema。

`summary-bindings-build.log` 與 `summary-bindings-sql.log` 通過；沿用 `check-read-sql-runner.py`，涵蓋全校分母、缺漏證據、撤回失效、交易等待及 HTTP 授權。完整 CSR `infra-analyzers-after-summary-bindings.log` 仍失敗，摘要 Checks/Membership/Responses 尚有 CSR003，不宣稱此檔或全專案通過。本輪仍 IN_PROGRESS / COMMIT_BLOCKED，無新增提交。

## 接續修正：摘要交易內讀取職責

將完整摘要讀取集中到 SqlVerificationSummarySnapshotReader；它借用呼叫端連線與交易，封裝 checks、membership、responses 的 SQL 讀取，不開新交易、不提交、不釋放借用資源。摘要 Repository 與核章提交共用此讀取物件，移除原 internal static 交易入口。stage → config → school → checks → membership → history 鎖定順序與核章提交 XLOCK 保持原樣。無 schema 變更。

- `summary-reader-build.log`：建置 PASS。
- `summary-reader-sql-runner.py` / `summary-reader-sql.log`：摘要、檢核讀取、核章提交與產品 HTTP 回歸 PASS。此 runner 的 SignatureUploadApplicationTests / SignatureUploadHttpTests 分支沒有匹配既有類別；不計為上傳入口證據。
- `summary-reader-upload-sql-runner.py` / `summary-reader-upload-sql.log`：使用實際 UploadApplication_ / UploadHttp_ 方法前綴，額外驗證上傳失敗、重試、撤回與授權，PASS。
- `infra-analyzers-after-summary-reader.log`：完整 Infrastructure CSR 仍 FAIL；摘要 Repository 與新 reader 沒有診斷。剩餘問題保存於 `remaining-infrastructure-after-summary-reader.json`。

僅本地 SQL 容器回歸，非正式驗收。本輪維持 IN_PROGRESS / COMMIT_BLOCKED，無提交或 push。

## 接續修正：進度查詢範圍綁定

移除 SqlSchoolProgressReadRepository.Command；各 SQL 明確綁定期程與學校，並在 GET/list 入口直接分類 SQL 可用性錯誤。外部核章驗證維持在資料庫交易與例外轉換範圍以外，無 schema 或業務規則變更。

`progress-bindings-build.log` 建置 PASS；`progress-bindings-sql-runner.py` / `progress-bindings-sql.log` 驗證進度 GET/list/HTTP、完整名冊、無需檢核、核章證據未知與交易並行，PASS。完整 CSR `infra-analyzers-after-progress-bindings.log` 仍 FAIL，進度讀取本身也尚有 SQL helper 診斷，保存於 `remaining-infrastructure-after-progress-bindings.json`。不得以局部回歸通過結案；下一步整理共用交易內進度快照讀取責任。

HEAD 核對仍 ca2d66ed29d993982e8d42df1b70dff9fdfc7859，分支 feature/openinfo-report-verification-migration。本輪仍未提交、不 push。

## 接續修正：共用交易內進度快照

將進度 SQL 讀取集中至 SqlSchoolProgressSnapshotReader，借用呼叫端的連線與交易，包含名冊、設定、學校、適用集合、回覆與核章證據。GET/list 仍在取得完整快照並釋放 SQL 資源後才驗證外部核章；解鎖、刪核章、適用集合異動與提醒 journal 改用 ReadForWriteAsync，保留原 UPDLOCK/HOLDLOCK 以及 stage → configs → school 順序。適用集合異動前後共用同一 reader 與交易，不快取舊快照。原 internal static 入口移除。未新增資料表，ETag 的 JSON 欄位、順序與內容不變。

- `progress-reader-build.log`：建置 PASS。
- `progress-reader-sql-runner.py` / `progress-reader-sql.log`：進度 GET/list/HTTP、原生核章證據、適用集合、提醒、管理者解鎖及核章刪除相關 SQL 回歸 PASS。驗證範圍以 runner 的實際 filter 為準，不代表全部產品測試或正式驗收。
- `infra-analyzers-after-progress-reader.log`：完整 Infrastructure CSR 仍 FAIL；SqlSchoolProgressReadRepository（含 List）及 SqlSchoolProgressSnapshotReader 無診斷。剩餘清單為 `remaining-infrastructure-after-progress-reader.json`。

本輪保持 IN_PROGRESS / COMMIT_BLOCKED；沒有提交或 push。其餘寫入 Repository 仍有未修正問題，不能因本次進度 reader 通過而宣稱整體完成。

## 接續修正：提醒請求回執 SQL 職責

SqlReminderRequestJournal 將 Lookup 的 SqlCommand 工廠與 ReadAsync 合併為 FindReceiptAsync，由同一操作建立、綁定、執行並釋放指令及 reader。移除 Put；每段 SQL 自行綁定參數。可用性錯誤由公開入口處理。保留原 issuer/subject/period/school/request 唯一查詢條件、交易鎖定、回執狀態驗證、重複回執拒絕與略過紀錄加稽核的原子性。沒有寄送郵件、修改通知設定或新增資料表。

`reminder-journal-build.log` PASS；`reminder-journal-sql-runner.py` / `reminder-journal-sql.log` 透過隔離 SQL 容器驗證略過請求、過期進度拒絕、回執重送及狀態/清單讀取，PASS。完整 CSR `infra-analyzers-after-reminder-journal.log` 仍 FAIL，但此 journal 無診斷；剩餘清單為 `remaining-infrastructure-after-reminder-journal.json`。未宣稱整體通過或正式驗收，本輪仍 IN_PROGRESS / COMMIT_BLOCKED，無新提交。

## 接續修正：提醒狀態與清單

SqlReminderStatusReader 借用呼叫端交易，集中讀取提醒請求與投遞嘗試；狀態 GET 與清單共用同一讀取流程，移除原 internal static 交易入口。清單就地綁定學校與游標參數，保留原固定上界、時間/ID 排序、HOLDLOCK 與 Limit+1 行為。無 schema 變更，未寄信。

ReminderListSqlTests 原碼保存於 `problem-tests/ReminderListSqlTests.cs.original`，SHA256 與問題特徵記於 `problem-tests/reminder-list-case-analysis.json`。分頁案例不再於斷言後操作，固定資料不以測試方法迴圈建立；不存在學校的結果拆成獨立情境。未刪除原始問題案例證據。

- `reminder-read-build.log`：PASS。
- 沿用 `reminder-journal-sql-runner.py`，最終 `reminder-read-sql.log`：提醒回執、狀態、清單（包含拆分案例）PASS。
- `infra-analyzers-after-reminder-read.log`：完整 CSR FAIL；本次提醒狀態/清單/reader 無診斷。
- `sql-test-analyzers-after-reminder-list.log`：完整 CTR FAIL；ReminderListSqlTests 無診斷。

本輪仍 IN_PROGRESS / COMMIT_BLOCKED；未達完整提交與驗收門檻，沒有提交或 push。

## 接續修正：提醒投遞結果

SqlReminderAttemptResultJournal 移除 BindIds 與 Put，由讀取/更新 SQL 自行綁定 ID、結果與 nullable 供應者資訊，保留 SQL 型別、長度、DBNull、鎖定、終態拒絕與提交順序。只整理持久化責任，沒有新增 audit 表寫入或寄送郵件。

原 ReminderAttemptResultJournalSqlTests 保存於 `problem-tests/ReminderAttemptResultJournalSqlTests.cs.original`，SHA256 與錯誤特徵記於 `problem-tests/reminder-attempt-case-analysis.json`。拆開未知結果保存、終態不得改為接受、完整成功回執及無關嘗試拒絕；操作/讀取完成後才斷言，fixture 移除隱藏斷言並使用 instance 初始化。原始錯誤案例可供後續分析。

`reminder-attempt-build.log` 與 `reminder-attempt-sql-runner.py` / `reminder-attempt-sql.log` PASS（模擬供應者回應與隔離 SQL 容器，非外部服務驗收）。`infra-analyzers-after-reminder-attempt.log` 完整 CSR FAIL，但本 journal 無診斷；`sql-test-analyzers-after-reminder-attempt.log` 完整 CTR FAIL，但本測試檔無診斷。本輪 IN_PROGRESS / COMMIT_BLOCKED，無新增提交或 push。

## 接續修正（2026-11-20 接手）：期程、解鎖、核章提交／歷史／刪檔、檢核寫入

接手時 HEAD 仍為 ca2d66ed2，未重做已提交內容。依 handoff 先處理 SqlStageRepository，再處理同型的 SQL 存取 helper：

- SqlStageRepository：期程建立、重送與稽核在同一 Serializable 交易，applock → receipt → stage UPDLOCK/HOLDLOCK → INSERT → audit → receipt 順序不變。移除修改外傳 SqlCommand 的 Bind／Identity，讀取 stage 與 receipt 改為 Repository 實例操作。冪等 payload 由匿名物件改為具名 StagePayload，欄位名稱與順序相同；以獨立程式確認新舊序列化位元組完全相同（IDENTICAL），既有 PayloadHash 不受影響。
- SqlUnlockGrantCreationRepository、SqlSignatureSubmissionRepository、SqlSignatureSubmissionHistoryRepository、SqlSignatureAttachmentDeletionRepository、SqlPreUploadCheckRepository：移除 Command／Identity／Put 工廠，各 SQL 在所屬命令內綁定參數；交易內讀取改為實例操作；SQL 可用性分類直接寫在入口 catch filter。SQL 文字、鎖定提示、參數型別與長度、稽核與冪等寫入順序未變；未新增資料表或業務規則。

驗證：

- stage-build.log、boundary-build.log：Verification.Sql.slnx 建置 PASS。
- stage-sql-runner.py／stage-sql.log：期程 Repository 與 HTTP 44 項情境 PASS（並行同請求、不同請求不得覆寫、requestId 重用、等價時區重送、SQL 失敗回滾後原請求重試、過期回執不重建、他人 subject／issuer 不得取得回執、目錄中斷）。StageMigrationTests 兩項 FAIL：該測試需以 RevertEmptyAsync 清空 schema，隔離庫保留不屬本輪的業務資料，SchemaMigrator 防護拒絕回退；查證後 schema 仍為 v18、25 表、無殘留 trigger 或 fixture-v3 資料。記為環境前置不足，不算 PASS，也不是本輪產品回歸；未刪除他人資料。
- boundary-sql-runner.py／boundary-sql.log：PreUploadCheckCommandTests 全部（核章上傳、提交、歷史、附件讀取、刪檔、刪檔後解鎖、解鎖建立／讀取、摘要與下載 HTTP）、InitialSchoolAssignment、SchoolProgressRead、Stage Repository／HTTP 回歸 PASS。數量僅記執行範圍。
- boundary-unit-tests.log：Verification.slnx 測試 PASS。
- infra-analyzers-at-boundary.log：完整 Infrastructure CSR 仍 FAIL，剩餘清單見 remaining-infrastructure-at-boundary.json（Batch*、ReportConfigCreation、Report、SchoolApplicabilityChange、SourceChange*）。本次修改的六個 Repository 皆無診斷。
- sql-test-analyzers-at-boundary.log：完整 SQL 測試 CTR 仍 FAIL。本輪修改／新增的測試檔中，僅 PreUploadCheckCommandTests.SignatureSubmission.cs 仍有 CTR 診斷；本輪對該檔只加入 v10 降版 fixture 的「目標表非空即拒絕」防護，診斷與本輪起始掃描相同，未新增。

提交邊界：使用者要求「做到一個乾淨的邊界停下來」。依 WI-18-0022 analyzer 仍為 opt-in，以及 WI-06-0055～0060 的既有提交方式，本輪以建置、相關 SQL／HTTP 與單元測試通過、修改檔無新增診斷作為提交門檻；完整 CSR／CTR 失敗如實保留，不宣稱 analyzer gate 通過。WI-06 仍 PARTIAL，未正式驗收，未 push。

## 提交拆分

依使用者要求，本輪原本的單一提交（未 push 的 56b2f4268）在獨立 worktree 重新拆成五個可各自建置的提交：舊表學校檢核讀取與 schema、核章 manifest／journal／檔案儲存、借用交易的讀取器、命令自行綁定參數、問題測試／fixture 防護與證據。跨群組檔案的中間版本只含該群組所需的一兩行呼叫變更，並與接手時保存的原檔逐位元比對。每個提交都先通過 Verification.Sql.slnx 建置；最終樹除本節與 state 外，與 56b2f4268 相同。只有最後一個提交帶本輪 trailer。
