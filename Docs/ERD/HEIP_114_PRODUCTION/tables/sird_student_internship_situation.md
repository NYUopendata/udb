# SIRD_STUDENT_INTERNSHIP_SITUATION

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_STUDENT_INTERNSHIP_SITUATION {
    int rpt_seq PK
    int serial_number
    varchar_50 id
    int year
    varchar_12 data_source
    varchar_12 university_key
    varchar_12 isced_id
    nvarchar_150 department_name
    varchar_12 school_system_id
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_STUDENT_INTERNSHIP_SITUATION] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [id] VARCHAR(50) NOT NULL,
    [year] INT NOT NULL,
    [data_source] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(12) NOT NULL,
    [isced_id] VARCHAR(12) NOT NULL,
    [department_name] NVARCHAR(150) NOT NULL,
    [school_system_id] VARCHAR(12) NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_STUDENT_INTERNSHIP_SITUATION] PRIMARY KEY ([rpt_seq])
);
```

