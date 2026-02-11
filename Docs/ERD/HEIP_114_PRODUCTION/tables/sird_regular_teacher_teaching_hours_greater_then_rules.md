# SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES {
        int rpt_seq PK
        int serial_number "NOT NULL"
        varchar_12 period_key "NOT NULL"
        varchar_12 data_source "NOT NULL"
        varchar_12 university_key "NOT NULL"
        varchar_12 isced_id "NOT NULL"
        varchar_150 department_name "NOT NULL"
        varchar_30 class "NOT NULL"
        varchar_2 reasons "NOT NULL"
        int count "NOT NULL"
        varchar_1 active "NOT NULL"
        varchar_19 trx_date "NOT NULL"
        varchar_12 trx_user "NOT NULL"
        int trx_user_serial_key "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [period_key] VARCHAR(12) NOT NULL,
    [data_source] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(12) NOT NULL,
    [isced_id] VARCHAR(12) NOT NULL,
    [department_name] VARCHAR(150) NOT NULL,
    [class] VARCHAR(30) NOT NULL,
    [reasons] VARCHAR(2) NOT NULL,
    [count] INT NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES] PRIMARY KEY ([rpt_seq])
);
```
