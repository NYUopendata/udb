# SYS_RPT_STUDENT11

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_STUDENT11 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEP_DET_ID
        varchar_12 AGE
        varchar_40 GENDER
        int GRADE
        int COUNT
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
        varchar_12 ISCED_ID
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_STUDENT11] (
    [RPT_KEY] VARCHAR(12) NOT NULL,
    [RPT_SERIAL_KEY] INT NOT NULL,
    [RPT_MST_KEY] VARCHAR(12) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12),
    [DEP_DET_ID] VARCHAR(12),
    [AGE] VARCHAR(12),
    [GENDER] VARCHAR(40),
    [GRADE] INT,
    [COUNT] INT,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    [ISCED_ID] VARCHAR(12),
    CONSTRAINT [PK_SYS_RPT_STUDENT11] PRIMARY KEY ([RPT_KEY], [RPT_SERIAL_KEY], [RPT_MST_KEY])
);
```
