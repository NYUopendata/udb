# SYS_RPT_S7_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_S7_SUM_VIEW {
        varchar_12 S7_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 DISCIPLINE_ID "NOT NULL"
        varchar_12 CLASS_ID "NOT NULL"
        varchar_12 DEPARTMENT_ID "NOT NULL"
        int GRADE "NOT NULL"
        varchar_12 STATIC_LV "NOT NULL"
        varchar_12 FILTER "NOT NULL"
        varchar_100 NATION "NOT NULL"
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_300 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_12 D_7_COUNT
        varchar_100 D_8_COUNT
        varchar_100 D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        varchar_1 ACTIVE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_S7_SUM_VIEW] (
    [S7_SUM_VIEW_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT,
    [SEMESTER] INT,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [DISCIPLINE_ID] VARCHAR(12) NOT NULL,
    [CLASS_ID] VARCHAR(12) NOT NULL,
    [DEPARTMENT_ID] VARCHAR(12) NOT NULL,
    [GRADE] INT NOT NULL,
    [STATIC_LV] VARCHAR(12) NOT NULL,
    [FILTER] VARCHAR(12) NOT NULL,
    [NATION] VARCHAR(100) NOT NULL,
    [D_1_COUNT] VARCHAR(12),
    [D_2_COUNT] VARCHAR(100),
    [D_3_COUNT] VARCHAR(300),
    [D_5_COUNT] VARCHAR(300),
    [D_6_COUNT] VARCHAR(100),
    [D_7_COUNT] VARCHAR(12),
    [D_8_COUNT] VARCHAR(100),
    [D_9_COUNT] VARCHAR(100),
    [D_10_COUNT] INT,
    [D_11_COUNT] INT,
    [D_12_COUNT] INT,
    [D_13_COUNT] INT,
    [D_14_COUNT] INT,
    [D_15_COUNT] INT,
    [D_16_COUNT] INT,
    [D_17_COUNT] INT,
    [D_18_COUNT] INT,
    [ACTIVE] VARCHAR(1),
    CONSTRAINT [PK_SYS_RPT_S7_SUM_VIEW] PRIMARY KEY ([S7_SUM_VIEW_KEY])
);
```
