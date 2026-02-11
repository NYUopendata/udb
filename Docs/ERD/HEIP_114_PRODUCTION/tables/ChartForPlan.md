# CHARTFORPLAN

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    CHARTFORPLAN {
        int YEAR
        int SEMESTER
        nvarchar_50 UTYPE
        nvarchar_50 UKIND
        nvarchar_50 SCHOOL
        int COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[CHARTFORPLAN] (
    [YEAR] INT,
    [SEMESTER] INT,
    [UTYPE] NVARCHAR(50),
    [UKIND] NVARCHAR(50),
    [SCHOOL] NVARCHAR(50),
    [COUNT] INT
);
```
