# ERD Cluster #90 — STUDB_STUDENT

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    STUDB_STUDENT_STATISTICS {
        int RPT_SEQ PK
        varchar_12 STUDB_STUDENT_KEY
        int STUDB_STUDENT_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 EDU_SYSTEM_ID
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
| 1 | [STUDB_STUDENT_STATISTICS](../tables/STUDB_STUDENT_STATISTICS.md) | 13 |


