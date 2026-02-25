# 「TOOL」統計訊息公告點閱次數

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    「TOOL」統計訊息公告點閱次數 {
    varchar_400 EVENT_NAME
    varchar_150 NOTICE_TITLE
    int CLICK_COUNT
    varchar_19 TRX_DATE
    }
```


## CREATE VIEW


```sql

  CREATE view [dbo].[「Tool」統計訊息公告點閱次數] as
  select l.EVENT_NAME,s.NOTICE_TITLE,count(s.NOTICE_KEY) as CLICK_COUNT,s.TRX_DATE
   FROM [HEIP_109_PRODUCTION].[dbo].[SYS_DOWNLOAD_LOG] l
   inner join[IP_109_PRODUCTION].[dbo].SYS_B_NOTICE s  on l.EVENT_NAME =s.NOTICE_KEY
     where EVENT_ID='/Home/Notice_Content' and HOST_IP='udb.moe.edu.tw'
	group by l.EVENT_NAME,s.NOTICE_TITLE,s.TRX_DATE

```



