# Contract Narrative: SHARED_ACCEPTANCE_DB_BOOTSTRAP

Document metadata:
- Version: 1.3.0
- Status: implemented
- Last updated: 2026-05-27
- Contract binding: `../shared-acceptance-db-bootstrap.contract.yaml`
- Changelog:
  - 1.3.0 / 2026-05-27: Added shared `SYS_RPT_MST` baseline support so acceptance DB bootstrap can satisfy `RPT_MST_KEY` lookups without hand-edited seed SQL.
  - 1.2.0 / 2026-05-26: Added slice-level `SYS_SYSTEM_DET` seed overrides and created databases with Traditional Chinese collation for zh-TW `varchar` lookup parity.
  - 1.1.1 / 2026-05-21: Added slice-level university key prefix override support after the school17 renderer rerun.
  - 1.1.0 / 2026-05-21: Implemented the shared MSSQL bootstrap renderer and standardized generated artifact outputs.
  - 1.0.0 / 2026-05-20: Established shared acceptance DB bootstrap governance from the school17 pilot findings.

## Version 1.3.0

The shared bootstrap baseline now includes `SYS_RPT_MST`. This is required for slices such as student participation where the active CLI path resolves `RPT_MST_KEY` directly from `YEAR` + `SEMESTER`; without a seeded report-master row, local acceptance DBs would fail before the business pipeline could be verified.

The renderer now generates deterministic `SYS_RPT_MST` seed rows from the same `--period YEAR/SEMESTER=PERIOD_KEY` arguments already used for `SYS_B_PERIOD`, and extends verify / lookup-smoke generation to assert that the active `YEAR`/`SEMESTER` pair is queryable through `SYS_RPT_MST`. Student `SIRD_PARTICIPATION_STATISTICS` is the first consuming slice bound to this extension.

## Version 1.2.0

The renderer now accepts slice-level `acceptance_db.reference_seed_overrides.system_det_rows`. This is required for slices such as student `學21` where the repo contains `SYS_SYSTEM_DET` schema but not the production reference rows needed by the active call-site. The override rows are deterministic local acceptance seeds keyed by `SYSTEM_NAME`, so lookup readiness can be proven without hand-editing generated SQL.

The generated create-database SQL also creates the local acceptance database with `Chinese_Taiwan_Stroke_CI_AS`. This matters because several legacy reference tables, especially `SYS_SYSTEM_DET.SYSTEM_NAME`, use `varchar` columns that still need to round-trip zh-TW text in acceptance.

## Version 1.1.1

The renderer supports a slice-level `acceptance_db.university_key_prefix` override. The default remains `UT-` for accounting first-adopter compatibility, while 校17 binds `UNI-` because its accepted source replay artifact expects `UNI-<school id>` values in `SYS_B_UNIVERSITY.UNIVERSITY_KEY`.

## Version 1.1.0

Shared bootstrap tooling is now implemented by `src/cli/tools/bootstrap_acceptance_db.py`. The renderer is MSSQL-only and produces deterministic SQL files for create-database, shared reference schema, slice target schema, reference seed, target reset, bootstrap verification, and optional CLI local connection override.

The renderer reads ERD sources through contract `ddl_source` paths instead of reconstructing file names from table names. This is required because ERD file casing is mixed across legacy documents. It also writes a `bootstrap-summary.json` with SHA-256 provenance for contracts, ERD sources, source workbooks, and generated non-secret artifacts. Local connection override hashes are redacted because those files contain credentials.

## Version 1.0.0

校17 pilot 顯示「有 container」不足以構成完整 MSSQL acceptance。每個 migration slice 都需要先宣告 acceptance DB 的 reference dependencies、target raw data tables、seed/reset policy、lookup smoke 與 evidence tier。這份 shared contract 將原本 accounting-first 的 test DB 經驗提升為跨表冊 baseline；`accounting-test-db.contract.yaml` 保留為 first adopter / extension。

## Purpose Bindings

Shared acceptance DB bootstrap 的責任是讓每個 report migration slice 都能在 disposable/container DB 中重建 legacy-equivalent QueryService reference data 與 target report raw tables。它不取代 report-specific import contract，也不宣稱所有 shared reference tables 都被每個 slice 的 business path 使用。

## Baseline Bindings

Shared baseline required tables：

