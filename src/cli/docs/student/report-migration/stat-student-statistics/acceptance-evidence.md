# STAT_STUDENT_STATISTICS 驗收證據

文件中繼資料：
- 版本：0.3.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-05-26
- Changelog:
  - 0.3.0 / 2026-05-26: Re-ran `學1-1` through the Python normalized-workbook path and recorded normalized artifact provenance.
  - 0.2.0 / 2026-05-25: Closed the first acceptance evidence packet.

## 來源證據

| 檢查項目 | 結果 |
| --- | --- |
| 原始活頁簿存在 | 通過 |
| SHA-256 | `bea45b2ce8aef7b1c836d563f604c7cde383ae881da007dcd2924cc8cb45d9b1` |
| 工作表 | `學1-1` |
| 資料列數 | `9642` |
| 數值總和 | `計=1057361`, `男=523821`, `女=533540` |

Normalized workbook evidence：

| 檢查項目 | 結果 |
| --- | --- |
| Normalization script | `src/cli/tools/normalize_student_excel.py` |
| Config | `src/cli/config/student-normalization.headers.json` |
| Normalized workbook | `/tmp/ipweb-stat-student-normalized/統計處-學生類-學1-1-正式學籍在學學生人數-系所統計-學1-1-student-stat-student-statistics-5aa1a6c1555c.normalized.xlsx` |
| Manifest schema | `ipweb.student.normalized-sheet.v1` |
| Normalized workbook SHA-256 | `6463e97c36e34b43fe7936fc7b7d9826c3915d5ca69fb946e3a5c85507fb21d9` |
| Data checksum | `5aa1a6c1555c7c49f45fa46704a5e8fb2a016e11e9a403512a76a00a6dfc8771` |
| Source header rows | `1,2,3` |

## 自動化驗證

| 關卡 | 命令 | 結果 |
| --- | --- | --- |
| Python normalization unit tests | `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py -v` | 通過 |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-restore --filter StatStudentStatistics -v minimal` | 通過 |
| 聚焦整合測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --no-restore --filter StatStudentStatistics -v minimal` | 通過 |
| CLI solution 回歸測試 | `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | 通過 |
| Analyzer 測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.AnalyzerTests/IPWeb.AccountingImport.AnalyzerTests.csproj --no-restore -v minimal` | 通過 |
| Contract YAML 解析 | `python` / `yaml.safe_load` over `src/cli/docs/contracts/*.yaml` | 通過 |
| Markdown 相對連結檢查 | 以本機檢查器掃描 student packet 與 contract narrative 文件 | 通過 |
| Diff 空白字元檢查 | `git diff --check` | 通過 |
| Python normalized workbook 產出 | `python3 src/cli/tools/normalize_student_excel.py --source /home/cys/mnt/openinfo/.../TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx --config src/cli/config/student-normalization.headers.json --out /tmp/ipweb-stat-student-normalized` | 通過；`dataRowCount=9642`、`dataChecksum=5aa1a6c1555c7c49f45fa46704a5e8fb2a016e11e9a403512a76a00a6dfc8771` |
| Normalized workbook JSON replay | `dotnet run --no-build -- student-stat-student-statistics import --file /tmp/ipweb-stat-student-normalized/...normalized.xlsx --sheet 學1-1 --target json --output /tmp/ipweb-stat-student-normalized/stat-student-statistics-normalized-write-plan.json` | 通過；`sourceRowCount=9642`、`preparedRowCount=19284`、`issues=0` |
| Normalized workbook MSSQL 驗收 | `dotnet run --no-build -- student-stat-student-statistics import --file /tmp/ipweb-stat-student-normalized/...normalized.xlsx --sheet 學1-1 --target mssql` 寫入 `IPWEB_STAT_STUDENT_IT` | 通過；`committedRowCount=19284` |
| Bootstrap DB 建置 | `python3 src/cli/tools/bootstrap_acceptance_db.py render --slice-contract src/cli/docs/contracts/student-stat-student-statistics.contract.yaml --output-dir src/cli/.local/stat-student-statistics/bootstrap --database IPWEB_STAT_STUDENT_IT --university-source-dir src/cli/.local/stat-student-statistics/university-seed-source --period 114/1=PERIOD-114-1` | 通過；`selected_row_count=147`、`conflict_count=0` |
| Existing JSON artifact / DB row parity baseline | 比對 `artifact-rows.tsv` 與 `db-rows.tsv` | 通過；兩者 SHA-256 皆為 `2120751c7c595833ef42897f6ba37d4fc84573ac325492dc3149767bed00fc25` |

