# CITY_TRANSFER

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    CITY_TRANSFER {
        nchar_10 HEDB_CITY "NOT NULL"
        nchar_10 HEIP_CITY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[CITY_TRANSFER] (
    [HEDB_CITY] NCHAR(10) NOT NULL,
    [HEIP_CITY] NCHAR(10) NOT NULL
);
```
