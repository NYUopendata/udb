# SYS_RPT_S20_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_S20_SUM_VIEW {
        varchar_12 S20_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        int D_5_COUNT
        int D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        varchar_1 ACTIVE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_S20_SUM_VIEW] (
    [S20_SUM_VIEW_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT,
    [SEMESTER] INT,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [D_1_COUNT] VARCHAR(12),
    [D_2_COUNT] VARCHAR(100),
    [D_3_COUNT] VARCHAR(400),
    [D_4_COUNT] VARCHAR(400),
    [D_5_COUNT] INT,
    [D_6_COUNT] INT,
    [D_7_COUNT] INT,
    [D_8_COUNT] INT,
    [D_9_COUNT] INT,
    [ACTIVE] VARCHAR(1),
    CONSTRAINT [PK_SYS_RPT_S20_SUM_VIEW] PRIMARY KEY ([S20_SUM_VIEW_KEY])
);
```
