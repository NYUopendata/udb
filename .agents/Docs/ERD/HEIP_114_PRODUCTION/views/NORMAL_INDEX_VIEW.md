# NORMAL_INDEX_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T11:10:55

## Table Schema

```mermaid
erDiagram
    NORMAL_INDEX_VIEW {
    varchar_800 UNIVERSITY_KIND
    int KIND
    int SORT
    varchar_16 S_NAME
    varchar_800 UNIVERSITY_SORT
    int COUNT
    int SEQ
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