## 驗收摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（source copy replay artifact -> DB verification） |
| Acceptance DB `STAT_STUDENT_STATISTICS` row count | `19284` |
| `SYS_SEQ.SEQ_RPT.NOW_VALUE` | `19284` |
| Distinct `UNIVERSITY_KEY` count | `147` |
| Distinct `RPT_MST_KEY` count | `1` |
| `ACTIVE != 'N'` rows | `0` |
| `DATA_SOURCE != 'STAT'` rows | `0` |
| `STATUS != 'Normal'` rows | `0` |
| `GRADE != 0` rows | `0` |
| `COUNTY_ID != '-'` rows | `0` |
| `RPT_MST_KEY != 'PERIOD-114-1'` rows | `0` |
| Female sum | `533540` |
| Male sum | `523821` |
| `RPT_SEQ` range | `0..19283` |

## Legacy 等價性檢視

### 已確認等價的行為

| 項目 | Legacy `FrmStatStudentStatistics` | CLI / 驗收結果 |
| --- | --- | --- |
| 讀取範圍 | 只讀第一個 worksheet | `學1-1` 驗收以單一 worksheet 執行 |
| 性別展開 | 每列展開 `男`、`女` 各 1 筆 detail row | `preparedRowCount=9642*2=19284` |
| `GRADE` | 寫入 `0` | `grade_not_zero=0` |
| `COUNTY_ID` | null 時寫 `-` | `county_id_not_dash=0` |
| `ACTIVE` | 寫 `N` | `active_not_n=0` |
| `HAVE_DATA` | 寫 `Y` | row parity 通過 |
| `RPT_MST_KEY` | 由 `SYS_B_PERIOD` 取得 | 全表只出現 `PERIOD-114-1` |
| `STAT_STUDENT_KEY` | 使用 `SEQ_RPT` | `NOW_VALUE=19284` 且 DB row parity 通過 |
| `RPT_SEQ` | legacy DataTable auto increment | Acceptance DB 寫入 `0..19283`，與 write plan parity 通過 |
| 學校 lookup | `SYS_B_UNIVERSITY.ACTIVE='Y'` | CLI 已補齊 `ACTIVE='Y'` 條件 |

### 刻意 normalization 差異

此 slice 的 SOP 主路徑現在是先以統計處 raw package 檔 `TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` 執行 Python normalization，再將 normalized workbook 交給 CLI。legacy form 的 `StudentStatus` 來自檔名包含字串 `學生人數` / `畢業生`；若直接使用 raw package 檔，legacy 的 `STATUS` 可能留空。CLI 則依 contract 將 `學1-1` 固定為 `STATUS='Normal'`。這是為了讓 raw source 經受控前處理後可直接匯入的 **刻意 normalization**，不是資料列展開或欄位映射錯誤。

### 等價性結論

對本次 114 年統計處 `學1-1` 來源檔，在 acceptance DB lookup coverage 完整、無學校 lookup miss 的前提下，CLI 經 Python normalized workbook 路徑產出的實際資料列集合與 legacy form 的核心寫入行為等價；唯一需明示的差異是 raw package 檔名推導 `STATUS` 的 legacy 例外已由 contract 正規化為 `Normal`。

## 最終 gate 狀態

| 關卡 | 狀態 | 原因 |
| --- | --- | --- |
| Production-equivalent acceptance DB sign-off | 已完成 | 本 slice 以 production ERD / actual call-site dependency / deterministic seed policy 建立 acceptance container DB，並完成 JSON replay、container MSSQL import、artifact/DB row parity 與 legacy equivalence review。真實 production database 不在本 SOP 驗收邊界內。 |
