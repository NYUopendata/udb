# STAT_DROP_OUT_STUDENT_STATISTICS 驗收證據

文件中繼資料：
- 版本：0.1.0
- 狀態：production-equivalent acceptance DB 簽核完成
- 最後更新：2026-06-03

## 來源證據

| 檢查項目 | 結果 |
| --- | --- |
| Raw workbook | `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART2_114學年公開指標資料_(休退學).xlsx` |
| SHA-256 | `dba076b899d3eaa804422297b7c3ee144555064de3d9fbe06b0db6ecac6466c5` |
| Size | `6821675` bytes |
| Worksheet | `學14` |
| Data rows | `38989` |
| Raw source shape | row 1 title / row 2 unit / row 3~5 grouped headers / row 6 data start |
| Raw title | `大專校院及宗教研修學院學生退學人數` |
| Raw unit | `單位：人` |
| Distinct university ids | `148` |
| Distinct department ids | `2913` |
| Semester split | `113/1=19542`, `113/2=19447` |
| `DropOutTotalMismatch` rows | `0` |
| `StudentInitiatedSubtotalMismatch` rows | `0` |
| `UniversityOrderedSubtotalMismatch` rows | `0` |

Normalized workbook evidence：

| 檢查項目 | 結果 |
| --- | --- |
| Normalization script | `src/cli/tools/normalize_student_excel.py` |
| Config | `src/cli/config/student-normalization.headers.json` |
| Normalized workbook | `/tmp/ipweb-stat-drop-out-student-real/artifacts/統計處-學生類-學14-退學人數-系所統計-學14-student-stat-drop-out-student-statistics-0a2b4a6b8894.normalized.xlsx` |
| Manifest path | `/tmp/ipweb-stat-drop-out-student-real/artifacts/統計處-學生類-學14-退學人數-系所統計-學14-student-stat-drop-out-student-statistics-0a2b4a6b8894.manifest.json` |
| Validation report path | `/tmp/ipweb-stat-drop-out-student-real/artifacts/統計處-學生類-學14-退學人數-系所統計-學14-student-stat-drop-out-student-statistics-0a2b4a6b8894.validation-report.json` |
| Normalized workbook SHA-256 | `ef77c90e554c4ab8a39025ca1c4b86cb8f5e90d03a9ae4591c24ba2cd2f7a5a6` |
| Data checksum | `0a2b4a6b8894b190fb5ef54fff86b92b838e34660853d83efe0959592be791a9` |
| Source header rows | `1,2,3,4,5` |
| Source data start row | `6` |

## 自動化驗證

