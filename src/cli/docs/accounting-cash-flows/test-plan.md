# ACCOUNTING_CASH_FLOWS_STATEMENT Test Plan

Document metadata:
- Version: 1.1.0
- Status: implemented
- Last updated: 2026-04-23
- Changelog:
  - 1.1.0 / 2026-04-23: Added config-driven preprocessor scenarios, Dapper lookup scenarios, shared domain value-object checks, and DTO resolver coverage.
  - 1.0.0 / 2026-04-23: Established the initial cash-flow import test plan.

## GWT Scenarios
- Given 財2-1 source workbook and a matching normalization config, when Python preprocessor runs, then source hash remains unchanged and normalized workbook contains the configured header row plus data rows only.
- Given a matched sheet data row whose column count differs from the configured header count, when Python preprocessor runs, then that mapping fails and no acceptance artifacts are created for it.
- Given normalized 財2-1 workbook, when CLI imports with dry-run, then output contains write plan rows for `ACCOUNTING_CASH_FLOWS_STATEMENT`.
- Given legacy single-row headers, when CLI imports, then alias mapping still produces equivalent write plan fields.
- Given a missing required header, when CLI imports, then validation fails before PrepareWrite and Commit.
- Given an invalid amount or year, when CLI imports, then business-rule stage fails and no write plan is produced.
- Given `--university-lookup dapper` without `ConnectionStrings:Opendata`, when CLI imports, then it returns `UniversityLookupUnavailable` and no write plan is produced.
- Given Dapper university lookup data with current non-old university, when resolver runs, then write plan uses `UniversityKey` instead of passthrough university id.

## AAA Test Cases
- Arrange workbook with 115-style normalized headers; Act import; Assert row count, year type, data source, amount parsing and dry-run keys.
- Arrange source workbook plus normalization config; Act preprocess; Assert batch result, manifest `configId`, source hash, data checksum and one output header row.
- Arrange source workbook with a short data row; Act preprocess; Assert `ColumnCountMismatch` and no artifacts.
- Arrange workbook with legacy headers; Act import; Assert legacy aliases map to the same target fields.
- Arrange workbook missing `小計/合計`; Act import; Assert `MissingRequiredHeader`.
- Arrange workbook with `(1,234.50)`; Act parse amount; Assert decimal is negative.
- Arrange domain data source/year type/university code value objects; Act infer/normalize; Assert legacy-equivalent values.
- Arrange Dapper lookup DTOs; Act resolver; Assert current non-old records resolve and old records fail.
- Arrange analyzer sample with mutable DataContract; Act run analyzer; Assert `IPAC002`.
- Arrange analyzer sample with direct stage Execute call; Act run analyzer; Assert `IPAC013`.

## QA Review Notes
- Known Contract Guardian：header drift 與 mutable contract 是主要風險，已納入 analyzer/unit tests。
- Unknown Risk Explorer：source workbook 的多列合併標題會讓 CLI 判斷複雜，已移到 Python 前處理並以 checksum 驗證。
- Review Integrator：v1 不做 DB 寫入，避免 sequence、lookup 與 SQL injection 風險進入 prototype 驗收。
