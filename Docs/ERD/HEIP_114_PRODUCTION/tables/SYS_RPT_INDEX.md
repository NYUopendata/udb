# SYS_RPT_INDEX

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SYS_RPT_INDEX {
    varchar_100 INDEX_TYPE
    varchar_100 UNIVERSITY_KIND
    int KIND
    int SORT
    varchar_200 S_NAME
    varchar_200 UNIVERSITY_SORT
    int COUNT
    int SEQ
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_INDEX] (
    [INDEX_TYPE] VARCHAR(100) NOT NULL,
    [UNIVERSITY_KIND] VARCHAR(100) NOT NULL,
    [KIND] INT NOT NULL,
    [SORT] INT NOT NULL,
    [S_NAME] VARCHAR(200) NOT NULL,
    [UNIVERSITY_SORT] VARCHAR(200),
    [COUNT] INT NOT NULL,
    [SEQ] INT
);
```

