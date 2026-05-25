# Contract Narrative: STUDENT_STAT_STUDENT_STATISTICS

Document metadata:
- Version: 1.0.1
- Status: implemented
- Last updated: 2026-05-25
- Contract binding: `../student-stat-student-statistics.contract.yaml`
- Changelog:
  - 1.0.1 / 2026-05-25: Closed the first STAT slice with Tier B production-equivalent acceptance DB parity sign-off.
  - 1.0.0 / 2026-05-22: Established the first STAT student slice contract for `學1-1 -> STAT_STUDENT_STATISTICS`.

## Version 1.0.1

學1-1 已完成 production-equivalent acceptance DB sign-off。最終驗收邊界是以 production ERD DDL、實際 call-site dependency、deterministic seed policy 所還原出的 acceptance container DB，而不是 live production database。

本輪 evidence tier 為 B：source copy replay artifact -> DB verification。JSON replay、container MSSQL import、artifact/DB row-level parity 與 legacy equivalence review 已全部通過。

## Version 1.0.0

This contract binds the first student STAT migration slice: `SRC-STAT-P3`, worksheet `學1-1`, into `STAT_STUDENT_STATISTICS`. The raw workbook is not a legacy-ready flat workbook: it has title/unit rows and uses source labels such as `學校代號`, `科系代號`, `系所名稱`, and `日間∕進修別`. The importer therefore performs header alias normalization in the reader while preserving data cells.

The slice declares `DATA_SOURCE=STAT` and `STATUS=Normal` at the contract level. This intentionally supersedes the legacy filename substring heuristic because the OpenInfo filename is the package name, not the old ImportExcel operator file name.

## Context Bindings

- Legacy form: `ImportExcel/OpenData/Student/FrmStatStudentStatistics.cs`.
- Legacy model: `ImportExcel/OpenDataInputModel/Student/STAT_STUDENT_STATISTICS.cs`.
- Target DDL: `Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_STUDENT_STATISTICS.md`.
- Governing gate document: `../../student/report-migration/stat-implementation-gates.md`.

## Source Bindings

The bound source workbook is:

`/home/cys/mnt/openinfo/整合平台暨一覽表/★整合平台行政相關資料/資訊公開/114年度/原始資料來源/統計處/TO平台PART3_114學年公開指標資料_(學生類及其他).xlsx`

The worksheet `學1-1` has 9,642 data rows. The observed numeric source totals are `計=1,057,361`, `男=523,821`, and `女=533,540`.

## Normalization Bindings

The importer accepts both legacy flat headers and the STAT P3 raw header block. The raw `計` column is not written to the target table; it is an invariant and every row must satisfy `計 = 男 + 女`. `設立別`, `學校類別`, and `學校名稱` are dropped because the legacy target write only persists `UNIVERSITY_KEY` and department-level fields.

`日間∕進修別` and `等級別` are already the codes written by the legacy direct-header path, so this slice does not query `SYS_SYSTEM_DET`.

## Pipeline Bindings

The pipeline uses the shared seven-stage shape: `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult`.

Rows with a university id that cannot be resolved through `SYS_B_UNIVERSITY` are skipped as non-current schools, matching the established legacy lookup behavior used by the CLI migration.

## Persistence Bindings

`STAT_STUDENT_KEY` is allocated from `SYS_SEQ` with `SEQ_RPT` through the shared `DapperSysSequenceService`. JSON artifacts keep deterministic temporary keys; MSSQL persistence replaces them during commit.

`RPT_SEQ` is carried as the write-plan placeholder used by the existing migration pattern. For this slice, final sign-off is based on production-equivalent acceptance DB parity rather than direct production sampling; the acceptance DB follows the production ERD shape and row-level parity is complete.

## Acceptance DB Bindings

Actual call-site dependencies are `SYS_B_UNIVERSITY`, `SYS_B_PERIOD`, `SYS_SEQ`, and the target table `STAT_STUDENT_STATISTICS`. `SYS_SYSTEM_DET` remains a shared baseline table but is not used by this slice.

The expected source-to-target expansion for full workbook acceptance is 9,642 source rows to 19,284 target rows before current-school filtering. Numeric acceptance must compare `Male` and `Female` target sums back to the source `男` and `女` sums. This slice now records Tier B evidence because the final proof is source-copy replay artifact -> acceptance DB verification.

## Quality Bindings

Minimum tests cover raw header alias mapping, raw header-block reader detection, `計=男+女` fail-stop, two-row gender expansion, DataTable/DDL column shape, JSON artifact persistence, and MSSQL persistence key allocation through `SYS_SEQ`.
