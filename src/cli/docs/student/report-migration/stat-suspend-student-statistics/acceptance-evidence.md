# STAT_SUSPEND_STUDENT_STATISTICS 驗收證據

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
| Worksheet | `學13` |
| Data rows | `18986` |
| Raw source shape | row 1 title / row 2 unit / row 3~5 grouped headers / row 6 data start |
| Raw title | `大專校院及宗教研修學院學生休學人數` |
| Raw unit | `單位：人` |
| Distinct university ids | `148` |
| Distinct department ids | `2902` |
| `SuspendTotalMismatch` rows | `0` |

Normalized workbook evidence：

| 檢查項目 | 結果 |
| --- | --- |
| Normalization script | `src/cli/tools/normalize_student_excel.py` |
| Config | `src/cli/config/student-normalization.headers.json` |
| Normalized workbook | `/tmp/ipweb-stat-suspend-student-real/統計處-學生類-學13-休學人數-系所統計-學13-student-stat-suspend-student-statistics-4f140f0c3c84.normalized.xlsx` |
| Manifest path | `/tmp/ipweb-stat-suspend-student-real/統計處-學生類-學13-休學人數-系所統計-學13-student-stat-suspend-student-statistics-4f140f0c3c84.manifest.json` |
| Validation report path | `/tmp/ipweb-stat-suspend-student-real/統計處-學生類-學13-休學人數-系所統計-學13-student-stat-suspend-student-statistics-4f140f0c3c84.validation-report.json` |
| Normalized workbook SHA-256 | `85b022623c7c1dc13d79f32d419573ce63919b90e1a38a85f1bb021204aaf41f` |
| Data checksum | `4f140f0c3c84cb9becee773750995d13a249ae4f45cba5f51f1a8f516f2eb70e` |
| Source header rows | `1,2,3,4,5` |
| Source data start row | `6` |

## 自動化驗證

| 關卡 | 命令 / artifact | 結果 |
| --- | --- | --- |
| Python normalization tests | `python -m pytest tests/python/test_normalize_student_excel.py -k "stat_suspend_student_sheet_is_flattened_from_raw_grouped_header_block"` | 通過 |
| Focused .NET tests | `dotnet test src/cli/IPWeb.AccountingImport.slnx --no-restore --filter StatSuspendStudentStatistics -v minimal` | 通過；`17` tests |
| CLI solution build | `dotnet build src/cli/IPWeb.AccountingImport.slnx --no-restore -v minimal` | 通過 |
| Real workbook normalization | `/tmp/ipweb-stat-suspend-student-real/batch.json` | 通過；`dataRowCount=18986` |
| Real workbook JSON replay | `/tmp/ipweb-stat-suspend-student-real/json-outcome.json` | 通過；`sourceRowCount=18986`、`preparedRowCount=348092`、`issues=0` |
| Bootstrap DB render | `/tmp/ipweb-stat-suspend-student-bootstrap/bootstrap-summary.json` | 通過；`database=IPWEB_STAT_SUSPEND_STUDENT_IT`、`selected_row_count=150`、`universityKeyPrefix=UNI-` |
| Shared-bootstrap MSSQL replay | `/tmp/ipweb-stat-suspend-student-real/mssql-outcome.json` | 通過；`preparedRowCount=348092` |
| Shared-bootstrap summary | `/tmp/ipweb-stat-suspend-student-bootstrap/db-summary.psv` | 通過；detail `322762`、summary `25330`、`RPT_SEQ=0..322761 / 0..25329`、`SEQ_RPT.NOW_VALUE=348092`、`summary_parity=0` |
| Shared-bootstrap parity | `/tmp/ipweb-stat-suspend-student-real/detail-write-plan.psv` / `university-write-plan.psv` vs DB exports | 通過；兩張 target table 的 ordered parity 一致 |

## Shared bootstrap closeout 摘要

| 檢查項目 | 結果 |
| --- | --- |
| Evidence tier | `B`（normalized artifact replay -> shared bootstrap DB verification） |
| Acceptance DB | `IPWEB_STAT_SUSPEND_STUDENT_IT` |
| School seed source | `/tmp/ipweb-stat-suspend-student-university-source/high-student-internship.xlsx`, `/tmp/ipweb-stat-suspend-student-university-source/tvedb-student-internship.xlsx`, `/tmp/ipweb-stat-suspend-student-university-source/extra-school-list.xlsx` |
| Seeded / active universities | `150` |
| Extra school ids | `1148`, `1195`, `1R04` |
| `sourceRowCount` | `18986` |
| `preparedRowCount` | `348092` |
| detail table rows | `322762` |
| university table rows | `25330` |
| `issues` | `0` |
| Distinct `UNIVERSITY_KEY` | `148` |
| Distinct `DEPARTMENT_ID` | `2902` |
| Distinct `RPT_MST_KEY` | `1` |
| `RPT_MST_KEY` value | `PERIOD-113-2` |
| detail `RPT_SEQ` range | `0..322761` |
| university `RPT_SEQ` range | `0..25329` |
| `SYS_SEQ.SEQ_RPT.NOW_VALUE` | `348092` |
| `summary_parity` | `0` |
| persisted suspend-total pseudo rows | `0` |
| Detail canonical parity hash | `293526583e387247510c55da511c65b8023ebd4267124dfddbbcb50fa8560425` |
| University canonical parity hash | `a965312fb73e50b8ff1ba063df3a87960f1290c34a108b31c798b45f69c12473` |

## Legacy 等價性備註

1. `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS` 由同一個 CLI slice 在 detail rows 之後 group derive，符合 legacy `FrmStatSuspendStudentStatistics` 的寫入形狀。
2. `休學(全)` workbook 只作 coarse-grained verification context，沒有新增第二支 importer。
3. `SuspendTotal` 只作 row-level arithmetic 驗證；final DB `persisted suspend-total pseudo rows = 0`。
4. `UniversityCode.FromText` 讓 alphanumeric school id `1R04` 維持原樣，shared bootstrap 另外補 `1148 / 1195 / 1R04` 最小 school seed 後，final acceptance replay 保持 `148` source university ids 全覆蓋。
5. `DEPARTMENT_NAME` 做 Unicode NFKC 後，write-plan / DB ordered parity 才能與 SQL `varchar(100)` persisted value 完全收斂。

## 最終 gate 狀態

| 關卡 | 狀態 | 原因 |
| --- | --- | --- |
| Production-equivalent acceptance DB sign-off | 已完成 | 本 slice 已以 shared bootstrap renderer 建立 deterministic acceptance DB，完成 normalized-workbook JSON/MSSQL replay、detail + derived-summary parity、`SEQ_RPT` 驗證，以及 dual-table ordered write-plan / DB parity。真實 production database 不在本 SOP 驗收邊界內。 |
