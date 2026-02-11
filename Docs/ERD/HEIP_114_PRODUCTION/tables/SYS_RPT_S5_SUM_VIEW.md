# SYS_RPT_S5_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_S5_SUM_VIEW {
        varchar_12 S5_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 DISCIPLINE_ID "NOT NULL"
        varchar_12 CLASS_ID "NOT NULL"
        varchar_12 STATIC_LV "NOT NULL"
        varchar_12 FILTER "NOT NULL"
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_300 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        varchar_1 ACTIVE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_S5_SUM_VIEW] (
    [S5_SUM_VIEW_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT,
    [SEMESTER] INT,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [DISCIPLINE_ID] VARCHAR(12) NOT NULL,
    [CLASS_ID] VARCHAR(12) NOT NULL,
    [STATIC_LV] VARCHAR(12) NOT NULL,
    [FILTER] VARCHAR(12) NOT NULL,
    [D_1_COUNT] VARCHAR(12),
    [D_2_COUNT] VARCHAR(100),
    [D_3_COUNT] VARCHAR(300),
    [D_5_COUNT] VARCHAR(300),
    [D_6_COUNT] VARCHAR(100),
    [D_7_COUNT] VARCHAR(100),
    [D_8_COUNT] INT,
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
    [ACTIVE] VARCHAR(1),
    CONSTRAINT [PK_SYS_RPT_S5_SUM_VIEW] PRIMARY KEY ([S5_SUM_VIEW_KEY])
);
```
