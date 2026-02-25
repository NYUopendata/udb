# REPORT_LIST

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    REPORT_LIST {
    varchar_50 REPORT_ID
    varchar_10 STATUS
    int YEAR
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[REPORT_LIST] (
    [REPORT_ID] VARCHAR(50),
    [STATUS] VARCHAR(10),
    [YEAR] INT
);
```

