# ERD Cluster #51 — SBR_REQUIREMENT

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_REQUIREMENT_FOR_GRADUATION {
        int RPT_SEQ PK
        varchar_12 UNIVERSITY_REQUIREMENT_KEY
        int UNIVERSITY_REQUIREMENT_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_1 REQUIRED
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SBR_REQUIREMENT_FOR_GRADUATION](../tables/SBR_REQUIREMENT_FOR_GRADUATION.md) | 10 |


