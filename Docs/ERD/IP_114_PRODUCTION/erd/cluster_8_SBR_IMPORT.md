# ERD Cluster #8 — SBR_IMPORT

> Tables: 2
> Generated: 2026-02-11T11:25:22

## Entity Relationship Diagram

```mermaid
erDiagram
    SBR_IMPORT_ERROR {
        int RPT_SEQ PK
        nvarchar_12 IMPORT_ERROR_KEY
        int IMPORT_ERROR_SERIAL_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_100 TABLE_NAME
        nvarchar_12 DATA_KEY
        nvarchar_20 ERROR_DATA_FORM
        nvarchar_20 ERROR_DATA_KIND
        nvarchar_800 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_IMPORT_ERROR {
        nvarchar_12 IMPORT_ERROR_KEY PK
        int IMPORT_ERROR_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_100 TABLE_NAME
        nvarchar_12 DATA_KEY
        nvarchar_20 ERROR_DATA_FORM
        nvarchar_20 ERROR_DATA_KIND
        nvarchar_800 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_IMPORT_ERROR }o--|| SBR_IMPORT_ERROR : "IMPORT_ERROR_KEY"
    SYS_B_IMPORT_ERROR }o--|| SBR_IMPORT_ERROR : "IMPORT_ERROR_SERIAL_KEY"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SBR_IMPORT_ERROR](../tables/SBR_IMPORT_ERROR.md) | 13 |
| 2 | [SYS_B_IMPORT_ERROR](../tables/SYS_B_IMPORT_ERROR.md) | 12 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SBR_IMPORT_ERROR | IMPORT_ERROR_KEY | SYS_B_IMPORT_ERROR | inferred_uk |
| SBR_IMPORT_ERROR | IMPORT_ERROR_SERIAL_KEY | SYS_B_IMPORT_ERROR | inferred_uk |

