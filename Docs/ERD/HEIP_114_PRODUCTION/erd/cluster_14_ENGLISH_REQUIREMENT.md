# ERD Cluster #14 — ENGLISH_REQUIREMENT

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    ENGLISH_REQUIREMENT_FOR_GRADUATION {
        int RPT_SEQ PK
        varchar_12 RPT_KEY
        int RPT_SERIAL_KEY
        varchar_12 REQUIREMENT_KEY
        varchar_1 GRADUATION
        varchar_250 EXAMINATION_CHT_NAME
        varchar_250 EXAMINATION_ENG_NAME
        varchar_800 SCORE
        varchar_1 TARGET
        varchar_12 GENDER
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
| 1 | [ENGLISH_REQUIREMENT_FOR_GRADUATION](../tables/ENGLISH_REQUIREMENT_FOR_GRADUATION.md) | 16 |


