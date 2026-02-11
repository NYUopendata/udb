# SYS_RPT_RESEARCH19

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_RESEARCH19 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        nvarchar_150 TYPE
        nvarchar_150 NAME
        nvarchar_20 UNICODE
        nvarchar_19 B_DATE
        int T1_COUNT
        int T2_COUNT
        int T3_COUNT
        int S1_COUNT
        int S3_COUNT
        int S3
        nvarchar_1 YN_RESEARCH
        nvarchar_1 YN_S_SUBSIDY
        nvarchar_10 SUBSIDY_KIND
        nvarchar_1 YN_SUBSIDY
        nvarchar_150 PROJECT_NAME
        nvarchar_1 YN_STUDY
        nvarchar_1 YN_UNIT
        nvarchar_150 UNIT_NAME
        nvarchar_19 UNIT_B_DATE
        nvarchar_19 UNIT_E_DATE
        nvarchar_1 YN_CONTRACT
        int YN_NTD
        int YN_STOCK
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_RESEARCH19] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [RPT_SERIAL_KEY] INT NOT NULL,
    [RPT_MST_KEY] VARCHAR(12) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [TYPE] NVARCHAR(150),
    [NAME] NVARCHAR(150),
    [UNICODE] NVARCHAR(20),
    [B_DATE] NVARCHAR(19),
    [T1_COUNT] INT,
    [T2_COUNT] INT,
    [T3_COUNT] INT,
    [S1_COUNT] INT,
    [S3_COUNT] INT,
    [S3] INT,
    [YN_RESEARCH] NVARCHAR(1),
    [YN_S_SUBSIDY] NVARCHAR(1),
    [SUBSIDY_KIND] NVARCHAR(10),
    [YN_SUBSIDY] NVARCHAR(1),
    [PROJECT_NAME] NVARCHAR(150),
    [YN_STUDY] NVARCHAR(1),
    [YN_UNIT] NVARCHAR(1),
    [UNIT_NAME] NVARCHAR(150),
    [UNIT_B_DATE] NVARCHAR(19),
    [UNIT_E_DATE] NVARCHAR(19),
    [YN_CONTRACT] NVARCHAR(1),
    [YN_NTD] INT,
    [YN_STOCK] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_RESEARCH19] PRIMARY KEY ([RPT_KEY], [RPT_SERIAL_KEY], [RPT_MST_KEY])
);
```
