# _DOWNLOAD_COUNT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T10:33:04

## Table Schema

```mermaid
erDiagram
    _DOWNLOAD_COUNT_VIEW {
    int count
    varchar_4 reportType
    varchar_4 year
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[_DOWNLOAD_COUNT_VIEW] (
    [count] INT,
    [reportType] VARCHAR(4) NOT NULL,
    [year] VARCHAR(4) NOT NULL
);
```
