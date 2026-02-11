# ERD Cluster #87 — STAT_TEACHER

> Tables: 2
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    STAT_TEACHER_INTEGATION_STATISTICS {
        int RPT_SEQ PK
        varchar_12 STAT_TEACHER_KEY
        int STAT_TEACHER_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_150 DEPARTMENT_NAME
        varchar_5 NATION_ID
        varchar_5 OFFICIAL_POST
        int AGE
        varchar_12 REGULAR
        varchar_5 EDUCATION
        varchar_30 TEACHER_KIND
        nvarchar_30 CONTRACT_RANK
        varchar_10 GENDER
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    STAT_TEACHER_STATISTICS {
        int RPT_SEQ
        varchar_12 STAT_TEACHER_KEY
        int STAT_TEACHER_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DNS
        varchar_12 REGULAR
        varchar_12 COUNTY_ID
        varchar_20 CONTRACT_RANK
        varchar_10 GENDER
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_5 OFFICIAL_POST
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [STAT_TEACHER_INTEGATION_STATISTICS](../tables/STAT_TEACHER_INTEGATION_STATISTICS.md) | 22 |
| 2 | [STAT_TEACHER_STATISTICS](../tables/STAT_TEACHER_STATISTICS.md) | 20 |