| Table | DDL source | Role | Seed policy |
| --- | --- | --- | --- |
| `SYS_B_UNIVERSITY` | `Docs/ERD/HEIP_114_PRODUCTION/tables/SYS_B_UNIVERSITY.md` | university lookup | deterministic school-list seed |
| `SYS_B_PERIOD` | `Docs/ERD/IP_114_PRODUCTION/tables/SYS_B_PERIOD.md` | period lookup | deterministic period seed from slice source |
| `SYS_RPT_MST` | `Docs/ERD/HEIP_114_PRODUCTION/tables/SYS_RPT_MST.md` | report master lookup | deterministic report-master seed from slice period arguments |
| `SYS_SEQ` | `Docs/ERD/HEIP_114_PRODUCTION/tables/SYS_SEQ.md` | report key sequence | seed `SEQ_RPT = 0` |
| `SSYS_COMBOBOX_LIST` | `Docs/ERD/HEIP_114_PRODUCTION/tables/SSYS_COMBOBOX_LIST.md` | legacy combobox reference | deterministic minimum rows |
| `OPENDATA_B_SBRD_UNIVERSITY_MTL` | `Docs/ERD/HEIP_114_PRODUCTION/views/OPENDATA_B_SBRD_UNIVERSITY_MTL.md` | university view projection | local projection table derived from `SYS_B_UNIVERSITY` |
| `SYS_SYSTEM_DET` | `Docs/ERD/HEIP_114_PRODUCTION/tables/SYS_SYSTEM_DET.md` | legacy system detail reference | deterministic minimum rows |

`SYS_SYSTEM_DET` and `SYS_RPT_MST` are included as baseline required because the pilot / student follow-up reviews identified them as common legacy reference dependencies that should not be rediscovered ad hoc during future acceptance runs.

## Slice Inventory Bindings

Every slice must record a dependency inventory before MSSQL acceptance:

| Field | Meaning |
| --- | --- |
| `object_name` | Table or projection name. |
| `object_role` | Reference lookup, sequence, target raw table, or view projection. |
| `required_by_callsite` | Whether this slice's code path directly needs the object. |
| `callsite_refs` | QueryService, resolver, sequence service, or persistence adapter references. |
| `ddl_source` | ERD `CREATE TABLE` source or documented view projection source. |
| `seed_source` | Workbook, artifact, deterministic literal rows, or derived projection source. |
| `reset_policy` | Delete/truncate/reseed behavior before acceptance. |
| `verification_query_or_assertion` | Bootstrap smoke query or acceptance assertion. |

Shared baseline tables are created and seeded before acceptance. Slice target report raw tables must start empty and only receive rows through the CLI import. If a baseline table is not used by the current call-site, the slice still records it as baseline-only and verifies existence/seed readiness, not business value parity.

## Tooling Design Bindings

The implemented renderer accepts the shared bootstrap contract, a slice dependency inventory, source fixture inputs, and optional slice-level seed overrides, then produces generated schema SQL, seed SQL, reset SQL, verify SQL, optional local connection override content, and `bootstrap-summary.json`.

Implemented components:
- shared reference schema renderer
- report-family target table renderer
- deterministic seed generator
- reset SQL renderer
- bootstrap verification SQL renderer, including shared lookup smoke for `SYS_RPT_MST`
- local appsettings writer

Example for 校17:

```bash
IPWEB_MSSQL_CREDENTIAL=<local-test-db-credential> \
python3 src/cli/tools/bootstrap_acceptance_db.py render \
  --slice-contract src/cli/docs/contracts/school-teacher-teaching-ratio.contract.yaml \
  --output-dir src/cli/.local/school17-bootstrap \
  --database IPWEB_SCHOOL17_ACCEPTANCE_IT \
  --university-source-dir <source-fixture-dir> \
  --period 113/2=PERIOD-113-2 \
  --period 114/1=PERIOD-114-1 \
  --connection-string-output src/cli/src/IPWeb.AccountingImport.Cli/appsettings.local.json
```

The connection override writer is intentionally restricted to `.local` paths or `*.local.json` filenames because it contains local credentials. Generated files under `.local/` are acceptance artifacts, not source-controlled contract authority.

## Evidence Bindings

Evidence tiers:

| Tier | Name | Sign-off strength |
| --- | --- | --- |
| A | raw or normalized workbook -> DB direct verification | Strongest |
| B | source replay artifact -> DB verification | Acceptable with provenance |
| C | artifact -> DB only | Fallback only |

Each report's closeout must name its evidence tier. If the original mounted source path is unavailable, the report must say so explicitly and identify the source copy, checksum, or fixture provenance used for replay.
