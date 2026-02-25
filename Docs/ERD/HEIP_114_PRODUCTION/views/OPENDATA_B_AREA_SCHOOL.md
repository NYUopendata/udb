# OPENDATA_B_AREA_SCHOOL

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_B_AREA_SCHOOL {
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UNIVERSITY_KIND
    nvarchar_12 UNIVERSITY_TYPE
    varchar_120 UNIVERSITY_CHT_NAME
    varchar_800 CITY_NAME
    varchar_80 CITY_ID
    int SORTING_CODE
    bigint SEQ
    varchar_12 UNIVERSITY_KEY
    varchar_25 UNIVERSITY_STATE
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql









/*=========表========================================================


=========來源=======================================================
select * from OPENDATA_B_SBRD_UNIVERSITY_MTL

=========欄位數：-==================================================


=========修改記錄：==================================================
2018/12/03 嘉揚
CASE WHEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY!='N' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_KEY END AS UNIVERSITY_KEY
UNIVERSITY_KEY使用群組學校代碼
WHERE 新增 and UNIVERSITY_ID !='0053'外層使用統計處學校代碼再次去掉高雄科技大學

2018/12/04 宇傑
怡禎發現臺北市沒有臺北科技大學,查詢是顯示到非校本部地區加入UNIVERSITY_TYPE

2018/12/25 宇傑
HEIP_PRODUCTION拿掉高雄3校=>記者會發佈版本

2019/1/3 宇傑
加入Active & university_state

2021/12/24 嘉揚
改為與一覽表提供的SYS_B_UNIVERSITY_AREA校區資料連結
=========View=======================================================*/


CREATE view [dbo].[OPENDATA_B_AREA_SCHOOL] as


select * from (
	SELECT U.UNIVERSITY_ID,U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE,UNIVERSITY_MTL.UNIVERSITY_CHT_NAME
	,SL.DATA_NAME AS CITY_NAME,SL.DATA_ID AS CITY_ID,SL.SORTING_CODE
	, ROW_NUMBER() OVER(PARTITION BY U.UNIVERSITY_NAME ORDER BY U.UNIVERSITY_ID) AS SEQ
	,CASE WHEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY!='N' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,UNIVERSITY_MTL.UNIVERSITY_STATE
	,UNIVERSITY_MTL.ACTIVE
	from OPENDATA_B_SBRD_UNIVERSITY_MTL as UNIVERSITY_MTL
	inner join IP_114_PRODUCTION.dbo.SYS_B_UNIVERSITY AS U ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID
	join IP_114_PRODUCTION.dbo.SYS_B_PERIOD p on u.RPT_MST_KEY=p.PERIOD_KEY
	join IP_114_PRODUCTION.dbo.SYS_B_UNIVERSITY_AREA a on  a.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST SL ON A.COUNTY_ID=SL.DATA_ID AND DATA_TYPE='CITY'
	where UNIVERSITY_MTL.university_state='Current' 
	and u.IMPORT_TYPE='second'
	and UNIVERSITY_MTL.IS_OLD ='N' 
	and UNIVERSITY_MTL.UNIVERSITY_TYPE!='air'
	and a.UNIVERSITY_TYPE=0
	and a.COL_OF_LEETER='Y'
	and p.YEAR=114
	 ) A
	WHERE A.SEQ =1 


```



