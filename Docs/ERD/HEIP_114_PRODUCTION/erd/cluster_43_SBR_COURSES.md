# ERD Cluster #43 — SBR_COURSES

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_COURSES_TAUGHT_IN_ENGLISH {
        int RPT_SEQ PK
        nvarchar_12 TAUGHT_IN_ENGLISH_KEY
        int TAUGHT_IN_ENGLISH_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_200 DEPARTMENT_TYPE
        nvarchar_12 REGULAR
        nvarchar_12 GENDER
        int COUNT
        varchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_10 STATUS
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SBR_COURSES_TAUGHT_IN_ENGLISH](../tables/SBR_COURSES_TAUGHT_IN_ENGLISH.md) | 15 |


