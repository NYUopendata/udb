# ERD Cluster #59 — SIRD_DELAY

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_DELAY_GRADUATION_STATISTICS {
        int RPT_SEQ PK
        varchar_12 DELAY_GRADUATION_KEY
        int DELAY_GRADUATION_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_100 COLLEGE_NAME
        varchar_12 ISCED_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 SYSTEM_ID
        varchar_10 GENDER
        varchar_1 STATUS
        int DELAY_TIME
        varchar_2 FACTOR
        int COUNT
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
| 1 | [SIRD_DELAY_GRADUATION_STATISTICS](../tables/SIRD_DELAY_GRADUATION_STATISTICS.md) | 21 |


