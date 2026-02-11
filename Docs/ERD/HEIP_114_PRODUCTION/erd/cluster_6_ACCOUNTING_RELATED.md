# ERD Cluster #6 — ACCOUNTING_RELATED

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    ACCOUNTING_RELATED_RATIO {
        int RPT_SEQ PK
        varchar_12 RELATED_RATIO_KEY
        int RELATED_RATIO_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_40 RATIO_TYPE
        decimal_15_5 ACCOUNTING_PERCENT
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
| 1 | [ACCOUNTING_RELATED_RATIO](../tables/ACCOUNTING_RELATED_RATIO.md) | 13 |


