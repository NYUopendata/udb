# 0225GRADETECHDEP_DET

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    0225GRADETECHDEP_DET {
        int year
        nvarchar_50 code
        nvarchar_50 uname
        nvarchar_50 dep_det
        int count
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[0225GRADETECHDEP_DET] (
    [year] INT,
    [code] NVARCHAR(50),
    [uname] NVARCHAR(50),
    [dep_det] NVARCHAR(50),
    [count] INT
);
```
