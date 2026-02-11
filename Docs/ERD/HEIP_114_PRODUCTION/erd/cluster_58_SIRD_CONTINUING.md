# ERD Cluster #58 — SIRD_CONTINUING

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS {
        int RPT_SEQ PK
        nvarchar_12 EXCHANGE_STUDENTS_KEY
        int EXCHANGE_STUDENTS_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_50 COLLEGE_NAME
        nvarchar_12 ISCED_ID
        nvarchar_12 EXTERNAL_DEPARTMENT_ID
        nvarchar_12 DEPARTMENT_ID
        nvarchar_100 DEPARTMENT_NAME
        nvarchar_12 SYSTEM_ID
        nvarchar_12 NATION
        nvarchar_200 COOPERATION_NAME
        nvarchar_200 COOPERATION_E_NAME
        nvarchar_12 DATE_TYPE
        nvarchar_1 LEARN_CHINESE
        nvarchar_40 GENDER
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
| 1 | [SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS](../tables/SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS.md) | 24 |


