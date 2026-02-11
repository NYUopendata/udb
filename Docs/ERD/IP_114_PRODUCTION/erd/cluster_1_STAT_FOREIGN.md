# ERD Cluster #1 — STAT_FOREIGN

> Tables: 1
> Generated: 2026-02-11T11:25:22

## Entity Relationship Diagram

```mermaid
erDiagram
    STAT_FOREIGN_STUDENT_STATISTICS {
        int RPT_SEQ PK
        nvarchar_12 FOREIGN_STUDENT_KEY
        int FOREIGN_STUDENT_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 DEPARTMENT_ID
        nvarchar_100 DEPARTMENT_NAME
        nvarchar_12 LEVEL
        nvarchar_12 DNS
        nvarchar_12 NATION
        nvarchar_50 AREA_NAME
        nvarchar_12 IDENTITY_STATUS
        nvarchar_12 ADMISSION
        nvarchar_100 CLASS
        decimal_10_2 FOREIGN_PERCENT
        varchar_2 GRADE
        varchar_10 GENDER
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
| 1 | [STAT_FOREIGN_STUDENT_STATISTICS](../tables/STAT_FOREIGN_STUDENT_STATISTICS.md) | 24 |


