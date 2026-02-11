# WEB_HIT

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    WEB_HIT {
        nvarchar_550 cs-uri-stem
        nvarchar_50 date
        int Hits
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[WEB_HIT] (
    [cs-uri-stem] NVARCHAR(550),
    [date] NVARCHAR(50),
    [Hits] INT
);
```
