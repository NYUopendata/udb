# ERD Cluster #52 — SBR_STUDENT

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_STUDENT_PARTICIPATE {
        int RPT_SEQ PK
        varchar_12 STUDENT_PARTICIPATE_KEY
        int STUDENT_PARTICIPATE_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_12 IN_SCHOOL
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
| 1 | [SBR_STUDENT_PARTICIPATE](../tables/SBR_STUDENT_PARTICIPATE.md) | 14 |


