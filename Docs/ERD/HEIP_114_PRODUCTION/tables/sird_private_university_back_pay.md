# SIRD_PRIVATE_UNIVERSITY_BACK_PAY

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_PRIVATE_UNIVERSITY_BACK_PAY {
        int rpt_seq PK
        int serial_number "NOT NULL"
        int year "NOT NULL"
        varchar_12 data_source "NOT NULL"
        varchar_12 university_key "NOT NULL"
        varchar_1 back_pay "NOT NULL"
        varchar_19 start_date "NOT NULL"
        varchar_19 last_date "NOT NULL"
        varchar_19 improvement_date "NOT NULL"
        varchar_400 reason "NOT NULL"
        varchar_1 active "NOT NULL"
        varchar_19 trx_date "NOT NULL"
        varchar_12 trx_user "NOT NULL"
        int trx_user_serial_key "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_PRIVATE_UNIVERSITY_BACK_PAY] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [year] INT NOT NULL,
    [data_source] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(12) NOT NULL,
    [back_pay] VARCHAR(1) NOT NULL,
    [start_date] VARCHAR(19) NOT NULL,
    [last_date] VARCHAR(19) NOT NULL,
    [improvement_date] VARCHAR(19) NOT NULL,
    [reason] VARCHAR(400) NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_PRIVATE_UNIVERSITY_BACK_PAY] PRIMARY KEY ([rpt_seq])
);
```
