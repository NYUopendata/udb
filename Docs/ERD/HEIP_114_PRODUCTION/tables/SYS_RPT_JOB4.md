# SYS_RPT_JOB4

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_JOB4 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER "NOT NULL"
        varchar_12 UNIVERSITY_KEY
        varchar_12 SERVICE_KIND
        int NormalCOUNT_Y
        int NormalCOUNT_N
        int JobCOUNT_Y
        int JobCOUNT_N
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_JOB4] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [RPT_SERIAL_KEY] INT NOT NULL,
    [RPT_MST_KEY] VARCHAR(12) NOT NULL,
    [SEMESTER] VARCHAR(12) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12),
    [SERVICE_KIND] VARCHAR(12),
    [NormalCOUNT_Y] INT,
    [NormalCOUNT_N] INT,
    [JobCOUNT_Y] INT,
    [JobCOUNT_N] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_JOB4] PRIMARY KEY ([RPT_KEY], [RPT_SERIAL_KEY], [RPT_MST_KEY])
);
```
