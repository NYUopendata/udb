# TOTAL_INDEX_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    TOTAL_INDEX_VIEW {
        varchar_800 UNIVERSITY_KIND "NOT NULL"
        int KIND
        varchar_800 UNIVERSITY_SORT "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE "NOT NULL"
        int COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[TOTAL_INDEX_VIEW] (
    [UNIVERSITY_KIND] VARCHAR(800) NOT NULL,
    [KIND] INT,
    [UNIVERSITY_SORT] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE] NVARCHAR(12) NOT NULL,
    [COUNT] INT
);
```
