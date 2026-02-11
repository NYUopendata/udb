# ERD Cluster #24 — MOE_PART

> Tables: 4
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    MOE_PART_TIME_STUDENT_ASSISTANT {
        int RPT_SEQ PK
        varchar_12 STUDENT_ASSISTANT_KEY
        int STUDENT_ASSISTANT_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        nvarchar_20 ASSISTANT_TYPE
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY {
        int RPT_SEQ PK
        varchar_12 ASSISTANT_IMPLEMENTATION_KEY
        int ASSISTANT_IMPLEMENTATION_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        nvarchar_20 WORKING_MONTH
        nvarchar_20 ASSISTANT_TYPE
        nvarchar_20 SALARY_TYPE
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION {
        int RPT_SEQ PK
        varchar_12 ASSISTANT_IMPLEMENTATION_KEY
        int ASSISTANT_IMPLEMENTATION_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        nvarchar_20 CATEGORY
        nvarchar_20 TYPE
        int COUNT
        decimal_10_0 NT
        decimal_10_2 HOUR
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION {
        int RPT_SEQ PK
        varchar_12 EMPLOYMENT_SITUATION_KEY
        int EMPLOYMENT_SITUATION_SERIAL_KEY
        varchar_12 PERIOD_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 HAS_MAIN_JOB
        varchar_35 EMPLOYMENT_TYPE
        nvarchar_35 REASON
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
| 1 | [MOE_PART_TIME_STUDENT_ASSISTANT](../tables/MOE_PART_TIME_STUDENT_ASSISTANT.md) | 13 |
| 2 | [MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY](../tables/MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY.md) | 15 |
| 3 | [MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION](../tables/MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION.md) | 16 |
| 4 | [MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION](../tables/MOE_PART_TIME_TEACHER_EMPLOYMENT_SITUATION.md) | 15 |


