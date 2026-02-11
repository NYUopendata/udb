# ERD Cluster #64 — SIRD_GRADUATING

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_GRADUATING_STUDENTS_STATISTICS {
        int RPT_SEQ PK
        varchar_12 RPT_KEY
        int RPT_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 BASE_DEPARTMENT_ID
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        varchar_12 SYSTEM_ID
        varchar_12 STATUS
        varchar_40 GENDER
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
| 1 | [SIRD_GRADUATING_STUDENTS_STATISTICS](../tables/SIRD_GRADUATING_STUDENTS_STATISTICS.md) | 17 |


