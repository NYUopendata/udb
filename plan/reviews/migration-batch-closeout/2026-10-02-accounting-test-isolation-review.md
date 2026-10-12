# Accounting test isolation review

## Baseline and root cause

Latest accepted baseline is capacity commit371f31b29: 1859 passed, 9 skipped; previous shared-DB/replay collision produced three old financial fixture failures. Static inspection confirms four rollback classes require prior source replay and fixed ports/DBs; FinancialDate reads existing TOP1; FinancialMixed suppresses Commit to roll back its fixtures; Python regression imports the dated replay with SQL/process dependencies.

Root cause → contract/test action: external state → case-owned schema/seed and all eleven existing SQL cases executed with only local-master opt-in; non-durable success → real commit and independent-connection main17/LOG18/sequence oracle; reverse task dependency → reusable source oracle and preserved three business cases plus dependency technical guard. Production runtime remains byte-identical.

## Approved design and QA

Independent design review PASS_WITH_CONDITIONS: preserve second-row failure, real allocation before collision, full state snapshots; date seed exact19 chars and new-connection rollback; mixed second-update failure after first update; oracle three-source byte/behavior parity. Implement these conditions before final green. Financial trigger is created inside persistence test transaction and must disappear on rollback. Fixture DDL stays independent of production DataTable implementation and matches documented ERD.

Technical red: six SQL test classes must use the single owned-database opt-in attribute, and the source oracle must not import database/process/task execution dependencies. These are architecture guards, not business cases; retained business cases still verify actual behavior and run independently. No tests deleted or skipped to achieve green.

Guardrails: materialized headers, totals, companion summaries and identifier normalization are skip because source/business semantics are unchanged; preserve exact oracle source and three-profile output. Run-dir/config precedence applies: local-master isolated fixture only, source acceptance uses explicit local override. No production access, no net4.8 build, no push; unrelated dirty files excluded.

## Verification

Contract/QA landed before red. Compiled technical red6 failed; Python dependency red1 failed/3 business cases passed. Post-fill independent architecture/QA gate PASS: production graph byte-identical to capacity baseline (SHA256 `dc0353a069f5d8196a67039071e7147a3a0097eea9360f30a769ff50b3d98425`), zero diagnostics, 266 bindings unchanged. Four rollback suites retain second-row failure, actual allocation and full state oracle. Dates and mixed writes use real SQL on case-owned schemas. The preexisting unrelated Student source diff is excluded.

Full green initially exposed another latent fixture problem: an empty `FOR JSON PATH` result yields no chunks, and scalar subquery yields NULL on this local SQL Server (confirmed with readonly constant SELECT). Read now uses scalar COALESCE to explicit empty array; nonempty all-column comparisons and errors remain strict. Two diagnostic full runs failed only the two Mixed cases; focused rerun then full suite passed. No production change or test suppression. This extra change is test snapshot SQL only, not importer wiring or graph.

Accepted final full solution: 1873 passed, 0 failed, 1 skipped (unconfigured formal lookup); 17 accounting SQL cases all passed using only the local-master opt-in, old per-report environment variables absent. Python246 passed. Event roots `/tmp/accounting-isolation-green-final` and `/tmp/accounting-isolation-python-green`; native TRX `src/cli/.local/accounting-isolation-trx` final21:20 run. Generated SQL test databases remaining0.

Oracle function byte identity SHA256 `afde0833419f633209f86e57ff69af56d66dba5cfb622a4befc7a10be12ad661`; constants unchanged. Three normalized sources with identical explicit empty lookup produce exactly the same 22/21/100 expected rows and source counts (transformation equivalence, not SQL school-reference proof). Actual financial reference/source replay uses a separate explicit test-isolation phase and its existing snapshot; no fresh formal capture claimed.

Final independent code/QA review PASS: all twenty staged files in scope, eleven retained SQL business cases plus six capacity SQL cases passed, byte-identical oracle and three-source replay verified. Cleanup was reconfirmed by the primary agent with read-only `SELECT name FROM sys.databases WHERE name LIKE 'IPWEB[_]TEST[_]%' ORDER BY name` against local master at 127.0.0.1:14341: rows [], count0. Reviewer did not independently execute that cleanup query.

Full all-report source replay is a separate follow-on gate, not implied by this test refactor. Scoped commit and same-lineage handoff precede that batch.
