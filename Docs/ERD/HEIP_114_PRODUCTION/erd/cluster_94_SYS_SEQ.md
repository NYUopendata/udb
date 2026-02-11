# ERD Cluster #94 — SYS_SEQ

> Tables: 1
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_SEQ {
        varchar_20 ID PK
        varchar_50 DESCRIPTION
        bigint NOW_VALUE
        int START_VAL
        bigint MAX_VAL
        int ID_LEN
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_SEQ](../tables/SYS_SEQ.md) | 6 |


