# 校務評鑑認可結果匯入與發布 Workflow

## Metadata

- item_type: `runbook`
- status: `implemented`
- owner: `OpenData`
- source_chain:
  - [`校務評鑑 CLI 匯入契約`](../../../src/cli/docs/contracts/institutional-evaluation.contract.yaml)
  - [`校務評鑑測試設計`](../../../src/cli/docs/evaluation-institutional-evaluation/test-design.md)
  - [`校務評鑑認可結果稽核規格`](../../design/specs/institutional-evaluation-audit/README.md)
  - [`IE-20260713-14-OPERATION` 證據](../../evidence/institutional-evaluation/2026-07-13-14-institutional-evaluation-operation/README.md)
  - [`2026-07 校務評鑑匯入作業經驗`](../../lessons-learned/institutional-evaluation-import-2026-07.md)
  - [`2026-08 技專第二週期校務評鑑作業經驗`](../../lessons-learned/institutional-evaluation-import-2026-08.md)

## 正式放置位置

本文件應固定放在 `core/operations/institutional-evaluation-import/README.md`。理由是它描述可重複執行的 runbook、人工 gate 與操作標準；不是業務規格、外部輸入或衍生閱讀 View。

相關資訊的唯一歸屬如下：

| 資訊 | 放置位置 | 權威邊界 |
| --- | --- | --- |
| 匯入行為與欄位規則 | `src/cli/docs/contracts/institutional-evaluation.contract.yaml` | CLI contract |
| 測試與驗收條件 | `src/cli/docs/evaluation-institutional-evaluation/test-design.md` | test design |
| 稽核業務規則 | `core/design/specs/institutional-evaluation-audit/` | spec，不放 SQL |
| 人員／Agent 操作流程 | `core/operations/institutional-evaluation-import/` | 本 workflow |
| 可重播來源轉換器 | `core/operations/institutional-evaluation-import/scripts/` | 只做具來源雜湊與批次契約的 deterministic 轉換 |
| View DDL、SP、修補與 Backfill SQL | `core/operations/database/institutional-evaluation/` | 可執行資料庫資產；檔案存在不等於已部署 |
| 每次執行輸出 | `core/evidence/institutional-evaluation/<evidence-id>/` | 不可覆寫的 evidence |
| 外部 PDF／Excel | `external/import/` | 外部輸入，不自動成為正式真相 |
| 回顧與固定改進規則 | `core/lessons-learned/` | 經驗資產 |
| 閱讀投影 | `view/` | 可再生，不得反向定義 core |
| 連線字串與憑證 | repo 外的 secret store／本機未追蹤設定 | 永不寫入 evidence 或 Git |

## 人員與 AI／Agent 的共同入口

開始任何校務評鑑匯入工作時，依序完整閱讀：

1. [`CHARTER.md`](../../../CHARTER.md) 與 [`PRINCIPLES.md`](../../../PRINCIPLES.md)。
2. 本 workflow。
3. [CLI contract](../../../src/cli/docs/contracts/institutional-evaluation.contract.yaml)、[敘事](../../../src/cli/docs/contracts/narratives/institutional-evaluation.md)與[測試設計](../../../src/cli/docs/evaluation-institutional-evaluation/test-design.md)。
4. [稽核規格](../../design/specs/institutional-evaluation-audit/README.md)與[資料庫作業說明](../database/institutional-evaluation/README.md)。
5. [最新證據索引](../../evidence/institutional-evaluation/README.md)及相關 lessons learned。
6. 本次 `external/import/` 來源檔、實際 CLI 程式與測試。

AI／Agent 完成閱讀後，必須先回報下列四類，不得直接寫資料庫：

- `已確認`：來源檔、雜湊、Git SHA、契約版本、預期筆數與環境標籤。
- `尚待確認`：來源核准、目標資料庫 identity、重覆處理、發布與 Backfill 決策。
- `風險`：dirty worktree、schema 差異、缺少 audit、View 篩選或無回滾條件。
- `下一個人工 gate`：只列一個即將需要的核准決定。

供使用者交給 AI／Agent 的啟動指令：

```text
依 core/operations/institutional-evaluation-import/README.md 執行校務評鑑匯入前置作業。
先完成唯讀盤點並建立 evidence manifest；將已確認、尚待確認、風險與下一個人工 gate 分開回報。
G1 只能在可拋棄的 Docker `Test` 資料庫執行 MSSQL 實寫驗收；未取得 G2 明確核准前，
不得對正式資料庫寫入。啟用、停用、View DDL 與 audit Backfill 仍各受後續 gate 管制。
```

## Gate 與角色

| Gate | 決定 | 最低證據 | 核准者 |
| --- | --- | --- | --- |
| G0 來源 | 本次使用哪個來源版本 | 檔名、大小、SHA-256、來源單位／日期 | 資料 owner |
| G1 Docker 驗收 | 隔離 Test MSSQL 是否已通過且可重現 | fresh volume、365 筆基準、兩輪 100 筆實寫、逐值查核、替換 rollback、清場與 teardown | 作業執行者＋reviewer |
| G2 正式寫入 | 是否允許對指定正式資料庫新增候選列 | G1 pass、正式庫唯讀重查、來源 hash、schema／重覆／audit 預檢、候選列不會改變 live View 輸出的證明 | 資料庫作業核准者 |
| G3 發布 | 是否將新批次 `N→Y` | 正式寫入後新連線查核、逐筆清單、audit 計畫 | OpenData owner |
| G4 修正 | 哪些舊列停用或是否改 View | 新舊業務鍵比對、預覽 SQL、影響筆數、回滾條件 | OpenData owner＋DBA |
| G5 Backfill | 是否補登歷史 audit | 目前狀態佐證、補登推導、唯一 PatchId | OpenData owner＋DBA |
| G6 封存 | 證據是否完整可關閉 | manifest、receipts、查核、核准與限制 | reviewer |

