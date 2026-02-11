# ERD Cluster #5 — SYS_RPT

> Tables: 3
> Generated: 2026-02-11T10:25:32

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_B_ERROR_LIST {
        nvarchar_12 ERROR_KEY PK
        int ERROR_SERIAL_KEY PK
        nvarchar_50 TEACHER_QUERY_KEY
        nvarchar_12 ERROR_COLUMN
        nvarchar_12 ERROR_ID
        nvarchar_200 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_TEACHER_QUERY {
        nvarchar_12 TEACHER_QUERY_KEY PK
        int TEACHER_QUERY_SERIAL_KEY PK
        int YEAR
        nvarchar_12 UKIND
        nvarchar_12 UTYPE
        nvarchar_12 UNIVERSITY_ID
        nvarchar_20 UNIVERSITY_KIND
        nvarchar_20 UNIVERSITY_TYPE
        nvarchar_100 UNIVERSITY_NAME
        nvarchar_6 DEPARTMENT_ID
        nvarchar_200 DEPARTMENT_NAME
        nvarchar_12 TEACHER_KEY
        nvarchar_100 TEACHER_NAME
        nvarchar_8 REGULAR
        nvarchar_8 POSITION
        nvarchar_20 TRANSFER
        nvarchar_8 RANKNO
        nvarchar_20 RANK
        nvarchar_250 EXPERTISE
        nvarchar_200 WEB_ADDRESS
        nvarchar_20 IMPORT_TYPE
        nvarchar_1 CHECK_STATUS
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_10 isced_id
        nvarchar_12 university_key
    }

    SYS_RPT_TEACHER_QUERY_HISTORY {
        nvarchar_12 TEACHER_QUERY_KEY
        int TEACHER_QUERY_SERIAL_KEY
        int YEAR
        nvarchar_12 UKIND
        nvarchar_12 UTYPE
        nvarchar_12 UNIVERSITY_ID
        nvarchar_20 UNIVERSITY_KIND
        nvarchar_20 UNIVERSITY_TYPE
        nvarchar_100 UNIVERSITY_NAME
        nvarchar_6 DEPARTMENT_ID
        nvarchar_200 DEPARTMENT_NAME
        nvarchar_12 TEACHER_KEY
        nvarchar_100 TEACHER_NAME
        nvarchar_8 REGULAR
        nvarchar_8 POSITION
        nvarchar_20 TRANSFER
        nvarchar_8 RANKNO
        nvarchar_20 RANK
        nvarchar_250 EXPERTISE
        nvarchar_200 WEB_ADDRESS
        nvarchar_20 IMPORT_TYPE
        nvarchar_1 CHECK_STATUS
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_10 isced_id
        nvarchar_12 university_key
    }

    SYS_RPT_TEACHER_QUERY }o--|| SYS_B_ERROR_LIST : "TEACHER_QUERY_KEY"
    SYS_RPT_TEACHER_QUERY }o--|| SYS_RPT_TEACHER_QUERY_HISTORY : "TEACHER_QUERY_KEY"
    SYS_RPT_TEACHER_QUERY }o--|| SYS_RPT_TEACHER_QUERY_HISTORY : "TEACHER_QUERY_SERIAL_KEY"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_B_ERROR_LIST](../tables/SYS_B_ERROR_LIST.md) | 10 |
| 2 | [SYS_RPT_TEACHER_QUERY](../tables/SYS_RPT_TEACHER_QUERY.md) | 28 |
| 3 | [SYS_RPT_TEACHER_QUERY_HISTORY](../tables/SYS_RPT_TEACHER_QUERY_HISTORY.md) | 28 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SYS_B_ERROR_LIST | TEACHER_QUERY_KEY | SYS_RPT_TEACHER_QUERY | inferred_uk |
| SYS_RPT_TEACHER_QUERY_HISTORY | TEACHER_QUERY_KEY | SYS_RPT_TEACHER_QUERY | inferred_uk |
| SYS_RPT_TEACHER_QUERY_HISTORY | TEACHER_QUERY_SERIAL_KEY | SYS_RPT_TEACHER_QUERY | inferred_uk |

