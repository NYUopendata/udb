# FIVE_STATE_FORCHART

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    FIVE_STATE_FORCHART {
        varchar_80 NEW_DATA_ID "NOT NULL"
        varchar_80 DATA_ID "NOT NULL"
        varchar_800 NEW_DATA_NAME "NOT NULL"
        varchar_800 DATA_NAME "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[FIVE_STATE_FORCHART] (
    [NEW_DATA_ID] VARCHAR(80) NOT NULL,
    [DATA_ID] VARCHAR(80) NOT NULL,
    [NEW_DATA_NAME] VARCHAR(800) NOT NULL,
    [DATA_NAME] VARCHAR(800) NOT NULL
);
```
