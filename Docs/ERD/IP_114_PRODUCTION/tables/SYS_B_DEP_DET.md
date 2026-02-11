# SYS_B_DEP_DET

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:25:32

## Table Schema

```mermaid
erDiagram
    SYS_B_DEP_DET {
        nvarchar_12 DEP_DET_KEY "NOT NULL"
        int DEP_DET_SERIAL_KEY "NOT NULL"
        nvarchar_12 CUSTOMIEZ_SYSTEM_ID "NOT NULL"
        nvarchar_12 DEPARTMENT_KEY "NOT NULL"
        nvarchar_12 DEP_DET_ID "NOT NULL"
        nvarchar_100 DEP_CLASS_NAME
        nvarchar_100 DEP_DET_NAME
        nvarchar_12 STATUS
        int DEGREE
        int TOTAL_CLASS
        numeric_18_0 MAX_REQUIRED_CREDIT
        numeric_18_0 REQUIRED_CREDIT
        numeric_18_0 MAX_REQUIRED_YEAR
        numeric_18_0 REQUIRED_YEAR
        nvarchar_800 COMMENT
        nvarchar_100 ACTIVE "NOT NULL"
        nvarchar_19 TRX_DATE "NOT NULL"
        nvarchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
        int RPT_SEQ PK
        nvarchar_150 Additional
        nvarchar_20 SchoolSystemType
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_B_DEP_DET] (
    [DEP_DET_KEY] NVARCHAR(12) NOT NULL,
    [DEP_DET_SERIAL_KEY] INT NOT NULL,
    [CUSTOMIEZ_SYSTEM_ID] NVARCHAR(12) NOT NULL,
    [DEPARTMENT_KEY] NVARCHAR(12) NOT NULL,
    [DEP_DET_ID] NVARCHAR(12) NOT NULL,
    [DEP_CLASS_NAME] NVARCHAR(100),
    [DEP_DET_NAME] NVARCHAR(100),
    [STATUS] NVARCHAR(12),
    [DEGREE] INT,
    [TOTAL_CLASS] INT,
    [MAX_REQUIRED_CREDIT] NUMERIC(18, 0),
    [REQUIRED_CREDIT] NUMERIC(18, 0),
    [MAX_REQUIRED_YEAR] NUMERIC(18, 0),
    [REQUIRED_YEAR] NUMERIC(18, 0),
    [COMMENT] NVARCHAR(800),
    [ACTIVE] NVARCHAR(100) NOT NULL,
    [TRX_DATE] NVARCHAR(19) NOT NULL,
    [TRX_USER_KEY] NVARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    [RPT_SEQ] INT NOT NULL,
    [Additional] NVARCHAR(150),
    [SchoolSystemType] NVARCHAR(20),
    CONSTRAINT [PK_SYS_B_DEP_DET] PRIMARY KEY ([RPT_SEQ])
);
```
