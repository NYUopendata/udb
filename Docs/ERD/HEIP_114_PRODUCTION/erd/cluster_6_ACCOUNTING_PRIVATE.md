# ERD Cluster #6 — ACCOUNTING_PRIVATE

> Tables: 4
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    ACCOUNTING_PRIVATE_ALL_INCOMES {
        int RPT_SEQ PK
        varchar_12 PRIVATE_ALL_INCOMES_KEY
        int PRIVATE_ALL_INCOMES_SERIAL_KEY
        int YEAR
        varchar_12 YEAR_TYPE
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 INCOMES_TYPE
        decimal_15_5 NT
        decimal_12_4 INCOMES_PERCENT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE {
        int RPT_SEQ PK
        varchar_12 CAPITAL_EXPENDITURE_KEY
        int CAPITAL_EXPENDITURE_SERIAL_KEY
        int YEAR
        varchar_12 YEAR_TYPE
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_40 CAPITAL_EXPENDITURE_TYPE
        decimal_15_5 NT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE_TEST {
        int RPT_SEQ
        varchar_12 CAPITAL_EXPENDITURE_KEY
        int CAPITAL_EXPENDITURE_SERIAL_KEY
        int YEAR
        varchar_12 YEAR_TYPE
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_40 CAPITAL_EXPENDITURE_TYPE
        decimal_15_5 NT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE {
        int RPT_SEQ PK
        varchar_12 CURRENT_EXPENDITURE_KEY
        int CURRENT_EXPENDITURE_SERIAL_KEY
        int YEAR
        varchar_12 YEAR_TYPE
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_40 CURRENT_EXPENDITURE_TYPE
        decimal_15_5 NT
        decimal_12_4 EXPENDITURE_PERCENT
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
| 1 | [ACCOUNTING_PRIVATE_ALL_INCOMES](../tables/ACCOUNTING_PRIVATE_ALL_INCOMES.md) | 15 |
| 2 | [ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE](../tables/ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE.md) | 14 |
| 3 | [ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE_TEST](../tables/ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE_TEST.md) | 14 |
| 4 | [ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE](../tables/ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE.md) | 15 |


