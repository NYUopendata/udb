# SYS_RPT_T1_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_T1_SUM_VIEW {
        varchar_12 T1_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        int RANK
        varchar_12 POSITION
        varchar_12 IN_OUT "NOT NULL"
        varchar_12 CHT_IN_OUT
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_100 D_4_COUNT
        varchar_12 D_5_COUNT
        varchar_12 D_6_COUNT
        varchar_100 D_7_COUNT
        varchar_100 D_8_COUNT
        varchar_12 D_9_COUNT
        varchar_300 D_10_COUNT
        varchar_300 D_11_COUNT
        varchar_100 D_12_COUNT
        varchar_100 D_13_COUNT
        varchar_300 D_14_COUNT
        varchar_300 D_15_COUNT
        varchar_300 D_16_COUNT
        varchar_100 D_17_COUNT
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
CREATE TABLE [dbo].[SYS_RPT_T1_SUM_VIEW] (
    [T1_SUM_VIEW_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT,
    [SEMESTER] INT,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [RANK] INT,
    [POSITION] VARCHAR(12),
    [IN_OUT] VARCHAR(12) NOT NULL,
    [CHT_IN_OUT] VARCHAR(12),
    [D_1_COUNT] VARCHAR(12),
    [D_2_COUNT] VARCHAR(100),
    [D_3_COUNT] VARCHAR(300),
    [D_4_COUNT] VARCHAR(100),
    [D_5_COUNT] VARCHAR(12),
    [D_6_COUNT] VARCHAR(12),
    [D_7_COUNT] VARCHAR(100),
    [D_8_COUNT] VARCHAR(100),
    [D_9_COUNT] VARCHAR(12),
    [D_10_COUNT] VARCHAR(300),
    [D_11_COUNT] VARCHAR(300),
    [D_12_COUNT] VARCHAR(100),
    [D_13_COUNT] VARCHAR(100),
    [D_14_COUNT] VARCHAR(300),
    [D_15_COUNT] VARCHAR(300),
    [D_16_COUNT] VARCHAR(300),
    [D_17_COUNT] VARCHAR(100),
    [D_18_COUNT] INT,
    [D_19_COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_T1_SUM_VIEW] PRIMARY KEY ([T1_SUM_VIEW_KEY])
);
```
