# 校1-1 第二 agent review

審查日期：2026-10-05。最新判定：isolated acceptance PASS；指定兩來源的本輪隔離資料驗收通過，正式 schema／reference 仍未驗。下列先行審查及當時完成條件保留，最終核對見末節。

## 範圍與依據

已讀 CHARTER.md、PRINCIPLES.md、報表 migration SOP、契約 0.6.0／narrative、使用者來源保留決策及 migration-batch-closeout skill。唯讀審查 SchoolFees command、importer、七階段、worksheet reader、system query、contracts、DataTable／JSON／SQL persistence、共用 SQL context／sequence allocator、單元與功能測試、獨立 Python oracle 與其測試；對照 legacy `ImportExcel/OpenData/School/FrmSirdSchoolFeesChargesStandards.cs`。

審查未操作資料庫、未修改 runtime、未 stage。此檔是本 agent 唯一寫入產物。

## 阻擋發現

未發現阻擋本次限定來源、限定離線 CP950 schema 與安全序號初值進入 SQL 驗收的新增缺陷。

## 已確認行為

- Rules 仍按 raw year、resolved university key、ISCED、原系名及 system key 做 first-wins；NBSP 映射不提前合併原 grain。費用保持字串，範圍與 NULL literal 未轉數值。
- NBSP U+00A0 在 ShapeTarget 轉一般空白，並於轉換後計算容量。U+F9E4／U+F969 僅於容量計算投影成已核准 SQL 存值，實際 target row／plan 保留原碼位，未啟用全域 Unicode normalization 或任意問號 fallback。
- SQL oracle 對這兩個相容字比較既有 CP950 存值；JSON oracle 比較原碼位。兩者共用 NBSP 轉空白後的原件推導 expected，expected 不來自 CLI 輸出。
- 七階段效果邊界維持；ReadSource 先核原件／normalized hash，再查參照；Prepare 產完整 17 欄、單次 audit clock 及固定值。JSON 使用新檔限定與 CreateNew，不能覆寫原件。
- SQL sequence 分配、bulk insert 使用同一 context transaction；bulk 例外由 Dispose rollback，包括 sequence 更新。BulkCopy 啟用 CheckConstraints，資料庫 identity 與業務 key 分開。
- Legacy DATA_SOURCE 完整路徑 precedence、學制 header 最後賦值勝出（含查無）、缺 lookup 空字串、原 year 去重後 Int32 轉換及 append 語意維持。
- Shared university CURRENT／ACTIVE／non-old 語意、提前 lookup 錯誤順序、audit clock、normalizer blank-type 限制及離線 identity overlay 都已有文件明示，不將它們誤稱完全 legacy 等價。
- 驗收器執行固定唯讀 SQL，限制 local Docker socket／acceptance container／loopback port 並核 endpoint；process receipt 比對 exit、完整 stdout/outcome、檔案 hash、來源／輸出路徑、時間窗、17 欄、全部既存列與 sequence。失敗要求 Prepare 成功、無 Commit success、指定唯一 CHECK constraint 及後續 retry。

## 證據與完成條件

本次已直接讀取 `src/cli/.local/school11/nbsp-20261005/final/` 的 receipt 及機器結果：build exit 0、unit 1257 passed、校1-1 functional 20 passed、Python stdout 322 passed，JUnit 內實際 testcase 322 個（外層 testsuite tests 屬性寫 350，摘要計數不一致，不使用該屬性作通過數）；測試均無 failure、error 或 skip。這是現存證據核對，並非本 agent 重跑。另核 NBSP RED TRX 為 19 executed／5 assertion failures，GREEN 為 19 passed；CJK RED TRX 為 21 executed／2 assertion failures，build/discovery exit 0。歷史 0.1 的 historical_sequence_gap 與 remediation 不因此抹除。

以下仍為完成前條件：

1. 兩個真來源 JSON／SQL 全欄驗收、兩輪 no-reset append、CHECK 失敗回滾與 retry，以及 sentinel／source hashes 不變，須以本輪實測補齐。
2. 已補讀 task-local `run-acceptance-resume.py`：每次 snapshot 核精確 container ID、endpoint 與 schema；保留每步 schema-before／after hash 並作相等比較，最後另比 initial-live／final-live 的 columns、identity、collation、primary_key。此設計補足長期 oracle 僅核 live 終態 schema 的限制；仍須本輪執行成功才算實測通過。
3. 同步目前進度／handoff 與歷史 review 的最新狀態入口；保留正式 schema／reference NOT_VERIFIED、synthetic reference 與 identity overlay、只涵蓋所驗年度／來源的限制。
4. 現有 sequence allocator 的 Int32 極限溢位是共用既存風險，此次安全初值驗收不證明極限容量；不屬本次 NBSP 修訂造成的回歸。

