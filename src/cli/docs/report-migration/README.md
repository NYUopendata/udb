# 業務盤點與 migration 整合入口

此交付區把歷年單位表冊、既有 migration 工作項目、CLI command 與實際程式放在同一個索引。先閱讀[統一看板](report-migration-checklist.md)，需要篩選及追到程式時使用 [Excel 對照](output/report-migration-matrix.xlsx)。

文件狀態：初版已交付，業務關係待逐筆審定。觀測與整合日期：2026-10-01。

技術對照範圍是 `migration/student-report-migration` 分支，不是全專案各分支的聯集。後續核對遠端 `github1/master`（`5721e8607`）發現主線已有 `institutional-evaluation import`，而本分支尚未納入。146 組「本CLI未找到已確認對應」僅表示此分支的分析結果，需補主線及會計工作分支的差異比對，才能用於全專案缺口排程。

## 交付內容

| 文件 | 內容與權威 |
| --- | --- |
| [整合方案](integration-plan.md) | 分析結果、模型、差異、後續批次與驗證要求 |
| [業務 registry](report-registry.yaml) | 126 個暫定表冊身分、261 組單位表冊關係；關係目前皆為 `candidate` |
| [來源 profiles](source-profiles.yaml) | 261 組來源觀測分類、年度、供應單位線索與格式待確認狀態 |
| [統一看板](report-migration-checklist.md) | 從 registry、技術擷取及原看板產生的業務入口 |
| [Excel 對照](output/report-migration-matrix.xlsx) | 單位表冊、CLI 反查、54 個原工作項目、115 會計來源與 2,670 個工作表觀測 |
| [三欄業務清單](evidence/unit-report-list.csv) | 使用者要求的單位、報表類別、表冊名稱 |
| [146組未確認CLI對應](output/unmapped-business-reports.md) | 本分支未確認對應的完整清單；另有同名合併[77組名稱與提供單位](output/unmapped-business-reports-by-name.md)及[Excel](output/unmapped-business-reports.xlsx) |
| [完整歷年盤點](evidence/112-114-excel-inventory.xlsx) | 1,183 個原始路徑、1,182 個有效 Excel；含輔助、空白、名稱候選與無效 lock file |
| [工作表觀測](evidence/observed-sources.jsonl) | 相對路徑、literal sheet、隱藏及原始標記，不包含 Excel 資料列 |
| [CLI 技術擷取](evidence/cli-contract-map.json) | 33 份 contract、32 個 command 的 handler、Importer、組件、target 與 normalization 參照 |
| [產生工具](../../tools/render_report_migration.py) | 檢查參照及技術檔案漂移，讀取目前各 family 看板，再產生 MD、CSV、Excel |

正式交付位置不等於業務關係已核定。107 組有同業務的 command 候選、3 組對應原待辦、146 組尚無已確認 CLI 對應、5 組名稱待確認；這些分類不能當作 migration 完成率。

## 狀態與來源範圍

Migration 狀態及驗收證據仍以原看板為準：

- [學生看板](../student/report-migration/student-migration-checklist.md)：35 項。
- [會計與共用 normalization 看板](../shared-workbook-normalization/migration-checklist.yaml)：18 項，含 `SUPPORT_ONLY` 及 `DOMAIN_DECISION`。
- [校務看板](../school/report-migration/school-migration-checklist.md)：1 項。

看板狀態由原文件讀取，registry 不複製 `CLI_DONE`。產生檔反映執行工具當下的狀態；原看板變動後需重新產生。學生及校務參照採原始項目名稱，會計採 workbook 代號與 literal sheet，不依賴易漂移的行號。

112–114 來源是 `匯入資料` 目錄的觀測；115 會計四檔是現有 migration 引用來源的補充，單獨保留。第二階段為交付分類，其子單位另欄記錄；台評會目錄歸屬也不直接當作實際產製單位。

`source-profiles.yaml` 目前描述觀測到的單位表冊群組，尚未核定完整 headers、期間或 sheet aliases。Normalization ID 是候選參照。112–114 觀測的 `sha256`、`data_period`、`acceptance_ref` 尚未補齊，保留空值；本次沒有重新匯入或執行 DB 驗收。

來源根目錄使用 `local-imports`、`accounting-115` aliases。查找原檔時由操作者在本機綁定根目錄，再接上 `relative_path`；產生工具不要求特定使用者的 `/home` 路徑或原始 Excel 存在。

## 產生與查詢

在 repository 根目錄執行，Python 環境需有 `PyYAML` 與 `openpyxl`。

```sh
python3 src/cli/tools/render_report_migration.py --check
python3 src/cli/tools/render_report_migration.py
python3 src/cli/tools/render_report_migration.py --unit 第二階段 --output-dir temp/report-migration-second-stage
python3 src/cli/tools/render_report_migration.py --year 113 --output-dir temp/report-migration-113
python3 src/cli/tools/render_report_migration.py --command student-stat-student-statistics --output-dir temp/report-migration-command
```

年度查詢表示該年有觀測紀錄，包含僅 X、未提供、刪除等原始標記；不代表實際有資料。篩選輸出須指定獨立目錄，完整來源證據及原工作項目仍保留於 Excel 的其他工作表。

技術對照是本次分析的擷取快照，以 [SHA256 清單](evidence/technical-input-sha256.json) 保護 218 個技術輸入。Contract、路由、handler、Importer、組件或 normalization 檔案變更時，工具會停止，需重新分析並審閱技術擷取；不可只更新 hash 來略過差異。此工具負責產生檢視，不是完整的 Excel 重掃或技術重新擷取工具。

若只需重新確認契約 YAML 能否解析，可執行：

```sh
python3 src/cli/tools/render_report_migration.py --refresh-contract-parsing
```

此操作更新契約索引中的解析錯誤、analysis/render facts 及既有 Excel 的解析狀態欄，並將本次語法檢查雜湊另存為 `evidence/contract-parse-sha256.json`。它保留 command、欄位對應等技術擷取內容，且不改 `technical-input-sha256.json`。因此解析成功後，技術內容有變更時 `--check` 仍會拒絕過期索引。此操作不可與 `--check` 或篩選參數合併；可用 `--output-dir` 指定要更新的既有輸出檢視。

## 後續工作

- 補主線校務評鑑及會計工作分支的技術對照，重新判定跨分支業務缺口；保留各版本的驗收範圍。
- 逐筆核定業務身分、來源格式及多對多關係，再將有證據的 `candidate` 分類為 direct、shared、derived 或 support。
- 修正 SIRD 修讀情形 contract 的 YAML 語法問題並執行契約檢查；目前技術擷取明載分段讀取限制，`--check` 不代表 contract schema 通過。
- 將學生看板補為機器可讀資料，保留原 35 項與全部 closeout 證據。
- 核對本機 114 統計處 PART3 與既有學1-1驗收來源的 hash 差異，再比較 headers、期間及資料列。
- 補來源版本 hash、資料期間及回放證據；115 會計、SIRD 新來源線索與 STUDB 重複入口依原阻塞原因分批處理。

原始分析腳本與審閱草稿仍留在 `temp/excel-report-inventory/`。正式區的產生流程只讀取已交付的索引、證據及 repository 原文件。
