# ERD Cluster #67 — SIRD_INTERNATIONAL

> Tables: 2
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION {
        int RPT_SEQ PK
        varchar_12 COLLABORATION_KEY
        int COLLABORATION_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 NATION_ID
        varchar_50 COLLABORATION_ITEM
        int COUNT
        varchar_15 NT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION {
        int RPT_SEQ PK
        varchar_12 COOPERATION_KEY
        int COOPERATION_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 NATION_ID
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_50 ITEM_TYPE
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION](../tables/SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION.md) | 15 |
| 2 | [SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION](../tables/SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION.md) | 14 |


