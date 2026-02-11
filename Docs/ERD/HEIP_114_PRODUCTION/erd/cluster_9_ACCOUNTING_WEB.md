# ERD Cluster #9 — ACCOUNTING_WEB

> Tables: 3
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    ACCOUNTING_WEB_ADDRESS {
        int RPT_SEQ PK
        varchar_12 WEB_ADDRESS_KEY
        int WEB_ADDRESS_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_500 WEB_ADDRESS
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_WEB_ADDRESS_20200814_bak {
        int RPT_SEQ
        varchar_12 WEB_ADDRESS_KEY
        int WEB_ADDRESS_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_500 WEB_ADDRESS
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ACCOUNTING_WEB_ADDRESS_bak {
        int RPT_SEQ
        varchar_12 WEB_ADDRESS_KEY
        int WEB_ADDRESS_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_500 WEB_ADDRESS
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
| 1 | [ACCOUNTING_WEB_ADDRESS](../tables/ACCOUNTING_WEB_ADDRESS.md) | 12 |
| 2 | [ACCOUNTING_WEB_ADDRESS_20200814_bak](../tables/ACCOUNTING_WEB_ADDRESS_20200814_bak.md) | 12 |
| 3 | [ACCOUNTING_WEB_ADDRESS_bak](../tables/ACCOUNTING_WEB_ADDRESS_bak.md) | 12 |


