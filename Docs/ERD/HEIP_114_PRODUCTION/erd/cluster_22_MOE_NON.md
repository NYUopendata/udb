# ERD Cluster #22 — MOE_NON

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    MOE_NON_REGULAR_TEACHER_STATISTICS {
        int RPT_SEQ PK
        varchar_12 NON_REGULAR_TEACHER_KEY
        int NON_REGULAR_TEACHER_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        int REGULAR_TEACHER
        int NON_REGULAR_PROF
        int NON_REGULAR_AP
        int NON_REGULAR_ASST_PROF
        int NON_REGULAR_INSTRUCTOR
        int NON_REGULAR_TEACHER
        varchar_6 NON_REGULAR_RATIO
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_25 TeacherType
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [MOE_NON_REGULAR_TEACHER_STATISTICS](../tables/MOE_NON_REGULAR_TEACHER_STATISTICS.md) | 19 |


