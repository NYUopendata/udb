# Contract Narrative: STUDENT_STAT_GRADUATE_STUDENT_STATISTICS

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-06-04
- Contract binding: `../student-stat-graduate-student-statistics.contract.yaml`
- Changelog:
  - 1.1.0 / 2026-06-04: Closed the graduate shared slice with shared bootstrap acceptance, corrected `113/2` period seeding, and verified derived `學2-2` university parity.
  - 1.0.0 / 2026-06-04: Added the graduate shared-slice contract for `學2-1`, bound the normalization path, and documented `學2-2` as a derived verification view.

## Version 1.1.0

This contract binds the graduate branch of the shared `STAT_STUDENT_STATISTICS` importer: `SRC-STAT-P3`, worksheet `學2-1`, into the same raw table already used by `學1-1`. The legacy WinForms entry is still `FrmStatStudentStatistics`, but this slice expands graduate-specific columns into `Graduate`, `MinorGraduate`, and `DoubleMajorGraduate` detail rows instead of the normal two-row male/female shape.

`學2-2` is not a second raw source. It is a university-level derived view over the same graduate raw rows, so the migration boundary here is: import `學2-1` once, then verify `學2-2` from the resulting `STAT_STUDENT_STATISTICS` rows.

## Context Bindings

- Legacy form: `ImportExcel/OpenData/Student/FrmStatStudentStatistics.cs`.
- Legacy model: `ImportExcel/OpenDataInputModel/Student/STAT_STUDENT_STATISTICS.cs`.
- Graduate exclusion rule: `ImportExcel/Specifications/ExcludeIntegratedSevenYearGraduateSpecification.cs`.
- Raw table DDL: `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_STUDENT_STATISTICS.md`.
- Derived university view: `Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW.md`.

## Source Bindings

The bound source workbook is:

`/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx`

Worksheet `學2-1` has `8606` observed data rows. Source sums are `graduate_total=258680`, `graduate_male=124182`, `graduate_female=134498`, `minor_total=2990`, `minor_male=985`, `minor_female=2005`, `double_major_total=2271`, `double_major_male=841`, and `double_major_female=1430`.

Although the workbook is packaged under the 114-year source directory, the sheet data resolves to `113/2`; the accepted bootstrap path therefore seeds `SYS_B_PERIOD` with `113/2=PERIOD-113-2`.

## Normalization Bindings

The shared student preprocessor (`src/cli/tools/normalize_student_excel.py`) now has a dedicated `學2-1` mapping in `src/cli/config/student-normalization.headers.json`. It flattens the grouped raw header block into one canonical row headed by:

- `畢業生數-小計 / 男 / 女`
- `畢業生取得輔系資格人數-小計 / 男 / 女`
- `畢業生取得雙主修資格人數-小計 / 男 / 女`

The CLI reader still accepts the raw grouped header block directly for compatibility and fixtures, but the SOP primary path is the normalized workbook.

## Pipeline Bindings

Graduate mode defaults `學期=2` when the source omits `學期`, because the production graduate report views read `STAT_STUDENT_STATISTICS` with `SEMESTER = 2`. Each source row expands to six target rows in fixed order:

1. `Graduate / Male`
2. `Graduate / Female`
3. `MinorGraduate / Male`
4. `MinorGraduate / Female`
5. `DoubleMajorGraduate / Male`
6. `DoubleMajorGraduate / Female`

Each `小計` remains an invariant only; it is validated against `男 + 女` and not persisted. The legacy seven-year integrated exclusion is bound here as a row-level pre-write skip rule, although the current 114-year source workbook has `0` observed `LEVEL=7` rows for this sheet.

## Persistence Bindings

Persistence is unchanged from the shared raw table path:

- `STAT_STUDENT_KEY` comes from `SYS_SEQ.SEQ_RPT`
- JSON dry-run artifacts keep deterministic temporary keys
- MSSQL commit still bulk inserts into `dbo.STAT_STUDENT_STATISTICS`

The only graduate-specific persistence difference is the detail row content (`STATUS`, `GENDER`, and `COUNT`) produced by the six-row expansion.

## Acceptance DB Bindings

Acceptance closeout is complete in shared bootstrap acceptance DB `IPWEB_STAT_GRADUATE_STUDENT_IT`. The accepted path seeds `150` active university rows plus `113/2=PERIOD-113-2`, then replays the normalized `學2-1` workbook through the same shared CLI command used by `學1-1`.

The final accepted facts are:

- real-workbook JSON replay: `8606` source rows -> `51636` prepared rows, `issues=0`
- MSSQL acceptance replay: `51636` committed detail rows, `RPT_SEQ=0..51635`, `SEQ_RPT.NOW_VALUE=51636`
- row coverage: `148` distinct `UNIVERSITY_KEY`, `3757` distinct `(UNIVERSITY_KEY, DEPARTMENT_ID)`
- exact `(STATUS, GENDER)` totals parity:
  - `Graduate / Male = 124182`
  - `Graduate / Female = 134498`
  - `MinorGraduate / Male = 985`
  - `MinorGraduate / Female = 2005`
  - `DoubleMajorGraduate / Male = 841`
  - `DoubleMajorGraduate / Female = 1430`
- derived `學2-2` university aggregation parity: `D_6..D_14` matches exactly between write-plan-derived output and committed DB grouped results (`0` mismatches across `148` universities)

`學2-1` is therefore signed off against the raw table and `學2-2` is signed off as a derived university-view query over the same committed rows.

## Quality Bindings

Minimum automated coverage now includes:

- Python normalization for raw `學2-1` grouped headers
- Reader integration for raw grouped and normalized flat graduate workbooks
- Unit coverage for graduate header-map selection, `SEMESTER=2` defaulting, six-row expansion, total mismatch fail-stop, and seven-year exclusion
- Functional end-to-end import of raw grouped `學2-1` through the shared `student-stat-student-statistics import` command

## Version 1.0.0

Initial implementation-binding release before acceptance closeout. This version established the shared graduate importer boundary, the normalized-workbook path, and the rule that `學2-2` must be verified as a derived university-level projection over the same committed `學2-1` rows.
