# ULIST_UNIVERSITY_STAT

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:25:32

## Table Schema

```mermaid
erDiagram
    ULIST_UNIVERSITY_STAT {
        nvarchar_12 UNIVERSITY_KIND "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE "NOT NULL"
        nvarchar_12 UNIVERSITY_SORT "NOT NULL"
        int number
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[ULIST_UNIVERSITY_STAT] (
    [UNIVERSITY_KIND] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_SORT] NVARCHAR(12) NOT NULL,
    [number] INT
);
```
