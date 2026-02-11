# WORK

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    WORK {
        int YEAR
        nvarchar_50 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        int COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[WORK] (
    [YEAR] INT,
    [UNIVERSITY_ID] NVARCHAR(50),
    [UNIVERSITY_NAME] NVARCHAR(150),
    [COUNT] INT
);
```
