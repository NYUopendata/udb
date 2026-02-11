# ERD Cluster #21 — MOE_LECTURE

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    MOE_LECTURE_INFO {
        int RPT_SEQ PK
        varchar_12 LECTURE_INFO_KEY PK
        int LECTURE_INFO_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 SYSTEM_ID
        varchar_50 SUBJECT_TYPE
        varchar_12 COURSE_TYPE
        int EACH_SEMESTER_COUNT
        int BETWEEN_100_AND_199_COUNT
        int OVER_200_COUNT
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
| 1 | [MOE_LECTURE_INFO](../tables/MOE_LECTURE_INFO.md) | 17 |


