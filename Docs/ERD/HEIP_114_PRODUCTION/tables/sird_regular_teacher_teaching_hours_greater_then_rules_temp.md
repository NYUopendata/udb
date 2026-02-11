# SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES_TEMP

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES_TEMP {
        int year
        tinyint semester
        nvarchar_4 university_id
        nvarchar_100 university_name
        nchar_10 department_type
        nchar_10 department_id
        nvarchar_150 department_name
        nvarchar_100 teacher_name
        nchar_20 contract_rank
        decimal_18_2 basic_hour
        decimal_18_2 actual_hour
        nchar_10 student
        nchar_10 internship
        nchar_10 advisor
        nvarchar_100 other
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES_TEMP] (
    [year] INT,
    [semester] TINYINT,
    [university_id] NVARCHAR(4),
    [university_name] NVARCHAR(100),
    [department_type] NCHAR(10),
    [department_id] NCHAR(10),
    [department_name] NVARCHAR(150),
    [teacher_name] NVARCHAR(100),
    [contract_rank] NCHAR(20),
    [basic_hour] DECIMAL(18, 2),
    [actual_hour] DECIMAL(18, 2),
    [student] NCHAR(10),
    [internship] NCHAR(10),
    [advisor] NCHAR(10),
    [other] NVARCHAR(100)
);
```
