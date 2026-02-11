# ERD Cluster #62 — SIRD_EMPLOYMENT

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_EMPLOYMENT_COUNSELOR {
        int RPT_SEQ PK
        varchar_12 EMPLOYMENT_COUNSELOR_KEY
        int EMPLOYMENT_COUNSELOR_SERIAL_KEY
        varchar_12 DATA_SOURCE
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 SERVICE_KIND
        varchar_1 HAVE_LICENSE
        int COUNSELOR
        int EMPLOYMENT_COUNSELOR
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
| 1 | [SIRD_EMPLOYMENT_COUNSELOR](../tables/SIRD_EMPLOYMENT_COUNSELOR.md) | 15 |


