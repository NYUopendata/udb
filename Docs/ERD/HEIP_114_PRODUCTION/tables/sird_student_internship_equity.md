# SIRD_STUDENT_INTERNSHIP_EQUITY

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_STUDENT_INTERNSHIP_EQUITY {
    int rpt_seq PK
    int serial_number
    varchar_70 internship_id
    varchar_15 equity
    varchar_15 item
    int count
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_STUDENT_INTERNSHIP_EQUITY] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [internship_id] VARCHAR(70) NOT NULL,
    [equity] VARCHAR(15) NOT NULL,
    [item] VARCHAR(15) NOT NULL,
    [count] INT NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_STUDENT_INTERNSHIP_EQUITY] PRIMARY KEY ([rpt_seq])
);
```

