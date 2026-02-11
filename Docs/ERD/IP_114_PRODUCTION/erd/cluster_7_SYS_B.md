# ERD Cluster #7 — SYS_B

> Tables: 2
> Generated: 2026-02-11T10:25:32

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_B_LEVENSHTEIN {
        nvarchar_12 LEVENSHTEIN_KEY PK
        int LEVENSHTEIN_SERIAL_KEY PK
        nvarchar_12 CUSTOMIEZ_UNIVERSITY_ID
        nvarchar_12 UNIVERSITY_ID
        nvarchar_80 UNIVERSITY_NAME
        nvarchar_40 CUSTOMIEZ_COL_ID
        nvarchar_100 COLLEGE_NAME
        nvarchar_12 CUSTOMIEZ_DEP_ID
        nvarchar_12 DEPARTMENT_ID
        nvarchar_200 DEPARTMENT_NAME
        decimal_10_2 DISTANCE_PERCENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_LEVENSHTEIN_DET {
        nvarchar_12 LEVENSHTEIN_DET_KEY PK
        int LEVENSHTEIN_DET_SERIAL_KEY PK
        nvarchar_12 LEVENSHTEIN_KEY
        nvarchar_12 CUSTOMIEZ_DEP_ID
        nvarchar_12 DEPARTMENT_ID
        nvarchar_200 DEPARTMENT_NAME
        decimal_10_2 DISTANCE_PERCENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_LEVENSHTEIN }o--|| SYS_B_LEVENSHTEIN_DET : "LEVENSHTEIN_KEY"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_B_LEVENSHTEIN](../tables/SYS_B_LEVENSHTEIN.md) | 15 |
| 2 | [SYS_B_LEVENSHTEIN_DET](../tables/SYS_B_LEVENSHTEIN_DET.md) | 11 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SYS_B_LEVENSHTEIN_DET | LEVENSHTEIN_KEY | SYS_B_LEVENSHTEIN | inferred_uk |

