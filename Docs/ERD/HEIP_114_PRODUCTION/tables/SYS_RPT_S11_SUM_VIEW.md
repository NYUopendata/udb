# SYS_RPT_S11_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_S11_SUM_VIEW {
        varchar_12 S11_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 GENDER "NOT NULL"
        varchar_12 DISCIPLINE_ID "NOT NULL"
        varchar_12 CLASS_ID "NOT NULL"
        varchar_12 DEPARTMENT_ID "NOT NULL"
        varchar_20 DEP_DET_TYPE "NOT NULL"
        varchar_12 HEIP_EDU_SYSTEM "NOT NULL"
        nvarchar_20 HEIP_EDU_SYSTEM_NAME "NOT NULL"
        nvarchar_12 D_1_COUNT
        nvarchar_100 D_2_COUNT
        nvarchar_50 D_3_COUNT
        nvarchar_12 D_4_COUNT
        nvarchar_50 D_5_COUNT
        nvarchar_20 D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        varchar_1 ACTIVE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_S11_SUM_VIEW] (
    [S11_SUM_VIEW_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT,
    [SEMESTER] INT,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [GENDER] VARCHAR(12) NOT NULL,
    [DISCIPLINE_ID] VARCHAR(12) NOT NULL,
    [CLASS_ID] VARCHAR(12) NOT NULL,
    [DEPARTMENT_ID] VARCHAR(12) NOT NULL,
    [DEP_DET_TYPE] VARCHAR(20) NOT NULL,
    [HEIP_EDU_SYSTEM] VARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM_NAME] NVARCHAR(20) NOT NULL,
    [D_1_COUNT] NVARCHAR(12),
    [D_2_COUNT] NVARCHAR(100),
    [D_3_COUNT] NVARCHAR(50),
    [D_4_COUNT] NVARCHAR(12),
    [D_5_COUNT] NVARCHAR(50),
    [D_6_COUNT] NVARCHAR(20),
    [D_7_COUNT] INT,
    [D_8_COUNT] INT,
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
    [ACTIVE] VARCHAR(1),
    CONSTRAINT [PK_SYS_RPT_S11_SUM_VIEW] PRIMARY KEY ([S11_SUM_VIEW_KEY])
);
```
