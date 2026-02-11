# SIRD_PART_TIME_TEACHER_RECRUITMENT

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_PART_TIME_TEACHER_RECRUITMENT {
        int rpt_seq PK
        int serial_number "NOT NULL"
        int year "NOT NULL"
        varchar_12 data_source "NOT NULL"
        varchar_12 university_key "NOT NULL"
        varchar_20 situation "NOT NULL"
        varchar_1 major_job "NOT NULL"
        int count "NOT NULL"
        varchar_1 active "NOT NULL"
        varchar_19 trx_date "NOT NULL"
        varchar_12 trx_user "NOT NULL"
        int trx_user_serial_key "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_PART_TIME_TEACHER_RECRUITMENT] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [year] INT NOT NULL,
    [data_source] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(12) NOT NULL,
    [situation] VARCHAR(20) NOT NULL,
    [major_job] VARCHAR(1) NOT NULL,
    [count] INT NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_PART_TIME_TEACHER_RECRUITMENT] PRIMARY KEY ([rpt_seq])
);
```
