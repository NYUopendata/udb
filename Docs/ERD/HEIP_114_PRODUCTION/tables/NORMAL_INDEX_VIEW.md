# NORMAL_INDEX_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    NORMAL_INDEX_VIEW {
        varchar_800 UNIVERSITY_KIND "NOT NULL"
        int KIND
        int SORT
        varchar_16 S_NAME "NOT NULL"
        varchar_800 UNIVERSITY_SORT "NOT NULL"
        int COUNT
        int SEQ "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[NORMAL_INDEX_VIEW] (
    [UNIVERSITY_KIND] VARCHAR(800) NOT NULL,
    [KIND] INT,
    [SORT] INT,
    [S_NAME] VARCHAR(16) NOT NULL,
    [UNIVERSITY_SORT] VARCHAR(800) NOT NULL,
    [COUNT] INT,
    [SEQ] INT NOT NULL
);
```
