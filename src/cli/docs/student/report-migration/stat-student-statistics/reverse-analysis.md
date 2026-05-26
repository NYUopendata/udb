# STAT_STUDENT_STATISTICS Reverse Analysis

Document metadata:
- Version: 0.2.0
- Status: acceptance-reviewed
- Last updated: 2026-05-26
- Changelog:
  - 0.2.0 / 2026-05-26: Recorded the Python normalization remediation path and kept raw header-block ingestion as compatibility only.
  - 0.1.0 / 2026-05-25: Added the first acceptance-reviewed reverse analysis.

## Legacy findings

`FrmStatStudentStatistics` reads only the first worksheet and uses the first row as legacy header. The form maps:

| Legacy header | Target behavior |
| --- | --- |
| `學年度` / `學期` | Resolve `RPT_MST_KEY` through `SYS_B_PERIOD`. |
| `學校代碼` | Pad numeric ids to 4 chars and resolve `UNIVERSITY_KEY`. |
| `科系代碼` / `科系名稱` | Write `DEPARTMENT_ID` / `DEPARTMENT_NAME`. |
| `日夜別` / `等級別` | Write raw `DNS` / `LEVEL` values. |
| `男` / `女` | Append detail rows with `GENDER=Male/Female`; `GRADE` is written as `0`. |

The reviewed `ExcludeIntegratedSevenYearGraduateSpecification` does not apply to this slice because `學1-1` only produces `STATUS=Normal` male/female rows, not `MinorGraduate` or `DoubleMajorGraduate`.

## Source shape

The bound source worksheet has title and unit rows before the real header:

1. `大專校院...學生數`
2. `單位：人`
3. `學年度`, `設立別`, `學校類別`, `學校名稱`, `系所名稱`, `日間∕進修別`, `等級別`, `計`, `男`, `女`, `學校代號`, `科系代號`

Observed data rows: `9642`. Observed sums: `計=1057361`, `男=523821`, `女=533540`.

2026-05-26 remediation path:

- Raw multi-sheet workbook remains the source of truth.
- `src/cli/tools/normalize_student_excel.py` with `src/cli/config/student-normalization.headers.json` now flattens the `學1-1` title / unit / header block into one flat-header workbook before CLI import.
- Reader-side raw header-block ingestion remains implemented only for compatibility and fixture review.

## Normalization decisions

| Source column | Decision |
| --- | --- |
| `學校代號` | Alias to legacy `學校代碼`. |
| `科系代號` | Alias to legacy `科系代碼`. |
| `系所名稱` | Alias to legacy `科系名稱`. |
| `日間∕進修別` | Alias to legacy `日夜別`; direct code passthrough, no `SYS_SYSTEM_DET` lookup. |
| `計` | Preserved in the normalized workbook as an invariant input; not persisted to the target table. |
| `設立別`, `學校類別`, `學校名稱` | Preserved in the normalized workbook for provenance; legacy target write still does not persist them. |

Contract-declared defaults:

| Field | Value | Reason |
| --- | --- | --- |
| `學期` | `1` | The STAT annual source omits semester but legacy period lookup requires it. |
| `DATA_SOURCE` | `STAT` | Slice source catalog is 統計處; filename substring inference is not reliable for this package file. |
| `STATUS` | `Normal` | 學1-1 is formal-enrollment student count. When the raw `TO平台PART3...` package file is used directly, this is a contract-level normalization over legacy filename inference. |
| `COUNTY_ID` | `-` | Source shape omits city. |

## Root-cause matrix

| Gap | Contract action | Test action | Implementation action |
| --- | --- | --- | --- |
| Shared SOP requires normalized workbooks, but the slice only closed with reader-side raw handling | Bind Python preprocessor config/script/schema refs and make normalized workbook the primary path | Add Python normalization test and flat-header reader integration test | `normalize_student_excel.py` + `student-normalization.headers.json` + normalized-workbook rerun |
| Raw workbook is not a legacy flat workbook | Keep `stat_p3_student_count_header_block` as preprocessor input and compatibility shape | Reader detects row 3 header block | `StatStudentStatisticsWorksheetReader` scans for required headers when compatibility path is exercised. |
| Source aliases differ from legacy labels | Bind alias map | Header map test for U+2215 separator | `StatStudentStatisticsHeaderMapBuilder`. |
| Source total could drift from gender counts | Bind `row_sum_equals_total` invariant | Negative total mismatch case | `EnsureTotalMatches` fail-stop. |
| No STAT CLI command existed | Add command contract | Pipeline/write-plan tests | `student-stat-student-statistics import`. |
| Target key requires `SEQ_RPT` | Add `SYS_SEQ` dependency | SQL persistence key allocation test | `SqlStatStudentStatisticsPersistence` uses `DapperSysSequenceService`. |
| Acceptance DB dependencies were implicit | Add inventory | Contract YAML parse and bootstrap use | Contract records actual call-site dependencies. |

## Legacy equivalence notes

1. `DapperUniversityQueryService` now restricts lookup to `SYS_B_UNIVERSITY.ACTIVE='Y'`, matching `UniversityQueryService.Initial()`.
2. For this acceptance source, lookup coverage is complete (`147` distinct `UNIVERSITY_KEY`, `9642` source rows, `19284` prepared rows), so the CLI's skip-on-miss branch is not exercised.
3. The remaining intentional deviation is `STATUS='Normal'` for raw `TO平台PART3...` input. Legacy would only derive `Normal` from filenames containing `學生人數`; the contract fixes the value based on report scope rather than package filename.
4. The 2026-05-26 remediation reran the slice through the Python normalized-workbook path and preserved the same source row count, prepared row count, and numeric sums; therefore the SOP path no longer depends on direct raw ingestion.
