# COMPOSITE1_1_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    COMPOSITE1_1_SUM_VIEW {
        int YEAR
        nvarchar_50 SEMESTER
        nvarchar_50 UNIVERSITY_ID
        nvarchar_50 UKIND
        nvarchar_50 UTYPE
        nvarchar_50 DEP_DET_TYPE
        nvarchar_50 D_1_COUNT
        nvarchar_50 D_2_COUNT
        nvarchar_50 D_3_COUNT
        nvarchar_50 D_4_COUNT
        nvarchar_50 D_5_COUNT
        nvarchar_50 D_6_COUNT
        nvarchar_50 D_7_COUNT
        nvarchar_50 ACTIVE
        nvarchar_50 SORTING_CODE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[COMPOSITE1_1_SUM_VIEW] (
    [YEAR] INT,
    [SEMESTER] NVARCHAR(50),
    [UNIVERSITY_ID] NVARCHAR(50),
    [UKIND] NVARCHAR(50),
    [UTYPE] NVARCHAR(50),
    [DEP_DET_TYPE] NVARCHAR(50),
    [D_1_COUNT] NVARCHAR(50),
    [D_2_COUNT] NVARCHAR(50),
    [D_3_COUNT] NVARCHAR(50),
    [D_4_COUNT] NVARCHAR(50),
    [D_5_COUNT] NVARCHAR(50),
    [D_6_COUNT] NVARCHAR(50),
    [D_7_COUNT] NVARCHAR(50),
    [ACTIVE] NVARCHAR(50),
    [SORTING_CODE] NVARCHAR(50)
);
```
