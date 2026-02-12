# FIVE_STATE_FORCHART

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T10:33:04

## Table Schema

```mermaid
erDiagram
    FIVE_STATE_FORCHART {
    varchar_80 NEW_DATA_ID
    varchar_80 DATA_ID
    varchar_800 NEW_DATA_NAME
    varchar_800 DATA_NAME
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
