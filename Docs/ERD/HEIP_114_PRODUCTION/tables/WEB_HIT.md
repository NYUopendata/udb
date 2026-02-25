# WEB_HIT

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    WEB_HIT {
    nvarchar_550 cs_uri_stem "cs-uri-stem"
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

