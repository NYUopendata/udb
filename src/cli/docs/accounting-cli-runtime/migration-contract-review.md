# Accounting CLI Runtime Contract Review

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-04-24
- Changelog:
  - 1.0.0 / 2026-04-24: Recorded failure baseline, root cause matrix, contract amendments, versioning, and QA gate for shared CLI runtime environment governance.

## 1. Failure Baseline

Baseline before this batch:
- CLI loaded only `appsettings.json` and `appsettings.local.json`.
- Connection resolution was direct `ConnectionStrings:Opendata` only.
- No first-class environment split existed for debug, test, and production.
- No shared guard blocked accidental `--target mssql` in the default local development profile.
- No current proof existed that the production `opendata` database was reachable from this workstation.

Observed operator risk:
- A local developer could switch from dry-run to database write by changing one local connection string and running the same command shape.
- Test/docker and production connection management required editing the same logical setting path instead of selecting a profile.
- ImportExcel and CLI were using different connection resolution models.

## 2. Root Cause Matrix

| Failure | Root cause | Contract action | Test action |
| --- | --- | --- | --- |
| Debug could drift into write mode | No runtime profile policy existed | Add environment profile contract and target matrix | Add functional test for blocked `mssql` target in debug |
| CLI config model diverged from ImportExcel | CLI only read `ConnectionStrings:Opendata` directly | Add named alias resolution contract using `AppSettings:opendata` | Add unit test for named alias resolution |
| Existing local operators could break on rollout | Legacy direct `ConnectionStrings:Opendata` files still exist | Keep direct fallback in the contract | Add unit test for backward compatibility |
| Production secrets risked entering repo | No documented split between tracked profile shape and local secret materialization | Bind tracked files to blank-only connection values and local overrides to secret materialization | Review tracked profile files and local ignore rules |
| Production readiness was unknown | No current reachability/schema probe had been executed | Bind readiness gate to queryable DB objects and sequence row | Capture test/prod readiness evidence in acceptance report |

## 3. Contract Review / Amendment

PO review:
- The runtime split must protect local dry-run work from accidental database writes.
- Test and production must be selectable without rewriting tracked settings.
- Real import remains blocked until production readiness is explicitly verified.

System architecture review:
- Follow ImportExcel `appSettings -> connectionStrings` semantics instead of inventing a new resolver model.
- Keep runtime resolution in one shared settings component.
- Keep target guard in one shared policy component so every command receives the same write gate.
- Preserve direct `ConnectionStrings:Opendata` fallback to avoid breaking existing local operators.

QA review:
- Cover named alias resolution, backward-compatible direct resolution, and debug write blocking.
- Acceptance must include database object readiness for test and an explicit fact for current production reachability.
- Contract and narrative must be created before sign-off; ad hoc report-specific PRD edits do not satisfy the shared runtime governance need.

## 4. Contract Versioning

- `accounting.cli_runtime.environment`: `1.0.0`, implemented shared CLI runtime profile contract.
- CLI contract changelog: `1.25.0`, added shared runtime environment governance and readiness contract.

## 5. Test Design Packet

| Test topic | Contract refs | GWT scenario | Assertion list |
| --- | --- | --- | --- |
| Named connection resolution | `accounting.cli_runtime.environment` | Given the active profile binds `opendata` to a named connection, when local overrides redefine that named connection, then the CLI uses the latest active connection | environment name, resolved `Opendata`, allowed target matrix |
| Direct fallback compatibility | `accounting.cli_runtime.environment` | Given only the direct `Opendata` connection exists, when runtime settings are loaded, then the CLI keeps the same connection value and write policy as before | direct value retained, debug target matrix |
| Debug write guard | `accounting.cli_runtime.environment` | Given the default debug profile, when a user asks for database write, then the request is rejected before lookup or persistence side effects | `PersistenceTargetNotAllowed`, no write plan |
| Test readiness | `accounting.cli_runtime.environment`, `accounting.test_db.bootstrap` | Given the docker test profile is selected, when readiness is checked, then required DB objects are queryable | tables exist, `SEQ_RPT` exists, legacy lookup query has a match |
| Production readiness | `accounting.cli_runtime.environment` | Given the current production `opendata` route, when readiness is checked, then reachability is reported as a fact before real import is attempted | success/failure, reachable DB name or transport error |

## 6. QA Planner Review Gate

Verdict: `QA_PASS_WITH_CONDITIONS`.

Required before sign-off:
- Red-first evidence must show the new runtime tests fail on `HEAD` without this implementation.
- Green evidence must show the full CLI solution still passes.
- Acceptance must state whether production is ready, not merely whether test is ready.
