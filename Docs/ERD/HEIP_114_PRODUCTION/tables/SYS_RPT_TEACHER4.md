# SYS_RPT_TEACHER4

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_TEACHER4 {
        nvarchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        nvarchar_12 RPT_MST_KEY PK
        nvarchar_12 UNIVERSITY_KEY "NOT NULL"
        nvarchar_1 PAY
        nvarchar_12 ORG "NOT NULL"
        nvarchar_12 GENDER
        int COUNT
        nvarchar_1 ACTIVE "NOT NULL"
        nvarchar_19 TRX_DATE "NOT NULL"
        nvarchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
        nvarchar_12 NATION
        nvarchar_12 STATUS
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_TEACHER4] (
    [RPT_KEY] NVARCHAR(12) NOT NULL,
    [RPT_SERIAL_KEY] INT NOT NULL,
    [RPT_MST_KEY] NVARCHAR(12) NOT NULL,
    [UNIVERSITY_KEY] NVARCHAR(12) NOT NULL,
    [PAY] NVARCHAR(1),
    [ORG] NVARCHAR(12) NOT NULL,
    [GENDER] NVARCHAR(12),
    [COUNT] INT,
    [ACTIVE] NVARCHAR(1) NOT NULL,
    [TRX_DATE] NVARCHAR(19) NOT NULL,
    [TRX_USER_KEY] NVARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    [NATION] NVARCHAR(12),
    [STATUS] NVARCHAR(12),
    CONSTRAINT [PK_SYS_RPT_TEACHER4] PRIMARY KEY ([RPT_KEY], [RPT_SERIAL_KEY], [RPT_MST_KEY])
);
```
