# MoePartTimeStudentAssistant Test Design

Document metadata:
- Version: 0.1.0
- Status: implemented
- Last updated: 2026-05-26

## Python normalization

- GWT HEDB `學17` title/header block, when normalization runs, then output headers become flat canonical student headers and data row count stays unchanged.
- GWT TVEDB `學17` workbook with blank spacer before footer, when normalization runs, then processing stops before `統計說明`.

## Functional CLI tests

- GWT normalized flat headers, when import runs, then each source row expands to `AWARD` and `LABOR`.
- GWT raw title/header workbook, when compatibility import runs, then reader still succeeds for fixture review.
- GWT missing required header, when import runs, then pipeline fails before `PrepareWrite`.
- GWT invalid lookup mode or `--dry-run --target mssql`, when command runs, then structured failure is returned.

## Unit / persistence tests

- Header map accepts `學校統計處代碼` and long count-header aliases.
- `InferDataSource` requires full path tokens and rejects ambiguous filenames.
- Data model / DataTable column order, nullability, and max length match ERD.
- JSON persistence emits artifact without DB side effects.
- MSSQL persistence allocates `STUDENT_ASSISTANT_KEY` from `SEQ_RPT` and commits one bulk insert.
