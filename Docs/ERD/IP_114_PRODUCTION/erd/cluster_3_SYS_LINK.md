# ERD Cluster #3 — SYS_LINK

> Tables: 1
> Generated: 2026-02-11T10:25:32

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_LINK_ERROR_LIST {
        nvarchar_12 ERROR_KEY PK
        int ERROR_SERIAL_KEY PK
        nvarchar_50 LINK_QUERY_KEY
        nvarchar_25 ERROR_COLUMN
        nvarchar_25 ERROR_ID
        nvarchar_450 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_LINK_ERROR_LIST](../tables/SYS_LINK_ERROR_LIST.md) | 10 |


