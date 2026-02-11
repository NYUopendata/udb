# ERD Cluster #39 — SBR_ADJUNT

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_ADJUNT_TEACHER_HIRING_STATISTICS {
        int RPT_SEQ PK
        varchar_12 ADJUNT_TEACHER_HIRING_KEY
        int ADJUNT_TEACHER_HIRING_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 QUALIFICATION
        varchar_25 HIRE_TYPE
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
| 1 | [SBR_ADJUNT_TEACHER_HIRING_STATISTICS](../tables/SBR_ADJUNT_TEACHER_HIRING_STATISTICS.md) | 13 |


