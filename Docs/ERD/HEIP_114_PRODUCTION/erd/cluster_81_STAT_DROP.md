# ERD Cluster #81 — STAT_DROP

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    STAT_DROP_OUT_STUDENT_STATISTICS {
        int RPT_SEQ PK
        varchar_12 DROP_OUT_KEY
        int DROP_OUT_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 LEVEL
        varchar_12 DNS
        varchar_12 FACTOR
        varchar_40 GENDER
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_200 CLASS
        nvarchar_12 IDENTITY_STATUS
        varchar_35 DROPOUT_STATUS
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [STAT_DROP_OUT_STUDENT_STATISTICS](../tables/STAT_DROP_OUT_STUDENT_STATISTICS.md) | 21 |


