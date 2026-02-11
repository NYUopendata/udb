# ERD Cluster #54 — SIRD_ACCOMMODATION

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SIRD_ACCOMMODATION_STATUS {
        int RPT_SEQ PK
        varchar_12 ACCOMMODATION_KEY
        int ACCOMMODATION_SERIAL_KEY
        varchar_12 DATA_SOURCE
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 COUNTY_ID
        varchar_100 DORMITORY_TYPE
        varchar_12 RESIDENT_IDENTIFICATION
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
| 1 | [SIRD_ACCOMMODATION_STATUS](../tables/SIRD_ACCOMMODATION_STATUS.md) | 16 |


