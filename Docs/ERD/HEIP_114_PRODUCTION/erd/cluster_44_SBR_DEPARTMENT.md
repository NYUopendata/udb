# ERD Cluster #44 — SBR_DEPARTMENT

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION {
        int RPT_SEQ PK
        varchar_12 DEPARTMENT_REQUIREMENT_KEY
        int DEPARTMENT_REQUIREMENT_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_1 REQUIRED
        varchar_1 IS_ENGLISH_CLASS
        varchar_12 DEP_DET_ID
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION](../tables/SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION.md) | 16 |


