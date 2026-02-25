# _SQLVIEW_OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    _SQLVIEW_OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW {
    int YEAR
    varchar_12 RPT_MST_KEY
    varchar_4 BUILD_TYPE_NAME
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_12 UNIVERSITY_TYPE_NAME
    varchar_12 UNIVERSITY_KEY
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    nvarchar_12 SYSTEM_NAME
    nvarchar_12 SYSTEM_ID
    nvarchar_12 NATION_ID
    varchar_100 NATION_CHT_NAME
    varchar_3 AREA_ID
    varchar_12 AREA_CHT_NAME
    varchar_1 ACTIVE
    int SORTING_CODE
    int TOTAL
    int TOTAL_MALE
    int TOTAL_FEMALE
    int FOREIGN_TOTAL
    int FOREIGN_MALE
    int FOREIGN_FEMALE
    int OVERSEA_TOTAL
    int OVERSEA_MALE
    int OVERSEA_FEMALE
    int HK_TOTAL
    int HK_MALE
    int HK_FEMALE
    int CHINA_TOTAL
    int CHINA_MALE
    int CHINA_FEMALE
    }
```


## CREATE VIEW


```sql

Create  VIEW [dbo].[_SQLVIEW_OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW]
AS

/*=========表名=============================================
學3-7.境外學位生數(依身份類別呈現)- 以「校(含學制班別)」統計(每年10月)

=========來源===============================================
select * from STAT_FOREIGN_STUDENT_STATISTICS

=========View===============================================*/

select 
YEAR  --學年度
, RPT_MST_KEY  --學年度KEY
, BUILD_TYPE_NAME  --設立別名稱
, UNIVERSITY_KIND AS BUILD_TYPE_ID  --設立別代碼
, UNIVERSITY_TYPE_ID--學校類別代碼
, UNIVERSITY_TYPE_NAME --學校類別名稱
, UNIVERSITY_KEY   --學校KEY
, UNIVERSITY_ID		--學校代碼
, UNIVERSITY_NAME  --學校名稱
, SYSTEM_NAME	   --學制班別
, SYSTEM_ID        --學制代碼
, sfss_nationID as NATION_ID	--國家代碼
, isnull(NATION_CHT_NAME,NATION_ID) as NATION_CHT_NAME   --國家別
, AREA_ID  --國家ID
, AREA_CHT_NAME    --國家區域別
, ACTIVE		 --Data_Active
, SORTING_CODE	--排序
, sum(Case when IDENTITY_STATUS='境外生' then People_Count else 0 end) as TOTAL  --境外學生總人數
, sum(Case when GENDER='Male' and IDENTITY_STATUS='境外生' then People_Count  else 0 end) as TOTAL_MALE  --境外學生-男
, sum(Case when GENDER='Female' and IDENTITY_STATUS='境外生' then People_Count  else 0 end ) as TOTAL_FEMALE  --境外學生-女

, sum(Case IDENTITY_STATUS when '外國學生' then   People_Count else 0 end )  AS FOREIGN_TOTAL            --外國學生人數-小計
, sum(Case GENDER when 'Male' then Case IDENTITY_STATUS when '外國學生' then People_Count else 0 end 
		          else 0 end) as FOREIGN_MALE --外國學生人數-男 
, sum(Case GENDER when 'Female' then case IDENTITY_STATUS when '外國學生' then   People_Count else 0 end
                  ELSE 0 END) AS FOREIGN_FEMALE --外國學生人數-女

, sum(case IDENTITY_STATUS when '僑生' then   People_Count else 0 end )  AS OVERSEA_TOTAL            --僑生學生人數-小計
, sum(Case GENDER when 'Male' then Case IDENTITY_STATUS when '僑生' then   People_Count else 0 end 
		          else 0 end) as OVERSEA_MALE --僑生人數-男 
, sum(Case GENDER when 'Female' then case IDENTITY_STATUS when '僑生' then   People_Count else 0 end
                  ELSE 0 END) AS OVERSEA_FEMALE --僑生人數-女

 , sum(Case IDENTITY_STATUS when '港澳生' then   People_Count else 0 end)  AS HK_TOTAL            --港澳生學生人數-小計
