# Identity metadata fidelity

Version: 1.0.0. Scope: SQL Server column extraction and table DDL generation.

The database owns identity values. A primary key declaration does not establish whether a column is identity. Missing identity metadata is unknown, not false.

Column extraction must retain the identity flag, original seed, increment, and replication behavior from system catalogs, joined by schema/object/column identity. Seed and increment must be represented without floating-point loss, including SQL decimal identity values beyond 64-bit range. Extraction is SELECT-only.

The existing table-name-only document namespace cannot represent same-name objects from distinct schemas; extraction must reject this ambiguity instead of merging columns. A full schema-qualified document-key migration is outside this correction.

For base tables, DDL generation must reject unknown identity metadata before writing that table's document. Confirmed nonidentity columns retain their existing DDL shape. Confirmed identity columns emit the captured seed/increment and NOT FOR REPLICATION when present; do not invent defaults. Seed and increment must be valid exact integers, increment nonzero, and the column nonnullable. Missing or malformed identity details fail closed.

Views retain existing definition rendering and need not declare storage identity. This change does not infer formal metadata from old ERD documents or modify any database. Existing table snapshots without identity metadata require recapture before use as generated DDL authority.

Verification: extraction transport of positive/negative/large identity values; generated DDL preserves identity and nonidentity distinctions; missing/invalid metadata refuses output; view compatibility. Regression cases use durable synthetic metadata, not task workbooks or dated scripts.
