# ERD Cluster #3 — ACCOUNTING_CASH

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    ACCOUNTING_CASH_FLOWS_STATEMENT {
        int RPT_SEQ PK
        varchar_12 CASH_FLOWS_KEY
        int CASH_FLOWS_SERIAL_KEY
        int YEAR
        varchar_12 YEAR_TYPE
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        decimal_15_5 AVAILABLE_FUNDS
        decimal_12_5 BUSINESS
        decimal_12_5 INVESTMENT
        decimal_12_5 FINANCING
        decimal_12_5 TOTAL
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        decimal_12_5 REMITTANCE_SPREAD
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [ACCOUNTING_CASH_FLOWS_STATEMENT](../tables/ACCOUNTING_CASH_FLOWS_STATEMENT.md) | 18 |


