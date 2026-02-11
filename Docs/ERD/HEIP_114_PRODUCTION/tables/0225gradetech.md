# 0225GRADETECH

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    0225GRADETECH {
        int year
        nvarchar_50 code
        nvarchar_50 uname
        int count
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[0225GRADETECH] (
    [year] INT,
    [code] NVARCHAR(50),
    [uname] NVARCHAR(50),
    [count] INT
);
```
