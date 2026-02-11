# ERD Cluster #2 — ACCOUNTING_BALANCE

> Tables: 2
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    ACCOUNTING_BALANCE_OF_PAYMENTS {
        int RPT_SEQ PK
        varchar_12 BALANCE_PAYMENTS_KEY
        int BALANCE_PAYMENTS_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        decimal_15_5 INCOME
        decimal_15_5 EXPENDITURE
        decimal_15_5 SURPLUS_OR_DEFICIT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        decimal_15_5 ACCUMULATED_PROFIT_AND_LOSS
    }

    ACCOUNTING_BALANCE_SHEET {
        int RPT_SEQ PK
        varchar_12 BALANCE_SHEET_KEY
        int BALANCE_SHEET_SERIAL_KEY
        int YEAR
        varchar_12 YEAR_TYPE
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        decimal_15_5 LIABILITIES
        decimal_15_5 ASSETS
        decimal_10_2 BALANCE_PERCENT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [ACCOUNTING_BALANCE_OF_PAYMENTS](../tables/ACCOUNTING_BALANCE_OF_PAYMENTS.md) | 15 |
| 2 | [ACCOUNTING_BALANCE_SHEET](../tables/ACCOUNTING_BALANCE_SHEET.md) | 15 |


