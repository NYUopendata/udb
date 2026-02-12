# HISTORICAL_SIRDSTUDYSITUATIONINTERSCHOLASTIC

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    HISTORICAL_SIRDSTUDYSITUATIONINTERSCHOLASTIC {
    int YEAR
    nvarchar_2 SEMESTER
    varchar_4 UNIVERSITY_KIND
    varchar_8 UNIVERSITY_TYPE
    nvarchar_12 UNIVERSITY_ID
    nvarchar_200 UNIVERSITY_NAME
    nvarchar_12 ISCED_ID
    nvarchar_200 ISCED_NAME
    nvarchar_12 SYSTEM_NAME
    int INTERSCHOLASTIC
    }
```


## CREATE VIEW


```sql













CREATE view [dbo].[Historical_SirdStudySituationInterscholastic] as




--//--校庫--//
--23678
select [YEAR]
      ,[SEMESTER]
	 , UNIVERSITY_KIND		
	  , UNIVERSITY_TYPE
      ,[UNIVERSITY_ID]
      ,[UNIVERSITY_NAME]
      ,[ISCED_ID] 
      ,[ISCED_NAME]
      --,[SYSTEM_ID] 
	  ,SYSTEM_NAME
	  ,sum((case when gender ='Male' then INTERSCHOLASTIC else 0 end)
	+(case when gender ='Female' then INTERSCHOLASTIC else 0 end)) as INTERSCHOLASTIC      

      
	   from 
	   (
select 
 [YEAR]
     , SEMESTER
	 ,case when s.UNIVERSITY_KIND='public' then '公立' 
	  when s.UNIVERSITY_KIND='Private' then '私立' 
	  end  
	  AS UNIVERSITY_KIND	
	  
	  ,case when s.UNIVERSITY_TYPE='Reg' then '一般大學' 
	  when s.UNIVERSITY_TYPE='Rel' then '一般大學' --宗教研修學院
	  when s.UNIVERSITY_TYPE='Tech' then '技專校院'	  
	  end  
	  AS UNIVERSITY_TYPE			  

      ,d.[UNIVERSITY_ID]
      ,d.[UNIVERSITY_NAME]
      ,[ISCED_ID] 
      ,[ISCED_NAME]
      ,[SYSTEM_ID]
	  ,HEIP_EDU_SYSTEM_NAME as SYSTEM_NAME
      ,[GENDER]
      ,[INTERSCHOLASTIC]
      ,[MINOR]
      ,[DOUBLE_MAJOR]
      ,[INTERPRETATION_PROGRAM]


--select *
from 
--[140.125.243.88].OpenInfo_Prod.dbo.SirdStudySituationInterscholasticAndMinor d
OpenInfo_Prod.dbo.SirdStudySituationInterscholasticAndMinor d
inner join SYS_SYSTEM_DET sd on d.[SYSTEM_ID]=sd.SCHOOL_SYSTEM
inner join SYS_B_UNIVERSITY s on d.UNIVERSITY_ID=s.UNIVERSITY_ID
--full outer join SYS_B_UNIVERSITY s on d.UNIVERSITY_ID=s.UNIVERSITY_ID
 inner join  
 (select * from  SYS_HEIP_EDU_SYSTEM) she  on she.BASIC_EDU_SYSTEM=sd.SCHOOL_SYSTEM

where system_id not in ('TNB1','TNB4') and s.UNIVERSITY_TYPE <>'air' and YEAR is not null

) s 

group by [YEAR]
      ,[SEMESTER]
	 , UNIVERSITY_KIND		
	  , UNIVERSITY_TYPE
      ,[UNIVERSITY_ID]
      ,[UNIVERSITY_NAME]
      ,[ISCED_ID] 
      ,[ISCED_NAME]
      --,[SYSTEM_ID] 
	  ,SYSTEM_NAME      
      --,[INTERSCHOLASTIC]
      --,[MINOR]
      --,[DOUBLE_MAJOR]
      --,[INTERPRETATION_PROGRAM]

union all


