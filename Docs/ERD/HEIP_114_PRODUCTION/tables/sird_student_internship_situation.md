# SIRD_STUDENT_INTERNSHIP_SITUATION

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_STUDENT_INTERNSHIP_SITUATION {
        int rpt_seq PK
        int serial_number "NOT NULL"
        varchar_50 id "NOT NULL"
        int year "NOT NULL"
        varchar_12 data_source "NOT NULL"
        varchar_12 university_key "NOT NULL"
        varchar_12 isced_id "NOT NULL"
        nvarchar_150 department_name "NOT NULL"
        varchar_12 school_system_id "NOT NULL"
        varchar_1 active "NOT NULL"
        varchar_19 trx_date "NOT NULL"
        varchar_12 trx_user "NOT NULL"
        int trx_user_serial_key "NOT NULL"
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
