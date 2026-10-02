# Graduate Shared Slice Packet

Document metadata:
- Version: 0.2.0
- Status: implemented
- Last updated: 2026-06-04
- Owner: Student report CLI migration
- Scope: `學2-1` + derived `學2-2`
- Changelog:
  - 0.2.0 / 2026-06-04: Closed graduate shared-slice acceptance with shared bootstrap replay, `113/2` period seeding, and derived `學2-2` university parity.
  - 0.1.0 / 2026-06-04: Added the graduate shared-slice implementation packet and tracked the remaining acceptance closeout gates.

## Purpose

這個 packet 記錄 `StatGraduateStudent` / derived `StatUniversityGraduateStudent` 的 shared-slice implementation 與 acceptance closeout。`學2-1` 與 `學1-1` 共用 `FrmStatStudentStatistics` / `student-stat-student-statistics import`；`學2-2` 沒有 standalone raw sheet，而是同一批 graduate raw rows 的 university-level derived view。

## Current Implementation

- shared CLI `student-stat-student-statistics import` 已支援 graduate mode。
- reader 可讀：
  - raw grouped-header `學2-1`
  - Python normalized flat graduate workbook
- graduate business rules：
  - default `SEMESTER=2`
  - per-source-row expansion:
    1. `Graduate / Male`
    2. `Graduate / Female`
    3. `MinorGraduate / Male`
    4. `MinorGraduate / Female`
    5. `DoubleMajorGraduate / Male`
    6. `DoubleMajorGraduate / Female`
  - `LEVEL=7` 維持 legacy exclusion rule
- normalization config 已新增 `學2-1` mapping。
- 真實 workbook normalization 已成功：
  - source: `SRC-STAT-P3 / 學2-1`
  - `dataRowCount = 8606`
  - materialized header widths: `row1=10 / row2=10 / row3=18 / row4=16`
- bound contract:
  - `../../../contracts/student-stat-graduate-student-statistics.contract.yaml`
  - `../../../contracts/narratives/student-stat-graduate-student-statistics.md`

## Automated Coverage

- Python normalization: `tests/python/test_normalize_student_excel.py`
- unit: `tests/IPWeb.AccountingImport.UnitTests/StatStudentStatisticsTests.cs`
- integration: `tests/IPWeb.AccountingImport.IntegrationTests/StatStudentStatisticsWorksheetReaderIntegrationTests.cs`
- functional: `tests/IPWeb.AccountingImport.FunctionalTests/StatStudentStatisticsImporterFunctionalTests.cs`

## Acceptance Closeout

- accepted bootstrap DB: `IPWEB_STAT_GRADUATE_STUDENT_IT`
- accepted period seed: `113/2=PERIOD-113-2`
- real-workbook JSON replay:
  - `sourceRowCount = 8606`
  - `preparedRowCount = 51636`
  - `issues = 0`
- MSSQL acceptance replay:
  - committed detail rows `51636`
  - `RPT_SEQ = 0..51635`
  - `SEQ_RPT.NOW_VALUE = 51636`
  - `148` distinct `UNIVERSITY_KEY`
  - `3757` distinct `(UNIVERSITY_KEY, DEPARTMENT_ID)`
- grouped `(STATUS, GENDER)` totals:
  - `Graduate / Male = 124182`
  - `Graduate / Female = 134498`
  - `MinorGraduate / Male = 985`
  - `MinorGraduate / Female = 2005`
  - `DoubleMajorGraduate / Male = 841`
  - `DoubleMajorGraduate / Female = 1430`
- derived `學2-2` parity:
  - university-level `D_6..D_14` aggregation matches exactly between write-plan-derived output and committed DB grouped results
  - `university_mismatches = 0`

## Closeout Notes

- earlier `UniversityLookupUnavailable` was an acceptance-environment issue, not an importer bug:
  - repo-root stale `appsettings.local.json` was not the accepted lookup source
  - the accepted path uses the bootstrap run-dir `appsettings.local.json`
- the workbook lives under the 114-year source folder, but the sheet data itself resolves to `113/2`; bootstrap seeding must follow the sheet period, not the parent folder name.