G1 只允許異動可拋棄的本機測試容器；G2 至 G5 才涉及正式資料狀態。
AI／Agent 不得以「前一步通過」推定下一個 gate 已核准。

## 每一步操作工具與語法索引

本節是操作介面索引，不取代後續各步驟的判斷條件。分類方式如下：

- **專案工具**：repo 內受版本控制的 CLI、Python runner、shell script 或 SQL asset；應優先使用。
- **標準工具**：作業系統或既有 runtime 提供的 `mount.cifs`、`sha256sum`、`dotnet`、`docker`、`sqlcmd`、`jq`、`git`、`gh`。
- **僅有語法**：目前沒有受治理 wrapper；必須把下列 SQL 或 shell 語法、輸出及人工判斷保存成 evidence。
- **人工 gate**：不是工具，也不能由前一個成功結果自動推導；以 gate request／authorization evidence 保存核准範圍。

所有 `<...>` 都必須由本次 manifest 或人工核准提供。credential、connection string、token 不得直接填入命令、receipt 或 Git；只能由 repo 外的 credentials file、secret store、未追蹤設定或環境變數注入。

### 前置：修復 OpenInfo 掛載與保存來源

- 工具：標準工具 `mount.cifs`、`findmnt`、`test`、`cp`、`cmp`、`stat`、`sha256sum`。
- 寫入邊界：只建立掛載點及保存外部來源；不連線資料庫。
- 本批使用 CIFS 3.1.1；若現有掛載仍可讀，不得為了重掛而先卸載。

```bash
mkdir -p /home/cys/mnt/openinfo
findmnt --target /home/cys/mnt/openinfo

# 只有 findmnt／讀取檢查證明掛載失效時，才卸載精確目標後重掛。
sudo umount /home/cys/mnt/openinfo
sudo mount -t cifs //140.125.180.162/OpenInfo /home/cys/mnt/openinfo \
  -o credentials=<repo外credentials檔>,vers=3.1.1,iocharset=utf8,uid="$(id -u)",gid="$(id -g)"

mounted_source='/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626.xlsx'
local_source='external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626.xlsx'

test -r "$mounted_source"
mkdir -p 'external/import/校務評鑑/115.08.28提供'
cp --no-clobber --preserve=timestamps -- "$mounted_source" "$local_source"
cmp --silent -- "$mounted_source" "$local_source"
stat -c '%s %n' -- "$local_source"
sha256sum -- "$local_source"
```

### 步驟 0／G0：建立 evidence ID、manifest 與來源核准

- 專案工具：`evidence-manifest.template.json`。
- 標準工具：`mkdir`、`cp`、`git`、`sha256sum`。
- 人工 gate：G0；必須保存來源 owner 對精確檔名、大小、SHA-256、提供單位／日期的決定。

```bash
evidence_id='<IE-YYYYMMDD-batch-id>'
evidence_dir="core/evidence/institutional-evaluation/$evidence_id"

mkdir -p "$evidence_dir"
cp --no-clobber \
  core/operations/institutional-evaluation-import/evidence-manifest.template.json \
  "$evidence_dir/execution-facts.json"

git branch --show-current
git rev-parse HEAD
git status --short
sha256sum -- "$local_source"
```

沒有自動核准工具。G0 evidence 至少必須具備下列語意欄位；`approved_by` 不得由 Agent 自填推定值：

```json
{
  "gate": "G0",
  "decision_status": "approved-for-preflight",
  "approved_by": "<資料 owner>",
  "source_path": "<精確路徑>",
  "source_sha256": "<64 位 SHA-256>",
  "database_mutation_authorized": false
}
```

### 步驟 1：來源與契約預檢、寬表轉七欄長表

- 專案工具：`prepare_tvedb_cycle2_1150626.py`。
- 標準工具：Python 3、`openpyxl`、`sha256sum`。
- 寫入邊界：只新增衍生 Excel 與 transformation receipt；不得覆寫外部原檔。

```bash
python3 core/operations/institutional-evaluation-import/scripts/prepare_tvedb_cycle2_1150626.py \
  --source 'external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626.xlsx' \
  --baseline 'external/import/校務評鑑/114.11.05提供/技專-校務評鑑二週期結果(台評會提供)_奉核.xlsx' \
  --output 'external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626_ImportExcel.xlsx' \
  --receipt "core/evidence/institutional-evaluation/$evidence_id/transformation-receipt.json" \
  --force

sha256sum \
  'external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626.xlsx' \
  'external/import/校務評鑑/114.11.05提供/技專-校務評鑑二週期結果(台評會提供)_奉核.xlsx' \
  'external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626_ImportExcel.xlsx'
```

### 步驟 2：程式、測試與 build 預檢

- 標準工具：.NET SDK `dotnet`；本 repo 的正式 receipt 可由 `test`／`build` skill 產生。
- 寫入邊界：只產生 build/test artifact；不寫資料庫。

```bash
set -o pipefail

dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj \
  --filter FullyQualifiedName~InstitutionalEvaluation \
  2>&1 | tee "$evidence_dir/institutional-evaluation-focused-test.log"

dotnet test src/cli/IPWeb.AccountingImport.slnx \
  2>&1 | tee "$evidence_dir/dotnet-test.log"

dotnet build src/cli/IPWeb.AccountingImport.slnx -c Release --no-restore \
  2>&1 | tee "$evidence_dir/release-build.log"

python3 -m unittest discover -s src/cli/tests/python -p 'test_*.py' \
  2>&1 | tee "$evidence_dir/python-test.log"
```

