# ERD Cluster #100 — SYS_RPT

> Tables: 7
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_RPT_FILE {
        varchar_12 FUNCTION_KEY PK
        int FUNCTION_SERIAL_KEY PK
        varchar_40 RPT_FILE_ID
        varchar_80 RPT_FILE_NAME
        varchar_100 FILE_DESC
        varchar_12 FILE_TYPE
        int SEQUENCE
        varchar_200 ACTION
        varchar_200 CONTROLLER
        varchar_200 DATA_NAME
        varchar_200 FILE_NAME
        varchar_1 SHOW_DETAIL
        varchar_1 IS_INDEX
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_GROUP_FILE {
        varchar_12 USER_GROUP_FILE_KEY PK
        int USER_GROUP_FILE_SERIAL_KEY PK
        varchar_12 USER_GROUP_KEY
        varchar_12 RPT_FILE_KEY
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_USER {
        varchar_12 USER_KEY PK
        int USER_SERIAL_KEY PK
        varchar_40 USER_ID
        nvarchar_80 USER_NAME
        varchar_40 JOB_TITLE
        varchar_100 PASSWORD
        varchar_100 E_MAIL
        varchar_40 TELEPHONE
        varchar_40 EXTENSION
        varchar_40 IP_ADR
        varchar_40 MOBILE_PHONE
        varchar_1 FIRST_TIME
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_USER_FUN {
        varchar_12 USER_FUN_KEY PK
        int USER_FUN_SERIAL_KEY PK
        varchar_12 USER_KEY
        varchar_12 FUNCTION_KEY
        varchar_12 FATHER_FUNCTION_KEY
        int SEQUENCE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_USER_GROUP {
        varchar_12 USER_GROUP_KEY PK
        int USER_GROUP_SERIAL_KEY PK
        varchar_40 USER_GROUP_ID
        varchar_80 USER_GROUP_NAME
        varchar_200 USER_GROUP_DESC
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_USER_GROUP_FUNCTION {
        varchar_12 USER_GROUP_FUN_KEY PK
        int USER_GROUP_FUN_SERIAL_KEY PK
        varchar_12 USER_GROUP_KEY
        varchar_12 FUNCTION_KEY
        varchar_1 UPDATEMODE
        varchar_1 INSERTMODE
        varchar_1 DELETEMODE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_USER_USER_GROUP {
        varchar_12 USER_USER_GROUP_KEY PK
        int USER_USER_GROUP_SERIAL_KEY PK
        varchar_12 USER_KEY
        varchar_12 USER_GROUP_KEY
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_USER_GROUP }o--|| SYS_RPT_GROUP_FILE : "USER_GROUP_KEY"
    SYS_RPT_USER }o--|| SYS_RPT_USER_FUN : "USER_KEY"
    SYS_RPT_FILE }o--|| SYS_RPT_USER_FUN : "FUNCTION_KEY"
    SYS_RPT_USER_GROUP }o--|| SYS_RPT_USER_GROUP_FUNCTION : "USER_GROUP_KEY"
    SYS_RPT_FILE }o--|| SYS_RPT_USER_GROUP_FUNCTION : "FUNCTION_KEY"
    SYS_RPT_USER }o--|| SYS_RPT_USER_USER_GROUP : "USER_KEY"
    SYS_RPT_USER_GROUP }o--|| SYS_RPT_USER_USER_GROUP : "USER_GROUP_KEY"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_RPT_FILE](../tables/SYS_RPT_FILE.md) | 17 |
| 2 | [SYS_RPT_GROUP_FILE](../tables/SYS_RPT_GROUP_FILE.md) | 8 |
| 3 | [SYS_RPT_USER](../tables/SYS_RPT_USER.md) | 16 |
| 4 | [SYS_RPT_USER_FUN](../tables/SYS_RPT_USER_FUN.md) | 10 |
| 5 | [SYS_RPT_USER_GROUP](../tables/SYS_RPT_USER_GROUP.md) | 9 |
| 6 | [SYS_RPT_USER_GROUP_FUNCTION](../tables/SYS_RPT_USER_GROUP_FUNCTION.md) | 11 |
| 7 | [SYS_RPT_USER_USER_GROUP](../tables/SYS_RPT_USER_USER_GROUP.md) | 8 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SYS_RPT_GROUP_FILE | USER_GROUP_KEY | SYS_RPT_USER_GROUP | inferred_uk |
| SYS_RPT_USER_FUN | USER_KEY | SYS_RPT_USER | inferred_uk |
| SYS_RPT_USER_FUN | FUNCTION_KEY | SYS_RPT_FILE | inferred_uk |
| SYS_RPT_USER_GROUP_FUNCTION | USER_GROUP_KEY | SYS_RPT_USER_GROUP | inferred_uk |
| SYS_RPT_USER_GROUP_FUNCTION | FUNCTION_KEY | SYS_RPT_FILE | inferred_uk |
| SYS_RPT_USER_USER_GROUP | USER_KEY | SYS_RPT_USER | inferred_uk |
| SYS_RPT_USER_USER_GROUP | USER_GROUP_KEY | SYS_RPT_USER_GROUP | inferred_uk |

