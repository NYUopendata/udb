# ERD Cluster #56 — SIRD_ASSISTANCES

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_ASSISTANCES_FOR_STUDENT {
        int RPT_SEQ PK
        varchar_12 ASSISTANCES_KEY
        int ASSISTANCES_SERIAL_KEY
        varchar_12 DATA_SOURCE
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_100 MEASURES_KIND
        varchar_40 GENDER
        int COUNT
        decimal_18_2 MOE_DOLLAR
        decimal_18_2 SCHOOL_DOLLAR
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
| 1 | [SIRD_ASSISTANCES_FOR_STUDENT](../tables/SIRD_ASSISTANCES_FOR_STUDENT.md) | 16 |


