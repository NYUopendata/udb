# SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES {
    int rpt_seq PK
    int serial_number
    varchar_25 info_id
    varchar_15 employees
    int count
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [info_id] VARCHAR(25) NOT NULL,
    [employees] VARCHAR(15) NOT NULL,
    [count] INT NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES] PRIMARY KEY ([rpt_seq])
);
```

