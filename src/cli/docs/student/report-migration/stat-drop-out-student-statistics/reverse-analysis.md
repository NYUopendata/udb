# Reverse Analysis: STAT_DROP_OUT_STUDENT_STATISTICS

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-06-03

## Legacy behavior

Primary legacy source:

- `ImportExcel/OpenData/Student/FrmStatDropOutStudentStatistics.cs`

Companion reference only:

- `ImportExcel/OpenData/Student/FrmStatUniversityDropOutStudentStatistics.cs`

Key legacy findings:

| Topic | Binding |
| --- | --- |
| SSOT | `FrmStatDropOutStudentStatistics` writes detail rows first, then groups them into `STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS`. |
| Summary importer | `FrmStatUniversityDropOutStudentStatistics` is **not** the trusted SSOT for migration because its grain lacks detail-table `DROPOUT_STATUS`. |
| Verification workbook | 學基庫 `退學(全)` is verification-only coarse summary context, not a runtime source workbook for the CLI. |
| Periods | source rows split across `113/1` and `113/2`; CLI must look up both `PERIOD-113-1` and `PERIOD-113-2`. |
| Dropout totals | raw `學期間退學人數總計`、`學生自請退學小計`、`學校勒令退學小計` only validate the 12 reason columns and are not persisted. |
| Dropout status token | migration keeps the legacy strings `StudentInitiatedSuspend` / `UniversityOrderedSuspend`; this slice does not rename them. |
| University code normalization | student slices should reuse `UniversityCode.FromText`; alphanumeric ids such as `1R04` must survive lookup intact. |
| Downstream summary source | after-111 `_SQLVIEW_OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW` reads from the detail table, reinforcing that detail is the authoritative source. |

## Source workbook facts

Workbook:

- `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART2_114學年公開指標資料_(休退學).xlsx`
- worksheet `學14`

Observed raw shape:

| Item | Value |
| --- | --- |
| data rows | `38989` |
| distinct university ids | `148` |
| distinct department ids | `2913` |
| row 1 | title `大專校院及宗教研修學院學生退學人數` |
| row 2 | unit `單位：人` |
| row 3~5 | grouped headers |
| row 6 | first data row |
| materialized widths | row1=`23`, row2=`26`, row3~5=`28` |
| periods | `113/1`, `113/2` |
| `DropOutTotalMismatch` rows | `0` |
| `StudentInitiatedSubtotalMismatch` rows | `0` |
| `UniversityOrderedSubtotalMismatch` rows | `0` |

Observed content facts:

- raw last columns are `學校代號` and `科系代號(113版)`
- grouped reason columns split into `學生自請退學` and `學校勒令退學`
- `學期間退學人數總計 = 學生自請退學小計 + 學校勒令退學小計`
- `學生自請退學小計 = L001..L007`
- `學校勒令退學小計 = L008..L012`
- minimal bootstrap extra-school-list coverage is required for `1148`, `1195`, and `1R04` to keep full source coverage in acceptance DB replay

## Target DDL facts

Sources of truth:

- `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_DROP_OUT_STUDENT_STATISTICS.md`
- `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS.md`

Important schema constraints:

| Column | Constraint |
| --- | --- |
| `DROP_OUT_KEY` | business key, generated from `SYS_SEQ.SEQ_RPT` |
| `DROP_OUT_SERIAL_KEY` | fixed `1` |
| `DEPARTMENT_NAME` | `VARCHAR(100)`; Unicode compatibility forms must converge to SQL varchar storage |
| `CLASS` | detail-only nullable `NVARCHAR(200)` |
| `IDENTITY_STATUS` | distinguishes `Normal` vs `DropOut` rows |
| `DROPOUT_STATUS` | distinguishes student-initiated vs university-ordered dropout rows using legacy tokens |
| summary table | omits department/class columns and must be grouped from detail rows |

## Migration decisions

1. 正式 importer 只有 `student-stat-drop-out-student-statistics import`；學校層 summary 由同一 pipeline group derive。
2. raw grouped-header workbook 經 Python normalization 後成為 primary path；reader-side raw compatibility 只保留給 regression / fixture。
3. `學期間退學人數總計` / `學生自請退學小計` / `學校勒令退學小計` 僅作驗證，不落成 pseudo-row。
4. `DROPOUT_STATUS` 保留 legacy token `StudentInitiatedSuspend` / `UniversityOrderedSuspend`，不在 migration 內做語意 rename。
5. `NormalizeUniversityId()` 沿用 `UniversityCode.FromText`，避免 `1R04` 被錯誤壓成 digits-only code。
6. `NormalizeDepartmentName()` 需做 Unicode NFKC，否則 JSON artifact 會和 SQL `varchar(100)` 的 persisted value 出現 compatibility-form parity 差異。
