# SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES {
    int rpt_seq PK
    int serial_number
    varchar_12 period_key
    varchar_12 data_source
    varchar_12 university_key
    varchar_12 isced_id
    varchar_150 department_name
    varchar_30 class
    varchar_2 reasons
    int count
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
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

