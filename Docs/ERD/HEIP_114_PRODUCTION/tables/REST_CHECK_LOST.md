# REST_CHECK_LOST

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    REST_CHECK_LOST {
        nvarchar_50 YEAR
        nvarchar_50 SEMESTER
        nvarchar_50 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        nvarchar_50 DEPARTMENT_ID
        nvarchar_150 DEPARTMENT_NAME
        nvarchar_150 S1_DEPARTMENT_NAME
        nvarchar_50 SYSTEM_NAME
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[REST_CHECK_LOST] (
    [YEAR] NVARCHAR(50),
    [SEMESTER] NVARCHAR(50),
    [UNIVERSITY_ID] NVARCHAR(50),
    [UNIVERSITY_NAME] NVARCHAR(150),
    [DEPARTMENT_ID] NVARCHAR(50),
    [DEPARTMENT_NAME] NVARCHAR(150),
    [S1_DEPARTMENT_NAME] NVARCHAR(150),
    [SYSTEM_NAME] NVARCHAR(50)
);
```
