# SYS_RPT_T1_SECONDMENT_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_T1_SECONDMENT_SUM_VIEW {
        varchar_12 RPT_KEY PK
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 INOUT "NOT NULL"
        varchar_1 IS_TAIWAN "NOT NULL"
        varchar_12 D_1_COUNT "NOT NULL"
        varchar_100 D_2_COUNT "NOT NULL"
        varchar_300 D_3_COUNT "NOT NULL"
        varchar_12 D_4_COUNT
        varchar_12 D_5_COUNT
        int D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_T1_SECONDMENT_SUM_VIEW] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [INOUT] VARCHAR(12) NOT NULL,
    [IS_TAIWAN] VARCHAR(1) NOT NULL,
    [D_1_COUNT] VARCHAR(12) NOT NULL,
    [D_2_COUNT] VARCHAR(100) NOT NULL,
    [D_3_COUNT] VARCHAR(300) NOT NULL,
    [D_4_COUNT] VARCHAR(12),
    [D_5_COUNT] VARCHAR(12),
    [D_6_COUNT] INT,
    [D_7_COUNT] INT,
    [D_8_COUNT] INT,
    [D_9_COUNT] INT,
    [D_10_COUNT] INT,
    [D_11_COUNT] INT,
    [D_12_COUNT] INT,
    [D_13_COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_T1_SECONDMENT_SUM_VIEW] PRIMARY KEY ([RPT_KEY])
);
```
