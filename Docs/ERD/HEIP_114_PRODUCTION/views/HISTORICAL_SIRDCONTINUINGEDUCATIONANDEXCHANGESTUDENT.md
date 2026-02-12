# HISTORICAL_SIRDCONTINUINGEDUCATIONANDEXCHANGESTUDENT

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    HISTORICAL_SIRDCONTINUINGEDUCATIONANDEXCHANGESTUDENT {
    int YEAR
    nvarchar_2 SEMESTER
    varchar_4 UNIVERSITY_KIND
    varchar_8 UNIVERSITY_TYPE
    nvarchar_4 UNIVERSITY_ID
    nvarchar_200 UNIVERSITY_NAME
    nvarchar_12 ISCED_ID
    nvarchar_200 ISCED_NAME
    nvarchar_12 SYSTEM_NAME
    nvarchar_200 AREA
    nvarchar_200 CNAME
    nvarchar_200 ENAME
    nvarchar_6 GENDER_COUNT
    int MALE
    int FEMALE
    }
```


## CREATE VIEW


```sql















CREATE view [dbo].[Historical_SirdContinuingEducationAndExchangeStudent] as


--29606 校庫
select 
 [YEAR]
      ,[SEMESTER]	 
	 ,case when s.UNIVERSITY_KIND='public' then '公立' 
	  when s.UNIVERSITY_KIND='Private' then '私立' 
	  end  
	  AS UNIVERSITY_KIND	
	  
	  ,case when s.UNIVERSITY_TYPE='Reg' then '一般大學' 
	  when s.UNIVERSITY_TYPE='Rel' then '一般大學' --宗教研修學院
	  when s.UNIVERSITY_TYPE='Tech' then '技專校院'	  
	  end  
	  AS UNIVERSITY_TYPE		
	  
	 -- ,case when s.UNIVERSITY_TYPE= CASE WHEN SL1.DATA_NAME = '宗教研修學院' then '一般大學' else SL1.DATA_NAME end AS UNIVERSITY_TYPE

      ,d.[UNIVERSITY_ID]
      ,d.[UNIVERSITY_NAME]
      ,d.[ISCED_ID]
      ,d.[ISCED_NAME]
      --,d.[SYSTEM_ID]
	  ,she.HEIP_EDU_SYSTEM_NAME	  as SYSTEM_NAME
      ,d.[AREA]
      --,[AREA_ID]
      ,d.[CNAME]
      ,d.[ENAME]
      --,d.[EDUCATION]
      ,d.[GENDER_COUNT]
      ,d.[MALE]
      ,d.[FEMALE] 

--select*
 from 
--[140.125.243.88].[OpenInfo_Prod].[dbo].[SirdContinuingEducationAndExchangeStudent] d
[OpenInfo_Prod].[dbo].[SirdContinuingEducationAndExchangeStudent] d
inner join SYS_SYSTEM_DET sd on d.[SYSTEM_ID]=sd.SCHOOL_SYSTEM
inner join SYS_B_UNIVERSITY s on d.UNIVERSITY_ID=s.UNIVERSITY_ID
inner join SYS_HEIP_EDU_SYSTEM she on she.BASIC_EDU_SYSTEM=sd.SCHOOL_SYSTEM

--full outer join SYS_B_UNIVERSITY s on d.UNIVERSITY_ID=s.UNIVERSITY_ID

where 
s.UNIVERSITY_TYPE<>'air'  and YEAR is not null

union all


