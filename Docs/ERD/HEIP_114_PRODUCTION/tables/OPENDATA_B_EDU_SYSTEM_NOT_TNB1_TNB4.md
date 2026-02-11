# OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4 {
        varchar_12 SYSTEM_DET_KEY "NOT NULL"
        varchar_12 SCHOOL_SYSTEM "NOT NULL"
        char_1 LV
        char_1 DNS
        varchar_40 SYSTEM_NAME "NOT NULL"
        bigint SEQ
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4] (
    [SYSTEM_DET_KEY] VARCHAR(12) NOT NULL,
    [SCHOOL_SYSTEM] VARCHAR(12) NOT NULL,
    [LV] CHAR(1),
    [DNS] CHAR(1),
    [SYSTEM_NAME] VARCHAR(40) NOT NULL,
    [SEQ] BIGINT
);
```
