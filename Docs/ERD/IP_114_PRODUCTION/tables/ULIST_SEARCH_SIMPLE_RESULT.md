# ULIST_SEARCH_SIMPLE_RESULT

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T11:25:22

## Table Schema

```mermaid
erDiagram
    ULIST_SEARCH_SIMPLE_RESULT {
        nvarchar_12 Id "NOT NULL"
        nvarchar_12 StatId "NOT NULL"
        nvarchar_12 BuildTypeId "NOT NULL"
        varchar_800 BuildTypeName "NOT NULL"
        nvarchar_12 InstitutionTypeId "NOT NULL"
        varchar_800 InstitutionTypeName "NOT NULL"
        nvarchar_80 ChtName "NOT NULL"
        nvarchar_100 EngName
        nvarchar_12 CountyId "NOT NULL"
        varchar_800 CountyName "NOT NULL"
        nvarchar_200 ADDRESS
        nvarchar_100 WebSite
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[ULIST_SEARCH_SIMPLE_RESULT] (
    [Id] NVARCHAR(12) NOT NULL,
    [StatId] NVARCHAR(12) NOT NULL,
    [BuildTypeId] NVARCHAR(12) NOT NULL,
    [BuildTypeName] VARCHAR(800) NOT NULL,
    [InstitutionTypeId] NVARCHAR(12) NOT NULL,
    [InstitutionTypeName] VARCHAR(800) NOT NULL,
    [ChtName] NVARCHAR(80) NOT NULL,
    [EngName] NVARCHAR(100),
    [CountyId] NVARCHAR(12) NOT NULL,
    [CountyName] VARCHAR(800) NOT NULL,
    [ADDRESS] NVARCHAR(200),
    [WebSite] NVARCHAR(100)
);
```
