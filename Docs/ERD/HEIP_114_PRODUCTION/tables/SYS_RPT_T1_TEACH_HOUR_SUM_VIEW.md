# SYS_RPT_T1_TEACH_HOUR_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_T1_TEACH_HOUR_SUM_VIEW {
        varchar_12 RPT_KEY PK
        int YEAR "NOT NULL"
        int SEMESTER "NOT NULL"
        varchar_12 UNIVERSITY_ID "NOT NULL"
        varchar_12 UKIND "NOT NULL"
        varchar_12 UTYPE "NOT NULL"
        varchar_12 POSITION "NOT NULL"
        varchar_12 TEACH_HOUR "NOT NULL"
        varchar_12 IN_OUT "NOT NULL"
        varchar_1 IS_TAIWAN "NOT NULL"
        varchar_12 D_1_COUNT "NOT NULL"
        varchar_100 D_2_COUNT "NOT NULL"
        varchar_300 D_3_COUNT "NOT NULL"
        varchar_100 D_4_COUNT
        varchar_50 CHT_IN_OUT
        varchar_12 D_5_COUNT
        varchar_12 NATION
        varchar_12 D_6_COUNT
        varchar_12 D_7_COUNT
        varchar_12 D_8_COUNT
        varchar_12 D_9_COUNT
        varchar_12 D_10_COUNT
        varchar_12 D_11_COUNT
        varchar_12 D_12_COUNT
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_T1_TEACH_HOUR_SUM_VIEW] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [YEAR] INT NOT NULL,
    [SEMESTER] INT NOT NULL,
    [UNIVERSITY_ID] VARCHAR(12) NOT NULL,
    [UKIND] VARCHAR(12) NOT NULL,
    [UTYPE] VARCHAR(12) NOT NULL,
    [POSITION] VARCHAR(12) NOT NULL,
    [TEACH_HOUR] VARCHAR(12) NOT NULL,
    [IN_OUT] VARCHAR(12) NOT NULL,
    [IS_TAIWAN] VARCHAR(1) NOT NULL,
    [D_1_COUNT] VARCHAR(12) NOT NULL,
    [D_2_COUNT] VARCHAR(100) NOT NULL,
    [D_3_COUNT] VARCHAR(300) NOT NULL,
    [D_4_COUNT] VARCHAR(100),
    [CHT_IN_OUT] VARCHAR(50),
    [D_5_COUNT] VARCHAR(12),
    [NATION] VARCHAR(12),
    [D_6_COUNT] VARCHAR(12),
    [D_7_COUNT] VARCHAR(12),
    [D_8_COUNT] VARCHAR(12),
    [D_9_COUNT] VARCHAR(12),
    [D_10_COUNT] VARCHAR(12),
    [D_11_COUNT] VARCHAR(12),
    [D_12_COUNT] VARCHAR(12),
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_T1_TEACH_HOUR_SUM_VIEW] PRIMARY KEY ([RPT_KEY])
);
```
