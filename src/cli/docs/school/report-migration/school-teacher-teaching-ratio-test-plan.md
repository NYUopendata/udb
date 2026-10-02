# 校17 Teacher Teaching Ratio Test Plan

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-05-20
- Changelog:
  - 1.0.0 / 2026-05-20: Backfilled the shared-SOP GWT/AAA packet for 校17 and bound provider parity expectations ahead of container MSSQL acceptance.

## GWT Scenarios

- Given a legacy 9-column 校17 workbook, when the user imports with JSON target, then one source row expands to one ratio row and four ordered allocation rows without database side effects.
- Given the 156 校17 course-network multi-row header block, when the importer reads the workbook, then it flattens the header block to the same legacy command headers without mutating the source workbook.
- Given a workbook missing one required header, when import runs, then it fails before writeable rows are prepared.
- Given the command receives an unsupported `--university-lookup` value, when execution starts, then it returns a structured failure before import work begins.
- Given the command receives `--dry-run --target mssql`, when execution starts, then it rejects the request before any source read or DB lookup.
- Given a valid write plan and JSON target, when persistence commits, then a JSON artifact is written and no DB side effects occur.
- Given a valid write plan and MSSQL target, when persistence commits, then the primary and detail tables are bulk inserted in one context and committed once.
- Given the accepted 156 workbook and a disposable/container MSSQL acceptance DB, when final acceptance runs, then source row counts, ordered values, ratio numeric sums, and allocation numeric sums match the JSON write-plan parity target; provider-only `trx_date` may differ by commit timestamp.

## AAA Test Cases

- Arrange a legacy 校17 workbook with the current 9 required headers; Act import with JSON target; Assert one source row becomes one ratio row and four ordered allocation rows.
- Arrange the 156 校17 multi-row header block; Act import; Assert the generated ID, ratio values, and allocation row count match the legacy command shape.
- Arrange a workbook missing `兼任教師授課比率`; Act import; Assert `MissingRequiredHeader` and no `PrepareWrite` stage trace.
- Arrange a valid workbook and `--university-lookup invalid`; Act run the command; Assert exit code `2` and issue code `InvalidUniversityLookupMode`.
- Arrange a dry-run request that also targets MSSQL; Act run the command; Assert exit code `2` and issue code `DryRunTargetConflict`.
- Arrange a valid write plan and JSON output path; Act commit through `JsonTeacherTeachingRatioPersistence`; Assert artifact schema id, table names, prepared row count, and `HasDatabaseSideEffects = false`.
- Arrange a valid write plan and recording DB context; Act commit through `SqlTeacherTeachingRatioPersistence`; Assert two bulk inserts occur in primary-then-detail order and `Commit()` is called.
- Arrange a recording DB context that throws on the second bulk insert; Act commit through `SqlTeacherTeachingRatioPersistence`; Assert an exception is raised and `Commit()` is not called.
- Arrange the accepted 156 workbook and committed DB rows in the disposable acceptance DB; Act final verifier; Assert `146` ratio rows, `584` allocation rows, ordered values, `full_time_teacher_teaching_ratio` sums, `part_time_teacher_teaching_ratio` sums, and `allocation` sums match.

## Technical Guards

- `TeacherTeachingRatioDataModel` constructor parameter names must equal the primary-table ERD column names in order.
- `CourseTeachingAllocationDataModel` constructor parameter names must equal the detail-table ERD column names in order.
- `TeacherTeachingRatioDataTables.CreateRatio` must preserve primary-table column order, non-nullability, and string `MaxLength`.
- `TeacherTeachingRatioDataTables.CreateAllocation` must preserve detail-table column order, non-nullability, and string `MaxLength`.
- JSON artifact schema id `ipweb.school.teacher-teaching-ratio.persistence-artifact.v1` must remain stable.
- MSSQL persistence must not report success if the detail-table bulk insert fails before `Commit()`.
