# ERD Cluster #74 — SIRD_STUDENT

> Tables: 2
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_STUDENT_COUNSELING_AND_GUIDANCE {
        int RPT_SEQ PK
        varchar_12 STUDENT_COUNSELING_KEY
        int STUDENT_COUNSELING_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_80 GUIDANCE_ITEM
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_STUDENT_OUTSIDE_SCHOOL_TRAINING {
        int RPT_SEQ PK
        varchar_12 TRAINING_KEY
        int TRAINING_SERIAL_KEY
        nvarchar_12 DATA_SOURCE
        int YEAR
        varchar_12 UNIVERSITY_KEY
        varchar_12 ISCED_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 SYSTEM_ID
        varchar_12 NATION
        varchar_100 TRAINING_CREDIT
        varchar_100 TRAINING_AREA
        varchar_100 TRAINING_PERIOD
        decimal_12_2 HOUR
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
| 1 | [SIRD_STUDENT_COUNSELING_AND_GUIDANCE](../tables/SIRD_STUDENT_COUNSELING_AND_GUIDANCE.md) | 13 |
| 2 | [SIRD_STUDENT_OUTSIDE_SCHOOL_TRAINING](../tables/SIRD_STUDENT_OUTSIDE_SCHOOL_TRAINING.md) | 20 |


