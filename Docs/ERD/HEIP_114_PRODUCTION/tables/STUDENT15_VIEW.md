# STUDENT15_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    STUDENT15_VIEW {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        nvarchar_10 GRADE
        varchar_12 DEP_DET_TYPE "NOT NULL"
        nvarchar_12 HEIP_EDU_SYSTEM "NOT NULL"
        nvarchar_12 HEIP_EDU_SYSTEM_NAME
        varchar_40 GENDER1
        varchar_800 D_1_COUNT "NOT NULL"
        varchar_800 D_2_COUNT "NOT NULL"
        nvarchar_80 D_3_COUNT "NOT NULL"
        varchar_40 D_4_COUNT "NOT NULL"
        int D_5_COUNT
        varchar_800 D_6_COUNT "NOT NULL"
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
        int D_28_COUNT
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[STUDENT15_VIEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [GRADE] NVARCHAR(10),
    [DEP_DET_TYPE] VARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM] NVARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM_NAME] NVARCHAR(12),
    [GENDER1] VARCHAR(40),
    [D_1_COUNT] VARCHAR(800) NOT NULL,
    [D_2_COUNT] VARCHAR(800) NOT NULL,
    [D_3_COUNT] NVARCHAR(80) NOT NULL,
    [D_4_COUNT] VARCHAR(40) NOT NULL,
    [D_5_COUNT] INT,
    [D_6_COUNT] VARCHAR(800) NOT NULL,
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
    [D_28_COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
