# TOTAL_INDEX_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T11:10:55

## Table Schema

```mermaid
erDiagram
    TOTAL_INDEX_VIEW {
    varchar_800 UNIVERSITY_KIND
    int KIND
    varchar_800 UNIVERSITY_SORT
    nvarchar_12 UNIVERSITY_TYPE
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
