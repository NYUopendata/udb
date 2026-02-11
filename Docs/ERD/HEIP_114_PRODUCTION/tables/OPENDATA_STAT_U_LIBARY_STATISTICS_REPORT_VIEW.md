# OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW {
        int YEAR "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 BUILD_TYPE_ID "NOT NULL"
        nvarchar_12 UNIVERSITY_TYPE_ID "NOT NULL"
        varchar_800 BUILD_TYPE_NAME "NOT NULL"
        varchar_800 UNIVERSITY_TYPE_NAME "NOT NULL"
        nvarchar_80 UNIVERSITY_NAME "NOT NULL"
        int D_5_COUNT
        int D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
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
        int D_23_COUNT
        int D_24_COUNT
        int D_25_COUNT
        int D_26_COUNT
        int D_27_COUNT
        varchar_1 ACTIVE "NOT NULL"
        int SORTING_CODE "NOT NULL"
        varchar_12 UNIVERSITY_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW] (
    [YEAR] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_ID] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_TYPE_ID] NVARCHAR(12) NOT NULL,
    [BUILD_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_TYPE_NAME] VARCHAR(800) NOT NULL,
    [UNIVERSITY_NAME] NVARCHAR(80) NOT NULL,
    [D_5_COUNT] INT,
    [D_6_COUNT] INT,
    [D_7_COUNT] INT,
    [D_8_COUNT] INT,
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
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
    [D_23_COUNT] INT,
    [D_24_COUNT] INT,
    [D_25_COUNT] INT,
    [D_26_COUNT] INT,
    [D_27_COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [SORTING_CODE] INT NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL
);
```
