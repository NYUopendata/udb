# SIRD_REGULAR_COURSE_TEACHING_ALLOCATION

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_REGULAR_COURSE_TEACHING_ALLOCATION {
        int rpt_seq PK
        int serial_number "NOT NULL"
        varchar_50 teacher_course_id "NOT NULL"
        varchar_20 teacher_type "NOT NULL"
        varchar_20 course_type "NOT NULL"
        int allocation "NOT NULL"
        varchar_1 active "NOT NULL"
        varchar_19 trx_date "NOT NULL"
        varchar_12 trx_user "NOT NULL"
        int trx_user_serial_key "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_REGULAR_COURSE_TEACHING_ALLOCATION] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [teacher_course_id] VARCHAR(50) NOT NULL,
    [teacher_type] VARCHAR(20) NOT NULL,
    [course_type] VARCHAR(20) NOT NULL,
    [allocation] INT NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_REGULAR_COURSE_TEACHING_ALLOCATION] PRIMARY KEY ([rpt_seq])
);
```
