# 「TOOL」表冊統計下載數

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    「TOOL」表冊統計下載數 {
    varchar_40 USER_ID
    varchar_400 EVENT_NAME
    int count
    }
```


## CREATE VIEW


```sql



/****** SSMS 中 SelectTopNRows 命令的指令碼  ******/
CREATE view [dbo].[「Tool」表冊統計下載數]as
SELECT  TOP 100 PERCENT
USER_ID, 
EVENT_NAME,
count(*) as count
--[DOWNLOAD_LOG_KEY]
--      ,[DOWNLOAD_LOG_SERIAL_KEY]
--      ,[USER_ID]
--      ,[IP_ADR]
--      ,[RPT_NAME] 
--      ,[ACTIVE]
--      ,[TRX_DATE]
--      ,[TRX_USER_KEY]
--      ,[TRX_USER_SERIAL_KEY]
--      ,[SYSTEM_NAME]
--select *
  FROM [SYS_DOWNLOAD_LOG]
  where SYSTEM_NAME ='OpenInfo' and TRX_DATE between '2021/12/27' and '2022/3/1' and ip_adr<>'140.125.243.105'  and action ='Download' 
group by USER_ID,EVENT_NAME
ORDER BY count DESC

```



