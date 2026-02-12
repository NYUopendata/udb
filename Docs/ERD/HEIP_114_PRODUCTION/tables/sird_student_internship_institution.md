# SIRD_STUDENT_INTERNSHIP_INSTITUTION

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_STUDENT_INTERNSHIP_INSTITUTION {
    int rpt_seq PK
    int serial_number
    varchar_70 id
    int year
    varchar_12 data_source
    varchar_12 university_key
    varchar_12 isced_id
    varchar_100 department_name
    varchar_12 school_system_id
    nvarchar_100 industry
    int count
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_STUDENT_INTERNSHIP_INSTITUTION] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [id] VARCHAR(70) NOT NULL,
    [year] INT NOT NULL,
    [data_source] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(12) NOT NULL,
    [isced_id] VARCHAR(12) NOT NULL,
    [department_name] VARCHAR(100) NOT NULL,
    [school_system_id] VARCHAR(12) NOT NULL,
    [industry] NVARCHAR(100) NOT NULL,
    [count] INT NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_STUDENT_INTERNSHIP_INSTITUTION] PRIMARY KEY ([rpt_seq])
);
```

