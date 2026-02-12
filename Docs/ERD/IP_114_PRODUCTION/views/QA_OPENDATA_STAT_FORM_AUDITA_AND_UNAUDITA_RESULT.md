# QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:05:59

## Table Schema

```mermaid
erDiagram
    QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT {
    int YEAR
    varchar_800 BUILD_TYPE_NAME
    varchar_800 UNIVERSITY_TYPE_NAME
    varchar_12 STAT_UNIVERSITY_ID
    varchar_120 UNIVERSITY_CHT_NAME
    varchar_120 GROUP_NAME
    varchar_100 REPORT_ID
    varchar_120 REPORT_NAME
    nvarchar_12 ERROR_ID
    nvarchar_200 COMMENT
    nvarchar_19 TRX_DATE
    int GROUP_SEQ
    int REPORT_SEQ
    }
```


## CREATE VIEW


```sql









create view [dbo].[QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT] as
/*=========表名=============================================


=========來源===============================================
select * from QA_OPENDATA_STAT_AUDIT_RESULT 


=========修改記錄：=========================================
2018/12/17 宇傑
加入 SERIALNO 追蹤序號
加入full join SBR_REPORT_DISPLAY 顯示全表冊

2020/12/17 宇傑
P.Year=109 修改 (YEAR(GETDATE())-1911)
直接取當年度避免年年都改

=========View===============================================*/
select 
unaudit.YEAR
		,unaudit.BUILD_TYPE_NAME
		,unaudit.UNIVERSITY_TYPE_NAME
		,unaudit.STAT_UNIVERSITY_ID
		,unaudit.UNIVERSITY_CHT_NAME
		,unaudit.GROUP_NAME
		,unaudit.REPORT_ID,unaudit.REPORT_NAME
		,case when audit.ERROR_ID  is not NULL then audit.ERROR_ID  else unaudit.ERROR_ID end as ERROR_ID
		,case when audit.COMMENT is not NULL then audit.COMMENT  else unaudit.COMMENT end as COMMENT
		,case when audit.TRX_DATE is not NULL then audit.TRX_DATE  else unaudit.TRX_DATE end as TRX_DATE		
		,unaudit.GROUP_SEQ
		,unaudit.REPORT_SEQ

 from (
 --select
 -- university_rport.REPORT_ID,university_rport.REPORT_NAME,UMTL.STAT_UNIVERSITY_ID
 select 
		--ROW_NUMBER() OVER(ORDER BY YEAR) AS SERIALNO
		--,
		YEAR
		,university_rport.BUILD_TYPE_NAME
		,university_rport.UNIVERSITY_TYPE_NAME
		,university_rport.STAT_UNIVERSITY_ID
		,university_rport.UNIVERSITY_CHT_NAME
		,university_rport.GROUP_NAME
		,university_rport.REPORT_ID,university_rport.REPORT_NAME
		,'未檢核' as ERROR_ID
		,'' as COMMENT
		,'' as TRX_DATE
		,university_rport.GROUP_SEQ
		,university_rport.REPORT_SEQ
		 from (
		select P.YEAR
			,SL.DATA_NAME AS BUILD_TYPE_NAME
		,SL1.DATA_NAME AS UNIVERSITY_TYPE_NAME
			,UMTL.STAT_UNIVERSITY_ID,UMTL.UNIVERSITY_CHT_NAME
			,SRG.GROUP_NAME
			,AR.QA_OPENDATA_STAT_KEY
			,SRD.REPORT_ID,SRD.REPORT_NAME
			,SRG.GROUP_SEQ
			,SRD.REPORT_SEQ
			,U.USER_KEY
			FROM QA_OPENDATA_STAT_AUDIT_FORM AR
			INNER JOIN SYS_B_PERIOD P ON AR.PERIOD_KEY=P.PERIOD_KEY
			INNER JOIN SBR_REPORT_DISPLAY SRD ON SRD.REPORT_DISPLAY_KEY=AR.FORM_KEY
			INNER JOIN SBR_REPORT_GROUP SRG ON SRD.REPORT_GROUP_KEY=SRG.REPORT_GROUP_KEY
			INNER JOIN SBR_REPORT_OPERATOR SRO ON SRD.REPORT_DISPLAY_KEY=SRO.REPORT_DISPLAY_KEY
			INNER JOIN SYS_B_USER_GROUP SG ON SRO.OPERATOR_KEY=SG.USER_GROUP_KEY
			INNER JOIN SYS_B_USER_GROUP_MATCH SGM ON SG.USER_GROUP_KEY=SGM.USER_GROUP_KEY
			INNER JOIN (SELECT ORGAN_ID,USER_KEY FROM SYS_B_USER WHERE ORGAN_ID !='N') U ON SGM.USER_KEY=U.USER_KEY
			INNER JOIN SBRD_UNIVERSITY_MTL UMTL ON UMTL.STAT_UNIVERSITY_ID=U.ORGAN_ID
			INNER JOIN SSYS_COMBOBOX_LIST SL ON SL.DATA_ID=UMTL.BUILD_TYPE AND SL.DATA_TYPE='BUILD_TYPE'
			INNER JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID=UMTL.UNIVERSITY_TYPE AND SL1.DATA_TYPE='UNIVERSITY_TYPE'
			where  AR.CHECK_STATUS = 'Processing' AND UMTL.UNIVERSITY_STATE='Current' AND 
			P.YEAR=(YEAR(getdate())-1911)  AND AR.SECTION='First'
			--order by STAT_UNIVERSITY_ID
			) university_rport 	
)unaudit 
left join QA_OPENDATA_STAT_FORM_AUDIT_RESULT audit on unaudit.REPORT_ID=audit.REPORT_ID and audit.STAT_UNIVERSITY_ID=unaudit.STAT_UNIVERSITY_ID
--ORDER BY unaudit.STAT_UNIVERSITY_ID		,unaudit.GROUP_SEQ
--		,unaudit.REPORT_SEQ



```



