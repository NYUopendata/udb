# ERD Cluster #7 — ACCOUNTING_TUITIONS

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    ACCOUNTING_TUITIONS_FEES_INCOME {
        int RPT_SEQ PK
        varchar_12 INCOME_KEY
        int INCOME_SERIAL_KEY
        int YEAR
        varchar_12 YEAR_TYPE
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        decimal_15_5 TUITION_INCOME
        decimal_15_5 TOTAL_INCOME
        decimal_10_2 INCOME_PERCENT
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
| 1 | [ACCOUNTING_TUITIONS_FEES_INCOME](../tables/ACCOUNTING_TUITIONS_FEES_INCOME.md) | 15 |


