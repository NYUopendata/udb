# ERD Cluster #102 — SYS_DEP

> Tables: 2
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_DEP_CODE {
        varchar_12 DEP_CODE_KEY PK
        int DEP_CODE_SERIAL_KEY PK
        varchar_12 AREA_ID
        varchar_40 AREA_NAME
        varchar_12 DISCIPLINE_ID
        varchar_40 DISCIPLINE_NAME
        varchar_12 CLASS_ID
        varchar_40 CLASS_NAME
        varchar_800 COMMENT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_20 KIND
    }

    SYS_DEP_CODE_DET {
        varchar_12 CODE_DET_KEY PK
        int CODE_DET_SERIAL_KEY PK
        varchar_12 DEP_CODE_KEY
        varchar_12 DEPARTMENT_ID
        varchar_40 DEPARTMENT_NAME
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_DEP_CODE }o--|| SYS_DEP_CODE_DET : "DEP_CODE_KEY"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_DEP_CODE](../tables/SYS_DEP_CODE.md) | 14 |
| 2 | [SYS_DEP_CODE_DET](../tables/SYS_DEP_CODE_DET.md) | 9 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SYS_DEP_CODE_DET | DEP_CODE_KEY | SYS_DEP_CODE | inferred_uk |

