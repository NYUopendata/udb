# 「TOOL」 公告資料插入

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    「TOOL」 公告資料插入 {
    int Code
    varchar_12 NOTICE_KEY
    int NOTICE_SERIAL_KEY
    nvarchar_200 NOTICE_TITLE
    nvarchar_200 CONTENT_TITLE
    nvarchar_600 NOTICE_CONTENT
    nvarchar_600 REGARDS
    nvarchar_600 UNIT
    nvarchar_12 NOTICE_GROUP
    varchar_1 ACTIVE
    varchar_19 TRX_DATE
    varchar_12 TRX_USER_KEY
    int TRX_USER_SERIAL_KEY
    varchar_200 FILE_NAME
    }
```


## CREATE VIEW


```sql



CREATE view [dbo].[「Tool」 公告資料插入]
as
select * from HEIP_TEST.[dbo].[SYS_OPENINFO_NOTICE_BOARD]

------公告資料插入
--Insert into HEIP.[dbo].[SYS_OPENINFO_NOTICE_BOARD]
-- (Notice_Key, Notice_Serial_key, Notice_Title
--, Content_Title, Notice_Content, Regards
--, Unit, Notice_Group, Active
--, TRX_Date, TRX_User_Key, TRX_User_Serial_Key
--, File_Name)
--values
-- ( 
-- 取得最新一筆序號
-- REPLICATE('0',3-len((select top(1) NOTICE_KEY+1 from SYS_OPENINFO_NOTICE_BOARD
--  order by NOTICE_KEY desc)))
--  +CONVERT(varchar,(select top(1) NOTICE_KEY+1 from SYS_OPENINFO_NOTICE_BOARD
--  order by NOTICE_KEY desc))
-- '024'
-- , '1', '106年度國立各校財務狀況結果及追蹤辦理情形更新'
-- , '敬啟者，您好：'
 
-- , '
--已更新106年度之財務類1-6.查核國立各校財務狀況結果及追蹤辦理情形-以「校」統計。
--</br>
--可由資訊查詢之財務類國立頁籤進行點選，供使用者參考。
--</br>
--'

-- , '敬祝    順心安康'
-- , '大專校院校務資訊公開平台 敬上', NULL, 'Y'
--   ,Replace(Convert(varchar(30),Getdate(),120),'-','/')
-- , '000000000001', '1'
-- , ''
--  )

  --select *,(
  --select top(1) NOTICE_KEY+1 from SYS_OPENINFO_NOTICE_BOARD
  --order by NOTICE_KEY desc)
  --from SYS_OPENINFO_NOTICE_BOARD
  --select * from SYS_OPENINFO_NOTICE_BOARD

```



