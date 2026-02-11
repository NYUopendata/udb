# RESEARCHTYPE_FORCHARTRESEARCH1

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    RESEARCHTYPE_FORCHARTRESEARCH1 {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        varchar_6 D_8_COUNT "NOT NULL"
        varchar_28 D_9_COUNT "NOT NULL"
        int D_10_COUNT
        varchar_1 SORTING_CODE "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[RESEARCHTYPE_FORCHARTRESEARCH1] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [D_8_COUNT] VARCHAR(6) NOT NULL,
    [D_9_COUNT] VARCHAR(28) NOT NULL,
    [D_10_COUNT] INT,
    [SORTING_CODE] VARCHAR(1) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
