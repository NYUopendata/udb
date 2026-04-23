# ACCOUNTING_CASH_FLOWS_STATEMENT Test Plan

## GWT Scenarios
- Given 財2-1 source workbook, when Python preprocessor runs, then source hash remains unchanged and normalized workbook contains one header row plus data rows only.
- Given normalized 財2-1 workbook, when CLI imports with dry-run, then output contains write plan rows for `ACCOUNTING_CASH_FLOWS_STATEMENT`.
- Given legacy single-row headers, when CLI imports, then alias mapping still produces equivalent write plan fields.
- Given a missing required header, when CLI imports, then validation fails before PrepareWrite and Commit.
- Given an invalid amount or year, when CLI imports, then business-rule stage fails and no write plan is produced.

## AAA Test Cases
- Arrange workbook with 115-style normalized headers; Act import; Assert row count, year type, data source, amount parsing and dry-run keys.
- Arrange workbook with legacy headers; Act import; Assert legacy aliases map to the same target fields.
- Arrange workbook missing `小計/合計`; Act import; Assert `MissingRequiredHeader`.
- Arrange workbook with `(1,234.50)`; Act parse amount; Assert decimal is negative.
- Arrange analyzer sample with mutable DataContract; Act run analyzer; Assert `IPAC002`.
- Arrange analyzer sample with direct stage Execute call; Act run analyzer; Assert `IPAC013`.

## QA Review Notes
- Known Contract Guardian：header drift 與 mutable contract 是主要風險，已納入 analyzer/unit tests。
- Unknown Risk Explorer：source workbook 的多列合併標題會讓 CLI 判斷複雜，已移到 Python 前處理並以 checksum 驗證。
- Review Integrator：v1 不做 DB 寫入，避免 sequence、lookup 與 SQL injection 風險進入 prototype 驗收。
