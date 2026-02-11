# SYS_RPT_T1_OLD_SUM_VIEW

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SYS_RPT_T1_OLD_SUM_VIEW {
        int YEAR "NOT NULL"
        nvarchar_12 UKIND "NOT NULL"
        nvarchar_12 UTYPE "NOT NULL"
        nvarchar_20 三分類
        varchar_12 AREA_ID
        varchar_40 AREA_NAME
        varchar_12 學門代碼
        varchar_40 學門
        varchar_800 D_1_count "NOT NULL"
        varchar_800 D_2_COUNT "NOT NULL"
        varchar_3 D_3_COUNT "NOT NULL"
        int D_4_COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SYS_RPT_T1_OLD_SUM_VIEW] (
    [YEAR] INT NOT NULL,
    [UKIND] NVARCHAR(12) NOT NULL,
    [UTYPE] NVARCHAR(12) NOT NULL,
    [三分類] NVARCHAR(20),
    [AREA_ID] VARCHAR(12),
    [AREA_NAME] VARCHAR(40),
    [學門代碼] VARCHAR(12),
    [學門] VARCHAR(40),
    [D_1_count] VARCHAR(800) NOT NULL,
    [D_2_COUNT] VARCHAR(800) NOT NULL,
    [D_3_COUNT] VARCHAR(3) NOT NULL,
    [D_4_COUNT] INT
);
```
