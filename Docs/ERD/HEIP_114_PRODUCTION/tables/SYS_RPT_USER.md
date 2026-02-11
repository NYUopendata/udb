# SYS_RPT_USER

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_USER {
        varchar_12 USER_KEY PK
        int USER_SERIAL_KEY PK
        varchar_40 USER_ID "NOT NULL"
        nvarchar_80 USER_NAME
        varchar_40 JOB_TITLE
        varchar_100 PASSWORD "NOT NULL"
        varchar_100 E_MAIL
        varchar_40 TELEPHONE
        varchar_40 EXTENSION
        varchar_40 IP_ADR
        varchar_40 MOBILE_PHONE
        varchar_1 FIRST_TIME
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_USER] (
    [USER_KEY] VARCHAR(12) NOT NULL,
    [USER_SERIAL_KEY] INT NOT NULL,
    [USER_ID] VARCHAR(40) NOT NULL,
    [USER_NAME] NVARCHAR(80),
    [JOB_TITLE] VARCHAR(40),
    [PASSWORD] VARCHAR(100) NOT NULL,
    [E_MAIL] VARCHAR(100),
    [TELEPHONE] VARCHAR(40),
    [EXTENSION] VARCHAR(40),
    [IP_ADR] VARCHAR(40),
    [MOBILE_PHONE] VARCHAR(40),
    [FIRST_TIME] VARCHAR(1),
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_USER] PRIMARY KEY ([USER_KEY], [USER_SERIAL_KEY])
);
```
