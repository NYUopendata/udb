# GRAUDATEDMASTERANDDOCTORATETHESISDETAIL

> Schema: `dbo` | Type: `BASE TABLE`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    GRAUDATEDMASTERANDDOCTORATETHESISDETAIL {
    int RptSeq PK
    varchar_12 GraudatedThesisDetailKey
    int GraudatedThesisDetailSerialKey
    varchar_12 GraudatedThesisMasterKey
    varchar_80 DataType
    varchar_50 DataItem
    decimal_10_3 Value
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

