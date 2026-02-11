# SIRD_SPIN_OUT_AND_COOPERATIVE_INFO

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_SPIN_OUT_AND_COOPERATIVE_INFO {
        int rpt_seq PK
        int serial_number "NOT NULL"
        int year "NOT NULL"
        varchar_20 id "NOT NULL"
        varchar_12 data_source "NOT NULL"
        varchar_12 university_key "NOT NULL"
        int category "NOT NULL"
        int count "NOT NULL"
        decimal_15_2 investment "NOT NULL"
        decimal_15_2 feedback_fund "NOT NULL"
        varchar_1 active "NOT NULL"
        varchar_19 trx_date "NOT NULL"
        varchar_12 trx_user "NOT NULL"
        int trx_user_serial_key "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_SPIN_OUT_AND_COOPERATIVE_INFO] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [year] INT NOT NULL,
    [id] VARCHAR(20) NOT NULL,
    [data_source] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(12) NOT NULL,
    [category] INT NOT NULL,
    [count] INT NOT NULL,
    [investment] DECIMAL(15, 2) NOT NULL,
    [feedback_fund] DECIMAL(15, 2) NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_SPIN_OUT_AND_COOPERATIVE_INFO] PRIMARY KEY ([rpt_seq])
);
```
