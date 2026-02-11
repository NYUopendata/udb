# ERD Cluster #105 — SYS_SYSTEM

> Tables: 2
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_SYSTEM_DET {
        varchar_12 SYSTEM_DET_KEY PK
        int SYSTEM_DET_SERIAL_KEY PK
        varchar_12 SCHOOL_SYSTEM
        varchar_40 SYSTEM_NAME
        varchar_12 SYSTEM_TYPE
        varchar_12 DATA_ID
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_50 UNIVERSITY_TYPE
        char_1 DNS
        char_1 LV
        char_4 BASE_DATA_CODE
    }

    SYS_SYSTEM_DETNAME {
        varchar_12 SYSTEM_DET_KEY
        int SYSTEM_DET_SERIAL_KEY
        varchar_12 SCHOOL_SYSTEM
        varchar_40 SYSTEM_NAME
        varchar_40 HEIP_EDU_SYSTEM
        varchar_40 HEIP_EDU_SYSTEM_NAME
        varchar_12 SYSTEM_TYPE
        varchar_12 DATA_ID
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_50 UNIVERSITY_TYPE
        char_1 DNS
        char_1 LV
        char_4 BASE_DATA_CODE
    }

    SYS_SYSTEM_DET }o--|| SYS_SYSTEM_DETNAME : "SYSTEM_DET_KEY"
    SYS_SYSTEM_DET }o--|| SYS_SYSTEM_DETNAME : "SYSTEM_DET_SERIAL_KEY"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_SYSTEM_DET](../tables/SYS_SYSTEM_DET.md) | 14 |
| 2 | [SYS_SYSTEM_DETNAME](../tables/SYS_SYSTEM_DETNAME.md) | 16 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SYS_SYSTEM_DETNAME | SYSTEM_DET_KEY | SYS_SYSTEM_DET | inferred_uk |
| SYS_SYSTEM_DETNAME | SYSTEM_DET_SERIAL_KEY | SYS_SYSTEM_DET | inferred_uk |

