# OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW {
    int YEAR
    nvarchar_12 BUILD_TYPE_ID
    nvarchar_12 UNIVERSITY_TYPE_ID
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    nvarchar_12 UNIVERSITY_ID
    nvarchar_80 UNIVERSITY_NAME
    int Total
    int Oneplan
    int Need
    int Mismatch
    int Change_teacher
    int Change_other
    int Comment
    int Cam_Pos
    int Desire
    int Satisfy
    int Student
    int Oth_Pos
    int Agree
    int Coo_Time
    int Healthy
    int Career
    int Review
    int Deadly
    int Other
    varchar_12 UNIVERSITY_KEY
    varchar_1 ACTIVE
    }
```


## CREATE VIEW


```sql

create VIEW [dbo].[OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW]
AS

/*=========表==========================================================
教16.兼任教師不予再聘理由-以「校」統計(每年10月) (111.12首次公布)

=========來源===========================================================
select * from sird_part_time_teacher_not_rehire_reasons

=========欄位數：-======================================================



=========View===========================================================*/
SELECT 
YEAR
, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID
, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_ID, UNIVERSITY_NAME

--不予再聘之各項理由人數--
		--總計

,sum(Total) Total
,sum(Oneplan		)  Oneplan
,sum(Need	 	)Need
,sum(Mismatch	)Mismatch
,sum(Change_teacher)Change_teacher
,sum(Change_other)Change_other
,sum(Comment		)  Comment
,sum(Cam_Pos		)Cam_Pos  
,sum(Desire		  )  Desire
,sum(Satisfy		)  Satisfy
,sum(Student		)  Student
,sum(Oth_Pos		)  Oth_Pos
,sum(Agree		  )Agree
,sum(Coo_Time	  )Coo_Time
,sum(Healthy		)  Healthy
,sum(Career		  )Career
,sum(Review		  )Review
,sum(Deadly		  )Deadly
,sum(Other		  )Other

















, UNIVERSITY_KEY
,ACTIVE



FROM
(
	SELECT
	YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS BUILD_TYPE_ID		
	, U.UNIVERSITY_TYPE AS UNIVERSITY_TYPE_ID
	, SL.DATA_NAME AS BUILD_TYPE_NAME		
	, SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
	, U.UNIVERSITY_NAME
	,SUM(COUNT)  AS Total	

	,CASE WHEN reasons = '1' THEN SUM(COUNT) ELSE 0 END  AS Oneplan		   --不予再聘之各項理由人數-僅規劃單一學期開課
,CASE WHEN reasons = '2' THEN SUM(COUNT) ELSE 0 END      AS Need	 		--不予再聘之各項理由人數-課程調整無開課需求
,CASE WHEN reasons = '3' THEN SUM(COUNT) ELSE 0 END      AS Mismatch		--不予再聘之各項理由人數-兼任教師專業與課程不符
,CASE WHEN reasons = '4' THEN SUM(COUNT) ELSE 0 END      AS Change_teacher--不予再聘之各項理由人數-原開設課程改由專任教師授課
,CASE WHEN reasons = '5' THEN SUM(COUNT) ELSE 0 END      AS Change_other	--不予再聘之各項理由人數-原開設課程改由其他兼任教師授課
,CASE WHEN reasons = '6' THEN SUM(COUNT) ELSE 0 END      AS Comment		  --不予再聘之各項理由人數-轉任校內專任教師
,CASE WHEN reasons = '7' THEN SUM(COUNT) ELSE 0 END      AS Cam_Pos		  --不予再聘之各項理由人數-轉任校內其他職務
,CASE WHEN reasons = '8' THEN SUM(COUNT) ELSE 0 END      AS Desire		  --不予再聘之各項理由人數-無繼續任教意願
,CASE WHEN reasons = '9' THEN SUM(COUNT) ELSE 0 END      AS Satisfy		  --不予再聘之各項理由人數-教學滿意度不佳
,CASE WHEN reasons = '10' THEN SUM(COUNT) ELSE 0 END     AS Student		  --不予再聘之各項理由人數-因學生選課人數未達開課標準
,CASE WHEN reasons = '11' THEN SUM(COUNT) ELSE 0 END     AS Oth_Pos		  --不予再聘之各項理由人數-轉任其他學校(機關或組織)專任職務
,CASE WHEN reasons = '12' THEN SUM(COUNT) ELSE 0 END     AS Agree		  	--不予再聘之各項理由人數-兼任教師本職機關未同意授課
,CASE WHEN reasons = '13' THEN SUM(COUNT) ELSE 0 END     AS Coo_Time	  	--不予再聘之各項理由人數-未能配合課程安排時間
,CASE WHEN reasons = '14' THEN SUM(COUNT) ELSE 0 END     AS Healthy		  --不予再聘之各項理由人數-兼任教師個人健康因素
,CASE WHEN reasons = '15' THEN SUM(COUNT) ELSE 0 END     AS Career		  --不予再聘之各項理由人數-兼任教師個人生涯規劃
,CASE WHEN reasons = '16' THEN SUM(COUNT) ELSE 0 END     AS Review		  --不予再聘之各項理由人數-經學校聘任程序審議後，未通過聘任
,CASE WHEN reasons = '17' THEN SUM(COUNT) ELSE 0 END     AS Deadly		  --不予再聘之各項理由人數-死亡
,CASE WHEN reasons = '18' THEN SUM(COUNT) ELSE 0 END     AS Other		  	--不予再聘之各項理由人數-其他因素

	, CASE WHEN UNIVERSITY_MTL.UNIVERSITY_STATE!='Current' THEN UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY ELSE UNIVERSITY_MTL.UNIVERSITY_KEY END AS UNIVERSITY_KEY
	,source.ACTIVE
	
	--select *
	FROM sird_part_time_teacher_not_rehire_reasons source
	
	INNER JOIN  dbo.SYS_B_UNIVERSITY AS U ON source.university_key = U.UNIVERSITY_KEY
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE' 
	INNER JOIN  dbo.SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	JOIN OPENDATA_B_SBRD_UNIVERSITY_MTL UNIVERSITY_MTL ON UNIVERSITY_MTL.STAT_UNIVERSITY_ID=U.UNIVERSITY_ID	
	where U.UNIVERSITY_TYPE NOT IN ('AIR')
	GROUP BY
	YEAR,U.UNIVERSITY_ID, U.UNIVERSITY_KIND,U.UNIVERSITY_TYPE, SL.DATA_NAME,SL1.DATA_NAME, U.UNIVERSITY_NAME
	
	, UNIVERSITY_MTL.UNIVERSITY_STATE, UNIVERSITY_MTL.UNIVERSITY_GROUP_KEY, UNIVERSITY_MTL.UNIVERSITY_KEY
	,source.ACTIVE
	,reasons

)TOP1
GROUP BY
YEAR, UNIVERSITY_ID, BUILD_TYPE_ID, UNIVERSITY_TYPE_ID, BUILD_TYPE_NAME, UNIVERSITY_TYPE_NAME
, UNIVERSITY_NAME
--,reasons
, UNIVERSITY_KEY
, ACTIVE

--ORDER BY YEAR,UNIVERSITY_ID,ISCED_ID,DEPARTMENT_NAME,SORTING_CODE





```



