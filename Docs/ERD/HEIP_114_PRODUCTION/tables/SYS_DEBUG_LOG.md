# SYS_DEBUG_LOG

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_DEBUG_LOG {
        varchar_12 DEBUG_LOG_KEY "NOT NULL"
        int DEBUG_LOG_SERIAL_KEY "NOT NULL"
        varchar_40 USER_ID
        varchar_40 IP_ADR
        varchar_12 ACTION
        varchar_400 RPT_NAME "NOT NULL"
        varchar_1 ACTIVE
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
        nvarchar_12 SYSTEM_NAME
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_DEBUG_LOG] (
    [DEBUG_LOG_KEY] VARCHAR(12) NOT NULL,
    [DEBUG_LOG_SERIAL_KEY] INT NOT NULL,
    [USER_ID] VARCHAR(40),
    [IP_ADR] VARCHAR(40),
    [ACTION] VARCHAR(12),
    [RPT_NAME] VARCHAR(400) NOT NULL,
    [ACTIVE] VARCHAR(1),
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    [SYSTEM_NAME] NVARCHAR(12)
);
```