--5014 技專
select 

 [YEAR]
        ,case when [SEMESTER]='上'then '1'
	  when [SEMESTER]='下' then '2'
	  end
	  as SEMESTER 
	 ,case when s.UNIVERSITY_KIND='public' then '公立' 
	  when s.UNIVERSITY_KIND='Private' then '私立' 
	  end  
	  AS UNIVERSITY_KIND	
	  
	  ,case when s.UNIVERSITY_TYPE='Reg' then '一般大學' 
	  when s.UNIVERSITY_TYPE='Rel' then '一般大學' --宗教研修學院
	  when s.UNIVERSITY_TYPE='Tech' then '技專校院'	  
	  end  
	  AS UNIVERSITY_TYPE		
	  
	 -- ,case when s.UNIVERSITY_TYPE= CASE WHEN SL1.DATA_NAME = '宗教研修學院' then '一般大學' else SL1.DATA_NAME end AS UNIVERSITY_TYPE

      ,d.[UNIVERSITY_ID]
      ,d.[UNIVERSITY_NAME]
      ,d.[ISCED_ID]
      ,d.[ISCED_NAME]
      ,she.HEIP_EDU_SYSTEM_NAME
	  --,sd.SYSTEM_NAME
      ,d.[AREA]
      --,[AREA_ID]
      ,d.[CNAME]
      ,d.[ENAME]
      --,d.[EDUCATION]
      ,d.[GENDER_COUNT]
      ,d.[MALE]
      ,d.[FEMALE] 

--select *
--from [140.125.243.88].[OpenInfo_Prod].[dbo].jc_SirdContinuingEducationAndExchangeStudent d 
from [OpenInfo_Prod].[dbo].jc_SirdContinuingEducationAndExchangeStudent d 

inner join 

(select DISTINCT  university_id,UNIVERSITY_KIND,UNIVERSITY_TYPE from  SYS_B_UNIVERSITY s) s
 on d.university_id=s.university_id


 inner join 

 --'TB8' 不分學制
 (select * from  SYS_SYSTEM_DET where UNIVERSITY_TYPE='Tec' and SCHOOL_SYSTEM<>'TB8' ) sd on d.system_id =sd.SYSTEM_NAME
 
 inner join 
 (select * from  SYS_HEIP_EDU_SYSTEM) she 
 on she.BASIC_EDU_SYSTEM=sd.SCHOOL_SYSTEM
 --where HEIP_EDU_SYSTEM ='Other'


--where  d.UNIVERSITY_ID <>'1036'
--full outer  join SYS_B_UNIVERSITY s on d.university_id=s.university_id
--on d.university_name=s.UNIVERSITY_NAME
where year is not null and sd.SCHOOL_SYSTEM not in ('TNB1','TNB4')


--and  d.UNIVERSITY_NAME like '%清雲%'
--and  system_id  in (select SYSTEM_NAME from SYS_SYSTEM_DET where SCHOOL_SYSTEM not in ('TNB1','TNB4'))
--and s.UNIVERSITY_TYPE<>'air'  

--select * from SYS_B_UNIVERSITY where UNIVERSITY_NAME 

--select university_id,count(*) from SYS_B_UNIVERSITY 
--GROUP BY university_id HAVING COUNT(*) > 1 

















--///------------------舊-------------------------------------------------------///

-- select * from (

-- select  
--  [YEAR]
--      ,[SEMESTER]	 
--	 ,case when s.UNIVERSITY_KIND='public' then '公立' 
--	  when s.UNIVERSITY_KIND='Private' then '私立' 
--	  end  
--	  AS UNIVERSITY_KIND	
	  
--	  ,case when s.UNIVERSITY_TYPE='Reg' then '一般大學' 
--	  when s.UNIVERSITY_TYPE='Rel' then '一般大學' --宗教研修學院
--	  when s.UNIVERSITY_TYPE='Tech' then '技專校院'	  
--	  end  
--	  AS UNIVERSITY_TYPE		
	  
--	 -- ,case when s.UNIVERSITY_TYPE= CASE WHEN SL1.DATA_NAME = '宗教研修學院' then '一般大學' else SL1.DATA_NAME end AS UNIVERSITY_TYPE

--      ,d.[UNIVERSITY_ID]
--      ,d.[UNIVERSITY_NAME]
--      ,d.[ISCED_ID]
--      ,d.[ISCED_NAME]
--      --,d.[SYSTEM_ID]
--	  ,sd.SYSTEM_NAME
--      ,d.[AREA]
--      --,[AREA_ID]
--      ,d.[CNAME]
--      ,d.[ENAME]
--      --,d.[EDUCATION]
--      ,d.[GENDER_COUNT]
--      ,d.[MALE]
--      ,d.[FEMALE] 

-- --select *
-- from 
--[140.125.243.88].[OpenInfo_Prod].[dbo].[SirdContinuingEducationAndExchangeStudent] d
--inner join SYS_SYSTEM_DET sd on d.[SYSTEM_ID]=sd.SCHOOL_SYSTEM
--full outer join SYS_B_UNIVERSITY s on d.UNIVERSITY_ID=s.UNIVERSITY_ID

--where 
--s.UNIVERSITY_TYPE<>'air'  and YEAR is not null

--)f


