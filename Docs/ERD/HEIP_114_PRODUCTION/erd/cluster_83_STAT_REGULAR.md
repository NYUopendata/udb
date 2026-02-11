# ERD Cluster #83 — STAT_REGULAR

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    STAT_REGULAR_TEACHER_GROWTH_RATE {
        int RPT_SEQ PK
        varchar_12 TEACHER_GROWTH_RATE_KEY
        int TEACHER_GROWTH_RATE_SERIAL_KEY
        int YEAR
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 REGULAR
        int CURRENT_TEACHER_COUNT
        int NEARLY_1_TEACHER_COUNT
        int NEARLY_2_TEACHER_COUNT
        int NEARLY_3_TEACHER_COUNT
        decimal_10_4 CURRENT_GROWTH_RATE
        decimal_10_4 NEARLY_1_GROWTH_RATE
        decimal_10_4 NEARLY_2_GROWTH_RATE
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
| 1 | [STAT_REGULAR_TEACHER_GROWTH_RATE](../tables/STAT_REGULAR_TEACHER_GROWTH_RATE.md) | 19 |


