# SIRD_FULL_TEACHER_ARREARS

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_FULL_TEACHER_ARREARS {
        int RptSeq PK
        varchar_12 FullTeacherArrearsKey "NOT NULL"
        int FullTeacherArrearsSerialKey "NOT NULL"
        varchar_12 PeriodKey PK
        varchar_12 DataSource PK
        varchar_12 UniversityKey PK
        varchar_8 DepartmentId PK
        varchar_150 DepartmentName "NOT NULL"
        varchar_150 Name PK
        varchar_1 HasBackPay "NOT NULL"
        varchar_12 Date PK
        varchar_150 Reason "NOT NULL"
        varchar_1 HAVE_DATA "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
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