--order by year 



--select * from [140.125.243.88].[OpenInfo_Prod].[dbo].jc_SirdContinuingEducationAndExchangeStudent d 
--full outer  join SYS_B_UNIVERSITY s on d.university_name=s.UNIVERSITY_NAME
--where system_id  in (select SYSTEM_NAME from SYS_SYSTEM_DET where SCHOOL_SYSTEM not in ('TNB1','TNB4'))
--and s.UNIVERSITY_TYPE<>'air'  



--select  [YEAR]
--      ,[SEMESTER]	 
--	  ,SL.DATA_NAME AS UNIVERSITY_KIND		
--	  , CASE WHEN SL1.DATA_NAME = '宗教研修學院' then '一般大學' else SL1.DATA_NAME end AS UNIVERSITY_TYPE

--      ,[UNIVERSITY_ID]
--      ,[UNIVERSITY_NAME]
--      ,[ISCED_ID]
--      ,[ISCED_NAME]
--      --,[SYSTEM_ID]
--	  ,SYSTEM_NAME
--      ,[AREA]
--      --,[AREA_ID]
--      ,[CNAME]
--      ,[ENAME]
--      --,[EDUCATION]
--      ,[GENDER_COUNT]
--      ,[MALE]
--      ,[FEMALE] 

-- from 
--(
--select
-- [YEAR]
--      ,[SEMESTER]
--	  ,um.BUILD_TYPE as UNIVERSITY_KIND
--	  ,um.UNIVERSITY_TYPE as UNIVERSITY_TYPE
	  
--      ,[UNIVERSITY_ID]
--      ,[UNIVERSITY_NAME]
--      ,[ISCED_ID]
--      ,[ISCED_NAME]
--      ,[SYSTEM_ID]
--	  ,SYSTEM_NAME
--      ,[AREA]
--      ,[AREA_ID]
--      ,[CNAME]
--      ,[ENAME]
--      ,[EDUCATION]
--      ,[GENDER_COUNT]
--      ,[MALE]
--      ,[FEMALE]
--	  , CASE WHEN UM.UNIVERSITY_STATE!='Current' THEN UM.UNIVERSITY_GROUP_KEY ELSE UM.UNIVERSITY_KEY END AS UNIVERSITY_KEY
--	  from 
--(
--select * 
-- from 
--[140.125.243.88].[OpenInfo_Prod].[dbo].[SirdContinuingEducationAndExchangeStudent] d
----JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = AC.RPT_MST_KEY 
----		JOIN SYS_B_UNIVERSITY AS U ON AC.UNIVERSITY_KEY = U.UNIVERSITY_KEY
--		--JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
--		--JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 
--inner join SYS_SYSTEM_DET sd on d.[SYSTEM_ID]=sd.SCHOOL_SYSTEM

--where   d.system_id not in ('TNB1','TNB4') 
--)U
--JOIN SBRD_UNIVERSITY_MTL UM ON U.UNIVERSITY_ID=UM.STAT_UNIVERSITY_ID
--where um.UNIVERSITY_TYPE <>'air'
--)ac
--inner JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(ac.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
--JOIN SSYS_COMBOBOX_LIST AS SL1 ON ac.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE' 


--GO



```



