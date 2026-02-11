# TEST

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T11:25:22

## Table Schema

```mermaid
erDiagram
    TEST {
        nvarchar_150 TEACHER_NAME "NOT NULL"
        nvarchar_150 EXPERTISE "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[TEST] (
    [TEACHER_NAME] NVARCHAR(150) NOT NULL,
    [EXPERTISE] NVARCHAR(150) NOT NULL
);
```
