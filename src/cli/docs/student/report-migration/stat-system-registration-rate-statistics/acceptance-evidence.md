# STAT_SYSTEM_REGISTRATION_RATE_STATISTICS 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-06-02

## 來源證據

| 檢查項目 | 結果 |
| --- | --- |
| Raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` |
| SHA-256 | `bea45b2ce8aef7b1c836d563f604c7cde383ae881da007dcd2924cc8cb45d9b1` |
| Worksheet | `學12-2` |
| Data rows | `720` |
| Raw source shape | row 1 title / row 2 unit / row 3 flat headers / row 4 data start |
| Merged title-unit width | `8` |

Normalized workbook evidence：

| 檢查項目 | 結果 |
| --- | --- |
| Normalization script | `src/cli/tools/normalize_student_excel.py` |
| Config | `src/cli/config/student-normalization.headers.json` |
| Normalized workbook | `/tmp/ipweb-stat-system-reg-rate-real/統計處-學生類-學12-2-新生含境外生註冊率-校學制統計-學12-2-student-stat-system-registration-rate-statistics-08c425c2acee.normalized.xlsx` |
| Manifest path | `/tmp/ipweb-stat-system-reg-rate-real/統計處-學生類-學12-2-新生含境外生註冊率-校學制統計-學12-2-student-stat-system-registration-rate-statistics-08c425c2acee.manifest.json` |
| Validation report path | `/tmp/ipweb-stat-system-reg-rate-real/統計處-學生類-學12-2-新生含境外生註冊率-校學制統計-學12-2-student-stat-system-registration-rate-statistics-08c425c2acee.validation-report.json` |
| Normalized workbook SHA-256 | `198f5563710052b90d2a960baa06ea4d5b377a7767f05b4cf234c32d6ad509f6` |
| Data checksum | `08c425c2aceefc68dc7e28cc69eb82358c94cf94297ebd24ae7c071291495a73` |
| Source header rows | `1,2,3` |
| Source data start row | `4` |

## 自動化驗證

| 關卡 | 命令 / artifact | 結果 |
| --- | --- | --- |
| Python normalization tests | `python3 -m unittest src/cli/tests/python/test_normalize_student_excel.py -k stat_system_registration_rate` | 通過 |
| 聚焦單元測試 | `dotnet test src/cli/tests/IPWeb.AccountingImport.UnitTests/IPWeb.AccountingImport.UnitTests.csproj --no-build --filter FullyQualifiedName~StatSystemRegistrationRateStatisticsTests --verbosity quiet` | 通過；`7` tests |
| 聚焦 integration tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.IntegrationTests/IPWeb.AccountingImport.IntegrationTests.csproj --no-build --filter FullyQualifiedName~StatSystemRegistrationRateStatistics --verbosity quiet` | 通過；`2` tests |
| 聚焦 functional tests | `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-build --filter StatSystemRegistrationRateStatistics --verbosity quiet` | 通過；`5` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | 通過 |
| Real workbook normalization | `/tmp/ipweb-stat-system-reg-rate-real/batch.json` | 通過；`dataRowCount=720` |
| Real workbook JSON replay | `/tmp/ipweb-stat-system-reg-rate-real/import-outcome.json` + `/tmp/ipweb-stat-system-reg-rate-real/json-outcome.json` | 通過；`sourceRowCount=720`、`preparedRowCount=720`、`issues=0` |
| Bootstrap DB render | `/tmp/ipweb-stat-system-reg-rate-bootstrap/render-result.json` | 通過；`database=IPWEB_STAT_SYSTEM_REG_RATE_IT`、`selected_row_count=147`、`universityKeyPrefix=UNI-` |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-system-reg-rate-real/mssql-outcome.json` | 通過；`preparedRowCount=720`、`committedRowCount=720` |
| Shared-bootstrap summary | `/tmp/ipweb-stat-system-reg-rate-bootstrap/mssql-summary.txt` | 通過；`row_count=720`、`RPT_SEQ=0..719`、`SEQ_RPT.NOW_VALUE=720` |
| Shared-bootstrap parity | `/tmp/ipweb-stat-system-reg-rate-real/json-outcome.json` vs `/tmp/ipweb-stat-system-reg-rate-bootstrap/db-rows.psv` | 通過；全部 persisted business columns ordered parity 一致 |

## Shared bootstrap closeout 摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（normalized artifact replay -> shared bootstrap DB verification） |
| Acceptance DB | `IPWEB_STAT_SYSTEM_REG_RATE_IT` |
| School seed source | `/tmp/ipweb-stat-dept-reg-rate-university-source/high-student-internship.xlsx`, `/tmp/ipweb-stat-dept-reg-rate-university-source/tvedb-student-internship.xlsx` |
| Seeded / active universities | `147` |
| `sourceRowCount` | `720` |
| `preparedRowCount` | `720` |
| `committedRowCount` | `720` |
| `issues` | `0` |
| Distinct `UNIVERSITY_KEY` | `146` |
| Distinct `RPT_MST_KEY` | `1` |
| `RPT_MST_KEY` value | `PERIOD-114-1` |
| `RPT_SEQ` range | `0..719` |
| `SYS_SEQ.SEQ_RPT.NOW_VALUE` | `720` |
| Distinct `SYSTEM_REGISTRATION_KEY` | `720` |
| `SYSTEM_REGISTRATION_KEY` length | `12` |
| `UNI-1085` rows | `5` |
| `WEB_SITE != '-'` rows | `0` |
| `DATA_SOURCE != 'STAT'` rows | `0` |
| `ACTIVE != 'N'` rows | `0` |
| `RPT_MST_KEY != 'PERIOD-114-1'` rows | `0` |

## Legacy 等價性備註

1. `學12-2` 沒有 Published source 欄；CLI 保持 legacy「全部有效 row 進 write plan」語意。
2. `WEB_SITE` 固定為 `"-"`，與 legacy WinForms 直接賦值一致。
3. `REGISTER_PERCENT` 延續 legacy 4-decimal storage semantics。
4. shared bootstrap write-plan / DB ordered parity 已通過，確認 `720` 筆最終 row set 與 CLI 產生的 persisted business values 完全一致。

## 最終 gate 狀態

| 關卡 | 狀態 | 原因 |
| --- | --- | --- |
| Production-equivalent acceptance DB sign-off | 已完成 | 本 slice 已以 shared bootstrap renderer 建立 deterministic acceptance DB，完成 normalized-workbook JSON/MSSQL replay、`RPT_SEQ` / `SEQ_RPT` 驗證、`WEB_SITE='-'` invariant 與 write-plan / DB parity。真實 production database 不在本 SOP 驗收邊界內。 |
