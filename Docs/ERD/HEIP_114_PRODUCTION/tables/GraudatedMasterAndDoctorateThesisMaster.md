# GRAUDATEDMASTERANDDOCTORATETHESISMASTER

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    GRAUDATEDMASTERANDDOCTORATETHESISMASTER {
    int RptSeq PK
    varchar_12 GraudatedThesisMasterKey
    int GraudatedThesisMasterSerialKey
    varchar_12 Year
    varchar_12 DataSource
    varchar_12 UniversityKey
    nvarchar_50 CollegeName
    nvarchar_12 DepartmentId
    nvarchar_100 DepartmentName
    nvarchar_12 EduSystemId
    nvarchar_50 Grouping
    varchar_1 HAVE_DATA
    varchar_1 ACTIVE
    varchar_19 TRX_DATE
    varchar_12 TRX_USER_KEY
    int TRX_USER_SERIAL_KEY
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

