# SYS_RPT_SCHOOL8

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_SCHOOL8 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY "NOT NULL"
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_100 KIND
        varchar_12 TYPE
        varchar_12 GENDER
        int COUNT
        int DOLLAR
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_SCHOOL8] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [RPT_SERIAL_KEY] INT NOT NULL,
    [RPT_MST_KEY] VARCHAR(12) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [KIND] VARCHAR(100),
    [TYPE] VARCHAR(12),
    [GENDER] VARCHAR(12),
    [COUNT] INT,
    [DOLLAR] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_SCHOOL8] PRIMARY KEY ([RPT_KEY], [RPT_SERIAL_KEY])
);
```