### 步驟 3：正式資料庫唯讀預檢

- 專案工具：目前沒有涵蓋初始 G2 schema／重覆／View 全項目的單一 wrapper。
- 標準工具：使用唯讀 credential 的 `sqlcmd` 或 `pymssql` 新連線。
- 僅有語法：至少執行下列 T-SQL 並將 result sets 保存到 evidence；不得把 credential 寫在命令列。

```sql
SET NOCOUNT ON;

SELECT ORDINAL_POSITION, COLUMN_NAME, DATA_TYPE,
       CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA = 'dbo'
  AND TABLE_NAME = 'SIRD_INSTITUTIONAL_EVALUATION'
ORDER BY ORDINAL_POSITION;

SELECT
  OBJECT_ID('dbo.SIRD_INSTITUTIONAL_EVALUATION', 'U') AS main_table_id,
  OBJECT_ID('dbo.sird_institutional_evaluation_log', 'U') AS log_table_id,
  OBJECT_ID('dbo.OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW', 'V') AS view_id;
```

序號狀態只能用下列唯讀語法查核；不得呼叫配置序號的程式或執行 `UPDATE`：

```sql
SELECT ID, NOW_VALUE
FROM dbo.SYS_SEQ
WHERE ID = 'SEQ_RPT';

SELECT MAX(rpt_seq) AS max_rpt_seq
FROM dbo.SIRD_INSTITUTIONAL_EVALUATION;

SELECT cycle_seq, cycle_start, cycle_end, data_source, active, COUNT(*) AS rows
FROM dbo.SIRD_INSTITUTIONAL_EVALUATION
WHERE cycle_seq = 2 AND cycle_start = 113 AND cycle_end = 117 AND data_source = 'TVEDB'
GROUP BY cycle_seq, cycle_start, cycle_end, data_source, active;

SELECT cycle_seq, cycle_start, cycle_end, data_source,
       university_key, category, COUNT(*) AS duplicate_rows
FROM dbo.SIRD_INSTITUTIONAL_EVALUATION
WHERE active = 'Y'
GROUP BY cycle_seq, cycle_start, cycle_end, data_source, university_key, category
HAVING COUNT(*) > 1;

SELECT OBJECT_DEFINITION(
  OBJECT_ID('dbo.OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW')
) AS view_definition;
```

### 步驟 4：JSON 預寫入

- 專案工具：`IPWeb.AccountingImport.Cli institutional-evaluation import`。
- 寫入邊界：`--target json` 只輸出 JSON，但會用正式環境的 `UniversityQueryService` 做唯讀查詢。

```bash
IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT=Production \
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- \
  institutional-evaluation import \
  --profile tvedb-cycle2-1150626 \
  --file 'external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626_ImportExcel.xlsx' \
  --sheet 校務評鑑 \
  --target json \
  --output "$evidence_dir/json-prewrite.json"
```

### 步驟 5／G1：Docker Test MSSQL 兩輪實寫驗收

- 專案工具：
  - `generate_tvedb_cycle2_container_baseline.py`
  - `docker/accounting-import-mssql/run.sh`、`down.sh`
  - `IPWeb.AccountingImport.Cli --target mssql`
  - `verify_institutional_evaluation_mssql_acceptance.py`
  - `run_tvedb_cycle2_container_replacement_preview.py`
  - `sql/04-clear-report-tables.sql`、`sql/90-verify.sql`
- 標準工具：Docker Compose、`docker exec`、容器內 `sqlcmd`。
- 寫入邊界：只准異動 `accounting-import-mssql/IPWEB_ACCOUNTING_IT` 專用容器與 volume。

```bash
python3 core/operations/institutional-evaluation-import/scripts/generate_tvedb_cycle2_container_baseline.py \
  --source "$local_source" \
  --baseline 'external/import/校務評鑑/114.11.05提供/技專-校務評鑑二週期結果(台評會提供)_奉核.xlsx' \
  --output docker/accounting-import-mssql/.local/generated/05-institutional-evaluation-baseline.sql \
  --report "$evidence_dir/container-baseline-seed.json" \
  --force

bash docker/accounting-import-mssql/down.sh -v
bash docker/accounting-import-mssql/run.sh

docker exec -i accounting-import-mssql /bin/bash -lc \
  'exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -b -v DB_NAME=IPWEB_ACCOUNTING_IT -i /dev/stdin' \
  < docker/accounting-import-mssql/.local/generated/05-institutional-evaluation-baseline.sql

IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT=Test \
IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING='<由未追蹤設定注入的 Test 連線字串>' \
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- \
  institutional-evaluation import \
  --profile tvedb-cycle2-1150626 \
  --file 'external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626_ImportExcel.xlsx' \
  --sheet 校務評鑑 \
  --target mssql

python3 src/cli/tools/acceptance/verify_institutional_evaluation_mssql_acceptance.py \
  --xlsx 'external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626_ImportExcel.xlsx' \
  --baseline-xlsx 'external/import/校務評鑑/114.11.05提供/技專-校務評鑑二週期結果(台評會提供)_奉核.xlsx' \
  --expected-xlsx-sha256 f3ecdedc35f0942b667d2ade6b02b607e7b75a8bf43908e23e31ec226dc755ae \
  --output "$evidence_dir/container-run-<n>-mssql-verification.json"

python3 core/operations/institutional-evaluation-import/scripts/run_tvedb_cycle2_container_replacement_preview.py \
  --procedure core/operations/database/institutional-evaluation/20260831_sird_institutional_evaluation_replace_active_batch.sql \
  --receipt "$evidence_dir/container-run-<n>-replacement-rollback.json" \
  --raw-output "$evidence_dir/container-run-<n>-replacement-rollback.txt" \
  --run-label "run-<n>"
```

