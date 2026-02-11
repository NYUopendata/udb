# TABPAGE_SUM_VIEW_FORCHART

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    TABPAGE_SUM_VIEW_FORCHART {
        int YEAR
        nvarchar_50 SEMESTER
        nvarchar_50 UKIND
        nvarchar_50 UTYPE
        nvarchar_50 D_1_COUNT
        nvarchar_50 D_10_COUNT
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[TABPAGE_SUM_VIEW_FORCHART] (
    [YEAR] INT,
    [SEMESTER] NVARCHAR(50),
    [UKIND] NVARCHAR(50),
    [UTYPE] NVARCHAR(50),
    [D_1_COUNT] NVARCHAR(50),
    [D_10_COUNT] NVARCHAR(50)
);
```
