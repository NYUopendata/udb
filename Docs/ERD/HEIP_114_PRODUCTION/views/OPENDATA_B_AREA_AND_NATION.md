# OPENDATA_B_AREA_AND_NATION

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_B_AREA_AND_NATION {
    varchar_3 AREA_ID
    varchar_12 AREA_CHT_NAME
    varchar_1 AREA_ENG_NAME
    varchar_12 NATION_ID_ORIGINAL
    varchar_6 NATION_ID
    varchar_100 NATION_CHT_NAME
    varchar_100 NATION_ENG_NAME
    }
```


## CREATE VIEW


```sql


CREATE view [dbo].[OPENDATA_B_AREA_AND_NATION] as


/*=========表=========================================================
基本表 地區&國家 

=========來源=========================================================
select * from OPENDATA_AREA_NATION__REPORT_VIEW

=========欄位數：-===================================================


=========修改記錄：==================================================
2019/11/07 宇傑
建立地區&國家表

=========View=======================================================*/
select 
AREA_ID,
AREA_CHT_NAME,
AREA_ENG_NAME,
NATION_ID as NATION_ID_ORIGINAL,
right('00000000' +NATION_ID,3) as NATION_ID,
NATION_CHT_NAME,
NATION_ENG_NAME
from OPENDATA_AREA_NATION__REPORT_VIEW


```



