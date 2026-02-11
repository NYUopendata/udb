# SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS_TEMP

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS_TEMP {
        int year
        tinyint semester
        nvarchar_4 university_id
        nvarchar_100 university_name
        nchar_10 department_type
        nchar_10 department_id
        nvarchar_150 department_name
        nvarchar_100 teacher_name
        nchar_20 contract_rank
        decimal_18_2 parttime_admin
        decimal_18_2 advisor
        decimal_18_2 teaching_excellence
        decimal_18_2 new_or_seminar
        decimal_18_2 couse
        decimal_18_2 vacation
        decimal_18_2 seconded
        decimal_18_2 other
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS_TEMP] (
    [year] INT,
    [semester] TINYINT,
    [university_id] NVARCHAR(4),
    [university_name] NVARCHAR(100),
    [department_type] NCHAR(10),
    [department_id] NCHAR(10),
    [department_name] NVARCHAR(150),
    [teacher_name] NVARCHAR(100),
    [contract_rank] NCHAR(20),
    [parttime_admin] DECIMAL(18, 2),
    [advisor] DECIMAL(18, 2),
    [teaching_excellence] DECIMAL(18, 2),
    [new_or_seminar] DECIMAL(18, 2),
    [couse] DECIMAL(18, 2),
    [vacation] DECIMAL(18, 2),
    [seconded] DECIMAL(18, 2),
    [other] DECIMAL(18, 2)
);
```
