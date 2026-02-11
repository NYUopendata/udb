# ERD Cluster #63 — SIRD_FRESHMAN

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_FRESHMAN_SOURCE_STATISTICS {
        int RPT_SEQ PK
        varchar_12 FRESHMAN_SOURCE_KEY
        int FRESHMAN_SOURCE_SERIAL_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 DATA_SOURCE
        varchar_12 UNIVERSITY_KEY
        varchar_12 SYSTEM_ID
        varchar_40 GENDER
        varchar_12 COUNTY_ID
        varchar_100 AREA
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
| 1 | [SIRD_FRESHMAN_SOURCE_STATISTICS](../tables/SIRD_FRESHMAN_SOURCE_STATISTICS.md) | 16 |


