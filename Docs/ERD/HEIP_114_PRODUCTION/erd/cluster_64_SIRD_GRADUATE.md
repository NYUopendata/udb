# ERD Cluster #64 — SIRD_GRADUATE

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_GRADUATE_CREDIT_STRUCTURE {
        int RPT_SEQ PK
        nvarchar_12 CREDIT_STRUCTURE_KEY
        int CREDIT_STRUCTURE_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_50 COLLAGE_NAME
        nvarchar_12 ISCED_ID
        nvarchar_12 DEPARTMENT_ID
        nvarchar_100 DEPARTMENT_NAME
        nvarchar_12 SYSTEM_ID
        nvarchar_20 CLASS
        nvarchar_20 SUBJECT_TYPE
        numeric_10_2 CREDITS
        nvarchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_12 AREA_ID
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SIRD_GRADUATE_CREDIT_STRUCTURE](../tables/SIRD_GRADUATE_CREDIT_STRUCTURE.md) | 20 |


