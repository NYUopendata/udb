# Accounting identity correction: preflight

User corrected RPT_SEQ ownership: database IDENTITY, not CLI allocation. Prior full-source baseline reproduced collisions on a container built from incomplete ERD; its general attribution to five faulty writers is withdrawn. Actual business key SYS_SEQ allocation remains a different concern.

Evidence: legacy HEIP.edmx ACCOUNTING_WEB_ADDRESS RPT_SEQ has StoreGeneratedPattern Identity; shared SqlAccountingDbContext uses CheckConstraints without KeepIdentity. ERD extractor _SQL_COLUMNS lacks identity metadata and generator omits IDENTITY. This is a confirmed tool defect. Other tables' identity seed/increment and LOG identity remain unverified; do not assume all are 1,1 or all have the same policy.

2026-10-03 configured production-local endpoint: socket connection timeout and SELECT attempt OperationalError, no returned metadata. Default production endpoint hostname cannot resolve. No database writes were attempted; no source workbooks touched. Production read-only schema confirmation is pending network restoration.

## Scope / QA

First repair the durable ERD extraction/rendering tool, using identity-metadata-contract.md. Tests prove catalog field transport and exact DDL semantics, rejection of unknown/malformed metadata, and nonidentity/view compatibility. Red precedes fill; independent QA review required. No runtime or existing target ERD guessed modifications. CLI .NET graph is unchanged by this tool-only batch.

After authoritative schema is available, capture ten target tables plus financial LOG, correct target DDL/builders, remove unnecessary identity allocations and test assumptions, rebuild a fresh owned container, then replay all thirteen profiles plus shared Web table. Revisit prior four expanded-report RPT_SEQ derivations and identity-including financial update/LOG before approving their correctness.

Guardrails: source headers/totals/companion summaries skip in tool-only scope; exact metadata/identifier fidelity applies; DB config precedence applies, no alternate guessed credentials. Preserve all prior artifacts but mark their nonidentity schema evidence invalid for production equivalence. Do not classify rollback on that schema as proof of a real CLI defect.

## Tool verification

Independent QA PASS_WITH_CONDITIONS; all conditions implemented, including rejection of cross-schema same-name table collisions (existing document namespace is table-name-only). Native ODBC shared library is absent locally, so pure transport tests substitute the connection type without pretending to test ODBC connectivity. Jinja2 declared dependency was installed only under /tmp/accounting-identity-python-deps; no global environment modified. Initial missing-Jinja collection error retained separately, not counted as red.

Meaningful red:20failed/2passed; after fill:22passed. Event roots /tmp/accounting-identity-erd-red-ready and /tmp/accounting-identity-erd-green. Tests cover exact large and negative values, NFR, confirmed nonidentity, unknown flag/seed/increment, malformed tokens, zero increment, nullable identity, preservation of existing document on rejection, view compatibility and schema-name collision. No task state or workbook imported by tests.

Actual new catalog SELECT executed read-only through pymssql against existing local14342 container:18tables/242columns, unknownIdentity0, identityColumns1, writes0. This validates SQL execution and field transport, not actual production target metadata. Full regression and review results follow; no CLI runtime change or new production equivalence signoff.

Full CLI Python246passed; tool Python22passed. Initial parallel build/test completed but emitted copy-retry MSB3026 and existing C# nullability warnings, so build and full solution tests were rerun sequentially: build zero diagnostics (/tmp/build-log-zkuz7l7_.json, /tmp/build-diagnostics-xbslmhoy.json), .NET1873passed/0failed/1formal lookup skipped, all17accounting SQL cases executed. Initial100diagnostic entries retained at /tmp/build-diagnostics-csxhws3e.json (including duplicate summary warnings); no runtime/C# edits made to hide warnings. Final events /tmp/accounting-identity-dotnet-final; native TRX05:33. These are regression checks, not identity-corrected source acceptance.

Post-fill independent tool architecture/QA PASS; nine scoped files staged, diffcheck PASS, no configured/executable pre-commit hook. Final independent evidence review PASS: reviewer recomputed native TRX1873/1 and17SQL, verified22/246 Python and empty sequential build diagnostics, and confirmed no guessed target ERD or runtime changes. This is a partial tool-fix delivery. Formal metadata and all thirteen source revalidation remain blocked; do not reopen the five-writer manual-allocation plan without database authority.
