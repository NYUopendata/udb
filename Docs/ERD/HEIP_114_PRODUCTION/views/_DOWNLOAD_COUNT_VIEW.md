# _DOWNLOAD_COUNT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    _DOWNLOAD_COUNT_VIEW {
    int count
    varchar_4 reportType
    varchar_4 year
    }
```


## CREATE VIEW


```sql




  CREATE view [dbo].[_DOWNLOAD_COUNT_VIEW] as

 select count(*) as count , '學生' as reportType,'2020' as year
 -- select *
  from  [HEIP_112_PRODUCTION].[dbo].[SYS_DOWNLOAD_LOG]
    where TRX_DATE between '2020/1/1' and '2020/12/31' and event_name like '學%'  --  or event_id like 'Student_%'

	union all 
select count(*) as count ,'教職' as reportType,'2020' as year
 -- select *
  from  [HEIP_112_PRODUCTION].[dbo].[SYS_DOWNLOAD_LOG]
    where TRX_DATE between '2020/1/1' and '2020/12/31' and event_name like '教%' 

	union all
	select count(*) as count ,'研究'as reportType,'2020' as year
 -- select *
  from  [HEIP_112_PRODUCTION].[dbo].[SYS_DOWNLOAD_LOG]
    where TRX_DATE between '2020/1/1' and '2020/12/31' and event_name like '研%'

	union all
	select count(*) as count ,'校務'as reportType,'2020' as year
 -- select *
  from  [HEIP_112_PRODUCTION].[dbo].[SYS_DOWNLOAD_LOG]
    where TRX_DATE between '2020/1/1' and '2020/12/31' and event_name like '校%' 
	union all
	select count(*) as count ,'財務'as reportType,'2020' as year
 -- select *
  from  [HEIP_112_PRODUCTION].[dbo].[SYS_DOWNLOAD_LOG]
    where TRX_DATE between '2020/1/1' and '2020/12/31' and event_name like '財%' 

```



