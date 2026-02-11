# UNITWEBADDRESSERROR

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T11:25:22

## Table Schema

```mermaid
erDiagram
    UNITWEBADDRESSERROR {
        int Id "NOT NULL"
        nvarchar_50 UniversityId "NOT NULL"
        nvarchar_150 UniversityName "NOT NULL"
        nvarchar_50 UnitId "NOT NULL"
        nvarchar_150 UnitName "NOT NULL"
        nvarchar_250 WebAddress "NOT NULL"
        nvarchar_50 IsAccess "NOT NULL"
        int year
        nvarchar_10 datasource
        nvarchar_50 reason
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[UNITWEBADDRESSERROR] (
    [Id] INT NOT NULL,
    [UniversityId] NVARCHAR(50) NOT NULL,
    [UniversityName] NVARCHAR(150) NOT NULL,
    [UnitId] NVARCHAR(50) NOT NULL,
    [UnitName] NVARCHAR(150) NOT NULL,
    [WebAddress] NVARCHAR(250) NOT NULL,
    [IsAccess] NVARCHAR(50) NOT NULL,
    [year] INT,
    [datasource] NVARCHAR(10),
    [reason] NVARCHAR(50)
);
```
