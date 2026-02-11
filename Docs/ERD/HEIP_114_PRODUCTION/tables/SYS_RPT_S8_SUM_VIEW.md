# SYS_RPT_S8_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_S8_SUM_VIEW {
        varchar_12 S8_SUM_VIEW_KEY PK
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 DISCIPLINE_ID "NOT NULL"
        varchar_12 CLASS_ID "NOT NULL"
        varchar_12 DEPARTMENT_ID "NOT NULL"
        varchar_12 DEP_DET_TYPE "NOT NULL"
        varchar_12 HEIP_EDU_SYSTEM "NOT NULL"
        varchar_100 HEIP_EDU_SYSTEM_NAME "NOT NULL"
        varchar_12 NATION "NOT NULL"
        varchar_12 DEGREE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        varchar_400 D_8_COUNT
        varchar_400 D_9_COUNT
        varchar_100 D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        int D_19_COUNT
        int D_20_COUNT
        int D_21_COUNT
        int D_22_COUNT
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_S8_SUM_VIEW] (
    [S8_SUM_VIEW_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [DISCIPLINE_ID] VARCHAR(12) NOT NULL,
    [CLASS_ID] VARCHAR(12) NOT NULL,
    [DEPARTMENT_ID] VARCHAR(12) NOT NULL,
    [DEP_DET_TYPE] VARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM] VARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM_NAME] VARCHAR(100) NOT NULL,
    [NATION] VARCHAR(12) NOT NULL,
    [DEGREE] VARCHAR(12),
    [D_1_COUNT] VARCHAR(12),
    [D_2_COUNT] VARCHAR(100),
    [D_3_COUNT] VARCHAR(400),
    [D_4_COUNT] VARCHAR(400),
    [D_5_COUNT] VARCHAR(400),
    [D_6_COUNT] VARCHAR(100),
    [D_7_COUNT] VARCHAR(100),
    [D_8_COUNT] VARCHAR(400),
    [D_9_COUNT] VARCHAR(400),
    [D_10_COUNT] VARCHAR(100),
    [D_11_COUNT] INT,
    [D_12_COUNT] INT,
    [D_13_COUNT] INT,
    [D_14_COUNT] INT,
    [D_15_COUNT] INT,
    [D_16_COUNT] INT,
    [D_17_COUNT] INT,
    [D_18_COUNT] INT,
    [D_19_COUNT] INT,
    [D_20_COUNT] INT,
    [D_21_COUNT] INT,
    [D_22_COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    CONSTRAINT [PK_SYS_RPT_S8_SUM_VIEW] PRIMARY KEY ([S8_SUM_VIEW_KEY])
);
```
