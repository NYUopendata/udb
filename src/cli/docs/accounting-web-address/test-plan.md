# ACCOUNTING_WEB_ADDRESS Test Plan

Document metadata:
- Version: 1.2.1
- Status: implemented
- Last updated: 2026-04-29
- Changelog:
  - 1.2.1 / 2026-04-29: Replaced transition-only constructor boundary wording with shared Seed pipeline boundary coverage after runtime cleanup.
  - 1.2.0 / 2026-04-28: Added Seed adapter boundary, public trace, fail-stop, and legacy executor sunset scenarios.
  - 1.1.0 / 2026-04-23: Marked test plan implemented after red-first, green, and real workbook MSSQL acceptance for both source variants.
  - 1.0.0 / 2026-04-23: Established GWT and AAA cases for shared W2 `財1-4` plus W3 `財2-4(0130已提供)` migration.

## GWT Scenarios

- Given a W2 `財1-4` source workbook that matches the approved public web-address report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given a W3 `財2-4(0130已提供)` source workbook that matches the approved private web-address report format, when the source is normalized, then the original workbook remains unchanged and the normalized result contains only the report header and report data rows.
- Given an accepted web-address workbook with the normalized target-year column, when the user requests a non-writing import, then the system produces reviewable rows with populated year and without database side effects.
- Given legacy web-address headers, when the report is imported, then the same business fields are recognized as in the legacy ImportExcel flow.
- Given a report missing school code or web address, when the report is imported, then it is rejected before writeable rows are produced.
- Given accepted rows are committed to the report table, when keys are assigned, then each report row receives the legacy report key shape and ordered `RPT_SEQ`.
- Given source workbooks have been committed to the report table, when final acceptance runs, then every compared table value, generated numeric field, and sequence position matches the source-derived business data.
- Given web-address import is migrated to Seed adapter mode, when architecture tests inspect importer boundaries, then `WebAddressImporter` delegates to `WebAddressSeedPipeline`.
- Given web-address import executes through Seed adapter mode, when all stages succeed, then the public CLI stage trace remains the seven-stage compatibility projection.
- Given a web-address workbook is missing a required school-code header, when adapter mode executes validation, then the public CLI trace stops after `ReadSource` and no write stage runs.
- Given every accounting importer has left the local legacy executor boundary, when sunset cleanup runs, then the local `TrackedPipelineExecutor`, transition boundary test, local stage contract, and transition-only constructor assertions are removed.

## AAA Test Cases

- Arrange a W2 workbook using the current official `財1-4` normalized header vocabulary; Act import without writing; Assert accepted row count, year, source type, school key, and web address.
- Arrange a W3 workbook using the current official `財2-4(0130已提供)` normalized header vocabulary; Act import without writing; Assert accepted row count, year, source type, school key, and web address.
- Arrange a workbook using legacy `財務公告網址` header; Act import; Assert it maps to the web-address business field.
- Arrange a workbook missing `學校代碼`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange a workbook missing `財務公告網址`; Act import; Assert `MissingRequiredHeader` and no persistence result.
- Arrange source data with a known row order; Act prepare write plan; Assert `RPT_SEQ` follows the same ordered row index used by the persistence contract.
- Arrange source data and committed table rows for both source variants; Act final acceptance; Assert row count, ordered row values, generated numeric fields, and sequence position match.
- Arrange shared accounting importer boundary coverage; Act inspect `WebAddressImporter`; Assert it delegates to `WebAddressSeedPipeline`.
- Arrange a valid normalized W2 web-address workbook; Act import with the Seed adapter; Assert `ReadSource`, `Validate`, `ApplyBusinessRules`, `ShapeTarget`, `PrepareWrite`, `Commit`, and `ProjectResult` are projected in order.
- Arrange a workbook missing `學校代碼`; Act import with the Seed adapter; Assert `MissingRequiredHeader`, public traces stop after `ReadSource`, and no persistence result is returned.
- Arrange the post-sunset source tree; Act search runtime usage; Assert no local `TrackedPipelineExecutor` component remains outside Seed package aliases.

## Technical Guards

- Data model constructor parameters must equal `ACCOUNTING_WEB_ADDRESS` table columns in order.
- DataTable column names must equal the target table columns in order, including `RPT_SEQ`.
- JSON artifact schema id must be stable.
- MSSQL persistence must allocate keys and bulk insert inside one context transaction.
- Architecture tests must keep shared accounting Seed support report-neutral and prove public importers delegate to report Seed pipelines.
