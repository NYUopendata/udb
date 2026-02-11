# ERD Cluster #72 — SIRD_REGULAR

> Tables: 3
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_REGULAR_RESEARCHERS_STATISTICS {
        int RPT_SEQ PK
        varchar_12 REGULAR_RESEARCHERS_KEY
        int REGULAR_RESEARCHERS_SERIAL_KEY
        nvarchar_12 DATA_SOURCE
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 ISCED_ID
        varchar_300 DEPARTMENT_NAME
        varchar_12 RESEARCH_LEVEL
        varchar_12 IS_PAY
        varchar_12 GENDER
        varchar_12 NATION
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_REGULAR_TEACHER_ACTIVITIES_STAISTICS {
        int RPT_SEQ PK
        varchar_12 ACTIVITIES_KEY
        int ACTIVITIES_SERIAL_KEY
        varchar_12 DATA_SOURCE
        int YEAR
        varchar_12 UNIVERSITY_KEY
        varchar_12 ISCED_ID
        varchar_200 DEPARTMENT_NAME
        varchar_200 TEACHER_NAME
        varchar_800 DISPLAY_NAME
        varchar_800 DISPLAY_UNIT
        varchar_12 DISPLAY_NATION
        varchar_19 BEGIN_DATE
        varchar_19 END_DATE
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS {
        int RPT_SEQ PK
        nvarchar_12 TEACHER_PROMOTION_KEY
        int TEACHER_PROMOTION_SERIAL_KEY
        int YEAR
        nvarchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_1 MOE_AUTHORIZE
        nvarchar_50 PROMOTION_TYPE
        nvarchar_1 PROMOTION_STATUS
        nvarchar_20 RANK
        int COUNT
        varchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SIRD_REGULAR_RESEARCHERS_STATISTICS](../tables/SIRD_REGULAR_RESEARCHERS_STATISTICS.md) | 18 |
| 2 | [SIRD_REGULAR_TEACHER_ACTIVITIES_STAISTICS](../tables/SIRD_REGULAR_TEACHER_ACTIVITIES_STAISTICS.md) | 19 |
| 3 | [SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS](../tables/SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS.md) | 16 |