`<n>` 必須依序為 1、2；兩輪之間使用 `04-clear-report-tables.sql` 清到主表 0、log 0、sequence 0。第二輪與 `90-verify.sql` 通過後才執行：

```bash
bash docker/accounting-import-mssql/down.sh -v
```

G1 是人工 gate；工具只產生 receipt，不會自動授權 G2。

### 步驟 6／G2：正式候選寫入

- 專案工具：`IPWeb.AccountingImport.Cli --target mssql`。
- 人工 gate：G2 gate request 必須精確核准 profile、來源 SHA-256、資料庫 identity、預期 100 筆及 `ACTIVE=N`。
- 寫入邊界：只新增候選列；不啟用、不停用舊列、不部署 View／SP、不做 Backfill。

```bash
IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT=Production \
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -c Release --no-build -- \
  institutional-evaluation import \
  --profile tvedb-cycle2-1150626 \
  --file 'external/import/校務評鑑/115.08.28提供/技專-校務評鑑二週期結果(台評會提供)-1150626_ImportExcel.xlsx' \
  --sheet 校務評鑑 \
  --target mssql
```

### 步驟 7：G2 提交後獨立新連線驗證

- 專案工具：目前沒有獨立的 G2 production verifier wrapper。
- 標準工具：另一個 process 的 `sqlcmd` 或 `pymssql` 唯讀新連線。
- 僅有語法：以 G2 receipt 的 `RPT_SEQ` 範圍代入，保存 result set；不得沿用 CLI 寫入連線。

```sql
SELECT @@TRANCOUNT AS transaction_count;

SELECT active, COUNT(*) AS rows, MIN(rpt_seq) AS min_rpt_seq, MAX(rpt_seq) AS max_rpt_seq
FROM dbo.SIRD_INSTITUTIONAL_EVALUATION
WHERE rpt_seq BETWEEN <first_rpt_seq> AND <last_rpt_seq>
GROUP BY active;

SELECT category, value, COUNT(*) AS rows
FROM dbo.SIRD_INSTITUTIONAL_EVALUATION
WHERE rpt_seq BETWEEN <first_rpt_seq> AND <last_rpt_seq>
GROUP BY category, value
ORDER BY category, value;

SELECT rpt_seq,
       CONVERT(nvarchar(100), name) AS name_as_nvarchar,
       CONVERT(varbinary(200), name) AS name_as_cp950_bytes
FROM dbo.SIRD_INSTITUTIONAL_EVALUATION
WHERE rpt_seq BETWEEN <first_rpt_seq> AND <last_rpt_seq>
ORDER BY rpt_seq;

SELECT COUNT(*) AS live_view_rows
FROM dbo.OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW;
```

### 步驟 8／G3＋G4：替換預演、正式切換與提交後驗證

- 專案工具：`run_tvedb_cycle2_production_replacement.py`。
- SQL asset：`20260831_sird_institutional_evaluation_replace_active_batch.sql`。
- 人工 gate：preview 與正式 commit 是兩次不同核准；`commit` 只接受 `approved-for-execution`、PatchId 相符且 authorization phrase 為「正式切換」的 request。
- 寫入邊界：`preflight`、`verify` 唯讀；`commit` 在單一明示交易持久化 SP、100 筆 `N→Y`、100 筆 `Y→N` 與 200 筆 audit。

```bash
python3 core/operations/institutional-evaluation-import/scripts/run_tvedb_cycle2_production_replacement.py \
  --mode preflight

# 僅在取得精確的「正式切換」核准後：
python3 core/operations/institutional-evaluation-import/scripts/run_tvedb_cycle2_production_replacement.py \
  --mode commit

# 必須由另一個 process 開新連線：
python3 core/operations/institutional-evaluation-import/scripts/run_tvedb_cycle2_production_replacement.py \
  --mode verify
```

### 步驟 9：重覆資料、修正與 View

- 專案工具：受治理 View DDL `20260831_opendata_moe_institutional_evaluation_tvedb_cycle2_report_view_active_filter.sql`。
- 專案工具現況：沒有獨立 View deployment wrapper；本批以 `pymssql` autocommit connection 搭配明示 SQL transaction 執行。
- 人工 gate：View DDL 授權獨立於 G2；部署前先 rollback preview，輸出不變後才可另行 commit。
- 僅有語法：

```python
connection.autocommit(True)
cursor.execute("SET XACT_ABORT ON; BEGIN TRANSACTION;")
cursor.execute("SELECT @@TRANCOUNT")
assert cursor.fetchone()[0] == 1
cursor.execute(governed_view_ddl_without_sqlcmd_go)
# 在同一交易核對 73 列及 semantic hash；任何差異都先 ROLLBACK。
cursor.execute("ROLLBACK TRANSACTION")
```

正式部署重開新連線並重做相同 precheck；只把最後一行改成 `COMMIT TRANSACTION`。提交後再開第三個新連線查 `@@TRANCOUNT=0`、definition hash、73 列與 semantic hash。不得使用 autocommit 關閉的 driver 連線再手動 `BEGIN`。

### 步驟 10／G5：歷史 audit Backfill

