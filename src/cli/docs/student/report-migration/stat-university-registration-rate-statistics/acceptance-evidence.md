# STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-06-02

## 來源證據

| 檢查項目 | 結果 |
| --- | --- |
| Raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx` |
| SHA-256 | `bea45b2ce8aef7b1c836d563f604c7cde383ae881da007dcd2924cc8cb45d9b1` |
| Worksheet | `學12-3` |
| Data rows | `146` |
| Raw source shape | row 1 title / row 2 unit / row 3 flat headers / row 4 data start |
| Merged title-unit width | `6` |

Normalized workbook evidence：

| 檢查項目 | 結果 |
| --- | --- |
| Normalization script | `src/cli/tools/normalize_student_excel.py` |
| Config | `src/cli/config/student-normalization.headers.json` |
| Normalized workbook | `/tmp/ipweb-stat-university-reg-rate-real/統計處-學生類-學12-3-新生含境外生註冊率-校統計-學12-3-student-stat-university-registration-rate-statistics-17dfacc4c97c.normalized.xlsx` |
| Manifest path | `/tmp/ipweb-stat-university-reg-rate-real/統計處-學生類-學12-3-新生含境外生註冊率-校統計-學12-3-student-stat-university-registration-rate-statistics-17dfacc4c97c.manifest.json` |
| Validation report path | `/tmp/ipweb-stat-university-reg-rate-real/統計處-學生類-學12-3-新生含境外生註冊率-校統計-學12-3-student-stat-university-registration-rate-statistics-17dfacc4c97c.validation-report.json` |
| Normalized workbook SHA-256 | `63b89163b1741c1bfd904129016a2f99a5bf35f17f48ec4b06e024df6b5fa2ff` |
| Data checksum | `17dfacc4c97c6e97063e763c657f57ce534ea2074546c54b41ce6cdf0cb62425` |
| Source header rows | `1,2,3` |
| Source data start row | `4` |

## 自動化驗證

| 關卡 | 命令 / artifact | 結果 |
| --- | --- | --- |
| Python normalization tests | `python -m pytest tests/python/test_normalize_student_excel.py -k "stat_university_registration_rate_sheet_is_flattened_from_raw_header_block"` | 通過 |
| Focused .NET tests | `dotnet test src/cli/IPWeb.AccountingImport.slnx --filter "FullyQualifiedName~StatUniversityRegistrationRateStatistics"` | 通過；`15` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | 通過 |
| Real workbook normalization | `/tmp/ipweb-stat-university-reg-rate-real/batch.json` | 通過；`dataRowCount=146` |
| Real workbook JSON replay | `/tmp/ipweb-stat-university-reg-rate-real/json-outcome.json` | 通過；`sourceRowCount=146`、`preparedRowCount=146`、`issues=0` |
| Bootstrap DB render | `/tmp/ipweb-stat-university-reg-rate-bootstrap/render-result.json` | 通過；`database=IPWEB_STAT_UNIVERSITY_REG_RATE_IT`、`selected_row_count=147`、`universityKeyPrefix=UNI-` |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-university-reg-rate-real/mssql-outcome.json` | 通過；`preparedRowCount=146`、`committedRowCount=146` |
| Shared-bootstrap summary | `/tmp/ipweb-stat-university-reg-rate-bootstrap/mssql-summary.txt` | 通過；`row_count=146`、`RPT_SEQ=0..145`、`SEQ_RPT.NOW_VALUE=146` |
| Shared-bootstrap parity | `/tmp/ipweb-stat-university-reg-rate-real/write-plan.json` vs `/tmp/ipweb-stat-university-reg-rate-bootstrap/db-rows.psv` | 通過；全部 persisted business columns ordered parity 一致 |

## Shared bootstrap closeout 摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（normalized artifact replay -> shared bootstrap DB verification） |
| Acceptance DB | `IPWEB_STAT_UNIVERSITY_REG_RATE_IT` |
| School seed source | `/tmp/ipweb-stat-dept-reg-rate-university-source/high-student-internship.xlsx`, `/tmp/ipweb-stat-dept-reg-rate-university-source/tvedb-student-internship.xlsx` |
| Seeded / active universities | `147` |
| `sourceRowCount` | `146` |
| `preparedRowCount` | `146` |
| `committedRowCount` | `146` |
| `issues` | `0` |
| Distinct `UNIVERSITY_KEY` | `146` |
| Distinct `RPT_MST_KEY` | `1` |
| `RPT_MST_KEY` value | `PERIOD-114-1` |
| `RPT_SEQ` range | `0..145` |
| `SYS_SEQ.SEQ_RPT.NOW_VALUE` | `146` |
| Distinct `UNIVERSITY_REGISTRATION_KEY` | `146` |
| `UNIVERSITY_REGISTRATION_KEY` length | `12` |
| `UNI-1085` rows | `1` |
| `FEATURES IS NULL` rows | `0` |
| `FOREIGN_REGISTER_COUNT IS NULL` rows | `0` |
| `DATA_SOURCE != 'STAT'` rows | `0` |
| `ACTIVE != 'N'` rows | `0` |
| `RPT_MST_KEY != 'PERIOD-114-1'` rows | `0` |

## Legacy 等價性備註

1. `學12-3` 沒有 Published source 欄；CLI 保持 legacy「全部有效 row 進 write plan」語意。
2. 12-3 target 沒有 `WEB_SITE` 欄；closeout 明確驗證沒有 12-2 website semantics 殘留。
3. `REGISTER_PERCENT` 以 4-decimal persistence semantics 落地，讓 JSON artifact 與 MSSQL row values 完全一致。
4. shared bootstrap write-plan / DB ordered parity 已通過，確認 `146` 筆最終 row set 與 CLI 產生的 persisted business values完全一致。

## 最終 gate 狀態

| 關卡 | 狀態 | 原因 |
| --- | --- | --- |
| Production-equivalent acceptance DB sign-off | 已完成 | 本 slice 已以 shared bootstrap renderer 建立 deterministic acceptance DB，完成 normalized-workbook JSON/MSSQL replay、`RPT_SEQ` / `SEQ_RPT` 驗證與 write-plan / DB parity。真實 production database 不在本 SOP 驗收邊界內。 |
