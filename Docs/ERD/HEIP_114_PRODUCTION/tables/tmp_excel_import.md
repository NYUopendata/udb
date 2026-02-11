# TMP_EXCEL_IMPORT

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    TMP_EXCEL_IMPORT {
        nvarchar_5 AcademicYear
        nvarchar_10 UnivCode
        nvarchar_200 UnivName
        nvarchar_4 a_id
        nvarchar_20 a_name
        nvarchar_4 di_id
        nvarchar_20 di_name
        nvarchar_12 isced_id
        nvarchar_200 DeptName
        nvarchar_50 Degree
        int Cnt1
        int Cnt2
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[TMP_EXCEL_IMPORT] (
    [AcademicYear] NVARCHAR(5),
    [UnivCode] NVARCHAR(10),
    [UnivName] NVARCHAR(200),
    [a_id] NVARCHAR(4),
    [a_name] NVARCHAR(20),
    [di_id] NVARCHAR(4),
    [di_name] NVARCHAR(20),
    [isced_id] NVARCHAR(12),
    [DeptName] NVARCHAR(200),
    [Degree] NVARCHAR(50),
    [Cnt1] INT,
    [Cnt2] INT
);
```
