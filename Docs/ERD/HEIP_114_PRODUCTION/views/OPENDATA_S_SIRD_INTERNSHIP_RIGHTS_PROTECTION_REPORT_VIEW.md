# OPENDATA_S_SIRD_INTERNSHIP_RIGHTS_PROTECTION_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_SIRD_INTERNSHIP_RIGHTS_PROTECTION_REPORT_VIEW {
    int YEAR
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 ISCED_ID
    varchar_100 ISCED_NAME
    nvarchar_12 HEIP_SYSTEM_ID
    nvarchar_12 HEIP_SYSTEM_NAME
    nvarchar_100 type
    int Count
    int Labor
    int Internship
    int Both
    int Neither
    int Salary
    int Scholarship
    int Allowance
    int Ntreatment
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

Create VIEW [dbo].[OPENDATA_S_SIRD_INTERNSHIP_RIGHTS_PROTECTION_REPORT_VIEW]
AS

/*=========表==========================================================
學 21.學生實習機構及權益保障-以「系(所)」統計(每年 10 月)(111.12 首次公布) 

=========來源===========================================================
select * from sird_student_internship_institution
select * from sird_student_internship_equity

=========欄位數：-======================================================



=========View===========================================================*/
SELECT 
YEAR
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME

,ISCED_ID
,DEPARTMENT_NAME AS ISCED_NAME

,  HEIP_SYSTEM_ID
,  HEIP_SYSTEM_NAME
, industry as type --實習機構行業別
, sum(Count)as Count--實習機構數
, sum(LaborProtection)Labor--僅勞保
, sum(IntershipInsurance)Internship--僅校外實習保險
, sum(BothofInsurances)Both--兩者皆有
, sum(NeitherOfInsurances)Neither--兩者皆無
, sum(Salary)Salary--工資
, sum(Scholarship)Scholarship--獎學金
, sum(Allowance)Allowance--津貼
, sum(None)Ntreatment--無待遇



, UNIVERSITY_KEY
,ACTIVE

FROM
(
select main.year
,BUILD_TYPE
,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
, SL.DATA_NAME AS BUILD_TYPE_NAME		
, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
,u.UNIVERSITY_TYPE
,u.UNIVERSITY_NAME
,main.isced_id
,main.department_name
,school_system_id 
,hes.HEIP_EDU_SYSTEM as HEIP_SYSTEM_ID
,hes.HEIP_EDU_SYSTEM_NAME as HEIP_SYSTEM_NAME
,main.industry
,main.count
,equity.LaborProtection
,equity.IntershipInsurance
,equity.BothofInsurances
,equity.NeitherOfInsurances
,equity.Salary
,equity.Scholarship
,equity.Allowance
,equity.None
,main.active
	, CASE WHEN mtl.UNIVERSITY_STATE!='Current' THEN mtl.UNIVERSITY_GROUP_KEY ELSE mtl.UNIVERSITY_KEY END AS UNIVERSITY_KEY


from sird_student_internship_institution main
inner join (
select 
internship_id
,sum(LaborProtection) as LaborProtection
,sum(IntershipInsurance) as IntershipInsurance
,sum(BothofInsurances) as BothofInsurances
,sum(NeitherOfInsurances) as NeitherOfInsurances
,sum(Salary) as Salary
,sum(Scholarship) as Scholarship
,sum(Allowance) as Allowance
,sum(None) as None
from (
select internship_id
,case when equity='insurance' and item='i1' then sum(count) else 0 end as LaborProtection
,case when equity='insurance' and item='i2' then sum(count) else 0 end as IntershipInsurance
,case when equity='insurance' and item='i3' then sum(count) else 0 end as BothofInsurances
,case when equity='insurance' and item='i4' then sum(count) else 0 end as NeitherOfInsurances
,case when equity='salary' and item='s1' then sum(count) else 0 end as Salary
,case when equity='salary' and item='s2' then sum(count) else 0 end as Scholarship
,case when equity='salary' and item='s3' then sum(count) else 0 end as Allowance
,case when equity='salary' and item='s4' then sum(count) else 0 end as None
from sird_student_internship_equity
group by internship_id,equity,item ) equity
group by internship_id) equity on main.id=equity.internship_id
inner join sys_b_university u on main.university_key=u.UNIVERSITY_KEY
left join OPENDATA_B_SBRD_UNIVERSITY_MTL mtl on u.UNIVERSITY_ID=mtl.STAT_UNIVERSITY_ID
INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
INNER JOIN  dbo.OPENDATA_B_EDU_SYSTEM_NOT_TNB1_TNB4 AS SD ON main.school_system_id = SD.SYSTEM_DET_KEY
INNER JOIN  dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM

	
)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME

,ISCED_ID
,DEPARTMENT_NAME

, HEIP_SYSTEM_ID
, HEIP_SYSTEM_NAME
,industry
, UNIVERSITY_KEY
, ACTIVE
--ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME,SORTING_CODE





```



