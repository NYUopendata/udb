# OPENDATA_B_EDU_SYSTEM

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T10:33:04

## Table Schema

```mermaid
erDiagram
    OPENDATA_B_EDU_SYSTEM {
    varchar_12 SYSTEM_DET_KEY
    varchar_12 SCHOOL_SYSTEM
    char_1 LV
    char_1 DNS
    varchar_40 SYSTEM_NAME
    bigint SEQ
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_B_EDU_SYSTEM] (
    [SYSTEM_DET_KEY] VARCHAR(12) NOT NULL,
    [SCHOOL_SYSTEM] VARCHAR(12) NOT NULL,
    [LV] CHAR(1),
    [DNS] CHAR(1),
    [SYSTEM_NAME] VARCHAR(40) NOT NULL,
    [SEQ] BIGINT
);
```
