# SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS {
        int rpt_seq PK
        int serial_number "NOT NULL"
        varchar_50 situation_id "NOT NULL"
        varchar_15 internship "NOT NULL"
        decimal_10_2 total_hour "NOT NULL"
        varchar_1 active "NOT NULL"
        varchar_19 trx_date "NOT NULL"
        varchar_12 trx_user "NOT NULL"
        int trx_user_serial_key "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [situation_id] VARCHAR(50) NOT NULL,
    [internship] VARCHAR(15) NOT NULL,
    [total_hour] DECIMAL(10, 2) NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS] PRIMARY KEY ([rpt_seq])
);
```
