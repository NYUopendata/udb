# SYS_RPT_GRADUATE_STAT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    SYS_RPT_GRADUATE_STAT_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UKIND
    varchar_800 UNIVERSITY_KIND
    nvarchar_12 UTYPE
    varchar_800 UNIVERSITY_TYPE
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    varchar_12 DISCIPLINE_ID
    varchar_12 CLASS_ID
    varchar_12 DEPARTMENT_ID
    varchar_200 DEPARTMENT_NAME
    nvarchar_12 SYSTEM_ID
    nvarchar_12 SYSTEM_NAME
    int SYSTEM_SORTING_CODE
    int TOTAL_MALE
    int TOTAL_FEMALE
    int TOTAL
    int ABORIGINAL_MALE
    int ABORIGINAL_FEMALE
    int ABORIGINAL_TOTAL
    int OVERSEAS_MALE
    int OVERSEAS_FEMALE
    int OVERSEAS_TOTAL
    int FOREIGN_MALE
    int FOREIGN_FEMALE
    int FOREIGN_TOTAL
    int CHINA_MALE
    int CHINA_FEMALE
    int CHINA_TOTAL
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

















CREATE VIEW [dbo].[SYS_RPT_GRADUATE_STAT_VIEW]
AS
--畢業生
SELECT TOP (100) PERCENT
  YEAR
  , SEMESTER
  , UKIND
  , UNIVERSITY_KIND                                                     
  , UTYPE
  , UNIVERSITY_TYPE                                                     
  , UNIVERSITY_ID
  , UNIVERSITY_NAME                                                    
  --, Substring(DEPARTMENT_ID, 1, 2)                                      AS DISCIPLINE_ID
  --, Substring(DEPARTMENT_ID, 1, 4)                                      AS CLASS_ID
  --, Substring(DEPARTMENT_ID, 1, 5)                                      AS DEPARTMENT_ID
  , CASE WHEN (YEAR BETWEEN 99 AND 104) THEN '統計處編碼中' ELSE Substring(DEPARTMENT_ID, 1, 2) END AS DISCIPLINE_ID
  , CASE WHEN (YEAR BETWEEN 99 AND 104) THEN '統計處編碼中' ELSE Substring(DEPARTMENT_ID, 1, 4) END AS CLASS_ID  
  , CASE WHEN (YEAR BETWEEN 99 AND 104) THEN '統計處編碼中' ELSE Substring(DEPARTMENT_ID, 1, 5) END AS DEPARTMENT_ID
  , DEPARTMENT_NAME
  , DEP_DET_TYPE AS SYSTEM_ID
  , DEP_DET_NAME AS SYSTEM_NAME
  , SORTING_CODE AS SYSTEM_SORTING_CODE
  , Sum(Isnull(T_Male, 0))                      AS TOTAL_MALE
  , Sum(Isnull(T_Female, 0))                     AS TOTAL_FEMALE
  , Sum(Isnull(T_Male, 0) + Isnull(T_Female, 0)) AS TOTAL
  , Sum(Isnull(N_Male, 0))                       AS ABORIGINAL_MALE
  , Sum(Isnull(N_Female, 0))                     AS ABORIGINAL_FEMALE
  , Sum(Isnull(N_Male, 0) + Isnull(N_Female, 0)) AS ABORIGINAL_TOTAL
  , Sum(Isnull(O_Male, 0))                       AS OVERSEAS_MALE
  , Sum(Isnull(O_Female, 0))                     AS OVERSEAS_FEMALE
  , Sum(Isnull(O_Male, 0) + Isnull(O_Female, 0)) AS OVERSEAS_TOTAL
  , Sum(Isnull(F_Male, 0))                       AS FOREIGN_MALE
  , Sum(Isnull(F_Female, 0))                     AS FOREIGN_FEMALE
  , Sum(Isnull(F_Male, 0) + Isnull(F_Female, 0)) AS FOREIGN_TOTAL
   , Sum(Isnull(C_Male, 0))                       AS CHINA_MALE
  , Sum(Isnull(C_Female, 0))                     AS CHINA_FEMALE
  , Sum(Isnull(C_Male, 0) + Isnull(C_Female, 0)) AS CHINA_TOTAL
  , ACTIVE

