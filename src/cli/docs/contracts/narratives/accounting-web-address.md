# Contract Narrative: ACCOUNTING_WEB_ADDRESS

Document metadata:
- Version: 1.0.0
- Status: approved_for_implementation
- Last updated: 2026-04-23
- Contract binding: `../accounting-web-address.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-04-23: Established the shared W2 `財1-4` and W3 `財2-4(0130已提供)` CLI import narrative.

## Version 1.0.0

This contract covers the web-address reports for public and private institutions. Both source sheets use `FrmAccountingWebAddress.cs` and persist to `ACCOUNTING_WEB_ADDRESS`, so the CLI migration uses one shared importer with source-variant header aliases.

## Context Bindings

- W2 `財1-4` binds to normalization config `accounting-public-web-address`.
- W3 `財2-4(0130已提供)` binds to normalization config `accounting-private-web-address`.
- `ImportExcel/OpenData/Financial/FrmAccountingWebAddress.cs` is the legacy behavior source.
- `ACCOUNTING_WEB_ADDRESS` is the target table.

## Preprocessing Bindings

The upstream normalization contract produces a single-header workbook with `設立別`, `學校類別`, `學校代碼`, `學校名稱`, and `財務公告網址`. Source workbook immutability and data checksum preservation are inherited from `accounting.excel_normalization.preprocessor`.

## Persistence Bindings

The import uses the same provider model as the completed accounting migrations: JSON is the default artifact provider and MSSQL is explicit. The report-specific persistence contract is `accounting.web_address.persistence`.

## Rule Bindings

The source sheets do not provide a year column, so `YEAR` is nullable. `DATA_SOURCE` is file-name based and falls back to `N/A` when source tokens are absent. School-code lookup follows the legacy `Public.GetUniversityKey` SQL predicate through the read-only Dapper query service.

## Quality Bindings

The first implementation pass must include functional import tests for both source variants, exact persistence data model shape tests including `RPT_SEQ`, command guard tests, and final source-to-MSSQL acceptance comparing ordered values, generated numeric fields, and sequence position.
