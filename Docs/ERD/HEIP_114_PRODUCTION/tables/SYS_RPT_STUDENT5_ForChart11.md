# SYS_RPT_STUDENT5_FORCHART11

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_STUDENT5_FORCHART11 {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        int SORTING_CODE
        varchar_1 TYPE_SORTING "NOT NULL"
        varchar_800 D_6_COUNT "NOT NULL"
        varchar_800 D_7_COUNT "NOT NULL"
        varchar_14 D_8_COUNT "NOT NULL"
        varchar_14 D_9_COUNT "NOT NULL"
        int D_10_COUNT
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_STUDENT5_FORCHART11] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [SORTING_CODE] INT,
    [TYPE_SORTING] VARCHAR(1) NOT NULL,
    [D_6_COUNT] VARCHAR(800) NOT NULL,
    [D_7_COUNT] VARCHAR(800) NOT NULL,
    [D_8_COUNT] VARCHAR(14) NOT NULL,
    [D_9_COUNT] VARCHAR(14) NOT NULL,
    [D_10_COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
