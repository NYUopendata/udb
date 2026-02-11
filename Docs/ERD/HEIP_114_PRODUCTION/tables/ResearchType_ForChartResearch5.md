# RESEARCHTYPE_FORCHARTRESEARCH5

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    RESEARCHTYPE_FORCHARTRESEARCH5 {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        int D_10_COUNT
        varchar_42 D_9_COUNT "NOT NULL"
        varchar_1 TYPE "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[RESEARCHTYPE_FORCHARTRESEARCH5] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [D_10_COUNT] INT,
    [D_9_COUNT] VARCHAR(42) NOT NULL,
    [TYPE] VARCHAR(1) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