- 專案工具：`20260714_sird_institutional_evaluation_deactivation_audit_backfill.sql`。
- 人工 gate：G5；本次 TVEDB 第二週期不需要 Backfill，因正式替換已同步建立 200 筆 audit。
- 語法：首次只能執行檔案內預設的 `ROLLBACK TRANSACTION`；確認 result sets 後另行核准，才建立一份明示 `COMMIT` 的受治理執行版本。

```bash
sqlcmd -S <server> -d <database> <repo外安全驗證參數> -b \
  -v PatchId='<唯一PatchId>' \
  -i core/operations/database/institutional-evaluation/20260714_sird_institutional_evaluation_deactivation_audit_backfill.sql
```

### 步驟 11／G6：證據完整性審查與封存

- 自動工具：目前沒有可自動核准 G6 的工具；`aagp-audit governance status` 在本 repo 的已知限制另見本批 evidence。
- 標準工具：`jq`、`sha256sum`、`git diff --check`、Markdown link checker（若環境有安裝）。
- 人工 gate：reviewer 必須核對來源、授權、receipts、限制與外部檔案保存決策，才能將 status 由 `in-progress` 改成 `complete`。

```bash
find "$evidence_dir" -type f -name '*.json' -print0 \
  | xargs -0 -n1 jq -e . >/dev/null

sha256sum -- "$local_source"
git diff --check
git status --short
```

G6 沒有「成功命令」可以取代人工審查；若 evidence 有缺漏，只能維持 `in-progress` 或標示 reconstructed 狀態。

### 版本控制與 PR 交付（不屬資料庫 gate）

- 專案／Agent 工具：若環境已安裝 `coding` skill，使用 `coding commit collect/plan/stage/batch-commit` 與 `coding pr collect/validate-draft/submit-github`。
- 標準工具 fallback：`git`、GitHub CLI `gh`。
- 權限邊界：commit／push／PR 必須由使用者明確要求；dirty worktree 使用 temporary `GIT_INDEX_FILE`，不得納入無關路徑。

```bash
git fetch -p origin
git switch -c <branch>

python3 <coding.py> commit collect --repo "$PWD"
python3 <coding.py> commit plan --repo "$PWD" --input <collect-facts.json>
python3 <coding.py> commit batch-commit --repo "$PWD" --input <batch-workflow.json> --dry-run
GIT_INDEX_FILE=<temporary-index> \
  python3 <coding.py> commit batch-commit --repo "$PWD" --input <batch-workflow.json> --auto-stage

git diff --check origin/master...HEAD
git push -u origin <branch>

python3 <coding.py> pr collect --repo "$PWD" --base master --change-scope committed-only
python3 <coding.py> pr validate-draft --repo "$PWD" --base master \
  --title-file <title.txt> --body-file <body.md> --mode strict
python3 <coding.py> pr submit-github --repo "$PWD" --base master \
  --title-file <title.txt> --body-file <body.md> --mode strict
```

沒有 `coding` skill 時的最小 fallback 語法如下；仍須自行完成 scoped staging、測試、PR template 與 secret 檢查：

```bash
git add -- <本批精確路徑>
git commit -m '<type: zh-TW subject>'
git push -u origin <branch>
gh pr create --base master --head <branch> --title '<已驗證標題>' --body-file <body.md>
```

## Workflow

### 0. 建立作業識別與證據目錄

1. 產生 evidence ID，例如 `IE-20260901-114H2-CYCLE3-01`。
2. 從 [`evidence-manifest.template.json`](evidence-manifest.template.json) 複製一份 manifest 至：

   ```text
   core/evidence/institutional-evaluation/<evidence-id>/execution-facts.json
   ```

3. 在執行任何測試或查詢前填入來源路徑、SHA-256、Git branch／commit、dirty paths、操作環境標籤與 G0 決定。
4. 連線字串、帳密、token、伺服器憑證內容不得寫入 manifest、stdout 或 Git。

停止條件：來源版本或 SHA-256 尚待確認、目標環境無法識別、工作樹含無法隔離的相關變更。

### 1. 來源與契約預檢

1. 先從 contract 選定且明示 `--profile`；未指定時雖會沿用舊 profile，但正式作業不得依賴隱含預設值。
2. CLI 輸入 Excel 的標題必須為 `週期、起、迄、學校代碼、學校名稱、項目、值`。若外部來源是寬表，先使用該 profile 指定的受治理轉換器，外部原檔不得被覆寫。
3. 學校代碼以文字處理並保留前導零；每校分類集合、週期、來源、值域、學校數、列數與結果分布均由選定 profile 決定，不得固定假設為兩項或 20 列。
4. 將原始來源、比較基準、機器匯入檔的路徑、大小、SHA-256、轉換 receipt、解析筆數及拒絕項目寫入同一 evidence ID。
5. `tvedb-cycle2-1150626` 必須使用 [`prepare_tvedb_cycle2_1150626.py`](scripts/prepare_tvedb_cycle2_1150626.py)，並取得 73 校同名單、20 校差異、100 列、69 筆通過、11 筆有條件通過與 20 筆 `-` 備註的結果；連續重跑輸出 SHA-256 必須一致。

停止條件：來源與 contract 不一致、同一學校缺列／多列、來源不是已核准版本。

### 2. 程式與測試預檢

至少執行聚焦測試；若程式、contract 或持久化行為有變更，再執行完整 CLI solution：

```bash
dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj \
  --filter FullyQualifiedName~InstitutionalEvaluation

dotnet test src/cli/IPWeb.AccountingImport.slnx
```

stdout／stderr 必須保存到本次 evidence 目錄；只在聊天或 `/tmp` 顯示不算完成證據。

### 3. 資料庫唯讀預檢

以唯讀權限完成並保存下列結果：

