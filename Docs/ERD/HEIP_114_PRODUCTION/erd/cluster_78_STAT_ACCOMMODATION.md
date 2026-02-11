# ERD Cluster #78 — STAT_ACCOMMODATION

> Tables: 1
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    STAT_ACCOMMODATION_STATUS {
        int RPT_SEQ PK
        varchar_12 ACCOMMODATION_KEY
        int ACCOMMODATION_SERIAL_KEY
        varchar_12 DATA_SOURCE
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 COUNTY_ID
        int NUMBER_OF_APPLICANTS
        int OWNERS_RESIDENCE_MALE
        int OWNERS_RESIDENCE_FEMALE
        int RENT_RESIDENCE_MALE
        int RENT_RESIDENCE_FEMALE
        decimal_10_4 RESIDENCE_PERCENT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 GRADE
        int OUTSIDE_RESIDENCE_MALE
        int OUTSIDE_RESIDENCE_FEMALE
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [STAT_ACCOMMODATION_STATUS](../tables/STAT_ACCOMMODATION_STATUS.md) | 21 |


