# R4_MODIFY

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    R4_MODIFY {
        nvarchar_350 OLD_PROJECT_NAME
        nvarchar_350 NEW_PROJECT_NAME
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[R4_MODIFY] (
    [OLD_PROJECT_NAME] NVARCHAR(350),
    [NEW_PROJECT_NAME] NVARCHAR(350)
);
```
