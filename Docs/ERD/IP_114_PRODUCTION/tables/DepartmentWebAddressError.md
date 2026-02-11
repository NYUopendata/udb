# DEPARTMENTWEBADDRESSERROR

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:25:32

## Table Schema

```mermaid
erDiagram
    DEPARTMENTWEBADDRESSERROR {
        int id "NOT NULL"
        nchar_10 UniversityId "NOT NULL"
        nvarchar_150 UniversiName "NOT NULL"
        nvarchar_10 CollegeId "NOT NULL"
        nvarchar_150 CollegeName "NOT NULL"
        nvarchar_150 DepartmentSourceId "NOT NULL"
        nvarchar_150 DepartmentId "NOT NULL"
        nvarchar_150 DepartmentName "NOT NULL"
        nvarchar_250 WebAddress "NOT NULL"
        nvarchar_50 IsAccess "NOT NULL"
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
