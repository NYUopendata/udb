# SIRD_PAYMENT_OF_ACADEMIC_RESEARCH

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_PAYMENT_OF_ACADEMIC_RESEARCH {
    int rpt_seq PK
    int serial_number
    varchar_12 period_key
    varchar_12 data_source
    varchar_12 university_key
    varchar_1 adjustment
    varchar_1 payment
    varchar_25 agreement
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_PAYMENT_OF_ACADEMIC_RESEARCH] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [period_key] VARCHAR(12) NOT NULL,
    [data_source] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(12) NOT NULL,
    [adjustment] VARCHAR(1) NOT NULL,
    [payment] VARCHAR(1) NOT NULL,
    [agreement] VARCHAR(25) NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_PAYMENT_OF_ACADEMIC_RESEARCH] PRIMARY KEY ([rpt_seq])
);
```

