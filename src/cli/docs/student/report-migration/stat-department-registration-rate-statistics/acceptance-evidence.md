# STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS 驗收證據

文件中繼資料：
- 版本：0.2.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-06-02
- Changelog:
  - 0.2.0 / 2026-06-02: Closed `學12-1` with shared bootstrap acceptance, write-plan / DB parity, and `UNI-1085` lookup restoration.
  - 0.1.0 / 2026-06-02: Recorded real-workbook normalization, JSON replay, and local scratch MSSQL acceptance evidence for `學12-1`.

## 來源證據

| 檢查項目 | 結果 |
| --- | --- |
| Raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` |
| SHA-256 | `bea45b2ce8aef7b1c836d563f604c7cde383ae881da007dcd2924cc8cb45d9b1` |
| Worksheet | `學12-1` |
| Data rows | `8023` |
| Published rows | `8005` |
| Unpublished rows | `18` |
| Raw source shape | row 1 title / row 2 unit / row 3 flat headers / row 4 data start |
| Merged title-unit width | `11` |

Normalized workbook evidence：

| 檢查項目 | 結果 |
| --- | --- |
| Normalization script | `src/cli/tools/normalize_student_excel.py` |
| Config | `src/cli/config/student-normalization.headers.json` |
| Normalized workbook | `/tmp/ipweb-stat-department-registration-rate-final/normalized/統計處-學生類-學12-1-新生含境外生註冊率-系所統計-學12-1-student-stat-department-registration-rate-statistics-42e6c0851843.normalized.xlsx` |
| Manifest path | `/tmp/ipweb-stat-department-registration-rate-final/normalized/統計處-學生類-學12-1-新生含境外生註冊率-系所統計-學12-1-student-stat-department-registration-rate-statistics-42e6c0851843.manifest.json` |
| Normalized workbook SHA-256 | `ecb830189a69b3043516ecd363f0bf3d6c3fac5d0cf7ee8f05033b5444ec9680` |
| Data checksum | `42e6c085184323452a85dd57d5050ab1a61bde61b979b62ca2c1679b574ca55e` |
| Source header rows | `1,2,3` |
| Source data start row | `4` |

## 自動化驗證

| 關卡 | 命令 / artifact | 結果 |
| --- | --- | --- |
| Python normalization tests | `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py -v` | 通過 |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --filter FullyQualifiedName~StatDepartmentRegistrationRateStatisticsTests --verbosity quiet` | 通過；`7` tests |
| 聚焦 integration tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --filter FullyQualifiedName~StatDepartmentRegistrationRateStatistics --verbosity quiet` | 通過；`2` tests |
| 聚焦 functional tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --filter StatDepartmentRegistrationRateStatistics --verbosity quiet` | 通過；`5` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | 通過 |
| Real workbook normalization | `/tmp/ipweb-stat-department-registration-rate-final/normalization-batch.json` | 通過；`dataRowCount=8023` |
| Local scratch acceptance DB | `IPWEB_STAT_DEPT_REG_RATE_ACCEPTANCE_IT` | 通過；`SYS_B_UNIVERSITY` seeded to `UNI-<UNIVERSITY_ID>`、`SYS_B_PERIOD=114/1 -> PERIOD-114-1`、`SEQ_RPT=0` |
| Real workbook JSON replay | `/tmp/ipweb-stat-department-registration-rate-final/stat-department-registration-rate-outcome.json` | 通過；`sourceRowCount=8023`、`preparedRowCount=7991`、`issues=0` |
| Local MSSQL replay | `/tmp/ipweb-stat-department-registration-rate-mssql/stat-department-registration-rate-mssql-outcome.json` | 通過；`preparedRowCount=7991`、`committedRowCount=7991` |
| Local MSSQL summary | `/tmp/ipweb-stat-department-registration-rate-mssql/mssql-summary.txt` | 通過；`row_count=7991`、`RPT_SEQ=0..7990`、`SEQ_RPT.NOW_VALUE=7991` |
| Bootstrap DB render | `/tmp/ipweb-stat-dept-reg-rate-bootstrap/render-result.json` | 通過；`database=IPWEB_STAT_DEPT_REG_RATE_IT`、`selected_row_count=147`、`universityKeyPrefix=UNI-` |
| Shared-bootstrap JSON replay | `/tmp/ipweb-stat-dept-reg-rate-bootstrap/current-json-outcome.json` + `/tmp/ipweb-stat-dept-reg-rate-bootstrap/current-write-plan.json` | 通過；`sourceRowCount=8023`、`preparedRowCount=8005`、`issues=0` |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-dept-reg-rate-bootstrap/current-mssql-outcome.json` | 通過；`preparedRowCount=8005`、`committedRowCount=8005` |
| Shared-bootstrap summary | `/tmp/ipweb-stat-dept-reg-rate-bootstrap/mssql-summary.txt` | 通過；`row_count=8005`、`RPT_SEQ=0..8004`、`SEQ_RPT.NOW_VALUE=8005` |
| Shared-bootstrap parity | `/tmp/ipweb-stat-dept-reg-rate-bootstrap/current-write-plan.json` vs `/tmp/ipweb-stat-dept-reg-rate-bootstrap/db-rows.tsv` | 通過；全部 persisted business columns ordered parity 一致 |

## Local scratch replay 摘要

| 檢查項目 | 結果 |
| --- | --- |
| `sourceRowCount` | `8023` |
| `preparedRowCount` | `7991` |
| `committedRowCount` | `7991` |
| `issues` | `0` |
| Distinct `UNIVERSITY_KEY` | `145` |
| Distinct `RPT_MST_KEY` | `1` |
| `RPT_MST_KEY` value | `PERIOD-114-1` |
| Data-side effects | `false` |

Local MSSQL acceptance facts:

| 檢查項目 | 結果 |
| --- | --- |
| Acceptance DB | `IPWEB_STAT_DEPT_REG_RATE_ACCEPTANCE_IT` |
| Target rows | `7991` |
| `RPT_SEQ` range | `0..7990` |
| `SYS_SEQ.SEQ_RPT.NOW_VALUE` | `7991` |
| Distinct `UNIVERSITY_KEY` | `145` |
| `DATA_SOURCE != 'STAT'` rows | `0` |
| `ACTIVE != 'N'` rows | `0` |

`8023 -> 7991` 的差異可解釋為：

1. `18` rows：`Published == 2`，依 legacy 規則 skip。
2. `14` rows：published rows，但 `UNIVERSITY_ID = 1085` 在 temporary lookup DB 中沒有 `ACTIVE='Y'` 對應，因此依 legacy lookup 行為 skip。

## Shared bootstrap closeout 摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（normalized artifact replay -> shared bootstrap DB verification） |
| Acceptance DB | `IPWEB_STAT_DEPT_REG_RATE_IT` |
| School seed source | `/tmp/ipweb-stat-dept-reg-rate-university-source/high-student-internship.xlsx`, `/tmp/ipweb-stat-dept-reg-rate-university-source/tvedb-student-internship.xlsx` |
| Seeded / active universities | `147` |
| `sourceRowCount` | `8023` |
| `preparedRowCount` | `8005` |
| `committedRowCount` | `8005` |
| `issues` | `0` |
| Distinct `UNIVERSITY_KEY` | `146` |
| Distinct `RPT_MST_KEY` | `1` |
| `RPT_MST_KEY` value | `PERIOD-114-1` |
| `RPT_SEQ` range | `0..8004` |
| `SYS_SEQ.SEQ_RPT.NOW_VALUE` | `8005` |
| Distinct `DEPARTMENT_REGISTRATION_KEY` | `8005` |
| `DEPARTMENT_REGISTRATION_KEY` length | `12` |
| `UNI-1085` rows | `14` |
| `DATA_SOURCE != 'STAT'` rows | `0` |
| `ACTIVE != 'N'` rows | `0` |
| `RPT_MST_KEY != 'PERIOD-114-1'` rows | `0` |

shared bootstrap closeout 下，`8023 -> 8005` 只剩下：

1. `18` rows：`Published == 2`，依 legacy business rule skip。

local scratch replay 遺失的 `14` 筆 `UNIVERSITY_ID = 1085`，在 shared bootstrap deterministic school-list seed 中會解析成 `UNI-1085`，因此全部回到最終 persisted row set。

## Legacy 等價性備註

1. CLI 沒有 runtime 重算 `註冊率調整規則` worksheet 的公式，與 legacy import 邊界一致。
2. `REGISTER_PERCENT` 延續 legacy 2-decimal storage semantics。
3. `FEATURES` 保留 named entity（例如 `&reg;`）原樣，同時維持 SQL-text quote escaping。
4. local scratch 與 shared bootstrap 的唯一 row-set 差異來自 lookup seed coverage，不是 parser / business-rule 分歧。
5. shared bootstrap write-plan / DB ordered parity 已通過，確認 `8005` 筆最終 row set 與 CLI 產生的 persisted business values 完全一致。

## 最終 gate 狀態

| 關卡 | 狀態 | 原因 |
| --- | --- | --- |
| Production-equivalent acceptance DB sign-off | 已完成 | 本 slice 已以 shared bootstrap renderer 建立 deterministic acceptance DB，完成 normalized-workbook JSON/MSSQL replay、`RPT_SEQ` / `SEQ_RPT` 驗證、`UNI-1085` row-set restoration 與 write-plan / DB parity。真實 production database 不在本 SOP 驗收邊界內。 |
