# GRAUDATEDMASTERANDDOCTORATETHESISDETAIL

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    GRAUDATEDMASTERANDDOCTORATETHESISDETAIL {
        int RptSeq PK
        varchar_12 GraudatedThesisDetailKey "NOT NULL"
        int GraudatedThesisDetailSerialKey "NOT NULL"
        varchar_12 GraudatedThesisMasterKey "NOT NULL"
        varchar_80 DataType "NOT NULL"
        varchar_50 DataItem "NOT NULL"
        decimal_10_3 Value "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[GRAUDATEDMASTERANDDOCTORATETHESISDETAIL] (
    [RptSeq] INT NOT NULL,
    [GraudatedThesisDetailKey] VARCHAR(12) NOT NULL,
    [GraudatedThesisDetailSerialKey] INT NOT NULL,
    [GraudatedThesisMasterKey] VARCHAR(12) NOT NULL,
    [DataType] VARCHAR(80) NOT NULL,
    [DataItem] VARCHAR(50) NOT NULL,
    [Value] DECIMAL(10, 3) NOT NULL,
    CONSTRAINT [PK_GRAUDATEDMASTERANDDOCTORATETHESISDETAIL] PRIMARY KEY ([RptSeq])
);
```
