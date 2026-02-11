# SYS_RPT_JOB1

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_JOB1 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DNS
        varchar_12 HIRE_KIND
        varchar_100 JOB_TYPE "NOT NULL"
        varchar_12 GENDER
        int COUNT
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_JOB1] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [RPT_SERIAL_KEY] INT NOT NULL,
    [RPT_MST_KEY] VARCHAR(12) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12),
    [DNS] VARCHAR(12),
    [HIRE_KIND] VARCHAR(12),
    [JOB_TYPE] VARCHAR(100) NOT NULL,
    [GENDER] VARCHAR(12),
    [COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_JOB1] PRIMARY KEY ([RPT_KEY], [RPT_SERIAL_KEY], [RPT_MST_KEY])
);
```