沒有審核 commit／staged diff 或正式部署；不得用本 review 取代實際資料驗收與提交關卡。

## Roslyn v4 靜態事實核對

直接讀 `src/cli/.local/school11/nbsp-20261005/final/graph.json`，七個 stage 均有對應的 generic stage interface BASE_TYPE relation，輸入／輸出 DTO 與契約鏈一致；七者有 Stage ATTRIBUTE type usage。目標接口在本次 facts 為 EXTERNAL 符號，因此不把它當作跨組件完整解析證明。collection_results 對 INHERITANCE、MEMBER_INTERACTION、REFERENCE、TYPE_USAGE 各記 PRESENT／COMPLETE；這是該 collector 回報範圍，不代表任意方法內容已證明。

七階段順序、Effect／Pure 責任、DI 註冊、Shape 無 IO、Prepare 無資料庫存取及 Commit port 委派，另以 SchoolFeesImporter.cs／SchoolFeesPipelineStages.cs 原始碼核對。交易 rollback 與實際 SQL 行為須由 source review 及資料驗收支持，未从 graph 推論方法內部語意，也未與舊版 graph 數量比較。

## 最終隔離資料驗收複審

獨立以系統 `python3` 載入長期 oracle，執行 `verify_manifest(run_manifest, final_live)`，結果為空錯誤清單，process exit 0。第一次使用 Agent venv 因缺 openpyxl 未啟動驗證；改用已有 openpyxl 的系統 Python 後成功，不修改環境或資料庫。此複審僅讀既存證據及 Excel，沒有資料庫寫入或再次匯入。

證據根目錄：`src/cli/.local/school11/acceptance-resume-20261005/`。核對 `run-manifest.json`、`verification.json`、`initial-live.json`、`final-live.json`，所有 receipt 的 stdout／stderr／outcome／before／after／JSON artifact SHA-256，以及另存的每步 schemaBefore／schemaAfter SHA-256，均通過。固定 fixture SQL 的完整 stdout／stderr hash 與四次 exit 0 亦核對。

| 項目 | 實測與複審結果 |
| --- | --- |
| 原始來源 | 高教 1846 列、技專 1173 列；raw／normalized／manifest hash 與逐格 parity 通過 |
| JSON | 兩 profile 各 exit 0；資料庫維持原 sentinel 1 列與 SEQ 0，完整 17 欄逐列比較通過 |
| 兩輪 SQL | 高教、技專各兩輪，累計 6038 業務列；既存資料保留、未 reset |
| 高教真 CHECK 失敗 | exit 2，全部 6039 列及 SEQ 6038 不變；指定 constraint 與 Prepare success／無 Commit success 通過 |
| 高教 retry | drop constraint 後 exit 0，新增 1846 列，SEQ 7884 |
| 技專真 CHECK 失敗 | exit 2，全部 7885 列及 SEQ 7884 不變；指定 constraint 與階段證據通過 |
| 技專 retry | drop constraint 後 exit 0，新增 1173 列，SEQ 9057 |
| 終態 | 9057 業務列加 1 sentinel，共 9058 列；SEQ 9057，初始 sentinel 17 欄完整不變 |
| Schema | 每步前後及 initial／final 的 columns、identity、collation、primary_key 精確相等 |

高教 JSON 實際各保留 1 個 U+F9E4／U+F969；SQL 逐列 expected 使用已核准的「理／數」儲存投影，完整存值比對通過。兩個 JSON 與最終 SQL 均無 U+00A0；原件導出的 NBSP 欄位在 oracle 以 U+0020 精確比較通過，並非僅以不存在 NBSP 判定。

原件 SHA-256：

- 高教：`c834a798b2f801b9633a8883fee22e12d463c6241ba96c88693464ad5f148c39`
- 技專：`7bcbfbc203a529b858ca96489f59b7ee30a3cf558af4515b96524fb081147722`

最終結論：本輪限定兩來源的 isolated acceptance PASS，未發現阻擋此限定範圍結案的缺陷。正式 schema／reference NOT_VERIFIED、synthetic reference、離線 identity overlay、共用序號 Int32 極限未驗，以及初版 historical_sequence_gap／remediation 界線繼續保留。此結論不等同正式匯入、部署、跨年度或跨表驗收；commit／staged diff 仍未由本 agent 審查。