--//-----技專---------------------------------------------------//--
--9348
select [YEAR]
      ,case when [SEMESTER]='上'then '1'
	  when [SEMESTER]='下' then '2'
	  end
	  as
	  [SEMESTER]

	 , UNIVERSITY_KIND		
	  , UNIVERSITY_TYPE
      ,[UNIVERSITY_ID]
      ,[UNIVERSITY_NAME]
      ,[ISCED_ID] 
      ,[ISCED_NAME]
      ,[SYSTEM_ID] 
	  --,SYSTEM_NAME
	  ,sum((case when gender ='女' then INTERSCHOLASTIC else 0 end)
	+(case when gender ='男' then INTERSCHOLASTIC else 0 end)) as INTERSCHOLASTIC      

      
	   from 
	   (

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

      ,d.[UNIVERSITY_ID]
      ,d.[UNIVERSITY_NAME]
      ,[ISCED_ID] 
      ,[ISCED_NAME]
      ,HEIP_EDU_SYSTEM_NAME as [SYSTEM_ID]
	 -- ,SYSTEM_NAME
      ,[GENDER]
      ,[INTERSCHOLASTIC]
      ,[MINOR]
      ,[DOUBLE_MAJOR]
      ,[INTERPRETATION_PROGRAM]

--select * 
from 
--[140.125.243.88].OpenInfo_Prod.dbo.jc_SirdStudySituationInterscholasticAndMinor d
OpenInfo_Prod.dbo.jc_SirdStudySituationInterscholasticAndMinor d
inner join 
(select DISTINCT  university_id,UNIVERSITY_KIND,UNIVERSITY_TYPE from  SYS_B_UNIVERSITY s) s
on d.university_id=s.UNIVERSITY_ID

 inner join  
 (select * from  SYS_SYSTEM_DET where UNIVERSITY_TYPE='Tec' ) sd on d.system_id =sd.SYSTEM_NAME
 
 inner join 
 (select * from  SYS_HEIP_EDU_SYSTEM) she  on she.BASIC_EDU_SYSTEM=sd.SCHOOL_SYSTEM
  
where year is not null and sd.SCHOOL_SYSTEM not in ('TNB1','TNB4')

) s 

group by [YEAR]
      ,[SEMESTER]
	 , UNIVERSITY_KIND		
	  , UNIVERSITY_TYPE
      ,[UNIVERSITY_ID]
      ,[UNIVERSITY_NAME]
      ,[ISCED_ID] 
      ,[ISCED_NAME]
      ,[SYSTEM_ID] 
	  --,SYSTEM_NAME      
      --,[INTERSCHOLASTIC]
      --,[MINOR]
      --,[DOUBLE_MAJOR]
      --,[INTERPRETATION_PROGRAM]




--///------------------舊-------------------------------------------------------///




--select [YEAR]
--      ,[SEMESTER]
--	 , UNIVERSITY_KIND		
--	  , UNIVERSITY_TYPE
--      ,[UNIVERSITY_ID]
--      ,[UNIVERSITY_NAME]
--      ,[ISCED_ID] 
--      ,[ISCED_NAME]
--      ,[SYSTEM_ID] 
--	  ,SYSTEM_NAME
--	  ,sum((case when gender ='Male' then INTERSCHOLASTIC else 0 end)
--	+(case when gender ='Female' then INTERSCHOLASTIC else 0 end)) as INTERSCHOLASTIC      

      
--	   from 
--	   (
--select 
-- [YEAR]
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

--      ,d.[UNIVERSITY_ID]
--      ,d.[UNIVERSITY_NAME]
--      ,[ISCED_ID] 
--      ,[ISCED_NAME]
--      ,[SYSTEM_ID]
--	  ,SYSTEM_NAME
--      ,[GENDER]
--      ,[INTERSCHOLASTIC]
--      ,[MINOR]
--      ,[DOUBLE_MAJOR]
--      ,[INTERPRETATION_PROGRAM]


--select *
--from 
--[140.125.243.88].OpenInfo_Prod.dbo.SirdStudySituationInterscholasticAndMinor d
--inner join SYS_SYSTEM_DET sd on d.[SYSTEM_ID]=sd.SCHOOL_SYSTEM
--full outer join SYS_B_UNIVERSITY s on d.UNIVERSITY_ID=s.UNIVERSITY_ID

--where system_id not in ('TNB1','TNB4') and s.UNIVERSITY_TYPE <>'air'

--) s 

--group by [YEAR]
--      ,[SEMESTER]
--	 , UNIVERSITY_KIND		
--	  , UNIVERSITY_TYPE
--      ,[UNIVERSITY_ID]
--      ,[UNIVERSITY_NAME]
--      ,[ISCED_ID] 
--      ,[ISCED_NAME]
--      ,[SYSTEM_ID] 
--	  ,SYSTEM_NAME      
--      ,[INTERSCHOLASTIC]
--      ,[MINOR]
--      ,[DOUBLE_MAJOR]
--      ,[INTERPRETATION_PROGRAM]


```



