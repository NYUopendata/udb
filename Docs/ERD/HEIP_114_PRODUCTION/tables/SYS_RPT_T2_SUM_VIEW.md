# SYS_RPT_T2_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_T2_SUM_VIEW {
        varchar_12 T2_SUM_VIEW_KEY PK
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 POSITION "NOT NULL"
        varchar_12 IN_OUT "NOT NULL"
        varchar_1 IS_TAIWAN "NOT NULL"
        varchar_12 D_1_COUNT
        varchar_12 D_2_COUNT
        varchar_150 D_3_COUNT
        varchar_20 D_4_COUNT
        varchar_12 D_5_COUNT
        varchar_12 D_6_COUNT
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
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_T2_SUM_VIEW] (
    [T2_SUM_VIEW_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [POSITION] VARCHAR(12) NOT NULL,
    [IN_OUT] VARCHAR(12) NOT NULL,
    [IS_TAIWAN] VARCHAR(1) NOT NULL,
    [D_1_COUNT] VARCHAR(12),
    [D_2_COUNT] VARCHAR(12),
    [D_3_COUNT] VARCHAR(150),
    [D_4_COUNT] VARCHAR(20),
    [D_5_COUNT] VARCHAR(12),
    [D_6_COUNT] VARCHAR(12),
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
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_T2_SUM_VIEW] PRIMARY KEY ([T2_SUM_VIEW_KEY])
);
```
