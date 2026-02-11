# ERD Cluster #56 — SIRD_COLLEGE

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO {
        int RPT_SEQ PK
        int ACADEMIC_YEAR
        varchar_12 UNIVERSITY_KEY
        varchar_50 COLLEGE_NAME
        nvarchar_12 ISCED_ID
        varchar_150 DEPARTMENT_NAME
        varchar_12 EDU_SYSTEM_ID
        varchar_75 DEPARTMENT_GROUP
        varchar_50 DEGREE_CHINESE_NAME
        varchar_150 DEGREE_ENGLISH_NAME
        varchar_800 DEGREE_ENGLISH_SHORT_NAME
        int GRADUATION_MALE_COUNT
        int GRADUATION_FEMALE_COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_12 DATA_SOURCE
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO](../tables/SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO.md) | 19 |


