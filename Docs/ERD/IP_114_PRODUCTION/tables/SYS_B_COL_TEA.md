# SYS_B_COL_TEA

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:25:32

## Table Schema

```mermaid
erDiagram
    SYS_B_COL_TEA {
        nvarchar_12 COL_TEA_KEY "NOT NULL"
        int COL_TEA_SERIAL_KEY "NOT NULL"
        nvarchar_12 COLLEGE_KEY "NOT NULL"
        nvarchar_12 TEACHER_KEY
        nvarchar_12 REGULAR
        nvarchar_1 ACTIVE "NOT NULL"
        nvarchar_19 TRX_DATE "NOT NULL"
        nvarchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
        int RPT_SEQ PK
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_B_COL_TEA] (
    [COL_TEA_KEY] NVARCHAR(12) NOT NULL,
    [COL_TEA_SERIAL_KEY] INT NOT NULL,
    [COLLEGE_KEY] NVARCHAR(12) NOT NULL,
    [TEACHER_KEY] NVARCHAR(12),
    [REGULAR] NVARCHAR(12),
    [ACTIVE] NVARCHAR(1) NOT NULL,
    [TRX_DATE] NVARCHAR(19) NOT NULL,
    [TRX_USER_KEY] NVARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    [RPT_SEQ] INT NOT NULL,
    CONSTRAINT [PK_SYS_B_COL_TEA] PRIMARY KEY ([RPT_SEQ])
);
```
