# 校17 Teacher Teaching Ratio Migration Contract Review

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-05-20
- Changelog:
  - 1.1.0 / 2026-05-20: Recorded container MSSQL acceptance closeout and promoted the QA gate from `QA_PASS_WITH_CONDITIONS` to `QA_PASS`.
  - 1.0.0 / 2026-05-20: Backfilled the shared-SOP review packet for 校17 after implementation, using the original red-first evidence plus new schema/provider guard coverage.

## 1. Failure Baseline

Original migration baseline captured in the implementation session:

- Before 校17 implementation existed, the first red-first functional build failed because `IPWeb.AccountingImport.Cli.School` and `IPWeb.AccountingImport.Contracts.School` types did not exist yet.
- No CLI command exposed `teacher-teaching-ratio import`.
- No typed persistence adapter or dual-table DataTable builder existed for `SIRD_REGULAR_ADJUNCT_TEACHER_RATIO` / `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION`.

SOP redo baseline before this backfill round:

- `dotnet test src/cli/tests/IPWeb.AccountingImport.FunctionalTests/IPWeb.AccountingImport.FunctionalTests.csproj --no-restore --filter TeacherTeachingRatio -v minimal` passed the importer-path tests, but there was no school rollout checklist, no review/test-plan packet, and no unit guard for schema/persistence shape.
- The import contract did not yet declare the already-implemented `--university-lookup legacy|dapper` option.

## 2. Root Cause Matrix

| Failure / drift risk | Root cause | Contract action | Test / evidence action |
| --- | --- | --- | --- |
| School pilot had no active rollout board | 校17 was implemented before a school-series checklist existed | Create school rollout checklist YAML/MD, keep 校17 as `CLI_PENDING` until final MSSQL acceptance closes, then promote it to `CLI_DONE` | Record checklist gate state and closeout evidence |
| CLI help and machine-readable contract drifted | `TeacherTeachingRatioCommand` supported `--university-lookup`, but contract options did not | Bump `school.teacher_teaching_ratio.import` to 1.1.0 and declare the option | Add command guard for invalid lookup mode |
| Schema gate could drift silently | No automated test guarded dual-table constructor names, DataTable order, non-nullability, or string lengths | Keep schema SSOT in ERD DDL and sync detail doc evidence | Add persistence unit guards for both tables and providers |
| Dual-table persistence could look green while allowing partial success | No explicit unit test covered second bulk insert failure | Bind transaction/bulk insert fail-stop as part of the quality gate | Add `Sql_persistence_does_not_commit_when_detail_bulk_insert_fails` |
| Final MSSQL gate lacked explicit parity target | JSON acceptance existed, but DB parity rules were not written down | Bind provider parity anchor in test plan/detail doc | Final container acceptance must compare row counts, ordered values, numeric sums; allow only provider-only `trx_date` difference |

## 3. Contract Review / Amendment

PO / business review:

- 校17 is a report importer target, not a support sheet.
- One accepted source row remains one ratio row plus four course-allocation detail rows, matching `BatchInsertTeacherTeachingRatioCommand`.
- Non-current schools continue to be skipped through legacy-equivalent lookup behavior.

System architecture review:

- Reuse the shared seven-stage pipeline shape.
- Keep worksheet DTO, normalized business row, write plan, persistence data model, and SQL adapter separate.
- JSON remains the default provider and requires `--output`; MSSQL remains explicit through `--target mssql`.
- `--university-lookup legacy|dapper` is a command/runtime selection token only; current school slice still uses the same QueryService-backed resolver semantics for row production.

QA review:

- Tests must cover both accepted source shapes: legacy flat headers and the 校17 multi-row header block.
- DataTable schema guards must prove both tables keep column order, string max length, and non-nullability aligned with ERD DDL.
- JSON provider must materialize a stable artifact schema without DB side effects.
- MSSQL provider must bulk insert both tables and must not report success if the detail-table bulk insert fails before `Commit`.
- Final sign-off requires container MSSQL acceptance with row count, ordered value, and numeric-sum parity; this gate is now recorded in the detail doc and checklist.

## 4. Contract Versioning

- `school.teacher_teaching_ratio.import`: `1.1.0`, backward-compatible sync that adds `--university-lookup` to the machine-readable contract and binds the extra quality guards.
- `school.teacher_teaching_ratio.persistence`: `1.0.0`, no behavioral contract change in this backfill round.
- CLI contract changelog: `1.52.1`.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Legacy flat-header import | `school.teacher_teaching_ratio.import` | Given a legacy 9-column workbook, when the user imports without DB side effects, then one source row becomes one ratio row plus four allocation rows | source row count, prepared row count, ID, period key, ratios, ordered allocation rows |
| Course-network header block | `school.teacher_teaching_ratio.import` | Given the 156 multi-row 校17 header block, when import runs, then the header block normalizes to the legacy command shape | normalized row values, ratio conversion, allocation row count |
| Required header fail-stop | `school.teacher_teaching_ratio.import` | Given a workbook missing one required header, when import runs, then it fails before `PrepareWrite` | `MissingRequiredHeader`, stage trace stops before `PrepareWrite` |
| Command option guard | `school.teacher_teaching_ratio.import` | Given an unsupported `--university-lookup`, when the command starts, then it returns a structured failure before import | exit code, issue code `InvalidUniversityLookupMode`, no success payload |
| Dry-run target guard | `school.teacher_teaching_ratio.import` | Given `--dry-run --target mssql`, when the command starts, then it rejects the request before source read | exit code, issue code `DryRunTargetConflict` |
| JSON provider | `school.teacher_teaching_ratio.persistence` | Given a valid write plan and JSON target, when persistence commits, then an artifact is written without DB side effects | schema id, table names, prepared row count, artifact path |
| MSSQL dual-table provider | `school.teacher_teaching_ratio.persistence` | Given a valid write plan and MSSQL target, when persistence commits, then both tables are bulk inserted and the context commits once | bulk table order, `trx_date`, fixed audit fields, committed row count |
| MSSQL fail-stop | `school.teacher_teaching_ratio.persistence` | Given the detail bulk insert fails, when persistence runs, then the context does not commit | thrown exception, no commit, only primary table bulk inserted |
| Final container acceptance | `school.teacher_teaching_ratio.persistence` | Given the accepted 156 JSON parity anchor and committed DB rows, when the verifier runs, then DB rows equal the write-plan target except provider-only audit timestamp | ratio/detail row counts, ordered values, numeric sums, allowed difference only `trx_date` |

## 6. QA Planner Review Gate

Verdict: `QA_PASS`

Closeout evidence:

- Backfilled artifacts remain aligned with the original red-first history; implementation order was not rewritten.
- Schema/provider closeout is covered by the new unit/functional guards plus container MSSQL acceptance evidence.
- Container acceptance evidence is recorded in `school-teacher-teaching-ratio.md`, `school-migration-checklist.yaml`, and `/tmp/ipweb-school17-mssql-acceptance/school17-mssql-verification.json`.
