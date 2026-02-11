# ERD Cluster #57 — SIRD_COMPULSORY

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_COMPULSORY_COURSE_CREDITS {
        int RPT_SEQ PK
        nvarchar_12 COURSE_CREDITS_KEY
        int COURSE_CREDITS_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_50 COLLAGE_NAME
        nvarchar_12 ISCED_ID
        nvarchar_12 DEPARTMENT_ID
        nvarchar_100 DEPARTMENT_NAME
        nvarchar_12 SYSTEM_ID
        numeric_10_2 COMPULSORY_CREDITS
        numeric_10_2 ELECTIVE_CREDITS
        nvarchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SIRD_COMPULSORY_COURSE_CREDITS](../tables/SIRD_COMPULSORY_COURSE_CREDITS.md) | 18 |


