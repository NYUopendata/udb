# Accounting capacity review

## Contract and QA before implementation

Approved scope: prevent shared allocation and financial serial Int32 wrapping without widening schema or changing predicates. Shared SYS_SEQ 1.0 and financial persistence 2.1.1 define error and zero-count behavior before runtime edits.

QA: negative count before SQL; missing sequence including count zero; negative current; zero count must not execute UPDATE; max-1 plus one succeeds durably; max plus one and max-1 plus two fail unchanged. Financial mixed insert/update with serial max fails before any bulk and rolls back the already allocated key; max-1 succeeds durably and logs the original row. Fresh Roslyn plus independent architecture gate precedes full green/source replay.

Fixture contract: explicit local master opt-in, generated unique database, mark owned only after successful CREATE, dispose only exact owned name; no fixed port/database, prior replay, real Excel, production database or dated test helper dependency. DDL matches documented HEIP ERD. Existing task-coupled tests remain review findings, not removed by this batch.

Independent contract/QA review: PASS. Compiled red: 5 failed, 2 passed, 0 skipped; `/tmp/accounting-capacity-red/events/root/2026-10-02/events.json`. Failures cover overflow UPDATE, negative current accepted, serial wrapping accepted, negative-count exception mismatch, zero-count UPDATE. Legal-limit controls passed against the old runtime. Reviewer requested full main-column durable parity; added alongside full old LOG parity.

Implementation: shared allocator validates negative count before SQL, negative current and checked end before allocation/update, zero count returns without UPDATE. Financial serial uses checked increment before any bulk. Runtime queries, transaction ownership, schema and public interfaces unchanged.

## Equivalence and intentional correction

`IP_Web.Domain.Common/SysSeqService.cs` also uses Int32 conversion, increment and uppercase hex padded to 12; normal key output remains identical. This capacity guard is an intentional hardening, not evidence that the old allocator was overflow-safe. SQL bigint storage stays unchanged. Financial school-group matching, ACTIVE=N, old LOG snapshot, mutable fields and original serial WHERE remain untouched. Negative count/current and zero-count UPDATE behavior intentionally follow the new explicit shared contract.

## Architecture and verification

Independent post-fill architecture gate PASS before green: fresh Roslyn zero diagnostics, 266 identical bindings (70 accounting), types1718, calls16625→16627. Added calls are ThrowIfNegative and InvalidOperationException construction only. Graph hashes and source replay hashes are in `src/cli/docs/accounting/stage-role-refactor-2026-10-02/capacity-facts.json`.

Final sequential full solution: 1859 passed, 0 failed, 9 skipped (eight other report rollback SQL cases and one formal lookup lacking environment settings). Python245 passed. All seven new capacity cases passed, including six real SQL cases on their own unique databases. CLI and complete new.NET solution builds succeeded with zero diagnostics; logs `/tmp/build-log-_f5j_hp4.json` and `/tmp/build-log-l4svynaw.json`.

Verification corrections retained: the first full suite overlapped shared acceptance DB replay/reset, causing three old financial SQL fixture failures (empty state). It is not the accepted green run; after replay finished the entire suite was rerun successfully at `/tmp/accounting-capacity-green-serial`. New isolated capacity tests passed in both runs. Initial build invocation forwarded a literal `--` before `--no-restore` and failed MSB1001; rerun through build skill without that passthrough succeeded. Neither failure was hidden by deleting or skipping tests.

Three FinancialSituation source profiles replayed twice: 22/21/100 rows, exact ordered values/numeric sums, old LOG all columns, serial+1, key/SEQ preserved on second import, JSON artifacts equal except paths. `rollbackStateUnchanged=false` in successful replay denotes expected state change, not rollback failure. Boundary failure rollback is verified separately by the isolated SQL cases. Other reports' real workbooks were not replayed in this batch; common allocator tests and full solution cover shared behavior.

No production DB reads/writes. Source replay only the fixed financial acceptance DB; boundary tests create/drop their own local GUID DBs. Readonly master verification after tests found zero remaining generated databases. Previous artifacts and unrelated dirty paths preserved. No configured pre-commit hook; staged diff check PASS.

Final independent code/QA review PASS: reviewer verified actual accepted sequential events and native TRX (1328+343+71+108+9=1859 passed), seven new cases passed, graph hashes match, three-source facts pass and 15 staged paths are scoped. No blocking findings. Remaining limitations are the unmodified old task-coupled tests and other reports' source replay not repeated in this batch. Authorized local commit and same-lineage handoff follow; no push.
