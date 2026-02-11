# ULIST_SEARCH_RESULT

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T11:25:22

## Table Schema

```mermaid
erDiagram
    ULIST_SEARCH_RESULT {
        int Year "NOT NULL"
        nvarchar_12 BuildTypeId "NOT NULL"
        varchar_800 BuildTypeName "NOT NULL"
        nvarchar_12 InstitutionTypeId "NOT NULL"
        varchar_800 institutionTypeName "NOT NULL"
        nvarchar_12 id "NOT NULL"
        nvarchar_12 StatId "NOT NULL"
        nvarchar_80 ChtName "NOT NULL"
        nvarchar_12 CountyId "NOT NULL"
        varchar_800 CountyName "NOT NULL"
        nvarchar_200 Address
        nvarchar_100 WebSite
        nvarchar_40 CollegeName
        nvarchar_12 DepartmentKey "NOT NULL"
        nvarchar_2 board
        nvarchar_35 boardName "NOT NULL"
        nvarchar_3 narrow
        nvarchar_35 narrowName "NOT NULL"
        nvarchar_4 detailed
        nvarchar_35 detailedName "NOT NULL"
        nvarchar_5 moredetailed
        nvarchar_35 moredetailedName "NOT NULL"
        nvarchar_12 IscedId "NOT NULL"
        nvarchar_50 DepartmentName
        nvarchar_250 DepartmentWebSite
        nvarchar_100 EducationSystem
        varchar_12 Degree "NOT NULL"
        int Sorting "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[ULIST_SEARCH_RESULT] (
    [Year] INT NOT NULL,
    [BuildTypeId] NVARCHAR(12) NOT NULL,
    [BuildTypeName] VARCHAR(800) NOT NULL,
    [InstitutionTypeId] NVARCHAR(12) NOT NULL,
    [institutionTypeName] VARCHAR(800) NOT NULL,
    [id] NVARCHAR(12) NOT NULL,
    [StatId] NVARCHAR(12) NOT NULL,
    [ChtName] NVARCHAR(80) NOT NULL,
    [CountyId] NVARCHAR(12) NOT NULL,
    [CountyName] VARCHAR(800) NOT NULL,
    [Address] NVARCHAR(200),
    [WebSite] NVARCHAR(100),
    [CollegeName] NVARCHAR(40),
    [DepartmentKey] NVARCHAR(12) NOT NULL,
    [board] NVARCHAR(2),
    [boardName] NVARCHAR(35) NOT NULL,
    [narrow] NVARCHAR(3),
    [narrowName] NVARCHAR(35) NOT NULL,
    [detailed] NVARCHAR(4),
    [detailedName] NVARCHAR(35) NOT NULL,
    [moredetailed] NVARCHAR(5),
    [moredetailedName] NVARCHAR(35) NOT NULL,
    [IscedId] NVARCHAR(12) NOT NULL,
    [DepartmentName] NVARCHAR(50),
    [DepartmentWebSite] NVARCHAR(250),
    [EducationSystem] NVARCHAR(100),
    [Degree] VARCHAR(12) NOT NULL,
    [Sorting] INT NOT NULL
);
```
