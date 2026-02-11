# GRAUDATEDMASTERANDDOCTORATETHESISMASTER

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    GRAUDATEDMASTERANDDOCTORATETHESISMASTER {
        int RptSeq PK
        varchar_12 GraudatedThesisMasterKey "NOT NULL"
        int GraudatedThesisMasterSerialKey "NOT NULL"
        varchar_12 Year "NOT NULL"
        varchar_12 DataSource "NOT NULL"
        varchar_12 UniversityKey "NOT NULL"
        nvarchar_50 CollegeName "NOT NULL"
        nvarchar_12 DepartmentId "NOT NULL"
        nvarchar_100 DepartmentName "NOT NULL"
        nvarchar_12 EduSystemId "NOT NULL"
        nvarchar_50 Grouping "NOT NULL"
        varchar_1 HAVE_DATA "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[GRAUDATEDMASTERANDDOCTORATETHESISMASTER] (
    [RptSeq] INT NOT NULL,
    [GraudatedThesisMasterKey] VARCHAR(12) NOT NULL,
    [GraudatedThesisMasterSerialKey] INT NOT NULL,
    [Year] VARCHAR(12) NOT NULL,
    [DataSource] VARCHAR(12) NOT NULL,
    [UniversityKey] VARCHAR(12) NOT NULL,
    [CollegeName] NVARCHAR(50) NOT NULL,
    [DepartmentId] NVARCHAR(12) NOT NULL,
    [DepartmentName] NVARCHAR(100) NOT NULL,
    [EduSystemId] NVARCHAR(12) NOT NULL,
    [Grouping] NVARCHAR(50) NOT NULL,
    [HAVE_DATA] VARCHAR(1) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_GRAUDATEDMASTERANDDOCTORATETHESISMASTER] PRIMARY KEY ([RptSeq])
);
```
