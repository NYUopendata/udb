# TEACHER1_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T10:33:04

## Table Schema

```mermaid
erDiagram
    TEACHER1_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_80 RANK
    nvarchar_400 POSITION
    nvarchar_20 IN_OUT
    nvarchar_20 CHT_IN_OUT
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    nvarchar_200 D_4_COUNT
    varchar_800 D_5_COUNT
    nvarchar_19 D_6_COUNT
    varchar_100 D_7_COUNT
    varchar_800 D_8_COUNT
    nvarchar_12 D_9_COUNT
    nvarchar_400 D_10_COUNT
    nvarchar_400 D_11_COUNT
    nvarchar_400 D_12_COUNT
    nvarchar_400 D_13_COUNT
    nvarchar_400 D_14_COUNT
    nvarchar_400 D_15_COUNT
    nvarchar_400 D_16_COUNT
    nvarchar_400 D_17_COUNT
    int D_18_COUNT
    int D_19_COUNT
    nvarchar_1 ACTIVE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[TEACHER1_VIEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [RANK] VARCHAR(80) NOT NULL,
    [POSITION] NVARCHAR(400),
    [IN_OUT] NVARCHAR(20) NOT NULL,
    [CHT_IN_OUT] NVARCHAR(20) NOT NULL,
    [D_1_COUNT] VARCHAR(800) NOT NULL,
    [D_2_COUNT] VARCHAR(800) NOT NULL,
    [D_3_COUNT] NVARCHAR(80) NOT NULL,
    [D_4_COUNT] NVARCHAR(200) NOT NULL,
    [D_5_COUNT] VARCHAR(800) NOT NULL,
    [D_6_COUNT] NVARCHAR(19),
    [D_7_COUNT] VARCHAR(100) NOT NULL,
    [D_8_COUNT] VARCHAR(800) NOT NULL,
    [D_9_COUNT] NVARCHAR(12),
    [D_10_COUNT] NVARCHAR(400),
    [D_11_COUNT] NVARCHAR(400),
    [D_12_COUNT] NVARCHAR(400),
    [D_13_COUNT] NVARCHAR(400),
    [D_14_COUNT] NVARCHAR(400),
    [D_15_COUNT] NVARCHAR(400),
    [D_16_COUNT] NVARCHAR(400),
    [D_17_COUNT] NVARCHAR(400),
    [D_18_COUNT] INT,
    [D_19_COUNT] INT,
    [ACTIVE] NVARCHAR(1) NOT NULL
);
```
