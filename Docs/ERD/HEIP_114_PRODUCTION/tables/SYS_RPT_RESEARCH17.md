# SYS_RPT_RESEARCH17

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_RESEARCH17 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        int A1
        int A2
        int A3
        int B1
        int B2
        int B3
        int C1
        int C2
        int D
        int E1
        int E2
        nvarchar_120 F1
        int F2
        int F3
        int F4
        int F5
        int F6
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_RESEARCH17] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [RPT_SERIAL_KEY] INT NOT NULL,
    [RPT_MST_KEY] VARCHAR(12) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [A1] INT,
    [A2] INT,
    [A3] INT,
    [B1] INT,
    [B2] INT,
    [B3] INT,
    [C1] INT,
    [C2] INT,
    [D] INT,
    [E1] INT,
    [E2] INT,
    [F1] NVARCHAR(120),
    [F2] INT,
    [F3] INT,
    [F4] INT,
    [F5] INT,
    [F6] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SYS_RPT_RESEARCH17] PRIMARY KEY ([RPT_KEY], [RPT_SERIAL_KEY], [RPT_MST_KEY])
);
```
