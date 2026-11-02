# 研4填充後架構與測試審查

## 基準及判定

2026-10-04，contract 1.0.0、Expected Graph 保持鎖版內容。Observed 的 28 個型別集合、7 個 stage binding（含順序與輸入／輸出）與 Expected 一致；314 個 scoped call／construction／delegate facts，semantic errors 為 0。`observed-graph.json` 的 `errors` 為空，結構檢查 PASS_STRUCTURAL_ONLY。

contract SHA-256：`a0e035f90786fc15f30628012eb93c7497d963f653131d4ff1fec2d683b8df98`。

Expected SHA-256：`9e0457d6c24eff219a56672da7f6d9a48d50072cc0fe945ce4503f7c1e85aa9d`。

## 責任與依賴審查

- Program 委派 IntellectualPropertyCommand；Command 僅驗參數、組裝 provider／query、呼叫 importer 及輸出 summary，無 SQL 或業務計算。
- Importer 每次建立獨立 context、warning state 與 DI scope，只呼叫一次既有 TrackedPipelineExecutor，使用既有七階段 Definition。無新 builder、executor、stage interface 或第八階段，kernal 不變。
- ReadSource 驗證原檔與正規化檔 SHA，讀取儲存格座標，僅透過共用 IUniversityQueryService.GetUniversityKey 取得 current／non-old 學校參照；Rules 不再連資料庫。
- Validate 檢查 16 欄名稱、唯一性、列寬及非空資料；Rules 依年度／學校／單位分組與方式配對，輸出 immutable business data 及警告。Shape 依固定 kind／organization 順序展開並檢查 numeric(20,2) 可表示性；均無直接檔案／SQL／Console 效果。
- Rules wrapper 擷取成功的 immutable warning snapshot；同 importer 重複使用仍每次新建 state。後段失敗由 importer 投影警告，不修改共享 context／executor。
- PrepareWrite 使用注入 clock 產生單批時間，檢查 codepage 950 容量並投影 16 欄資料，RPT_SEQ 保留零 placeholder，不配號。
- Commit 只呼叫持久化 port。SQL adapter 先查 identity／文字 codepage，再使用同一 context transaction 配 SEQ_RPT、bulk insert、commit。共用 SqlAccountingDbContext 使用 CheckConstraints、不使用 KeepIdentity；未完成時 Dispose rollback。這是程式審查結果，尚非實際 SQL rollback 證據。
- JSON adapter 以 CreateNew 保護既有檔案；ProjectResult 投影筆數、警告、persistence 與 trace，無新增外部效果。

圖未涵蓋所有 transitive helper effects、DI runtime dispatch 或資料等價性；上述人工檢查及測試補足目前審查，資料庫行為仍留待隔離验收。

## 第二輪測試證據

入口填充前新增 4 項 CLI 測試。第一次執行遭遇 sequence 陣列 Count／Length 編譯錯誤，不計 RED；修正後取得可執行 RED：33 項中 27 passed、6 failed，其中 4 項入口未填充、2 項 manifest tamper 錯誤分類不符。後者根因是 InvalidDataException 未被 manifest 專用 catch 收斂，落入 UnexpectedImportError；加入精確例外類型，不放寬斷言。

- RED：`/tmp/research4-command-red-retry.log`。
- 研4 GREEN：`/tmp/research4-filled-tests.log`，33 passed、0 failed、0 skipped；同時建置 CLI 與測試專案成功。
- 完整 CLI solution：`/tmp/research4-full-suite.log`，1676 passed、0 failed、1 skipped。包含 Unit 1269、Functional 221、Integration 61、Analyzer 9、Architecture 37、AcademicExchange 46、IntellectualProperty 33。
- 跳過的是 `CurrentUniversityLookupSqlTests.Formal_key_and_current_school_boundaries_hold_in_a_rolled_back_transaction`，不計正式學校參照驗證。
- Roslyn 輸入 `/tmp/research4-filled-roslyn-inputs`、完整原始圖 `/tmp/research4-filled-roslyn.json`；可重跑指令見 `architecture.py`，Expected 不可覆寫。

## 尚未完成

兩份 contract 原始 Excel 的正規化與逐格核對、隔離 DB bootstrap／schema gate、各兩輪不重設重播、全欄位／合計比較、CHECK 故障 rollback 及 retry，尚未執行。允許採使用者核准的 IDENTITY(101,3)、Chinese_Taiwan_Stroke_CI_AS、模擬學校對照；正式 schema／reference 仍為 NOT_VERIFIED。不得將本文件的 GREEN 當成研4完整驗收完成。
