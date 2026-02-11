# HEIP_SIRD_DROP_OUT_OF_FACTOR_REPORT_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    HEIP_SIRD_DROP_OUT_OF_FACTOR_REPORT_VIEW {
        varchar_12 DROP_OUT_KEY PK
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 DISCIPLINE_ID "NOT NULL"
        varchar_12 CLASS_ID "NOT NULL"
        varchar_12 DEPARTMENT_ID "NOT NULL"
        varchar_100 DEP_DET_TYPE "NOT NULL"
        varchar_12 HEIP_EDU_SYSTEM "NOT NULL"
        varchar_100 HEIP_EDU_SYSTEM_NAME "NOT NULL"
        varchar_12 GENDER
        varchar_12 ISRACE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        varchar_100 D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        varchar_12 D_11_COUNT
        varchar_12 D_12_COUNT
        varchar_12 D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        varchar_12 D_17_COUNT
        varchar_12 D_18_COUNT
        varchar_12 D_19_COUNT
        varchar_12 D_20_COUNT
        varchar_12 D_21_COUNT
        varchar_12 D_22_COUNT
        int D_23_COUNT
        int D_24_COUNT
        int D_25_COUNT
        varchar_12 D_26_COUNT
        varchar_12 D_27_COUNT
        varchar_12 D_28_COUNT
        varchar_12 D_29_COUNT
        int D_30_COUNT
        int D_31_COUNT
        int D_32_COUNT
        varchar_12 D_33_COUNT
        varchar_12 D_34_COUNT
        varchar_12 D_35_COUNT
        int D_36_COUNT
        int D_37_COUNT
        int D_38_COUNT
        varchar_12 D_39_COUNT
        varchar_12 D_40_COUNT
        varchar_12 D_41_COUNT
        varchar_12 D_42_COUNT
        varchar_12 D_43_COUNT
        varchar_12 D_44_COUNT
        int D_45_COUNT
        int D_46_COUNT
        int SORTING_CODE
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[HEIP_SIRD_DROP_OUT_OF_FACTOR_REPORT_VIEW] (
    [DROP_OUT_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [DISCIPLINE_ID] VARCHAR(12) NOT NULL,
    [CLASS_ID] VARCHAR(12) NOT NULL,
    [DEPARTMENT_ID] VARCHAR(12) NOT NULL,
    [DEP_DET_TYPE] VARCHAR(100) NOT NULL,
    [HEIP_EDU_SYSTEM] VARCHAR(12) NOT NULL,
    [HEIP_EDU_SYSTEM_NAME] VARCHAR(100) NOT NULL,
    [GENDER] VARCHAR(12),
    [ISRACE] VARCHAR(12),
    [D_1_COUNT] VARCHAR(12),
    [D_2_COUNT] VARCHAR(100),
    [D_3_COUNT] VARCHAR(400),
    [D_5_COUNT] VARCHAR(400),
    [D_6_COUNT] VARCHAR(100),
    [D_7_COUNT] VARCHAR(100),
    [D_8_COUNT] VARCHAR(100),
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
    [D_11_COUNT] VARCHAR(12),
    [D_12_COUNT] VARCHAR(12),
    [D_13_COUNT] VARCHAR(12),
    [D_14_COUNT] INT,
    [D_15_COUNT] INT,
    [D_16_COUNT] INT,
    [D_17_COUNT] VARCHAR(12),
    [D_18_COUNT] VARCHAR(12),
    [D_19_COUNT] VARCHAR(12),
    [D_20_COUNT] VARCHAR(12),
    [D_21_COUNT] VARCHAR(12),
    [D_22_COUNT] VARCHAR(12),
    [D_23_COUNT] INT,
    [D_24_COUNT] INT,
    [D_25_COUNT] INT,
    [D_26_COUNT] VARCHAR(12),
    [D_27_COUNT] VARCHAR(12),
    [D_28_COUNT] VARCHAR(12),
    [D_29_COUNT] VARCHAR(12),
    [D_30_COUNT] INT,
    [D_31_COUNT] INT,
    [D_32_COUNT] INT,
    [D_33_COUNT] VARCHAR(12),
    [D_34_COUNT] VARCHAR(12),
    [D_35_COUNT] VARCHAR(12),
    [D_36_COUNT] INT,
    [D_37_COUNT] INT,
    [D_38_COUNT] INT,
    [D_39_COUNT] VARCHAR(12),
    [D_40_COUNT] VARCHAR(12),
    [D_41_COUNT] VARCHAR(12),
    [D_42_COUNT] VARCHAR(12),
    [D_43_COUNT] VARCHAR(12),
    [D_44_COUNT] VARCHAR(12),
    [D_45_COUNT] INT,
    [D_46_COUNT] INT,
    [SORTING_CODE] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_HEIP_SIRD_DROP_OUT_OF_FACTOR_REPORT_VIEW] PRIMARY KEY ([DROP_OUT_KEY])
);
```