1. `INFORMATION_SCHEMA.COLUMNS` 的實體欄名、順序與型別，確認大小寫與 BulkCopy mapping 一致。
2. `sird_institutional_evaluation`、對應 log 表、trigger 與必要 sequence 的存在狀態。
3. 以週期、來源、學校、項目比對既有資料；日期只能縮小範圍，不能單獨決定停用目標。
4. 目標報表 View 的實際定義是否含 `ACTIVE='Y'`，以及目前 `ACTIVE` 分布。
5. 寫入前 `MAX(rpt_seq)` 與預期配置範圍。

停止條件：schema 與程式 mapping 不一致、重覆處理尚未決定、log 寫入能力不存在，或候選列即使為 `ACTIVE=N` 仍會被 live View 輸出。不得把「未啟用」推定為「不會發布」。

### 4. JSON 預寫入

JSON 目標不得產生資料庫寫入，但仍會使用 `UniversityQueryService` 查詢學校鍵值；這不是完全離線模式。

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- \
  institutional-evaluation import \
  --profile <已核准 profile> \
  --file <已核准來源活頁簿> \
  --sheet 校務評鑑 \
  --target json \
  --output core/evidence/institutional-evaluation/<evidence-id>/json-prewrite.json
```

必須核對：

- `success=true`、`issues=[]`；
- 七階段均完成；
- source、prepared、committed 筆數一致；
- 學校數、每校分類集合與結果分布符合選定 profile；
- `hasDatabaseSideEffects=false`。

JSON 產物完成後，須以緊鄰的執行前／後唯讀查核證明目標主表、log 與報表最大序號沒有因本命令改變。`SYS_SEQ` 是共用資源，若較早快照與目前值不同，必須記錄為並行狀態漂移，不能只靠該共用值歸因；改以緊鄰取樣及程式提供者路徑共同判斷。

通過後進入 G1 Docker MSSQL 驗收；不得因此連線或寫入正式資料庫。

### 5. G1 Docker Test MSSQL 驗收

G1 的目的是真正驗證 SQL Server schema、Dapper lookup、序號配置、BulkCopy、交易、替換程序與回滾；
JSON provider、mock、一般單元測試或只產生 SQL 均不能取代此步驟。

1. 使用 `docker/accounting-import-mssql`，先移除該專用容器與 volume，再由受治理 DDL 重新建立 `IPWEB_ACCOUNTING_IT`；不得停止或清除其他容器。
2. 資料庫 collation、校務評鑑主表與 log schema 必須由 contract 指定的正式權威產生；初始化後校務評鑑主表、log 與 `SEQ_RPT` 必須為 0。
3. 以已核實的舊快照建立 73 校 × 5 項共 365 筆 `ACTIVE=Y` 基準。只在基準 `name` 欄位套用已與正式 `VARCHAR(100)` 表示核實的 Unicode NFKC；外部原檔不得改寫。
4. 明示 `Test` environment 與測試連線，使用正式 CLI `--target mssql` 實際新增本批 100 筆；連線 secret 只能由未追蹤設定或環境變數提供。
5. 以獨立新連線逐列核對來源與資料庫，並確認 365 筆舊列未改、100 筆新列全為 `ACTIVE=N`、`RPT_SEQ` 連續、log 為 0、sequence 恰增加 100。
6. 將替換 SP 只部署到測試容器，在明確交易內預演新 100 筆 `N→Y`、舊 100 筆 `Y→N` 與 200 筆 audit，隨即 `ROLLBACK`；回滾後狀態必須逐項等於預演前。
7. 清空主表、log 並重設 sequence 至 0，先證明清場完成；重新套用 365 筆基準，完整執行第二輪 100 筆 MSSQL 實寫、逐值驗證與替換 rollback。
8. 兩輪基準與新列的 semantic SHA-256 必須分別唯一且一致。保存所有失敗嘗試、原因、修正與無正式資料庫副作用證明。
9. 最後再清空測試資料，執行初始化驗證，停止並移除 `accounting-import-mssql` 的專用 container、network 與 volume；驗證其他既有容器未受影響。

批次命令骨架如下；`<...>` 必須由本次 manifest 決定，secret 不得出現在命令紀錄或 receipt：

```bash
python3 core/operations/institutional-evaluation-import/scripts/generate_tvedb_cycle2_container_baseline.py \
  --source <已核准寬表> \
  --baseline <已核准舊基準> \
  --output docker/accounting-import-mssql/.local/generated/05-institutional-evaluation-baseline.sql \
  --report core/evidence/institutional-evaluation/<evidence-id>/container-baseline-seed.json \
  --force

bash docker/accounting-import-mssql/down.sh -v
bash docker/accounting-import-mssql/run.sh

docker exec -i accounting-import-mssql /bin/bash -lc \
  'exec /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -b -v DB_NAME=IPWEB_ACCOUNTING_IT -i /dev/stdin' \
  < docker/accounting-import-mssql/.local/generated/05-institutional-evaluation-baseline.sql

IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT=Test \
IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING='<由未追蹤設定取得的 Test 連線字串>' \
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- \
  institutional-evaluation import \
  --profile <已核准 profile> \
  --file <已核准七欄活頁簿> \
  --sheet 校務評鑑 \
  --target mssql

python3 src/cli/tools/acceptance/verify_institutional_evaluation_mssql_acceptance.py \
  --xlsx <已核准七欄活頁簿> \
  --baseline-xlsx <已核准舊基準> \
  --expected-xlsx-sha256 <七欄活頁簿 SHA-256> \
  --output core/evidence/institutional-evaluation/<evidence-id>/container-run-<n>-mssql-verification.json

