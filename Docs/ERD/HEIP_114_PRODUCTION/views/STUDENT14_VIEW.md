# STUDENT14_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT14_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_12 DID
    varchar_12 DID1
    varchar_12 DEPARTMENT_ID
    varchar_12 DEP_DET_TYPE
    nvarchar_12 HEIP_EDU_SYSTEM
    nvarchar_12 HEIP_EDU_SYSTEM_NAME
    varchar_40 GENDER1
    varchar_1 ISRACE
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_100 D_5_COUNT
    varchar_40 D_6_COUNT
    varchar_800 D_7_COUNT
    varchar_14 D_8_COUNT
    int D_9_COUNT
    int D_10_COUNT
    int D_11_COUNT
    int D_12_COUNT
    int D_13_COUNT
    int D_14_COUNT
    int D_15_COUNT
    varchar_30 D_16_COUNT
    varchar_30 D_17_COUNT
    varchar_30 D_18_COUNT
    varchar_30 D_19_COUNT
    int D_20_COUNT
    int D_21_COUNT
    int D_22_COUNT
    int D_23_COUNT
    int D_24_COUNT
    int SORTING_CODE
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql












CREATE VIEW [dbo].[STUDENT14_VIEW]
AS
--退學
select TOP (100) PERCENT *
from
(
	SELECT YEAR,
							 SEMESTER,
							 UNIVERSITY_ID,
							 UKIND,
							 UTYPE,
							 '統計處編碼中'                                            AS DID,
							 '統計處編碼中'                                            AS DID1,
							 '統計處編碼中' as DEPARTMENT_ID,
							 DEP_DET_TYPE,
							 HEIP_EDU_SYSTEM,
							 HEIP_EDU_SYSTEM_NAME,
							 GENDER1,
							 STATUS                                                                    AS ISRACE,
							 UNIVERSITY_KIND                                                           AS D_1_COUNT,
							 UNIVERSITY_TYPE                                                           AS D_2_COUNT,
							 UNIVERSITY_NAME                                                           AS D_3_COUNT,
							 DEPARTMENT_NAME                                                           AS D_5_COUNT,
							 DEP_DET_NAME                                                              AS D_6_COUNT,
							 GENDER                                                                    AS D_7_COUNT,
							 CASE WHEN STATUS = 'Y' THEN '原住民族學生' ELSE '非原住民族學生' END      AS D_8_COUNT,
							 Sum(Isnull(L_1_COUNT, 0))                          AS D_9_COUNT,
							 Sum(Isnull(L_2_COUNT, 0))                          AS D_10_COUNT,
							 Sum(Isnull(L_3_COUNT, 0))                          AS D_11_COUNT,
							 Sum(Isnull(L_4_COUNT, 0))                          AS D_12_COUNT,
							 Sum(Isnull(L_5_COUNT, 0))                          AS D_13_COUNT,
							 Sum(Isnull(L_6_COUNT, 0))                          AS D_14_COUNT,
							 Sum(Isnull(L_7_COUNT, 0))                          AS D_15_COUNT,
							 '該期未蒐集'                          AS D_16_COUNT,
							 '該期未蒐集'                          AS D_17_COUNT,
							 '該期未蒐集'                          AS D_18_COUNT,
							 '該期未蒐集'                          AS D_19_COUNT,
							 Sum(Isnull(L_10_COUNT, 0))                          AS D_20_COUNT,
							 Sum(Isnull(L_1_COUNT, 0) + Isnull(L_2_COUNT, 0)
													   + Isnull(L_3_COUNT, 0) + Isnull(L_4_COUNT, 0)
													   + Isnull(L_5_COUNT, 0) + Isnull(L_6_COUNT, 0)
													   + Isnull(L_7_COUNT, 0) + Isnull(L_8_COUNT, 0)
													   + Isnull(L_9_COUNT, 0) + Isnull(L_10_COUNT, 0)) AS D_21_COUNT,
							 Sum(Isnull(L_11_COUNT, 0))                          AS D_22_COUNT,
							 Sum(Isnull(L_12_COUNT, 0))                         AS D_23_COUNT,
							 Sum(Isnull(TotalPeople, 0))                        AS D_24_COUNT
							 ,SORTING_CODE
							 ,ACTIVE
							 
							 
	FROM   (SELECT RM.YEAR,
				   RM.SEMESTER,
				   S10.GENDER        AS GENDER1,
				   U.UNIVERSITY_ID,
				   U.UNIVERSITY_KIND AS UKIND,				   
				   CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE,
				   S10.DEPARTMENT_ID,
				   SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE,
				   HES.HEIP_EDU_SYSTEM,
				   HES.HEIP_EDU_SYSTEM_NAME,
				   SL1.DATA_NAME     AS UNIVERSITY_KIND,
				   SL2.DATA_NAME     AS UNIVERSITY_TYPE,
				   U.UNIVERSITY_NAME,
				   S10.DEPARTMENT_NAME,
				   SD.SYSTEM_NAME    AS DEP_DET_NAME,
				   SL.DATA_NAME      AS GENDER,
				   S10.STATUS,
				   CASE
					 WHEN SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S10.COUNT)
				   END               AS L_1_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因操行成績因素' THEN Sum(S10.COUNT)
				   END               AS L_2_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S10.COUNT)
				   END               AS L_3_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因逾期未註冊因素' THEN Sum(S10.COUNT)
				   END               AS L_4_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因休學逾期未復學因素' THEN Sum(S10.COUNT)
				   END               AS L_5_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S10.COUNT)
				   END               AS L_6_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S10.COUNT)
				   END               AS L_7_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因病因素' THEN Sum(S10.COUNT)
				   END               AS L_8_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S10.COUNT)
				   END               AS L_9_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '其他因素' THEN Sum(S10.COUNT)
				   END               AS L_10_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因開除學籍因素' THEN Sum(S10.COUNT)
				   END               AS L_11_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因死亡因素' THEN Sum(S10.COUNT)
				   END               AS L_12_COUNT,
				   Sum(S10.COUNT)    AS TotalPeople,
				   S10.ACTIVE
				   ,hes.SORTING_CODE
			FROM   dbo.SYS_RPT_STUDENT10 AS S10 INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S10.RPT_MST_KEY
				   INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S10.UNIVERSITY_KEY = U.UNIVERSITY_KEY
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON S10.GENDER = SL.DATA_ID AND SL.DATA_TYPE = 'GENDER'
				   INNER JOIN dbo.SYS_FACTOR AS SF ON S10.FACTOR = SF.FACTOR_ID AND SF.FACTOR_TYPE = 'Leave'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
				   INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S10.DEP_DET_ID = SD.SYSTEM_DET_KEY
				   INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
			WHERE  ( U.ACTIVE = 'Y' ) AND ( SL.ACTIVE = 'Y' ) AND ( SF.ACTIVE = 'Y' ) AND ( SL1.ACTIVE = 'Y' )
				   AND ( SL2.ACTIVE = 'Y' ) AND ( SD.ACTIVE = 'Y' )
				   AND ( U.UNIVERSITY_TYPE NOT IN ( 'Air', 'Mil' ) ) AND SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
			GROUP  BY S10.DEPARTMENT_ID, SD.SCHOOL_SYSTEM, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
					  SL1.DATA_NAME, SL2.DATA_NAME, U.UNIVERSITY_NAME, S10.DEPARTMENT_NAME, SD.SYSTEM_NAME,
					  HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME, SL.DATA_NAME, S10.STATUS, SF.FACTOR_NAME, S10.GENDER,
					  RM.YEAR, RM.SEMESTER,
					  hes.SORTING_CODE,
					  S10.ACTIVE) AS A
					  where year between 99 and 104
	GROUP  BY UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, DEPARTMENT_NAME,
			  DEP_DET_NAME, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME, GENDER, STATUS, DEPARTMENT_ID, DEP_DET_TYPE,
			  GENDER1, YEAR, SEMESTER, ACTIVE,SORTING_CODE
	          
	UNION ALL

	SELECT YEAR,
							 SEMESTER,
							 UNIVERSITY_ID,
							 UKIND,
							 UTYPE,
							 CASE WHEN SEMESTER = 1 THEN '統計處編碼中' ELSE Substring(DEPARTMENT_ID, 1, 2) END AS DID,
							 CASE WHEN SEMESTER = 1 THEN '統計處編碼中' ELSE Substring(DEPARTMENT_ID, 1, 4) END AS DID1,
							 CASE WHEN SEMESTER = 1 THEN '統計處編碼中' ELSE Substring(DEPARTMENT_ID, 1, 5) END AS DEPARTMENT_ID,
							 DEP_DET_TYPE,
							 HEIP_EDU_SYSTEM,
							 HEIP_EDU_SYSTEM_NAME,
							 GENDER1,
							 STATUS                                                                    AS ISRACE,
							 UNIVERSITY_KIND                                                           AS D_1_COUNT,
							 UNIVERSITY_TYPE                                                           AS D_2_COUNT,
							 UNIVERSITY_NAME                                                           AS D_3_COUNT,
							 DEPARTMENT_NAME                                                           AS D_5_COUNT,
							 DEP_DET_NAME                                                              AS D_6_COUNT,
							 GENDER                                                                    AS D_7_COUNT,
							 CASE WHEN STATUS = 'Y' THEN '原住民族學生' ELSE '非原住民族學生' END AS D_8_COUNT,
							 Sum(Isnull(L_1_COUNT, 0))                          AS D_9_COUNT,
							 Sum(Isnull(L_2_COUNT, 0))                          AS D_10_COUNT,
							 Sum(Isnull(L_3_COUNT, 0))                          AS D_11_COUNT,
							 Sum(Isnull(L_4_COUNT, 0))                          AS D_12_COUNT,
							 Sum(Isnull(L_5_COUNT, 0))                          AS D_13_COUNT,
							 Sum(Isnull(L_6_COUNT, 0))                          AS D_14_COUNT,
							 Sum(Isnull(L_7_COUNT, 0))                          AS D_15_COUNT,
							 cast(Sum(Isnull(L_8_COUNT, 0)) as char)                          AS D_16_COUNT,
							 cast(Sum(Isnull(L_9_COUNT, 0)) as char)                         AS D_17_COUNT,
							 '該期未蒐集'                          AS D_18_COUNT,
							 '該期未蒐集'                          AS D_19_COUNT,
							 Sum(Isnull(L_10_COUNT, 0))                          AS D_20_COUNT,
							 Sum(Isnull(L_1_COUNT, 0) + Isnull(L_2_COUNT, 0)
													   + Isnull(L_3_COUNT, 0) + Isnull(L_4_COUNT, 0)
													   + Isnull(L_5_COUNT, 0) + Isnull(L_6_COUNT, 0)
													   + Isnull(L_7_COUNT, 0) + Isnull(L_8_COUNT, 0)
													   + Isnull(L_9_COUNT, 0) + Isnull(L_10_COUNT, 0)) AS D_21_COUNT,
							 Sum(Isnull(L_11_COUNT, 0))                          AS D_22_COUNT,
							 Sum(Isnull(L_12_COUNT, 0))                         AS D_23_COUNT,
							 Sum(Isnull(TotalPeople, 0))                        AS D_24_COUNT
							 ,SORTING_CODE
							 ,ACTIVE
							 
	FROM   (SELECT RM.YEAR,
				   RM.SEMESTER,
				   S10.GENDER        AS GENDER1,
				   U.UNIVERSITY_ID,
				   U.UNIVERSITY_KIND AS UKIND,				   
				   CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE,
				   S10.ISCED_ID AS DEPARTMENT_ID,
				   SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE,
				   HES.HEIP_EDU_SYSTEM,
				   HES.HEIP_EDU_SYSTEM_NAME,
				   SL1.DATA_NAME     AS UNIVERSITY_KIND,
				   SL2.DATA_NAME     AS UNIVERSITY_TYPE,
				   U.UNIVERSITY_NAME,
				   S10.DEPARTMENT_NAME,
				   SD.SYSTEM_NAME    AS DEP_DET_NAME,
				   SL.DATA_NAME      AS GENDER,
				   S10.STATUS,
				   CASE
					 WHEN SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S10.COUNT)
				   END               AS L_1_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因操行成績因素' THEN Sum(S10.COUNT)
				   END               AS L_2_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S10.COUNT)
				   END               AS L_3_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因逾期未註冊因素' THEN Sum(S10.COUNT)
				   END               AS L_4_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因休學逾期未復學因素' THEN Sum(S10.COUNT)
				   END               AS L_5_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S10.COUNT)
				   END               AS L_6_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S10.COUNT)
				   END               AS L_7_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因病因素' THEN Sum(S10.COUNT)
				   END               AS L_8_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S10.COUNT)
				   END               AS L_9_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '其他因素' THEN Sum(S10.COUNT)
				   END               AS L_10_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因開除學籍因素' THEN Sum(S10.COUNT)
				   END               AS L_11_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因死亡因素' THEN Sum(S10.COUNT)
				   END               AS L_12_COUNT,
				   Sum(S10.COUNT)    AS TotalPeople,
				   S10.ACTIVE
				   ,hes.SORTING_CODE
			FROM   dbo.SYS_RPT_STUDENT10 AS S10 INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S10.RPT_MST_KEY
				   INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S10.UNIVERSITY_KEY = U.UNIVERSITY_KEY
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON S10.GENDER = SL.DATA_ID AND SL.DATA_TYPE = 'GENDER'
				   INNER JOIN dbo.SYS_FACTOR AS SF ON S10.FACTOR = SF.FACTOR_ID AND SF.FACTOR_TYPE = 'Leave'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
				   INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S10.DEP_DET_ID = SD.SYSTEM_DET_KEY
				   INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
			WHERE  ( U.ACTIVE = 'Y' ) AND ( SL.ACTIVE = 'Y' ) AND ( SF.ACTIVE = 'Y' ) AND ( SL1.ACTIVE = 'Y' )
				   AND ( SL2.ACTIVE = 'Y' ) AND ( SD.ACTIVE = 'Y' ) 
				   AND ( U.UNIVERSITY_TYPE NOT IN ( 'Air', 'Mil' ) ) AND SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
			GROUP  BY S10.ISCED_ID, SD.SCHOOL_SYSTEM, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
					  SL1.DATA_NAME, SL2.DATA_NAME, U.UNIVERSITY_NAME, S10.DEPARTMENT_NAME, SD.SYSTEM_NAME,
					  HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME, SL.DATA_NAME, S10.STATUS, SF.FACTOR_NAME,
					  S10.GENDER, RM.YEAR, RM.SEMESTER,
					  S10.ACTIVE
					  ,hes.SORTING_CODE) AS A
					  where year = 105
	GROUP  BY UNIVERSITY_ID,UKIND,UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, DEPARTMENT_NAME,
			  DEP_DET_NAME, HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME, GENDER, STATUS,
			  DEPARTMENT_ID, DEP_DET_TYPE, GENDER1, YEAR, SEMESTER, ACTIVE,SORTING_CODE
			  
			  UNION ALL

	SELECT YEAR,
							 SEMESTER,
							 UNIVERSITY_ID,
							 UKIND,
							 UTYPE,
							 Substring(DEPARTMENT_ID, 1, 2)                          AS DID,
							 Substring(DEPARTMENT_ID, 1, 4)                          AS DID1,
							 Substring(DEPARTMENT_ID, 1, 5)                          AS DEPARTMENT_ID,
							 DEP_DET_TYPE,
							 HEIP_EDU_SYSTEM,
							 HEIP_EDU_SYSTEM_NAME,
							 GENDER1,
							 STATUS                                                                    AS ISRACE,
							 UNIVERSITY_KIND                                                           AS D_1_COUNT,
							 UNIVERSITY_TYPE                                                           AS D_2_COUNT,
							 UNIVERSITY_NAME                                                           AS D_3_COUNT,
							 DEPARTMENT_NAME                                                           AS D_5_COUNT,
							 DEP_DET_NAME                                                              AS D_6_COUNT,
							 GENDER                                                                    AS D_7_COUNT,
							 CASE WHEN STATUS = 'Y' THEN '原住民族學生' ELSE '非原住民族學生' END AS D_8_COUNT,
							 Sum(Isnull(L_1_COUNT, 0))                          AS D_9_COUNT,
							 Sum(Isnull(L_2_COUNT, 0))                          AS D_10_COUNT,
							 Sum(Isnull(L_3_COUNT, 0))                          AS D_11_COUNT,
							 Sum(Isnull(L_4_COUNT, 0))                          AS D_12_COUNT,
							 Sum(Isnull(L_5_COUNT, 0))                          AS D_13_COUNT,
							 Sum(Isnull(L_6_COUNT, 0))                          AS D_14_COUNT,
							 Sum(Isnull(L_7_COUNT, 0))                          AS D_15_COUNT,
							 cast(Sum(Isnull(L_8_COUNT, 0)) as char)                          AS D_16_COUNT,
							 cast(Sum(Isnull(L_9_COUNT, 0)) as char)                         AS D_17_COUNT,
							 cast(Sum(Isnull(L_13_COUNT, 0)) as CHAR)                          AS D_18_COUNT,
							 cast(Sum(Isnull(L_14_COUNT, 0)) as CHAR)                          AS D_19_COUNT,
							 Sum(Isnull(L_10_COUNT, 0))                          AS D_20_COUNT,
							 Sum(Isnull(L_1_COUNT, 0) + Isnull(L_2_COUNT, 0)
													   + Isnull(L_3_COUNT, 0) + Isnull(L_4_COUNT, 0)
													   + Isnull(L_5_COUNT, 0) + Isnull(L_6_COUNT, 0)
													   + Isnull(L_7_COUNT, 0) + Isnull(L_8_COUNT, 0)
													   + Isnull(L_13_COUNT, 0) + Isnull(L_14_COUNT, 0)
													   + Isnull(L_9_COUNT, 0) + Isnull(L_10_COUNT, 0)) AS D_21_COUNT,
							 Sum(Isnull(L_11_COUNT, 0))                          AS D_22_COUNT,
							 Sum(Isnull(L_12_COUNT, 0))                         AS D_23_COUNT,
							 Sum(Isnull(TotalPeople, 0))                        AS D_24_COUNT
							 ,SORTING_CODE
							 ,ACTIVE
							 							 
	FROM   (SELECT RM.YEAR,
				   RM.SEMESTER,
				   S10.GENDER        AS GENDER1,
				   U.UNIVERSITY_ID,
				   U.UNIVERSITY_KIND AS UKIND,				   
				   CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE,
				   S10.ISCED_ID AS DEPARTMENT_ID,
				   SD.SCHOOL_SYSTEM  AS DEP_DET_TYPE,
				   HES.HEIP_EDU_SYSTEM,
				   HES.HEIP_EDU_SYSTEM_NAME,
				   SL1.DATA_NAME     AS UNIVERSITY_KIND,
				   SL2.DATA_NAME     AS UNIVERSITY_TYPE,
				   U.UNIVERSITY_NAME,
				   S10.DEPARTMENT_NAME,
				   SD.SYSTEM_NAME    AS DEP_DET_NAME,
				   SL.DATA_NAME      AS GENDER,
				   S10.STATUS,
				   CASE
					 WHEN SF.FACTOR_NAME = '因學業成績因素' THEN Sum(S10.COUNT)
				   END               AS L_1_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因操行成績因素' THEN Sum(S10.COUNT)
				   END               AS L_2_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因志趣不合因素' THEN Sum(S10.COUNT)
				   END               AS L_3_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因逾期未註冊因素' THEN Sum(S10.COUNT)
				   END               AS L_4_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因休學逾期未復學因素' THEN Sum(S10.COUNT)
				   END               AS L_5_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因懷孕因素' THEN Sum(S10.COUNT)
				   END               AS L_6_COUNT,
				   CASE
					 WHEN SF.FACTOR_NAME = '因育嬰因素' THEN Sum(S10.COUNT)
				   END               AS L_7_COUNT,
				   CASE WHEN SF.FACTOR_NAME = '因病因素' THEN Sum(S10.COUNT) END AS L_8_COUNT,
				   CASE WHEN SF.FACTOR_NAME = '因工作需求因素' THEN Sum(S10.COUNT) END AS L_9_COUNT,
				   CASE WHEN SF.FACTOR_NAME = '因經濟困難因素' THEN Sum(S10.COUNT) END AS L_13_COUNT,
				   CASE WHEN SF.FACTOR_NAME = '因生涯規劃因素' THEN Sum(S10.COUNT) END AS L_14_COUNT,
				   CASE WHEN SF.FACTOR_NAME = '其他因素' THEN Sum(S10.COUNT) END AS L_10_COUNT,
				   CASE WHEN SF.FACTOR_NAME = '因開除學籍因素' THEN Sum(S10.COUNT) END AS L_11_COUNT,
				   CASE WHEN SF.FACTOR_NAME = '因死亡因素' THEN Sum(S10.COUNT) END AS L_12_COUNT,
				   Sum(S10.COUNT)    AS TotalPeople,
				   S10.ACTIVE
				   ,hes.SORTING_CODE
			FROM   dbo.SYS_RPT_STUDENT10 AS S10 INNER JOIN dbo.SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S10.RPT_MST_KEY
				   INNER JOIN dbo.SYS_B_UNIVERSITY AS U ON S10.UNIVERSITY_KEY = U.UNIVERSITY_KEY
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL ON S10.GENDER = SL.DATA_ID AND SL.DATA_TYPE = 'GENDER'
				   INNER JOIN dbo.SYS_FACTOR AS SF ON S10.FACTOR = SF.FACTOR_ID AND SF.FACTOR_TYPE = 'Leave'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL1 ON Upper(U.UNIVERSITY_KIND) = SL1.DATA_ID AND SL1.DATA_TYPE = 'BUILD_TYPE'
				   INNER JOIN dbo.SSYS_COMBOBOX_LIST AS SL2 ON U.UNIVERSITY_TYPE = SL2.DATA_ID AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
				   INNER JOIN dbo.SYS_SYSTEM_DET AS SD ON S10.DEP_DET_ID = SD.SYSTEM_DET_KEY
				   INNER JOIN dbo.SYS_HEIP_EDU_SYSTEM AS HES ON SD.SCHOOL_SYSTEM = HES.BASIC_EDU_SYSTEM
			WHERE  ( U.ACTIVE = 'Y' ) AND ( SL.ACTIVE = 'Y' ) AND ( SF.ACTIVE = 'Y' ) AND ( SL1.ACTIVE = 'Y' )
				   AND ( SL2.ACTIVE = 'Y' ) AND ( SD.ACTIVE = 'Y' ) 
				   AND ( U.UNIVERSITY_TYPE NOT IN ( 'Air', 'Mil' ) ) AND SD.SCHOOL_SYSTEM NOT IN ('TNB1','TNB4')
			GROUP  BY S10.ISCED_ID, SD.SCHOOL_SYSTEM, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE,
					  SL1.DATA_NAME, SL2.DATA_NAME, U.UNIVERSITY_NAME, S10.DEPARTMENT_NAME, SD.SYSTEM_NAME,
					  HES.HEIP_EDU_SYSTEM, HES.HEIP_EDU_SYSTEM_NAME, SL.DATA_NAME, S10.STATUS,
					  SF.FACTOR_NAME, S10.GENDER, RM.YEAR, RM.SEMESTER,
					  S10.ACTIVE
					  ,hes.SORTING_CODE) AS A
					  where year not between 99 and 105
	GROUP  BY UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, DEPARTMENT_NAME, DEP_DET_NAME,
			  HEIP_EDU_SYSTEM, HEIP_EDU_SYSTEM_NAME, GENDER, STATUS, DEPARTMENT_ID, DEP_DET_TYPE, GENDER1, YEAR, SEMESTER, ACTIVE,SORTING_CODE
)top1          
ORDER  BY YEAR, SEMESTER, UNIVERSITY_ID














```



