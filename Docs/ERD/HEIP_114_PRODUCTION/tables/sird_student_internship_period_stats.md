# SIRD_STUDENT_INTERNSHIP_PERIOD_STATS

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_STUDENT_INTERNSHIP_PERIOD_STATS {
    int rpt_seq PK
    int serial_number
    varchar_50 situation_id
    varchar_20 internship
    varchar_15 gender
    int count
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_STUDENT_INTERNSHIP_PERIOD_STATS] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [situation_id] VARCHAR(50) NOT NULL,
    [internship] VARCHAR(20) NOT NULL,
    [gender] VARCHAR(15) NOT NULL,
    [count] INT NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_STUDENT_INTERNSHIP_PERIOD_STATS] PRIMARY KEY ([rpt_seq])
);
```

