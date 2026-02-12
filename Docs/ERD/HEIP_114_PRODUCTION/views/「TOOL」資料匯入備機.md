# 「TOOL」資料匯入備機

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    「TOOL」資料匯入備機 {
    varchar_12 PRIVATE_ALL_INCOMES_KEY
    int PRIVATE_ALL_INCOMES_SERIAL_KEY
    int YEAR
    varchar_12 YEAR_TYPE
    varchar_12 DATA_SOURCE
    varchar_12 UNIVERSITY_KEY
    varchar_12 INCOMES_TYPE
    decimal_15_5 NT
    decimal_12_4 INCOMES_PERCENT
    varchar_1 HAVE_DATA
    varchar_1 ACTIVE
    varchar_19 TRX_DATE
    varchar_12 TRX_USER_KEY
    int TRX_USER_SERIAL_KEY
    }
```


## CREATE VIEW


```sql


create view [「Tool」資料匯入備機]as
--Insert into [140.125.243.88].HEIP.dbo.ACCOUNTING_PRIVATE_ALL_INCOMES
-- (PRIVATE_ALL_INCOMES_KEY
--,PRIVATE_ALL_INCOMES_SERIAL_KEY
--,YEAR
--,YEAR_TYPE
--,DATA_SOURCE
--,UNIVERSITY_KEY
--,INCOMES_TYPE
--,NT
--,INCOMES_PERCENT
--,HAVE_DATA
--,ACTIVE,TRX_DATE
--,TRX_USER_KEY
--,TRX_USER_SERIAL_KEY )
select
PRIVATE_ALL_INCOMES_KEY
,PRIVATE_ALL_INCOMES_SERIAL_KEY
,YEAR
,YEAR_TYPE
,DATA_SOURCE
,UNIVERSITY_KEY
,INCOMES_TYPE
,NT
,INCOMES_PERCENT
,HAVE_DATA
,ACTIVE,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY 
from ACCOUNTING_PRIVATE_ALL_INCOMES 
where ACTIVE='-' 
```



