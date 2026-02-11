# SIRD_INSTITUTIONAL_EVALUATION_LOG

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    SIRD_INSTITUTIONAL_EVALUATION_LOG {
        int rpt_seq "NOT NULL"
        varchar_12 institutional_evaluation_key "NOT NULL"
        int version "NOT NULL"
        int cycle_start "NOT NULL"
        int cycle_end "NOT NULL"
        int cycle_seq "NOT NULL"
        varchar_12 data_source "NOT NULL"
        varchar_12 university_key "NOT NULL"
        nvarchar_64 category "NOT NULL"
        nvarchar_250 value "NOT NULL"
        varchar_1 have_data "NOT NULL"
        varchar_1 active "NOT NULL"
        varchar_19 trx_date "NOT NULL"
        varchar_12 trx_user_key "NOT NULL"
        int trx_user_serial_key "NOT NULL"
        varchar_100 name
        varchar_12 institutional_evaluation_log_key "NOT NULL"
        varchar_10 trx_mode "NOT NULL"
        varchar_50 patch_id "NOT NULL"
        varchar_19 log_trx_date "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[SIRD_INSTITUTIONAL_EVALUATION_LOG] (
    [rpt_seq] INT NOT NULL,
    [institutional_evaluation_key] VARCHAR(12) NOT NULL,
    [version] INT NOT NULL,
    [cycle_start] INT NOT NULL,
    [cycle_end] INT NOT NULL,
    [cycle_seq] INT NOT NULL,
    [data_source] VARCHAR(12) NOT NULL,
    [university_key] VARCHAR(12) NOT NULL,
    [category] NVARCHAR(64) NOT NULL,
    [value] NVARCHAR(250) NOT NULL,
    [have_data] VARCHAR(1) NOT NULL,
    [active] VARCHAR(1) NOT NULL,
    [trx_date] VARCHAR(19) NOT NULL,
    [trx_user_key] VARCHAR(12) NOT NULL,
    [trx_user_serial_key] INT NOT NULL,
    [name] VARCHAR(100),
    [institutional_evaluation_log_key] VARCHAR(12) NOT NULL,
    [trx_mode] VARCHAR(10) NOT NULL,
    [patch_id] VARCHAR(50) NOT NULL,
    [log_trx_date] VARCHAR(19) NOT NULL
);
```
