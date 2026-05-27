# Test Design

## Python normalization

- grouped headers flatten to flat headers for HEDB `學18`
- grouped headers flatten to flat headers for TVEDB `學18`
- TVEDB normalization stops before footer while preserving the year-only total row for CLI filtering

## CLI importer

- flat-header import carries forward blank year and skips total row
- raw grouped-header compatibility path is readable
- missing required header fails before `PrepareWrite`
- numeric `NULL` / blank values become `0`
- `data_source` is inferred from full path or normalized artifact prefix

## Persistence

- JSON artifact schema and row projection match contract
- MSSQL persistence writes `MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION`
- MSSQL persistence offsets `rpt_seq` when target table already has rows

## Acceptance

- run dual-source HEDB / TVEDB normalization against real raw workbooks
- run JSON replay for each source
- run sequential MSSQL import into a fresh acceptance DB
- verify row counts, grouped sums, `SEQ_RPT`, and target table parity
