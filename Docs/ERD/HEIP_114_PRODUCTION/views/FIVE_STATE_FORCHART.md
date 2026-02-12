# FIVE_STATE_FORCHART

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    FIVE_STATE_FORCHART {
    varchar_80 NEW_DATA_ID
    varchar_80 DATA_ID
    varchar_800 NEW_DATA_NAME
    varchar_800 DATA_NAME
    }
```


## CREATE VIEW


```sql

CREATE VIEW [dbo].[FIVE_STATE_ForChart]
AS
SELECT     CASE WHEN DATA_ID = '1' OR DATA_ID = '2' OR DATA_ID = '9' THEN '1'
				WHEN DATA_ID = '5' OR DATA_ID = '6' OR DATA_ID = '7' THEN '7' ELSE DATA_ID END AS NEW_DATA_ID
				, DATA_ID
				, CASE WHEN DATA_NAME = '北美洲' OR DATA_NAME = '中南美' OR DATA_NAME = '南美' THEN '美洲' 
				  WHEN DATA_NAME = '亞西' OR DATA_NAME = '亞太' OR DATA_NAME = '亞洲' THEN '亞洲' ELSE DATA_NAME END AS NEW_DATA_NAME
				  , DATA_NAME
FROM         dbo.SSYS_COMBOBOX_LIST
WHERE     (DATA_TYPE = 'STATE')


```



