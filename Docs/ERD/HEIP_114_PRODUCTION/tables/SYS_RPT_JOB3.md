# SYS_RPT_JOB3

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_JOB3 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_12 DATA_TYPE "NOT NULL"
        varchar_80 UNIT "NOT NULL"
        varchar_80 JOB_TITLE "NOT NULL"
        varchar_80 NAME "NOT NULL"
        varchar_12 GENDER "NOT NULL"
        varchar_80 PHONE
        varchar_80 EXTENSION
        varchar_80 FAX
        varchar_80 EMAIL
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_JOB3] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [RPT_SERIAL_KEY] INT NOT NULL,
    [RPT_MST_KEY] VARCHAR(12) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [DATA_TYPE] VARCHAR(12) NOT NULL,
    [UNIT] VARCHAR(80) NOT NULL,
    [JOB_TITLE] VARCHAR(80) NOT NULL,
    [NAME] VARCHAR(80) NOT NULL,
    [GENDER] VARCHAR(12) NOT NULL,
    [PHONE] VARCHAR(80),
    [EXTENSION] VARCHAR(80),
    [FAX] VARCHAR(80),
    [EMAIL] VARCHAR(80),
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_JOB3] PRIMARY KEY ([RPT_KEY], [RPT_SERIAL_KEY], [RPT_MST_KEY])
);
```
