# SYS_SEQ

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T11:25:22

## Table Schema

```mermaid
erDiagram
    SYS_SEQ {
        varchar_20 ID PK
        varchar_50 DESCRIPTION
        bigint NOW_VALUE
        int START_VAL
        bigint MAX_VAL
        int ID_LEN
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_SEQ] (
    [ID] VARCHAR(20) NOT NULL,
    [DESCRIPTION] VARCHAR(50),
    [NOW_VALUE] BIGINT,
    [START_VAL] INT,
    [MAX_VAL] BIGINT,
    [ID_LEN] INT,
    CONSTRAINT [PK_SYS_SEQ] PRIMARY KEY ([ID])
);
```
