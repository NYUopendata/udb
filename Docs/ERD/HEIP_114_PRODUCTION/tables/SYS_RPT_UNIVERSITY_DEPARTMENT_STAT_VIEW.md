# SYS_RPT_UNIVERSITY_DEPARTMENT_STAT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_UNIVERSITY_DEPARTMENT_STAT_VIEW {
        int YEAR
        nvarchar_12 UKIND
        varchar_800 UNIVERSITY_KIND
        nvarchar_12 UTYPE
        varchar_800 UNIVERSITY_TYPE
        nvarchar_12 UNIVERSITY_ID
        nvarchar_80 UNIVERSITY_NAME
        int D_5_COUNT "NOT NULL"
        varchar_30 D_6_COUNT
        varchar_30 D_7_COUNT
        nvarchar_1 ACTIVE
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_UNIVERSITY_DEPARTMENT_STAT_VIEW] (
    [YEAR] INT,
    [UKIND] NVARCHAR(12),
    [UNIVERSITY_KIND] VARCHAR(800),
    [UTYPE] NVARCHAR(12),
    [UNIVERSITY_TYPE] VARCHAR(800),
    [UNIVERSITY_ID] NVARCHAR(12),
    [UNIVERSITY_NAME] NVARCHAR(80),
    [D_5_COUNT] INT NOT NULL,
    [D_6_COUNT] VARCHAR(30),
    [D_7_COUNT] VARCHAR(30),
    [ACTIVE] NVARCHAR(1)
);
```
