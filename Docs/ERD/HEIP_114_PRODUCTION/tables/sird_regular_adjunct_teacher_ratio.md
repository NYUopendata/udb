# SIRD_REGULAR_ADJUNCT_TEACHER_RATIO

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_REGULAR_ADJUNCT_TEACHER_RATIO {
    int rpt_seq PK
    int serial_number
    varchar_50 id
    varchar_25 data_source
    varchar_12 period_key
    varchar_25 university_key
    decimal_10_2 full_time_teacher_teaching_ratio
    decimal_10_2 part_time_teacher_teaching_ratio
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_REGULAR_ADJUNCT_TEACHER_RATIO] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [id] VARCHAR(50) NOT NULL,
    [data_source] VARCHAR(25) NOT NULL,
    [period_key] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(25) NOT NULL,
    [full_time_teacher_teaching_ratio] DECIMAL(10, 2) NOT NULL,
    [part_time_teacher_teaching_ratio] DECIMAL(10, 2) NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO] PRIMARY KEY ([rpt_seq])
);
```

