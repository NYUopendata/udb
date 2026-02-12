# DEPARTMENTWEBADDRESSERROR

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:05:59

## Table Schema

```mermaid
erDiagram
    DEPARTMENTWEBADDRESSERROR {
    int id
    nchar_10 UniversityId
    nvarchar_150 UniversiName
    nvarchar_10 CollegeId
    nvarchar_150 CollegeName
    nvarchar_150 DepartmentSourceId
    nvarchar_150 DepartmentId
    nvarchar_150 DepartmentName
    nvarchar_250 WebAddress
    nvarchar_50 IsAccess
    int year
    nvarchar_10 datasource
    nvarchar_50 reason
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[DEPARTMENTWEBADDRESSERROR] (
    [id] INT NOT NULL,
    [UniversityId] NCHAR(10) NOT NULL,
    [UniversiName] NVARCHAR(150) NOT NULL,
    [CollegeId] NVARCHAR(10) NOT NULL,
    [CollegeName] NVARCHAR(150) NOT NULL,
    [DepartmentSourceId] NVARCHAR(150) NOT NULL,
    [DepartmentId] NVARCHAR(150) NOT NULL,
    [DepartmentName] NVARCHAR(150) NOT NULL,
    [WebAddress] NVARCHAR(250) NOT NULL,
    [IsAccess] NVARCHAR(50) NOT NULL,
    [year] INT,
    [datasource] NVARCHAR(10),
    [reason] NVARCHAR(50)
);
```