| 關卡 | 命令 / artifact | 結果 |
| --- | --- | --- |
| Python normalization tests | `python -m pytest tests/python/test_normalize_student_excel.py -k "stat_drop_out_student_sheet_is_flattened_from_raw_grouped_header_block"` | 通過 |
| Focused .NET tests | `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore --filter StatDropOutStudentStatistics -v minimal` | 通過；`16` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | 通過 |
| Real workbook normalization | `/tmp/ipweb-stat-drop-out-student-real/normalize-batch.json` | 通過；`dataRowCount=38989` |
| Real workbook JSON replay | `/tmp/ipweb-stat-drop-out-student-bootstrap/run/dropout-json-outcome.json` | 通過；`sourceRowCount=38989`、`preparedRowCount=545896`、`issues=0` |
| Bootstrap DB render | `/tmp/ipweb-stat-drop-out-student-bootstrap/bootstrap-summary.json` | 通過；`database=IPWEB_STAT_DROP_OUT_STUDENT_IT`、`selected_row_count=150`、`universityKeyPrefix=UNI-` |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-drop-out-student-bootstrap/run/dropout-mssql-outcome.json` | 通過；`preparedRowCount=545896` |
| Shared-bootstrap semantic facts | `/tmp/ipweb-stat-drop-out-student-bootstrap/run/acceptance-facts.json` + `/tmp/ipweb-stat-drop-out-student-bootstrap/run/raw-semantic-summary.json` | 通過；detail `506857`、summary `39039`、`summary_parity=0`、subtotal/factor totals 全部對齊 |
| Shared-bootstrap parity | `/tmp/ipweb-stat-drop-out-student-bootstrap/run/detail-write-plan.psv` / `university-write-plan.psv` vs DB exports | 通過；兩張 target table 的 ordered parity 一致 |

## Shared bootstrap closeout 摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（normalized artifact replay -> shared bootstrap DB verification） |
| Acceptance DB | `IPWEB_STAT_DROP_OUT_STUDENT_IT` |
| School seed source | `/tmp/ipweb-stat-suspend-student-university-source/high-student-internship.xlsx`, `/tmp/ipweb-stat-suspend-student-university-source/tvedb-student-internship.xlsx`, `/tmp/ipweb-stat-suspend-student-university-source/extra-school-list.xlsx` |
| Seeded / active universities | `150` |
| Extra school ids | `1148`, `1195`, `1R04` |
| `sourceRowCount` | `38989` |
| `preparedRowCount` | `545896` |
| detail table rows | `506857` |
| university table rows | `39039` |
| `issues` | `0` |
| Distinct `UNIVERSITY_KEY` | `148` |
| Distinct `DEPARTMENT_ID` | `2913` |
| Distinct `RPT_MST_KEY` | `2` |
| `RPT_MST_KEY` values | `PERIOD-113-1`, `PERIOD-113-2` |
| detail `RPT_SEQ` range | `0..506856` |
| university `RPT_SEQ` range | `0..39038` |
| `SYS_SEQ.SEQ_RPT.NOW_VALUE` | `545896` |
| `summary_parity` | `0` |
| Allowed `DROPOUT_STATUS` | `-`, `StudentInitiatedSuspend`, `UniversityOrderedSuspend` |
| Factor coverage | `-`, `L001..L012` |
| Raw `student_total` -> DB `Normal/-` total | `2149724 -> 2149724` |
| Raw `student_initiated_subtotal` -> DB `StudentInitiatedSuspend` total | `29608 -> 29608` |
| Raw `university_ordered_subtotal` -> DB `UniversityOrderedSuspend` total | `53791 -> 53791` |
| Detail canonical parity hash | `4a1a28de6263bc9ad1053f8dcea9350178443ee8479d08e0d8770d1e4db0d99d` |
| University canonical parity hash | `dcbf0d906f783481a4288b9715eeea11ca6839dc7473f520da3a386c31102491` |

## Legacy 等價性備註

1. `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS` 由同一個 CLI slice 在 detail rows 之後 group derive，符合 legacy `FrmStatDropOutStudentStatistics` 的寫入形狀。
2. `FrmStatUniversityDropOutStudentStatistics` 與 `退學(全)` 只作 coarse-grained verification context，沒有新增第二支 importer。
3. `學期間退學人數總計` / `學生自請退學小計` / `學校勒令退學小計` 只作 row-level arithmetic 驗證；final DB 沒有任何 total/subtotal pseudo-row。
4. `UniversityCode.FromText` 讓 alphanumeric school id `1R04` 維持原樣，shared bootstrap 另外補 `1148 / 1195 / 1R04` 最小 school seed 後，final acceptance replay 保持 `148` source university ids 全覆蓋。
5. `DEPARTMENT_NAME` 做 Unicode NFKC 後，write-plan / DB ordered parity 才能與 SQL `varchar(100)` persisted value 完全收斂。

## 最終 gate 狀態

| 關卡 | 狀態 | 原因 |
| --- | --- | --- |
| Production-equivalent acceptance DB sign-off | 已完成 | 本 slice 已以 shared bootstrap renderer 建立 deterministic acceptance DB，完成 normalized-workbook JSON/MSSQL replay、detail + derived-summary parity、`SEQ_RPT` 驗證、subtotal/factor semantic parity，以及 dual-table ordered write-plan / DB parity。真實 production database 不在本 SOP 驗收邊界內。 |
