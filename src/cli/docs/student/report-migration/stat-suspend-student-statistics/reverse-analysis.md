# Reverse Analysis: STAT_SUSPEND_STUDENT_STATISTICS

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-06-03

## Legacy behavior

Primary legacy source:

- `ImportExcel/OpenData/Student/FrmStatSuspendStudentStatistics.cs`

Companion reference only:

- `ImportExcel/OpenData/Student/FrmStatUniversitySuspendStudentStatistics.cs`

Key legacy findings:

| Topic | Binding |
| --- | --- |
| SSOT | `FrmStatSuspendStudentStatistics` writes detail rows first, then groups them into `STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS`. |
| Summary importer | `FrmStatUniversitySuspendStudentStatistics` is **not** the trusted SSOT for migration because its grain lacks the detail-table `SUSPEND_STATUS` breakdown. |
| Verification workbook | 學基庫 `休學(全)` is verification-only coarse summary context, not a runtime source workbook for the CLI. |
| Semester | source rows resolve to `113/2`; CLI fixes `semester=2`. |
| Suspend total | raw `於學期底處於休學狀態之人數總計` only validates the 16 reason columns and is not persisted. |
| University code normalization | student slices should reuse `UniversityCode.FromText`; alphanumeric ids such as `1R04` must survive lookup intact. |

## Source workbook facts

Workbook:

- `/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART2_114學年公開指標資料_(休退學).xlsx`
- worksheet `學13`

Observed raw shape:

| Item | Value |
| --- | --- |
| data rows | `18986` |
| distinct university ids | `148` |
| distinct department ids | `2902` |
| row 1 | title `大專校院及宗教研修學院學生休學人數` |
| row 2 | unit `單位：人` |
| row 3~5 | grouped headers |
| row 6 | first data row |
| row-level year | `113` |
| `SuspendTotalMismatch` rows | `0` |

Observed content facts:

- raw last columns are `學校代號` and `科系代號(113版)`
- grouped reason columns split into `學生自請休學原因` and `學校勒令休學原因`
- the source path lives under `114年度`, but accepted rows still resolve to `113/2`
- minimal bootstrap extra-school-list coverage is required for `1148`, `1195`, and `1R04` to keep full source coverage in acceptance DB replay

## Target DDL facts

Sources of truth:

- `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_SUSPEND_STUDENT_STATISTICS.md`
- `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS.md`

Important schema constraints:

| Column | Constraint |
| --- | --- |
| `SUSPEND_KEY` | business key, generated from `SYS_SEQ.SEQ_RPT` |
| `SUSPEND_SERIAL_KEY` | fixed `1` |
| `DEPARTMENT_NAME` | `VARCHAR(100)`; Unicode compatibility forms must converge to SQL varchar storage |
| `CLASS` | detail-only nullable `NVARCHAR(200)` |
| `IDENTITY_STATUS` | distinguishes `Normal` vs `Suspend` rows |
| `SUSPEND_STATUS` | distinguishes student-initiated vs university-ordered suspend rows |
| summary table | omits department columns and must be grouped from detail rows |

## Migration decisions

1. 正式 importer 只有 `student-stat-suspend-student-statistics import`；學校層 summary 由同一 pipeline group derive。
2. raw grouped-header workbook 經 Python normalization 後成為 primary path；reader-side raw compatibility 只保留給 regression / fixture。
3. `SuspendTotal` 僅作驗證，不落成 pseudo-row。
4. `NormalizeUniversityId()` 改為沿用 `UniversityCode.FromText`，避免 `1R04` 被錯誤壓成 `0104`。
5. `NormalizeDepartmentName()` 需做 Unicode NFKC，否則 JSON artifact 會和 SQL `varchar(100)` 的 persisted value 出現 compatibility-form parity 差異。
