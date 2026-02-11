# ERD Cluster #45 — SBR_FOREIGN

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_FOREIGN_LANGUAGE_TEACHER_AND_STUDENT_STATISTIC {
        int RPT_SEQ PK
        nvarchar_12 FOREIGN_LANGUAGE_KEY
        int FOREIGN_LANGUAGE_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_50 COLLAGE_NAME
        nvarchar_12 DEPARTMENT_ID
        nvarchar_100 DEPARTMENT_NAME
        nvarchar_12 DEP_DET_ID
        nvarchar_12 LANGUAGE_OF_TEACHING
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SBR_FOREIGN_LANGUAGE_TEACHER_AND_STUDENT_STATISTIC](../tables/SBR_FOREIGN_LANGUAGE_TEACHER_AND_STUDENT_STATISTIC.md) | 15 |


