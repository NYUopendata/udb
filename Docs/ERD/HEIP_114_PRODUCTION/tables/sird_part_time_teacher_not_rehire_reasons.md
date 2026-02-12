# SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS {
    int rpt_seq PK
    int serial_number
    int year
    varchar_12 data_source
    varchar_12 university_key
    varchar_20 reasons
    int count
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [year] INT NOT NULL,
    [data_source] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(12) NOT NULL,
    [reasons] VARCHAR(20) NOT NULL,
    [count] INT NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS] PRIMARY KEY ([rpt_seq])
);
```

