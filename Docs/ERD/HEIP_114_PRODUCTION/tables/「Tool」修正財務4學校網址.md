# 「TOOL」修正財務4學校網址

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-11T10:28:51

## Table Schema

```mermaid
erDiagram
    「TOOL」修正財務4學校網址 {
        int RPT_SEQ "NOT NULL"
        varchar_12 WEB_ADDRESS_KEY "NOT NULL"
        int WEB_ADDRESS_SERIAL_KEY "NOT NULL"
        int YEAR "NOT NULL"
        varchar_12 DATA_SOURCE "NOT NULL"
        varchar_12 UNIVERSITY_KEY "NOT NULL"
        varchar_500 WEB_ADDRESS "NOT NULL"
        varchar_1 HAVE_DATA "NOT NULL"
        varchar_1 ACTIVE "NOT NULL"
        varchar_19 TRX_DATE "NOT NULL"
        varchar_12 TRX_USER_KEY "NOT NULL"
        int TRX_USER_SERIAL_KEY "NOT NULL"
        varchar_9 UPDATE_TIME "NOT NULL"
    }
```

## CREATE TABLE

```sql
CREATE TABLE [dbo].[「TOOL」修正財務4學校網址] (
    [RPT_SEQ] INT NOT NULL,
    [WEB_ADDRESS_KEY] VARCHAR(12) NOT NULL,
    [WEB_ADDRESS_SERIAL_KEY] INT NOT NULL,
    [YEAR] INT NOT NULL,
    [DATA_SOURCE] VARCHAR(12) NOT NULL,
    [UNIVERSITY_KEY] VARCHAR(12) NOT NULL,
    [WEB_ADDRESS] VARCHAR(500) NOT NULL,
    [HAVE_DATA] VARCHAR(1) NOT NULL,
    [ACTIVE] VARCHAR(1) NOT NULL,
    [TRX_DATE] VARCHAR(19) NOT NULL,
    [TRX_USER_KEY] VARCHAR(12) NOT NULL,
    [TRX_USER_SERIAL_KEY] INT NOT NULL,
    [UPDATE_TIME] VARCHAR(9) NOT NULL
);
```
