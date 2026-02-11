# ERD Cluster #5 — ACCOUNTING_FINANCIAL

> Tables: 6
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    ACCOUNTING_FINANCIAL_MONITORING_INDICATOR {
        int RPT_SEQ PK
        varchar_12 FINANCIAL_RATIO_KEY
        int FINANCIAL_RATIO_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 ITEM
        varchar_12 RATIO_TYPE
        varchar_20 INDICATOR
        numeric_8_2 RATIO
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_FINANCIAL_RATIO {
        int RPT_SEQ PK
        varchar_12 FINANCIAL_RATIO_KEY
        int FINANCIAL_RATIO_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 ITEM
        varchar_12 RATIO_TYPE
        varchar_20 VALUE
        decimal_6_2 RATIO
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_FINANCIAL_SITUATION {
        int RPT_SEQ
        varchar_12 FINANCIAL_SITUATION_KEY
        int FINANCIAL_SITUATION_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_20 AUDIT_RANGE
        varchar_40 SITUATION
        varchar_400 FACTOR
        int COUNT
        varchar_400 RESULT
        varchar_400 COMMENT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_FINANCIAL_SITUATION_bak_20180209 {
        int RPT_SEQ
        varchar_12 FINANCIAL_SITUATION_KEY
        int FINANCIAL_SITUATION_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_20 AUDIT_RANGE
        varchar_40 SITUATION
        varchar_400 FACTOR
        int COUNT
        varchar_400 RESULT
        varchar_400 COMMENT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_FINANCIAL_SITUATION_bak_20190223 {
        int RPT_SEQ
        varchar_12 FINANCIAL_SITUATION_KEY
        int FINANCIAL_SITUATION_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_20 AUDIT_RANGE
        varchar_40 SITUATION
        varchar_400 FACTOR
        int COUNT
        varchar_400 RESULT
        varchar_400 COMMENT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_FINANCIAL_SITUATION_bak_20200212 {
        int RPT_SEQ
        varchar_12 FINANCIAL_SITUATION_KEY
        int FINANCIAL_SITUATION_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_20 AUDIT_RANGE
        varchar_40 SITUATION
        varchar_400 FACTOR
        int COUNT
        varchar_400 RESULT
        varchar_400 COMMENT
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
| 1 | [ACCOUNTING_FINANCIAL_MONITORING_INDICATOR](../tables/ACCOUNTING_FINANCIAL_MONITORING_INDICATOR.md) | 15 |
| 2 | [ACCOUNTING_FINANCIAL_RATIO](../tables/ACCOUNTING_FINANCIAL_RATIO.md) | 15 |
| 3 | [ACCOUNTING_FINANCIAL_SITUATION](../tables/ACCOUNTING_FINANCIAL_SITUATION.md) | 17 |
| 4 | [ACCOUNTING_FINANCIAL_SITUATION_bak_20180209](../tables/ACCOUNTING_FINANCIAL_SITUATION_bak_20180209.md) | 17 |
| 5 | [ACCOUNTING_FINANCIAL_SITUATION_bak_20190223](../tables/ACCOUNTING_FINANCIAL_SITUATION_bak_20190223.md) | 17 |
| 6 | [ACCOUNTING_FINANCIAL_SITUATION_bak_20200212](../tables/ACCOUNTING_FINANCIAL_SITUATION_bak_20200212.md) | 17 |


