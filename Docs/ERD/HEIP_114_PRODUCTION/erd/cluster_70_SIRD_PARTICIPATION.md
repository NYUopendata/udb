# ERD Cluster #70 — SIRD_PARTICIPATION

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_PARTICIPATION_STATISTICS {
        int RPT_SEQ PK
        varchar_12 STUDENT_PARTICIPATE_KEY
        int STUDENT_PARTICIPATE_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 ISCED_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 SYSTEM_ID
        varchar_12 IN_SCHOOL
        varchar_30 ITEM
        varchar_12 AREA
        varchar_20 ARTICLES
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
| 1 | [SIRD_PARTICIPATION_STATISTICS](../tables/SIRD_PARTICIPATION_STATISTICS.md) | 19 |