, sum(Case GENDER when 'Male' then Case IDENTITY_STATUS when '港澳生' then   People_Count else 0 end 
		          else 0 end) as HK_MALE --港澳生人數-男 
, sum(Case GENDER when 'Female' then case IDENTITY_STATUS when '港澳生' then   People_Count else 0 end
                  ELSE 0 END) AS HK_FEMALE --港澳生人數-女

, sum(Case IDENTITY_STATUS when '大陸地區來臺學生' then   People_Count else 0 end )   AS CHINA_TOTAL            --港澳生學生人數-小計
, sum(Case GENDER when 'Male' then Case IDENTITY_STATUS when '大陸地區來臺學生' then   People_Count else 0 end 
		          else 0 end) as CHINA_MALE --港澳生人數-男 
, sum(Case GENDER when 'Female' then case IDENTITY_STATUS when '大陸地區來臺學生' then   People_Count else 0 end
                  ELSE 0 END) AS CHINA_FEMALE --港澳生人數-女


 from (
SELECT rm.YEAR --as '學年度'
, RM.RPT_MST_KEY	--學年度KEY
,CASE WHEN UM.UNIVERSITY_STATE!='Current' THEN UM.UNIVERSITY_GROUP_KEY ELSE UM.UNIVERSITY_KEY END AS UNIVERSITY_KEY
, u.UNIVERSITY_KIND --設立別代碼
, case upper(u.UNIVERSITY_KIND) when 'PUBLIC' then '公立' 
                                 when 'PRIVATE' then '私立' end as BUILD_TYPE_NAME --設立別名稱
,U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
, case (u.UNIVERSITY_TYPE) when 'Tech' then '技專校院'
                           when 'Reg'  then '一般大學'
						      when 'Rel'  then '宗教研修學院' end as UNIVERSITY_TYPE_NAME --學校類別
, rm.SEMESTER --as '學期'
, u.UNIVERSITY_ID --as '學校代碼'
, u.UNIVERSITY_NAME --as '學校名稱'
, syst.SYSTEM_NAME --as '學制班別'
, NATION.NATION_CHT_NAME --AS '國家別'
, NATION.AREA_CHT_NAME --as '國家區域別'
, NATION.AREA_ID  --國家ID
, sfss.DEPARTMENT_ID-- as '系所代碼'
, sfss.DEPARTMENT_NAME --as '系所名稱'


, sfss.NATION as '國別代碼'
--, Sum(case sfss.GENDER when'Male' then sfss.count)as  '依就學辦法_男生'
, case sfss.ADMISSION 
  when 'A' then '依就學辦法'
  when 'B' then '雙聯學制'
  when 'C' then '境外專班'--xx(不顯示)
  when 'D' then '依一般升學管道'
  when 'N' then '預設'
  end as ADMISSION --as '入學管道'

, case sfss.IDENTITY_STATUS when 'Hk' then '港澳生' 
                        when 'Overseas' then '僑生'
                        when 'China' then '大陸地區來臺學生'
						when 'Foreign' then '外國學生'
						when 'ForeignTotal' then '境外生'
                        else sfss.IDENTITY_STATUS end as IDENTITY_STATUS--as '身分類別'

, sfss.GENDER --as '性別'
, SYST.SYSTEM_ID
, SYST.BASIC_EDU_SYSTEM
, SYST.SORTING_CODE
, SFSS.NATION
, NATION.NATION_ID
, sfss.ACTIVE
, sfss.NATION as sfss_nationID
, sum(sfss.count) as People_Count
--select*
FROM STAT_FOREIGN_STUDENT_STATISTICS sfss  --主資料來源
LEFT JOIN sys_rpt_mst rm on sfss.RPT_MST_KEY=rm.RPT_MST_KEY  --學年度資料
LEFT OUTER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=sfss.UNIVERSITY_KEY--學校資料
LEFT OUTER JOIN (--學制代碼/名稱--
select system_c.HEIP_EDU_SYSTEM as SYSTEM_ID, system_c.HEIP_EDU_SYSTEM_NAME as SYSTEM_NAME, system_c.BASIC_EDU_SYSTEM, system_a.DNS, system_a.LV, system_d.SYSTEM_TYPE, system_C.SORTING_CODE
 from [dbo].[OPENDATA_B_EDU_SYSTEM] as system_a
join (select min(seq)as seq, lv, DNS from [dbo].[OPENDATA_B_EDU_SYSTEM] group by dns, lv) as system_b
on system_a.seq = system_b.seq and system_a.lv = system_b.lv and system_a.DNS = system_b.DNS
join [dbo].[SYS_HEIP_EDU_SYSTEM] system_c on system_a.SCHOOL_SYSTEM = system_c.BASIC_EDU_SYSTEM

--join [dbo].[SYS_SYSTEM_DET] system_d on system_a.system_det_key = system_d.system_det_key  --排除技專的 產業碩士專班
join (select * from [dbo].[SYS_SYSTEM_DET] where SCHOOL_SYSTEM not in ('TM3'))  system_d on system_a.system_det_key = system_d.system_det_key

) SYST on SYST.DNS = sfss.DNS and SYST.LV = sfss.LEVEL
--left outer join dbo.OPENDATA_AREA_NATION__REPORT_VIEW NATION ON NATION.NATION_ID = SFSS.NATION --國家別
left outer join dbo.OPENDATA_AREA_NATION__REPORT_VIEW NATION ON REPLICATE('0',3-LEN(NATION.NATION_ID)) + RTRIM(CAST(NATION.NATION_ID AS CHAR)) = REPLICATE('0',3-LEN(SFSS.NATION)) + RTRIM(CAST(SFSS.NATION AS CHAR)) --國家別
--NATION.NATION_ID = SFSS.NATION 補齊三碼0
INNER JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UM ON U.UNIVERSITY_ID=UM.STAT_UNIVERSITY_ID
WHERE
-- sfss.ACTIVE='N' --and GRADE = 'GRADE'
--and 
sfss.ADMISSION not in ('C') --c:境外專班xx不顯示C的資料、其他都顯示
----and sfss.GRADE = 'G' and rm.YEAR in ('106') --畢業學生:G(106)
----and rm.YEAR in ('107')  
and sfss.GRADE not in ('G') -- 在學生:N(107)
and SYST.SYSTEM_TYPE in ('DAY')  --只取日間
AND sfss.DATA_TYPE='NATION' 
group by  rm.YEAR, rm.SEMESTER, RM.RPT_MST_KEY	--學年度KEY
, sfss.UNIVERSITY_KEY, sfss.DEPARTMENT_ID, sfss.DEPARTMENT_NAME, sfss.AREA_NAME, sfss.ADMISSION , sfss.GENDER ,sfss.IDENTITY_STATUS, sfss.count, sfss.ACTIVE
, u.UNIVERSITY_NAME, u.UNIVERSITY_ID, u.UNIVERSITY_KIND, u.UNIVERSITY_TYPE, u.UNIVERSITY_KIND
, SYST.SYSTEM_ID, syst.SYSTEM_NAME, SYST.BASIC_EDU_SYSTEM, SYST.SORTING_CODE
, sfss.NATION, NATION.NATION_CHT_NAME, NATION.NATION_ID, NATION.AREA_CHT_NAME, NATION.AREA_ID
,UM.UNIVERSITY_STATE
		,UM.UNIVERSITY_KEY
		,UM.UNIVERSITY_GROUP_KEY
--order by rm.YEAR, rm.SEMESTER, UNIVERSITY_NAME, DEPARTMENT_NAME, sfss.ADMISSION , GENDER
) as aaa
group by YEAR --學年度
, RPT_MST_KEY	--學年度KEY
, BUILD_TYPE_NAME  --設立別名稱
, UNIVERSITY_KIND  --設立別代碼
, UNIVERSITY_KEY   --學校KEY
, UNIVERSITY_TYPE_ID  --學校類別
, UNIVERSITY_TYPE_NAME  --學校類別
, UNIVERSITY_ID		--學校代碼
, UNIVERSITY_NAME  --學校名稱
, SYSTEM_NAME	   --學制班別
, SYSTEM_ID        --學制代碼
, SORTING_CODE  --學制sorting code
, NATION_CHT_NAME  --國家別
, NATION_ID		--國家代碼
, sfss_nationID --原始資料:國家代碼
, AREA_CHT_NAME    --國家區域別
, AREA_ID  --國家ID
, ACTIVE		 --Data_Active
, SORTING_CODE	--排序



```



