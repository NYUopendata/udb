# SIRD_MEMBER_OF_THE_BOARD_RELATIVES_BY_BLOOD

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SIRD_MEMBER_OF_THE_BOARD_RELATIVES_BY_BLOOD {
    int rpt_seq PK
    int serial_number
    varchar_25 data_source
    int year
    varchar_25 university_key
    int count
    varchar_1 active
    varchar_19 trx_date
    varchar_12 trx_user
    int trx_user_serial_key
    }
```


## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_MEMBER_OF_THE_BOARD_RELATIVES_BY_BLOOD] (
    [rpt_seq] INT NOT NULL,
    [serial_number] INT NOT NULL,
    [data_source] VARCHAR(25) NOT NULL,
    [year] INT NOT NULL,
    [university_key] VARCHAR(25) NOT NULL,
    [count] INT NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    CONSTRAINT [PK_SIRD_MEMBER_OF_THE_BOARD_RELATIVES_BY_BLOOD] PRIMARY KEY ([rpt_seq])
);
```

