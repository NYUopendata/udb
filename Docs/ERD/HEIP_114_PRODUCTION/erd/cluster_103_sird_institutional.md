# ERD Cluster #103 — sird_institutional

> Tables: 2
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    sird_institutional_evaluation {
        int rpt_seq PK
        varchar_12 institutional_evaluation_key
        int version
        int cycle_start
        int cycle_end
        int cycle_seq
        varchar_12 data_source
        varchar_12 university_key
        nvarchar_64 category
        nvarchar_250 value
        varchar_1 have_data
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user_key
        int trx_user_serial_key
        varchar_100 name
    }

    sird_institutional_evaluation_log {
        int rpt_seq
        varchar_12 institutional_evaluation_key
        int version
        int cycle_start
        int cycle_end
        int cycle_seq
        varchar_12 data_source
        varchar_12 university_key
        nvarchar_64 category
        nvarchar_250 value
        varchar_1 have_data
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user_key
        int trx_user_serial_key
        varchar_100 name
        varchar_12 institutional_evaluation_log_key
        varchar_10 trx_mode
        varchar_50 patch_id
        varchar_19 log_trx_date
    }

    sird_institutional_evaluation }o--|| sird_institutional_evaluation_log : "rpt_seq"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [sird_institutional_evaluation](../tables/sird_institutional_evaluation.md) | 16 |
| 2 | [sird_institutional_evaluation_log](../tables/sird_institutional_evaluation_log.md) | 20 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| sird_institutional_evaluation_log | rpt_seq | sird_institutional_evaluation | inferred_uk |

