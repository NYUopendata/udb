# 「TOOL」 研究類-狀態資料驗證

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    「TOOL」 研究類-狀態資料驗證 {
        varchar_5 R1_count "NOT NULL"
        varchar_5 R1_check "NOT NULL"
        varchar_5 R2_count "NOT NULL"
        varchar_5 R2_check "NOT NULL"
        varchar_5 R3_count "NOT NULL"
        varchar_5 R3_check "NOT NULL"
        varchar_5 R4_count "NOT NULL"
        varchar_5 R4_check "NOT NULL"
        varchar_5 R5_count "NOT NULL"
        varchar_5 R5_check "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[「TOOL」 研究類-狀態資料驗證] (
    [R1_count] VARCHAR(5) NOT NULL,
    [R1_check] VARCHAR(5) NOT NULL,
    [R2_count] VARCHAR(5) NOT NULL,
    [R2_check] VARCHAR(5) NOT NULL,
    [R3_count] VARCHAR(5) NOT NULL,
    [R3_check] VARCHAR(5) NOT NULL,
    [R4_count] VARCHAR(5) NOT NULL,
    [R4_check] VARCHAR(5) NOT NULL,
    [R5_count] VARCHAR(5) NOT NULL,
    [R5_check] VARCHAR(5) NOT NULL
);
```
