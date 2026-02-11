# STUDENT13_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    STUDENT13_VIEW {
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        nvarchar_12 UNIVERSITY_ID "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_12 DEP_DET_TYPE "NOT NULL"
        nvarchar_12 HEIP_EDU_SYSTEM "NOT NULL"
        nvarchar_12 HEIP_EDU_SYSTEM_NAME
        varchar_40 GENDER "NOT NULL"
        varchar_1 ISRACE "NOT NULL"
        varchar_800 D_1_COUNT "NOT NULL"
        varchar_800 D_2_COUNT "NOT NULL"
        nvarchar_80 D_3_COUNT "NOT NULL"
        varchar_100 D_5_COUNT "NOT NULL"
        varchar_40 D_6_COUNT "NOT NULL"
        varchar_800 D_7_COUNT "NOT NULL"
        varchar_14 D_8_COUNT "NOT NULL"
        int D_9_COUNT
        int D_10_COUNT
        varchar_30 D_11_COUNT
        varchar_30 D_12_COUNT
        varchar_30 D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        varchar_30 D_17_COUNT
        varchar_30 D_18_COUNT
        varchar_30 D_19_COUNT
        varchar_30 D_20_COUNT
        varchar_30 D_21_COUNT
        varchar_30 D_22_COUNT
        int D_23_COUNT
        int D_24_COUNT
        int D_25_COUNT
        int D_26_COUNT
        int D_27_COUNT
        varchar_30 D_28_COUNT
        int D_29_COUNT
        int D_30_COUNT
        int D_31_COUNT
        int D_32_COUNT
        varchar_30 D_33_COUNT
        varchar_30 D_34_COUNT
        varchar_30 D_35_COUNT
        int D_36_COUNT
        int D_37_COUNT
        int D_38_COUNT
        varchar_30 D_39_COUNT
        varchar_30 D_40_COUNT
        varchar_30 D_41_COUNT
        varchar_30 D_42_COUNT
        varchar_30 D_43_COUNT
        varchar_30 D_44_COUNT
        int D_45_COUNT
        int D_46_COUNT
        int SORTING_CODE
        varchar_1 ACTIVE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[STUDENT13_VIEW] (
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] NVARCHAR(12) NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [DISCIPLINE_ID] VARCHAR(12),
    [CLASS_ID] VARCHAR(12),
    [DEPARTMENT_ID] VARCHAR(12),
    [DEP_DET_TYPE] VARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM] NVARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM_NAME] NVARCHAR(12),
    [GENDER] VARCHAR(40) NOT NULL,
    [ISRACE] VARCHAR(1) NOT NULL,
    [D_1_COUNT] VARCHAR(800) NOT NULL,
    [D_2_COUNT] VARCHAR(800) NOT NULL,
    [D_3_COUNT] NVARCHAR(80) NOT NULL,
    [D_5_COUNT] VARCHAR(100) NOT NULL,
    [D_6_COUNT] VARCHAR(40) NOT NULL,
    [D_7_COUNT] VARCHAR(800) NOT NULL,
    [D_8_COUNT] VARCHAR(14) NOT NULL,
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
    [D_11_COUNT] VARCHAR(30),
    [D_12_COUNT] VARCHAR(30),
    [D_13_COUNT] VARCHAR(30),
    [D_14_COUNT] INT,
    [D_15_COUNT] INT,
    [D_16_COUNT] INT,
    [D_17_COUNT] VARCHAR(30),
    [D_18_COUNT] VARCHAR(30),
    [D_19_COUNT] VARCHAR(30),
    [D_20_COUNT] VARCHAR(30),
    [D_21_COUNT] VARCHAR(30),
    [D_22_COUNT] VARCHAR(30),
    [D_23_COUNT] INT,
    [D_24_COUNT] INT,
    [D_25_COUNT] INT,
    [D_26_COUNT] INT,
    [D_27_COUNT] INT,
    [D_28_COUNT] VARCHAR(30),
    [D_29_COUNT] INT,
    [D_30_COUNT] INT,
    [D_31_COUNT] INT,
    [D_32_COUNT] INT,
    [D_33_COUNT] VARCHAR(30),
    [D_34_COUNT] VARCHAR(30),
    [D_35_COUNT] VARCHAR(30),
    [D_36_COUNT] INT,
    [D_37_COUNT] INT,
    [D_38_COUNT] INT,
    [D_39_COUNT] VARCHAR(30),
    [D_40_COUNT] VARCHAR(30),
    [D_41_COUNT] VARCHAR(30),
    [D_42_COUNT] VARCHAR(30),
    [D_43_COUNT] VARCHAR(30),
    [D_44_COUNT] VARCHAR(30),
    [D_45_COUNT] INT,
    [D_46_COUNT] INT,
    [SORTING_CODE] INT,
    [ACTIVE] VARCHAR(1) NOT NULL
);
```
