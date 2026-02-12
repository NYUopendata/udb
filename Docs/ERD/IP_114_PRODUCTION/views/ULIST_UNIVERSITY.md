# ULIST_UNIVERSITY

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T17:57:37

## Table Schema

```mermaid
erDiagram
    ULIST_UNIVERSITY {
    nvarchar_12 UNIVERSITY_KEY
    int UNIVERSITY_SERIAL_KEY
    nvarchar_12 RPT_MST_KEY
    nvarchar_12 CUSTOMIEZ_UNIVERSITY_ID
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UNIVERSITY_TYPE
    nvarchar_12 UNIVERSITY_KIND
    nvarchar_12 UNIVERSITY_SORT
    nvarchar_12 IMPORT_TYPE
    nvarchar_80 UNIVERSITY_NAME
    nvarchar_40 SHORT_NAME
    nvarchar_100 ENGLISH_NAME
    nvarchar_100 WEB_ADDRESS
    nvarchar_1800 COMMENT
    nvarchar_1 ACTIVE
    nvarchar_19 TRX_DATE
    nvarchar_12 TRX_USER_KEY
    int TRX_USER_SERIAL_KEY
    int RPT_SEQ
    }
```


## CREATE VIEW


```sql











/****** SSMS 中 SelectTopNRows 命令的指令碼  ******/


CREATE view  [dbo].[ULIST_UNIVERSITY] as
SELECT  [UNIVERSITY_KEY]
      ,[UNIVERSITY_SERIAL_KEY]
      ,[RPT_MST_KEY]
      ,[CUSTOMIEZ_UNIVERSITY_ID]
      ,[UNIVERSITY_ID]
      ,[UNIVERSITY_TYPE]
      ,[UNIVERSITY_KIND]
      ,[UNIVERSITY_SORT]
      ,[IMPORT_TYPE]
      ,[UNIVERSITY_NAME]
      ,[SHORT_NAME]
      ,[ENGLISH_NAME]
      ,[WEB_ADDRESS]
      ,[COMMENT]
      ,u.[ACTIVE]
      ,u.[TRX_DATE]
      ,u.[TRX_USER_KEY]
      ,u.[TRX_USER_SERIAL_KEY]
      ,u.[RPT_SEQ]
  FROM [dbo].[SYS_B_UNIVERSITY] u
  JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
  WHERE P.YEAR=114 AND U.IMPORT_TYPE='SECOND'

```



