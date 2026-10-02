# Accounting full-source acceptance gate

## Scope and authority

Baseline: `f23e731015f1257e05a00cb1700bd87c0521326b` and handoff `33fc490c6815d5d3068e1b7f24204461e46daa34`. No runtime implementation in this batch. Re-execute ten commands / thirteen CLI_DONE profiles from the four original workbooks under `/home/cys/external/plan-work/115/會計處`; retain hashes before/after normalization. The four support sheets and `尚需追蹤名單1` (DOMAIN_DECISION) are not implemented source acceptance.

Contract / architecture / QA baseline remains the reviewed per-family contracts, current migration checklist, and accepted graph SHA256 dc0353a069f5d8196a67039071e7147a3a0097eea9360f30a769ff50b3d98425. Red/fill is not applicable to a replay-only batch; any new runtime finding must return to its own contract/QA/red/fill/graph gates before repair. No changes to expected behavior to turn a failing replay green.

## Database dependency inventory

Fresh `IPWEB_ACCOUNTING_FULL_20261002` in new loopback container `udb-acceptance-accounting-full-20261002`, port14342. Build through `core/operations/import-acceptance-db`, after independent SQL review. Importer receives explicit local override and runs from isolated output directory.

- SYS_B_UNIVERSITY and OPENDATA_B_SBRD_UNIVERSITY_MTL: UniversityQueryService current-school lookup; existing reviewed formal reference snapshot, projection remains local table, not newly captured production view.
- SYS_SEQ: DapperSysSequenceService; existing schema plus deterministic SEQ_RPT seed0; query NOW_VALUE before/after import and rollback.
- SYS_B_PERIOD / SYS_RPT_MST / SSYS_COMBOBOX_LIST / SYS_SYSTEM_DET: shared baseline readiness, not asserted as direct calls for every accounting importer; retain captured rows unchanged.
- Ten accounting target tables and financial LOG: documented HEIP ERD DDL with original PK/types/lengths/nullability/order; initially empty, source CLI is sole report writer. Query sys.columns/PK and all persisted columns.
- Reset: only exact owned local database and known target table, explicit flag between profiles; no reset between first/second import. Reset sequence0 together with target only because each profile runs alone. Preserve evidence and source files.

## QA / parity design

Per implemented profile: normalization validation and source hashes; JSON read/write-plan result and zero SQL effect; first SQL import compared to independent existing workbook oracle (ordered values, numeric sums, count, keys and sequence); second import verifies approved append or financial update+full old LOG semantics, real commit, transaction-date format and no partial writes on failure. Shared-table source profiles remain the same command/persistence boundary. Full snapshot hashes and errors retained, failures cannot count as successful acceptance. Cross-profile shared-table imports are a separate explicit check if individual append fails.

Physical schema compared to reviewed DDL before import. Existing materialization/model regression suite1873passed (17 real SQL)/1formal lookup skipped supplies the unchanged-code baseline, not a substitute for source replay. JSON comparison and database reference predicate differences must be surfaced rather than silently normalized.

## Conditional guardrails

- Materialized headers apply: original merged/multirow headers are normalized by the existing config and validated manifests, no mapping changes.
- Verification-only totals apply where existing profile excludes summaries; persisted totals remain per legacy oracle. No new pseudo rows.
- Companion summaries skip: no new derived destination or importer; shared financial source variants remain one persistence boundary.
- Identifier/text parity apply: existing UniversityCode/current-school policy and SQL varchar behavior; source codes outside current set are distinguished from missing reference.
- Run-dir/config precedence apply: pinned local settings and explicit environment override; production access and root fallback prohibited.

Independent preflight/QA review PASS: seven reference records identical, eleven target/LOG DDL byte-equivalent to ERD, SQL1872 lines independently reconstructed, four source/14 normalization manifests verified; thirteen implemented profiles correctly selected. Core operation bootstrap succeeded on new local port14342, eighteen tables verified, no production access.

Initial baseline exposed an existing Web acceptance-tool defect: YEAR is returned as string but numeric sum adds it directly to Decimal. Both Web first SQL calls succeeded, but baseline second calls were NOT_RUN because this TypeError halted comparison. Independent QA approved a same-value Decimal(str(value)) transport conversion for NUMERIC_COLUMNS in the task wrapper, without changing source parsing or runtime. Retain baseline and rerun all thirteen in a new phase. Permanent standalone Web verifier repair remains separately tracked.

Independent QA also required exact preservation of previously committed rows (including TRX_DATE) on successful append, beyond business fields and valid-date checks. This assertion was added before rerun. First SQL failure additionally records state/rollback facts. Runtime remains unchanged. Do not mark whole architecture signoff complete until this gate and any findings are resolved.

## Executed result

verified-baseline completed all thirteen profiles: JSON and first SQL values13/13; second SQL7passed/6failed on RPT_SEQ=0 PK. Failures cover five adapters (Web public/private share one). Every failed second transaction preserved all rows and sequence exactly. Successful append retained all first-round columns including TRX_DATE; three financial variants preserved full old rows in LOG and updated serial/text as expected. All source hashes unchanged and eleven physical target/LOG schemas match documented ERD including PK and nonidentity metadata.

This is a verified failure-baseline delivery, not a successful importer closeout. Board remains NOT_COMPLETE, new COE OPEN. Next per-family repair must follow contract/QA/red-first and synchronize permanent source verifiers, beginning with CashFlows. No new runtime code, .NET test code or build inputs changed; accepted f23e73101 full-suite/build/graph evidence remains baseline only. Task scripts syntax checked. Final independent evidence review PASS for delivery of this failure baseline: tracked/raw/binary/source hashes matched, thirteen first/second summaries checked, fourteen numeric parity files successful, seven second-value successes supported by executed assertions, six PK failures and identical before/after state hashes verified. Seven staged files remain in scope. This review does not approve runtime repairs or whole completion. No push, no production access, unrelated worktree preserved.
