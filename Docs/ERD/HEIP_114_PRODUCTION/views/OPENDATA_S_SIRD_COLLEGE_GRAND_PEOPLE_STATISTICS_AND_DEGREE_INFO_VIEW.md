# OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW {
    int YEAR
    varchar_25 BUILD_TYPE_ID
    varchar_4 BUILD_TYPE_NAME
    varchar_12 UNIVERSITY_TYPE_NAME
    varchar_25 UNIVERSITY_TYPE_ID
    varchar_120 UNIVERSITY_NAME
    varchar_50 COLLEGE_NAME
    nvarchar_12 ISCED_ID
    varchar_150 ISCED_NAME
    nvarchar_12 SYSTEM_ID
    nvarchar_12 SYSTEM_NAME
    varchar_75 DEPARTMENT_GROUP
    varchar_50 DEGREE_CHINESE_NAME
    varchar_150 DEGREE_ENGLISH_NAME
    varchar_800 DEGREE_ENGLISH_SHORT_NAME
    int GRADUATION_MALE_COUNT
    int GRADUATION_FEMALE_COUNT
    int GRADUATION_TOTAL_COUNT
    varchar_1 ACTIVE
    int SORTING_CODE
    varchar_12 UNIVERSITY_KEY
    varchar_12 UNIVERSITY_ID
    }
```


## CREATE VIEW


```sql


Create VIEW [dbo].[OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW]
AS
/*=========表名========================================================
學2-3. 畢業授予學位之中英文名稱及人數表-以「系(所)」統計(每年10月)

=========來源=======================================================
select * from SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO

=========欄位數：14==================================================*/
select SIRD_C.ACADEMIC_YEAR as YEAR--學年度
, OPEN_U.BUILD_TYPE AS BUILD_TYPE_ID --設立別代碼
 , case upper(OPEN_U.BUILD_TYPE) when 'PUBLIC' then '公立' 
                                 when 'PRIVATE' then '私立' end as BUILD_TYPE_NAME --設立別名稱
 , case OPEN_U.UNIVERSITY_TYPE when'Reg' then '一般大學'
                               when 'Rel' then '宗教研修學院'
                               when 'Tech' then '技專校院' end as UNIVERSITY_TYPE_NAME --學校類別名稱
, OPEN_U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID --UNIVERSITY 學校類別ID
, OPEN_U.UNIVERSITY_CHT_NAME as UNIVERSITY_NAME --學校名稱
, SIRD_C.COLLEGE_NAME   --學院名稱
, SIRD_C.ISCED_ID --系所名稱KEY [DATA] --
, SIRD_C.DEPARTMENT_NAME as ISCED_NAME --系所名稱 [DATA] --
, SYS_HEIP_EDU.HEIP_EDU_SYSTEM AS SYSTEM_ID --學制班別ID
 , SYS_HEIP_EDU.HEIP_EDU_SYSTEM_NAME as SYSTEM_NAME --學制班別名稱(2)--------V  
 , case when SIRD_C.DEPARTMENT_GROUP='-'then '' else  SIRD_C.DEPARTMENT_GROUP end as DEPARTMENT_GROUP--學籍分組
 , SIRD_C.DEGREE_CHINESE_NAME --畢業授予學位-中文名稱
 , SIRD_C.DEGREE_ENGLISH_NAME --畢業授予學位-英文名稱-全稱
 , SIRD_C.DEGREE_ENGLISH_SHORT_NAME  --畢業授予學位-英文名稱-簡稱
 , sum(SIRD_C.GRADUATION_MALE_COUNT) as GRADUATION_MALE_COUNT --畢業總人數-男
 , sum(SIRD_C.GRADUATION_FEMALE_COUNT) as GRADUATION_FEMALE_COUNT --畢業總人數-女
 , sum(SIRD_C.GRADUATION_MALE_COUNT + SIRD_C.GRADUATION_FEMALE_COUNT) AS GRADUATION_TOTAL_COUNT --畢業總人數-小計
 , SIRD_C.ACTIVE --資料狀態


 ,SYS_HEIP_EDU.SORTING_CODE
 ,CASE WHEN open_U.UNIVERSITY_STATE!='Current' THEN open_U.UNIVERSITY_GROUP_KEY 
       ELSE open_U.UNIVERSITY_KEY END AS UNIVERSITY_KEY --當年度學校已被合併,則改顯示GROUP ID
 , OPEN_U.STAT_UNIVERSITY_ID UNIVERSITY_ID --學校ID
-- select*
from SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO SIRD_C --新表/資料來源
inner join dbo.[SYS_B_UNIVERSITY] AS U on SIRD_C.UNIVERSITY_KEY = u.UNIVERSITY_KEY --學校主檔
inner join OPENDATA_B_SBRD_UNIVERSITY_MTL OPEN_U on u.UNIVERSITY_ID = open_U.STAT_UNIVERSITY_ID --學校[判斷是否合併, 合併則改顯示新學校代號]
inner join  [dbo].[SYS_SYSTEM_DET] SYS_SYSTEM on SIRD_C.EDU_SYSTEM_ID = SYS_SYSTEM.SYSTEM_DET_KEY --學制(1)
inner join dbo.SYS_HEIP_EDU_SYSTEM SYS_HEIP_EDU on SYS_HEIP_EDU.BASIC_EDU_SYSTEM = SYS_SYSTEM.SCHOOL_SYSTEM--學制(2)
group by 
SIRD_C.ACADEMIC_YEAR--學年度
, OPEN_U.BUILD_TYPE --設立別代碼
,OPEN_U.BUILD_TYPE
,OPEN_U.UNIVERSITY_TYPE
,OPEN_U.UNIVERSITY_TYPE
,OPEN_U.UNIVERSITY_CHT_NAME
, SIRD_C.COLLEGE_NAME   --學院名稱
, SIRD_C.ISCED_ID --系所名稱KEY [DATA] --
, SIRD_C.DEPARTMENT_NAME --系所名稱 [DATA] --
,SYS_HEIP_EDU.HEIP_EDU_SYSTEM
 , SYS_HEIP_EDU.HEIP_EDU_SYSTEM_NAME --學制班別名稱(2)--------V  
 , SIRD_C.DEPARTMENT_GROUP --學籍分組
 , SIRD_C.DEGREE_CHINESE_NAME --畢業授予學位-中文名稱
 , SIRD_C.DEGREE_ENGLISH_NAME --畢業授予學位-英文名稱-全稱
 , SIRD_C.DEGREE_ENGLISH_SHORT_NAME  --畢業授予學位-英文名稱-簡稱
 , SIRD_C.ACTIVE --資料狀態
 , SYS_HEIP_EDU.SORTING_CODE
 , open_U.UNIVERSITY_STATE
 , OPEN_U.STAT_UNIVERSITY_ID --學校ID
 , open_U.UNIVERSITY_GROUP_KEY
 , open_U.UNIVERSITY_KEY


```



