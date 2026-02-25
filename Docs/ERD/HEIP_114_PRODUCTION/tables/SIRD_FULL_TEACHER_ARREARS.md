# SIRD_FULL_TEACHER_ARREARS

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_FULL_TEACHER_ARREARS {
    int RptSeq PK
    varchar_12 FullTeacherArrearsKey
    int FullTeacherArrearsSerialKey
    varchar_12 PeriodKey PK
    varchar_12 DataSource PK
    varchar_12 UniversityKey PK
    varchar_8 DepartmentId PK
    varchar_150 DepartmentName
    varchar_150 Name PK
    varchar_1 HasBackPay
    varchar_12 Date PK
    varchar_150 Reason
    varchar_1 HAVE_DATA
    varchar_1 ACTIVE
    varchar_19 TRX_DATE
    varchar_12 TRX_USER_KEY
    int TRX_USER_SERIAL_KEY
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_FULL_TEACHER_ARREARS] (
    [RptSeq] INT NOT NULL,
    [FullTeacherArrearsKey] VARCHAR(12) NOT NULL,
    [FullTeacherArrearsSerialKey] INT NOT NULL,
    [PeriodKey] VARCHAR(12) NOT NULL,
    [DataSource] VARCHAR(12) NOT NULL,
    [UniversityKey] VARCHAR(12) NOT NULL,
    [DepartmentId] VARCHAR(8) NOT NULL,
    [DepartmentName] VARCHAR(150) NOT NULL,
    [Name] VARCHAR(150) NOT NULL,
    [HasBackPay] VARCHAR(1) NOT NULL,
    [Date] VARCHAR(12) NOT NULL,
    [Reason] VARCHAR(150) NOT NULL,
    [HAVE_DATA] VARCHAR(1) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    CONSTRAINT [PK_SIRD_FULL_TEACHER_ARREARS] PRIMARY KEY ([RptSeq], [PeriodKey], [DataSource], [UniversityKey], [DepartmentId], [Name], [Date])
);
```

