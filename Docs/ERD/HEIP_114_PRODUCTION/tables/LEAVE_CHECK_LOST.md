# LEAVE_CHECK_LOST

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    LEAVE_CHECK_LOST {
        nvarchar_8 YEAR
        nvarchar_8 SEMESTER
        nvarchar_50 UNIVERSITY_ID
        nvarchar_250 UNIVERSITY_NAME
        nvarchar_50 DEPARTMENT_ID
        nvarchar_250 DEPARTMENT_NAME
        nvarchar_250 S1_DEPARTMENT_NAME
        nvarchar_50 SYSTEM_NAME
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[LEAVE_CHECK_LOST] (
    [YEAR] NVARCHAR(8),
    [SEMESTER] NVARCHAR(8),
    [UNIVERSITY_ID] NVARCHAR(50),
    [UNIVERSITY_NAME] NVARCHAR(250),
    [DEPARTMENT_ID] NVARCHAR(50),
    [DEPARTMENT_NAME] NVARCHAR(250),
    [S1_DEPARTMENT_NAME] NVARCHAR(250),
    [SYSTEM_NAME] NVARCHAR(50)
);
```
