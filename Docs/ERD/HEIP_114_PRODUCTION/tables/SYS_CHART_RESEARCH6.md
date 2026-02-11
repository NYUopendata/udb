# SYS_CHART_RESEARCH6

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_CHART_RESEARCH6 {
        varchar_12 CHART_RESEARCH6_KEY PK
        varchar_12 YEAR "NOT NULL"
        varchar_12 SEMESTER "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 D_1_COUNT
        varchar_12 D_8_COUNT
        varchar_300 D_9_COUNT
        decimal_13_2 D_10_COUNT
        int MONEY_SOURCE
        int SORTING_CODE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_CHART_RESEARCH6] (
    [CHART_RESEARCH6_KEY] VARCHAR(12) NOT NULL,
    [YEAR] VARCHAR(12) NOT NULL,
    [SEMESTER] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [D_1_COUNT] VARCHAR(12),
    [D_8_COUNT] VARCHAR(12),
    [D_9_COUNT] VARCHAR(300),
    [D_10_COUNT] DECIMAL(13, 2),
    [MONEY_SOURCE] INT,
    [SORTING_CODE] INT,
    CONSTRAINT [PK_SYS_CHART_RESEARCH6] PRIMARY KEY ([CHART_RESEARCH6_KEY])
);
```
