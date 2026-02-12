# WORK

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T10:33:04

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
