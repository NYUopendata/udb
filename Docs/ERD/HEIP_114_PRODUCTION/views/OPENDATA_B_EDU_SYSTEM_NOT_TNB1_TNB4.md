# OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4 {
    varchar_12 SYSTEM_DET_KEY
    varchar_12 SCHOOL_SYSTEM
    char_1 LV
    char_1 DNS
    varchar_40 SYSTEM_NAME
    bigint SEQ
    }
```


## CREATE VIEW


```sql

	
	create view  [dbo].[OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4] as
	SELECT
				SYSTEM_DET_KEY,SCHOOL_SYSTEM,LV,DNS,SYSTEM_NAME
				, ROW_NUMBER() OVER(PARTITION BY LV,DNS ORDER BY SCHOOL_SYSTEM) AS SEQ
				FROM SYS_SYSTEM_DET --where system_type = 'day' 
				WHERE SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')


```



