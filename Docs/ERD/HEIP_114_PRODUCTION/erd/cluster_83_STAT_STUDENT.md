# ERD Cluster #83 — STAT_STUDENT

> Tables: 3
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    STAT_STUDENT_RETENTION_RATE_STATISTICS {
        int RPT_SEQ PK
        varchar_12 STUDENT_RETENTION_RATE_KEY
        int STUDENT_RETENTION_RATE_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 DNS
        varchar_12 LEVEL
        varchar_12 SYSTEM_ID
        int EX_FRESHMAN
        int CURRENT_SOPHOMORE
        decimal_12_4 EX_RETENTION_RATE
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    STAT_STUDENT_STATISTICS {
        int RPT_SEQ PK
        nvarchar_12 STAT_STUDENT_KEY
        int STAT_STUDENT_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 DEPARTMENT_ID
        nvarchar_100 DEPARTMENT_NAME
        nvarchar_12 LEVEL
        nvarchar_12 DNS
        varchar_35 STATUS
        int GRADE
        nvarchar_40 GENDER
        nvarchar_12 COUNTY_ID
        int COUNT
        nvarchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_150 CLASS
    }

    STAT_STUDENT_STATISTICS_105 {
        int RPT_SEQ PK
        varchar_12 STAT_STUDENT_KEY
        int STAT_STUDENT_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 LEVEL
        varchar_12 DNS
        nvarchar_150 CLASS
        varchar_12 STATUS
        int GRADE
        varchar_40 GENDER
        varchar_12 COUNTY_ID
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
| 1 | [STAT_STUDENT_RETENTION_RATE_STATISTICS](../tables/STAT_STUDENT_RETENTION_RATE_STATISTICS.md) | 17 |
| 2 | [STAT_STUDENT_STATISTICS](../tables/STAT_STUDENT_STATISTICS.md) | 21 |
| 3 | [STAT_STUDENT_STATISTICS_105](../tables/STAT_STUDENT_STATISTICS_105.md) | 21 |