python3 core/operations/institutional-evaluation-import/scripts/run_tvedb_cycle2_container_replacement_preview.py \
  --procedure core/operations/database/institutional-evaluation/20260831_sird_institutional_evaluation_replace_active_batch.sql \
  --receipt core/evidence/institutional-evaluation/<evidence-id>/container-run-<n>-replacement-rollback.json \
  --raw-output core/evidence/institutional-evaluation/<evidence-id>/container-run-<n>-replacement-rollback.txt \
  --run-label run-<n>
```

清場使用 `docker/accounting-import-mssql/sql/04-clear-report-tables.sql`，最終以 `sql/90-verify.sql` 驗證，再執行精確目標的 `bash docker/accounting-import-mssql/down.sh -v`。第二輪不得沿用第一輪新增列；必須先取得主表 0、log 0、sequence 0 的證據再重建基準。

G1 receipt 至少包含 container／database identity、SQL Server version、schema／seed hash、兩輪 CLI 結果、兩輪逐值查核、兩輪 rollback 預演、清場及 teardown。G1 通過後只能提出 G2，不得直接執行正式寫入。

### 6. G2 正式 MSSQL 寫入

1. 只使用 G2 明確核准的正式環境與來源 hash；G1 pass 不是正式寫入授權。
2. G2 執行前必須以純 SELECT 模擬候選列加入後的 live View 筆數與狀態分布；只有輸出不變，或 View 已由獨立核准先完成 `ACTIVE='Y'` 隔離並驗證，才可寫入。
3. 若 View 缺少有效列篩選且候選寫入會改變 live 輸出，立即停止。此時可將 G4 的 View 安全修正提前處理；不得因 G2 已核准而擴張成 View DDL 授權。
4. 將 CLI 結構化 stdout 直接保存至 evidence；不得只保留終端畫面。
5. CLI 必須以單一交易完成序號配置與 BulkCopy；任何 stage 失敗時整批回滾。
6. 記錄實際 `RPT_SEQ` 範圍，作為目前缺少持久化 batch ID 時的代理識別。

```bash
dotnet run --project src/cli/src/IPWeb.AccountingImport.Cli -- \
  institutional-evaluation import \
  --profile <G2 核准之 profile> \
  --file <已核准來源活頁簿> \
  --sheet 校務評鑑 \
  --target mssql
```

### 7. 提交後獨立驗證

完成 CLI 寫入後，以新資料庫連線核對並保存：

- 寫入筆數與 `RPT_SEQ` 範圍；
- 週期、資料來源、profile 規定的學校數與分類分布；
- 新資料全部為 `ACTIVE=N`；
- sequence 配置無缺號或碰撞；
- 非目標資料筆數未改變。
- `VARCHAR` 中文欄位不得只依 pymssql 直接解碼結果判定。先查目標 collation code page；code page 950 的欄位須同時以 SQL Server 端 `CONVERT(nvarchar, ...)` 比對文字，並以 `CONVERT(varbinary, ...)` 對照來源 CP950 bytes。
- View 定義仍含核准的有效列篩選，且候選寫入後的列數、狀態分布與語意雜湊均未改變。

同一連線內的成功輸出不能取代新連線驗證。任何不一致均停止發布並進入回滾／修復判斷。

### 8. 啟用、替換與稽核

只新增而不取代既有業務鍵的批次，在 G3 核准後使用[具原子 audit 的啟用 SP](../database/institutional-evaluation/20260714_sird_institutional_evaluation_activate.sql)。

若同一批次的業務鍵已有有效舊列，禁止先單獨啟用再事後停用。必須先完成 View 有效列篩選與 G3、G4 兩個明確核准，再使用[具雙側原子 audit 的替換 SP](../database/institutional-evaluation/20260831_sird_institutional_evaluation_replace_active_batch.sql)，在同一交易完成新列 `N→Y`、舊列 `Y→N`，並為兩側都保存異動前快照。

兩種程序均須遵守：

1. 第一次在明確交易中執行並以 `ROLLBACK` 預覽。
2. 核對 `@@TRANCOUNT`、precheck、postcheck、逐筆 `N→Y`、serial／version 與 audit 筆數。
3. 第二次才允許 `COMMIT`。
4. 提交後以新連線驗證主表與 log；一般啟用的異動／audit 為 `N/N`，替換 `N` 個業務鍵時則為 `2N/2N`。

production 替換預演必須把 `CREATE OR ALTER` 的受治理 SP 定義與 procedure 執行放在同一個明示交易中，不能只預演資料更新。預演交易內除了 100／100／200 筆數，還要驗證 View 仍為 73 列、20 個目標校符合新來源、53 個非目標校的輸出不變。之後整筆 `ROLLBACK`，以同連線及新連線確認 200 筆目標列、log 與 View semantic hash 均回到預演前、`@@TRANCOUNT=0`，且預演建立的 SP 未持久化。preview 通過仍只能提出正式 G3／G4 commit 核准，不得沿用 preview 核准直接提交。

SQL Server 可能把 `CREATE OR ALTER PROCEDURE` 的 stored definition header 正規化為 `CREATE   PROCEDURE`。定義驗證須保留資產與資料庫原始 hash，另做只允許此 header 轉換的 canonical 比對；canonical 化後若仍有任何差異，必須在 procedure 執行或 commit 前停止。替換程序不配置新 `RPT_SEQ`，因此共享 `SEQ_RPT` 的並行漂移只列為資訊；不得用它取代目標 200 列、完整業務鍵、log、View 與 transaction count 的驗收。

`tvedb-cycle2-1150626` 的 production 操作器固定為 [`scripts/run_tvedb_cycle2_production_replacement.py`](scripts/run_tvedb_cycle2_production_replacement.py)。它從未追蹤的 production local config 取用連線但不輸出 secret；`commit` mode 只接受狀態為 `approved-for-execution`、PatchId 相符且授權文字為「正式切換」的 gate request。標準順序如下：

```bash
python3 core/operations/institutional-evaluation-import/scripts/run_tvedb_cycle2_production_replacement.py \
  --mode preflight

