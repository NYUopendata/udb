# ERD Cluster #77 — SIRD_TEACHER

> Tables: 3
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_TEACHER_AND_FOREIGNEXPORT_ACADEXCHANGE {
        int RPT_SEQ PK
        varchar_12 ACADEXCHANGE_KEY
        int ACADEXCHANGE_SERIAL_KEY
        varchar_12 DATA_SOURCE
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 ISCED_ID
        varchar_200 DEPARTMENT_NAME
        varchar_12 NATION
        varchar_50 OBJECT
        varchar_50 ACTIVITIES
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_TEACHER_RESEARCH_SPONSOR {
        int RPT_SEQ PK
        varchar_12 RESEARCH_SPONSOR_KEY
        int RESEARCH_SPONSOR_SERIAL_KEY
        int YEAR PK
        nvarchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 DEPARTMENT_ID
        nvarchar_12 ISCED_ID
        nvarchar_150 DEPARTMENT_NAME
        varchar_20 DIRECTOR_TYPE
        varchar_50 DIRECTOR
        varchar_100 PROJECT_ID
        nvarchar_800 PROJECT_NAME
        varchar_12 SPONSOR
        int DOLLAR
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_TEACHER_STATISTICS {
        int RPT_SEQ
        nvarchar_12 TEACHER_KEY
        int TEACHER_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_25 EXTERNAL_TEACHER_ID
        nvarchar_50 NAME
        nvarchar_12 GENDER
        nvarchar_19 BIRTH_DATE
        nvarchar_12 NATION
        nvarchar_10 POSITION
        varchar_12 ISCED_ID
        varchar_12 EXTERNAL_DEPARTMENT_ID
        nvarchar_12 HOST_HIRES_ID
        nvarchar_100 HOST_HIRES
        nvarchar_100 GATHERS_HIRES_ID
        nvarchar_150 GATHERS_HIRES
        nvarchar_25 TEACHER_KIND
        nvarchar_12 SUBJECT_CLASSIFICATION
        nvarchar_25 CONTRACT_RANK
        nvarchar_125 CONTRACT_ID
        nvarchar_25 EDU_RANK
        nvarchar_5 IN_OUT
        nvarchar_20 TEMPORARILY
        nvarchar_250 HIGHEST_BACKGROUND
        nvarchar_250 HIGHEST_DEPARTMENT
        nvarchar_170 HIGHEST_DEGREE
        decimal_10_2 CLASS_HOUR
        nvarchar_1 ELASTICITY_PAY
        nvarchar_12 STATUS
        nvarchar_12 ADJUNT_TEACHER_APPOINTMENT_STATUS
        nvarchar_12 LANGUAGE_OF_TEACHING
        nvarchar_1 QUALIFY
        nvarchar_1 IS_BOOK
        nvarchar_1 IS_MANAGER
        nvarchar_1 ONLY_TEACHING_DCE
        nvarchar_1 FIRST_FULL_A
        nvarchar_1 HAVE_PERMANENT_JOB
        nvarchar_1 IS_NATIVE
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
| 1 | [SIRD_TEACHER_AND_FOREIGNEXPORT_ACADEXCHANGE](../tables/SIRD_TEACHER_AND_FOREIGNEXPORT_ACADEXCHANGE.md) | 17 |
| 2 | [SIRD_TEACHER_RESEARCH_SPONSOR](../tables/SIRD_TEACHER_RESEARCH_SPONSOR.md) | 20 |
| 3 | [SIRD_TEACHER_STATISTICS](../tables/SIRD_TEACHER_STATISTICS.md) | 45 |


