# Test Design

## Python normalization

- grouped headers flatten to flat headers for HEDB `學19`
- grouped headers flatten to flat headers for TVEDB `學19`
- TVEDB blank spacer rows are skipped before footer
- repo config regression：TVEDB `學19` filename must not match the HEDB avg-salary mapping

## CLI importer

- flat-header import carries forward blank year and canonicalizes `WORKING_MONTH`
- skipped aggregate row does not overwrite later year carry-forward state
- raw grouped-header compatibility path is readable
- missing required header fails before `PrepareWrite`
- `NULL` / blank counts become `0`
- `data_source` is inferred from full path or normalized artifact prefix

## Persistence

- JSON artifact schema and row projection match contract
- MSSQL persistence writes `MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY`
- MSSQL persistence offsets `rpt_seq` when target table already has rows

## Acceptance

- run dual-source HEDB / TVEDB normalization against real raw workbooks
- run JSON replay for each source
- run sequential MSSQL import into a fresh acceptance DB
- verify row counts, assistant/salary grouped sums, working-month distribution, `SEQ_RPT`, and target-table audit defaults