# 人工核准正式 G3／G4 後才可執行：
python3 core/operations/institutional-evaluation-import/scripts/run_tvedb_cycle2_production_replacement.py \
  --mode commit

# commit 完成後，由另一個 process 再開新連線做純唯讀驗證：
python3 core/operations/institutional-evaluation-import/scripts/run_tvedb_cycle2_production_replacement.py \
  --mode verify
```

三個 mode 的 receipt 分別為 `production-replacement-commit-preflight.json`、`production-replacement-commit.json` 與 `production-replacement-post-commit-verification.json`。SQL `COMMIT` 回傳成功後，操作器必須先原子寫入 `post_commit_verification_status=pending` 的 commit receipt，再進行同程序新連線驗證；若後驗失敗，receipt 改記 `failed`，但仍保留 `transaction_outcome=commit`、交易內 semantic hash 與 `persistent_production_side_effects=true`，不得覆寫成無法判斷是否已提交的一般錯誤。`verify` 可從 `pending`、`failed` 或 `verified` 的 committed receipt 接手，並須證明目前 200 筆目標列、200 筆 Patch log、73 列 View 與 SP canonical definition hash 都等於 receipt；任何不一致不得宣稱正式切換完成。

若 driver 會建立隱含交易，必須改用可明確控制交易的連線模式；不得根據 driver 的 `commit()` 回傳自行判定持久化成功。使用 pymssql 執行明示 SQL 交易時，connection 應先設為 autocommit，再以 SQL `BEGIN TRANSACTION`／`COMMIT TRANSACTION`／`ROLLBACK TRANSACTION` 控制邊界；寫入或 DDL 前 `@@TRANCOUNT` 必須為 1，提交及新連線必須為 0。若發現 2 或其他非預期值，必須在 commit 前停止並回滾。

### 9. 重覆資料、修正與 View

1. 先產生新舊逐筆對照表，明示保留列、候選停用列與每一業務鍵的新舊值。
2. 停用條件使用業務鍵 join；不得只依日期、連續序號或檔名猜測。
3. G4 核准後，單純停用的主表快照與 `Y→N` 更新必須在同一交易完成；若屬替換，依步驟 8 的雙側原子程序處理，不得拆成兩次提交。
4. View 必須只輸出有效列；若需修改 DDL，必須另存受治理的 DDL 資產與部署 receipt，並在資料替換前先證明套用篩選後目前輸出不變。
5. 若 G2 候選新增本身就會被未篩選 View 輸出，G4 的 View 修正必須提前到 G2 前完成；部署前後都須證明目前正式輸出仍為同一組有效資料。

本作業專屬 View DDL 正式放在 `core/operations/database/institutional-evaluation/`，例如 [`20260831_opendata_moe_institutional_evaluation_tvedb_cycle2_report_view_active_filter.sql`](../database/institutional-evaluation/20260831_opendata_moe_institutional_evaluation_tvedb_cycle2_report_view_active_filter.sql)。DDL 檔案存在不代表已部署；每次部署仍須獨立核准、先交易回滾預演、再提交，並保存新連線的 definition hash、輸出筆數與語意雜湊。跨作業共用 View 是否改放 `core/operations/database/views/` 仍尚待確認。

### 10. Backfill

Backfill 是獨立 G5，不是一般發布步驟。只能在目前狀態仍與已核實的異動後狀態一致時，使用[明示 Backfill 的補登腳本](../database/institutional-evaluation/20260714_sird_institutional_evaluation_deactivation_audit_backfill.sql)。

- 必須指定唯一 PatchId。
- 先 `ROLLBACK` 預覽，再由核准者決定是否提交。
- 補登時間與原異動時間分開；不得偽裝成當時即時 log。
- 重複 PatchId 必須被拒絕。

### 11. 證據封存與交付

G6 前確認 evidence 至少包含：

- 完整 manifest；
- 來源與程式版本雜湊；
- 測試 receipt；
- JSON 預寫入 artifact；
- schema／重覆／audit／View 預檢；
- MSSQL receipt 與提交後新連線查核；
- production replacement 的 preflight、全交易 rollback preview、同／新連線回復證明，以及另行核准的正式 commit receipt（若已執行）；
- G0–G5 的核准者、時間與決定；
- 回滾／失敗嘗試及其無副作用證明；
- 未解事項與 current-state 驗證時間。

只有上述資料完整且 reviewer 核對後，status 才能由 `in-progress` 改為 `complete`。事後補建只能標為 `reconstructed-partial` 或 `reconstructed-complete`，不得改寫原始執行時間或核准紀錄。

## Agent 完成條件

Agent 回報「完成」前必須同時回答：

1. 使用哪個 evidence ID、來源 hash 與 Git SHA？
2. 哪些 gate 已由誰明確核准？
3. G1 是否完成兩輪 Docker MSSQL 實寫、逐值查核、替換 rollback、清場與 teardown？
4. JSON、測試／正式 MSSQL、主表、log 與 View 的筆數各是多少？
5. 是否以新連線驗證每次提交結果？
6. 有哪些 `尚待確認`、遺失或只由 session 重建的證據？

任何一題無法回答時，只能回報部分完成或阻塞，不得宣稱驗收完成。