FROM
  (SELECT
     RM.YEAR
     , RM.SEMESTER
     , U.UNIVERSITY_ID
     , U.UNIVERSITY_KIND AS UKIND
     , U.UNIVERSITY_TYPE AS UTYPE
     , S14.DEPARTMENT_ID
     , SL.DATA_NAME      AS UNIVERSITY_KIND
     , SL1.DATA_NAME     AS UNIVERSITY_TYPE
     , U.UNIVERSITY_NAME
     , S14.DEPARTMENT_NAME
     --, SL2.DATA_NAME     AS DNS
     --, SL3.DATA_NAME     AS LEVEL1
     , HES.HEIP_EDU_SYSTEM AS DEP_DET_TYPE, HES.HEIP_EDU_SYSTEM_NAME AS DEP_DET_NAME,HES.SORTING_CODE
     , CASE WHEN S14.STATUS = 'Total' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS T_Male
     , CASE WHEN S14.STATUS = 'Total' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS T_Female
     , CASE WHEN S14.STATUS = 'Native' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS N_Male
     , CASE WHEN S14.STATUS = 'Native' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS N_Female
     , CASE WHEN S14.STATUS = 'Overseas' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS O_Male
     , CASE WHEN S14.STATUS = 'Overseas' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS O_Female
     , CASE WHEN S14.STATUS = 'Foreign' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS F_Male
     , CASE WHEN S14.STATUS = 'Foreign' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS F_Female
     , CASE WHEN S14.STATUS = 'China' AND S14.GENDER = 'Male' THEN Sum(S14.COUNT) END               AS C_Male
     , CASE WHEN S14.STATUS = 'China' AND S14.GENDER = 'Female' THEN Sum(S14.COUNT) END               AS C_Female
     , S14.ACTIVE
   FROM	SYS_RPT_STUDENT14 S14
     JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S14.RPT_MST_KEY
     JOIN SYS_B_UNIVERSITY U ON S14.UNIVERSITY_KEY = U.UNIVERSITY_KEY
     JOIN SSYS_COMBOBOX_LIST SL ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
     JOIN SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
     JOIN
       (
		SELECT *
		FROM
		(
			SELECT
			SYSTEM_DET_KEY,SCHOOL_SYSTEM,LV,DNS,SYSTEM_NAME
			, ROW_NUMBER() OVER(PARTITION BY LV,DNS ORDER BY SCHOOL_SYSTEM) AS SEQ
			FROM SYS_SYSTEM_DET --where system_type = 'day' 
		)A
		WHERE A.SEQ=1 
       )SD ON S14.LEVEL = SD.LV AND S14.DNS = SD.DNS
       JOIN  SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
     --LEFT JOIN SSYS_COMBOBOX_LIST SL2 ON S14.DNS = SL2.DATA_ID AND SL2.DATA_TYPE = 'STATIC_DNS'
     --LEFT JOIN SSYS_COMBOBOX_LIST SL3 ON S14. LEVEL = SL3.DATA_ID AND SL3.DATA_TYPE = 'STATIC_LEVEL'
   WHERE  U.ACTIVE = 'Y' AND SL.ACTIVE = 'Y' AND SL1.ACTIVE = 'Y'
   GROUP  BY
	 RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE
     , S14.DEPARTMENT_ID, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S14.DEPARTMENT_NAME     
     , HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME,HES.SORTING_CODE
     , STATUS, GENDER,S14.ACTIVE
   ) A
GROUP  BY
  YEAR , SEMESTER , UNIVERSITY_ID , UKIND , UTYPE , DEP_DET_TYPE  
  , UNIVERSITY_KIND, UNIVERSITY_TYPE , UNIVERSITY_NAME, DEPARTMENT_ID
  , DEPARTMENT_NAME, DEP_DET_NAME, ACTIVE , SORTING_CODE
ORDER  BY YEAR, UNIVERSITY_ID, DEPARTMENT_ID,SORTING_CODE          








```



