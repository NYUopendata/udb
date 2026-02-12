# CITY_TRANSFER

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T11:10:55

## Table Schema

```mermaid
erDiagram
    CITY_TRANSFER {
    nchar_10 HEDB_CITY
    nchar_10 HEIP_CITY
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[CITY_TRANSFER] (
    [HEDB_CITY] NCHAR(10) NOT NULL,
    [HEIP_CITY] NCHAR(10) NOT NULL
);
```
