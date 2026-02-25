# UNITWEBADDRESSERROR

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:05:59

## Table Schema

```mermaid
erDiagram
    UNITWEBADDRESSERROR {
    int Id
    nvarchar_50 UniversityId
    nvarchar_150 UniversityName
    nvarchar_50 UnitId
    nvarchar_150 UnitName
    nvarchar_250 WebAddress
    nvarchar_50 IsAccess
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

