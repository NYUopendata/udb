# ERD Cluster #39 — SBRD_UNIVERSITY

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SBRD_UNIVERSITY_MTL {
        int RPT_SEQ PK
        varchar_12 UNIVERSITY_KEY
        int UNIVERSITY_SERIAL_KEY
        varchar_12 STAT_UNIVERSITY_ID
        varchar_12 EXTERNAL_UNIVERSITY_ID
        varchar_12 UNIVERSITY_GROUP_KEY
        varchar_120 UNIVERSITY_CHT_NAME
        varchar_120 UNIVERSITY_ENG_NAME
        varchar_25 BUILD_TYPE
        varchar_25 UNIVERSITY_TYPE
        varchar_25 UNIVERSITY_STATE
        int UNIVERSITY_VERSION
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SBRD_UNIVERSITY_MTL](../tables/SBRD_UNIVERSITY_MTL.md) | 16 |


