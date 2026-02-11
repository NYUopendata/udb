# ERD Cluster #0 — ISOLATED

> Tables: 62
> Generated: 2026-02-11T10:25:32

## Entity Relationship Diagram

```mermaid
erDiagram
    DEPARTMENTWEBADDRESSERROR {
        int id
        nchar_10 UniversityId
        nvarchar_150 UniversiName
        nvarchar_10 CollegeId
        nvarchar_150 CollegeName
        nvarchar_150 DepartmentSourceId
        nvarchar_150 DepartmentId
        nvarchar_150 DepartmentName
        nvarchar_250 WebAddress
        nvarchar_50 IsAccess
        int year
        nvarchar_10 datasource
        nvarchar_50 reason
    }

    ORAGAN_RELATION {
        nvarchar_12 RELATION_KEY PK
        int RELATION_SERIAL_KEY PK
        nvarchar_150 JOB_TITLE
        nvarchar_150 ORGANE
        nvarchar_150 R_JOB_TITLE
        nvarchar_150 R_ORGAN
        int SEQ
        int ORGAN_SEQ
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    QA_OPENDATA_STAT_AUDIT_FORM {
        int RPT_SEQ PK
        nvarchar_12 QA_OPENDATA_STAT_KEY
        int QA_OPENDATA_STAT_SERIAL_KEY
        nvarchar_12 PERIOD_KEY
        nvarchar_12 SECTION
        nvarchar_100 FORM_KEY
        nvarchar_15 CHECK_STATUS
        nvarchar_200 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    QA_OPENDATA_STAT_AUDIT_NOTIFY {
        int RPT_SEQ PK
        nvarchar_12 AUDIT_NOTIFY_KEY
        int AUDIT_NOTIFY_SERIAL_KEY
        nvarchar_12 PERIOD_KEY
        nvarchar_12 SECTION
        varchar_12 UNIVERSTIY_KEY
        nvarchar_30 ITEM_TYPE
        int NOTIFY_COUNT
        nvarchar_200 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    QA_OPENDATA_STAT_AUDIT_RESULT {
        int RPT_SEQ PK
        nvarchar_12 AUDIT_RESULT_KEY
        int AUDIT_RESULT_SERIAL_KEY
        nvarchar_50 QA_OPENDATA_STAT_KEY
        nvarchar_12 ERROR_ID
        nvarchar_200 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 UNIVERSITY_KEY
    }

    QA_OPENDATA_STAT_AUDIT_SIGNATURE {
        int RPT_SEQ PK
        nvarchar_12 AUDIT_SIGNATURE_KEY
        int AUDIT_SIGNATURE_SERIAL_KEY
        nvarchar_12 PERIOD_KEY
        nvarchar_50 UNIVERSITY_KEY
        nvarchar_1 HAVE_FILE
        nvarchar_200 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_12 SECTION
        varchar_25 ENTITY_STATUS
    }

    QA_OPENDATA_STAT_FORM {
        int RPT_SEQ PK
        nvarchar_12 QA_OPENDATA_STAT_KEY
        int QA_OPENDATA_STAT_SERIAL_KEY
        nvarchar_12 PERIOD_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_100 FORM_NAME
        nvarchar_80 CONTROLLER
        nvarchar_80 ACTION
        nvarchar_1 CHECK_STATUS
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_200 COMMENT
    }

    QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT_TABLE {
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

    QCT_EXPERTISE_ERROR {
        int RPT_SEQ PK
        nvarchar_12 EXPERTISE_ERROR_KEY
        int EXPERTISE_ERROR_SERIAL_KEY
        nvarchar_50 TEACHER_KEY
        nvarchar_15 ERROR_COLUMN
        nvarchar_12 ERROR_ID
        nvarchar_200 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    QC_TEACHER_EXPERTISE {
        int RPT_SEQ PK
        nvarchar_12 QC_TEACHER_KEY
        int QC_TEACHER_SERIAL_KEY
        nvarchar_12 PERIOD_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_100 UNIT_NAME
        nvarchar_12 TEACHER_KEY
        nvarchar_250 HIS_EXPERTISE
        nvarchar_1 CHECK_STATUS
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_30 DATA_SOURCE
    }

    SBRD_UNIVERSITY_MTL {
        int RPT_SEQ PK
        varchar_12 UNIVERSITY_KEY
        int UNIVERSITY_SERIAL_KEY
        varchar_12 STAT_UNIVERSITY_ID
        varchar_12 EXTERNAL_UNIVERSITY_ID
        varchar_12 UNIVERSITY_GROUP_KEY
        varchar_120 UNIVERSITY_CHT_NAME
        varchar_120 UNIVERSITY_ENG_NAME
        varchar_25 BUILD_TYPE
        varchar_25 UNIVERSITY_TYPE
        varchar_25 UNIVERSITY_STATE
        int UNIVERSITY_VERSION
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SBRM_STEP {
        int RPT_SEQ PK
        nvarchar_12 STEP_KEY
        int STEP_SERIAL_KEY
        nvarchar_50 STEP_ID
        nvarchar_50 STEP_NAME
        nvarchar_20 STEP_TYPE
        nvarchar_80 STEP_DESC
        nvarchar_50 CONTROLLER
        nvarchar_50 ACTION
        nvarchar_200 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SBRM_STEP_USER {
        int RPT_SEQ PK
        nvarchar_12 STEP_USER_KEY
        int STEP_USER_SERIAL_KEY
        nvarchar_12 STEP_KEY
        nvarchar_12 USER_TYPE
        nvarchar_12 USER_KEY
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SBR_REPORT_DISPLAY {
        int RPT_SEQ PK
        varchar_12 REPORT_DISPLAY_KEY
        int REPORT_DISPLAY_SERIAL_KEY
        varchar_100 REPORT_ID
        varchar_120 REPORT_NAME
        varchar_120 REPORT_DESC
        int REPORT_SEQ
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 REPORT_GROUP_KEY
        varchar_20 DISPLAY_ON_OPENDATA
        varchar_30 COLLECTION_TIME
        varchar_12 LINE_WRAP
        varchar_20 DATA_YEAR
        varchar_1 DATA_UN_UPDATE
    }

    SBR_REPORT_DISPLAY_CONTACT {
        int RPT_SEQ PK
        varchar_12 DISPLAY_CONTACT_KEY
        int DISPLAY_CONTACT_SERIAL_KEY
        varchar_12 REPORT_DISPLAY_KEY
        varchar_100 CONTACT
        varchar_100 CONTACT_PHONE
        varchar_400 REPORT_SOURCE
        int SEQ
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SBR_REPORT_DISPLAY_FORM {
        int REPORT_DISPLAY_FORM_KEY PK
        int YEAR
        varchar_100 REPORT_ID
        varchar_20 VERSION
        varchar_255 SHEET_COLUMN
        nvarchar_255 SHEET_HEADER
        int SHEET_SEQ
        varchar_1 ACTIVE
        datetime TRX_DATE
        varchar_20 STATUS
    }

    SBR_REPORT_GROUP {
        int RPT_SEQ PK
        varchar_12 REPORT_GROUP_KEY
        int REPORT_GROUP_SERIAL_KEY
        varchar_500 GROUP_ID
        varchar_120 GROUP_NAME
        varchar_500 GROUP_DESC
        int GROUP_SEQ
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_120 GROUP_TYPE
    }

    SBR_REPORT_IMPORT {
        int RPT_SEQ PK
        varchar_12 REPORT_IMPORT_KEY
        int REPORT_IMPORT_SERIAL_KEY
        varchar_120 REPORT_ID
        varchar_120 REPORT_NAME
        varchar_120 REPORT_DESC
        int REPORT_SEQ
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SBR_REPORT_OPERATOR {
        int RPT_SEQ PK
        varchar_12 REPORT_OPERATOR_KEY
        int REPORT_OPERATOR_SERIAL_KEY
        varchar_12 REPORT_DISPLAY_KEY
        varchar_12 OPERATOR_KEY
        varchar_12 OPERATOR_TYPE
        varchar_100 OPERATOR_STATUS
        int REPORT_SEQ
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SQCM_UNIVERSITY {
        int RPT_SEQ PK
        nvarchar_12 QC_ENTITY_KEY
        int QC_ENTITY_SERIAL_KEY
        varchar_10 QC_TYPE
        varchar_10 UNIVERSITY_DATA_TYPE
        varchar_12 UNIVERSITY_KEY
        int UNIVERSITY_SERIAL_KEY
        varchar_12 WORK_KEY
        int WORK_SERIAL_KEY
        nvarchar_12 STEP_KEY
        int STEP_SERIAL_KEY
        varchar_12 QC_USER_KEY
        int QC_USER_SERIAL_KEY
        varchar_19 QC_DATE
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SSYS_COMBOBOX_LIST {
        varchar_12 COMBOBOX_KEY
        int COMBOBOX_SERIAL_KEY
        varchar_40 DATA_TYPE
        varchar_80 DATA_ID
        varchar_800 DATA_NAME
        int SORTING_CODE
        varchar_1 DEFAULT_VALUE
        varchar_80 RESERVE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SSYS_COMBOBOX_LIST_TYPE {
        int RPT_SEQ PK
        varchar_12 COMBOBOX_TYPE_KEY
        int COMBOBOX_TYPE_SERIAL_KEY
        varchar_40 DATA_TYPE
        varchar_40 DATA_TYPE_NAME
        varchar_1 DATA_TYPE_DISPLAN
        int DATA_LENGTH
        varchar_80 RESERVE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    STAT_ISCED {
        int RPT_SEQ
        varchar_12 ISCED_F_KEY
        int ISCED_F_SERIAL_KEY
        nvarchar_50 ISCED_CURRENT_ID
        nvarchar_50 ISCED_PARENT_ID
        nvarchar_50 ISCED_PATH
        nvarchar_50 ISCED_LEVEL
        nvarchar_12 ISCED_ID
        nvarchar_35 CHT_NAME
        nvarchar_70 ENG_NAME
        nvarchar_25 FILED_TYPE
        nvarchar_400 COMMENT
        int ISCED_VER
        varchar_40 GENCODE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varbinary_892 LEVEL_BIN
    }

    SWIP_ENTITY {
        int RPT_SEQ PK
        nvarchar_12 ENTITY_KEY
        int ENTITY_SERIAL_KEY
        nvarchar_40 ENTITY_ID
        nvarchar_50 ENTITY_NAME
        nvarchar_20 ENTITY_STATUS
        nvarchar_20 ENTITY_TYPE
        nvarchar_12 FLOW_KEY
        int FLOW_SERIAL_KEY
        nvarchar_12 WORK_KEY
        nvarchar_12 STEP_KEY
        nvarchar_200 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_DEP_DET_WRONG {
        nvarchar_12 DET_WRONG_KEY PK
        int DET_WRONG_SERIAL_KEY PK
        nvarchar_12 DATA_SOURCE
        nvarchar_12 CUSTOMIEZ_UNIVERSITY_ID
        nvarchar_12 CUSTOMIEZ_COLLEGE_ID
        nvarchar_12 CUSTOMIEZ_DEPARTMENT_ID
        nvarchar_12 DEP_DET_ID
        nvarchar_100 DEP_CLASS_NAME
        nvarchar_100 DEP_DET_NAME
        nvarchar_12 STATUS
        nvarchar_12 DEGREE
        int TOTAL_CLASS
        numeric_18_0 MAX_REQUIRED_CREDIT
        numeric_18_0 REQUIRED_CREDIT
        numeric_18_0 MAX_REQUIRED_YEAR
        numeric_18_0 REQUIRED_YEAR
        nvarchar_100 COMMENT
        nvarchar_100 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
        nvarchar_150 UniversityName
        nvarchar_150 CollegeName
        nvarchar_150 DepartmentName
    }

    SYS_B_DOWLOAD_DET {
        varchar_12 DOWLOAD_DET_KEY PK
        int DOWLOAD_DET_SERIAL_KEY PK
        varchar_50 IP_ADR
        varchar_100 COUNTRY_CODE
        varchar_140 COUNTRY_NAME
        varchar_100 REGION_CODE
        varchar_140 REGION_NAME
        varchar_140 CITY
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_DOWNLOAD {
        varchar_12 DOWNLOAD_KEY PK
        int DOWNLOAD_SERIAL_KEY PK
        varchar_12 USER_ID
        varchar_40 IP_ADR
        varchar_400 RPT_NAME
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_FILE {
        int RPT_SEQ PK
        varchar_12 FILE_KEY
        int FILE_SERIAL_KEY
        varchar_12 DATA_KEY
        varchar_100 FILE_ID
        varchar_150 FILE_NAME
        varchar_250 FILE_PATH
        int FILE_SIZE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_FUNCTION {
        int RPT_SEQ PK
        varchar_12 FUNCTION_KEY
        int FUNCTION_SERIAL_KEY
        varchar_40 FUNCTION_ID
        varchar_80 FUNCTION_NAME
        varchar_100 FUNCTION_DESC
        varchar_12 FUNCTION_TYPE
        varchar_12 ROOT_TYPE
        varchar_12 FATHER_FUNCTION_KEY
        int SEQUENCE
        varchar_1 SUB_ITEM
        varchar_200 ACTION
        varchar_200 CONTROLLER
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_NOTICE {
        varchar_12 NOTICE_KEY
        int NOTICE_SERIAL_KEY
        varchar_8 WEB_SITE
        varchar_150 NOTICE_TITLE
        varchar_50 CONTENT_TITLE
        nvarchar_2400 NOTICE_CONTENT
        varchar_100 REGARDS
        varchar_50 UNIT
        varchar_12 NOTICE_GROUP
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
        varchar_50 FILE_NAME
    }

    SYS_B_PERIOD {
        varchar_12 PERIOD_KEY
        int PERIOD_SERIAL_KEY
        int YEAR
        int SEMESTER
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_POSTAL_CODE {
        int RPT_SEQ PK
        varchar_5 POSTAL_CODE
        varchar_50 COUNTY_NAME
        varchar_50 DISTRICT_NAME
        varchar_50 ROAD_NAME
        varchar_50 DELIVERY_RANGE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_UNIT {
        int RPT_SEQ PK
        nvarchar_12 UNIT_KEY
        int UNIT_SERIAL_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 CUSTOMIEZ_UNIT_ID
        nvarchar_80 UNIT_NAME
        nvarchar_10 UNIT_TYPE
        nvarchar_100 E_MAIL
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_20 FAX
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_20 PHONE
        nvarchar_10 EXTENSION
        nvarchar_250 WEB_ADDRESS
        nvarchar_1 INDEPENDENT_ENGAGE
        nvarchar_1 INDEPENDENT_RESEARCH
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_UNIVERSITY_AREA {
        nvarchar_12 UNIVERSITY_AREA_KEY
        int UNIVERSITY_AREA_SERIAL_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_80 AREA_NAME
        nvarchar_1 UNIVERSITY_TYPE
        nvarchar_12 ADDRESS_NUMBER
        nvarchar_200 ADDRESS
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_100 PHONE
        nvarchar_100 WEB_ADDRESS
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_100 FAX
        nvarchar_100 EXTENSION
        nvarchar_12 COUNTY_ID
        nvarchar_1 COL_OF_LEETER
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
        nvarchar_12 THIRD_DISTRICT
    }

    SYS_B_UNIVERSITY_DETAIL {
        nvarchar_12 DETAIL_KEY
        int DETAIL_SERIAL_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_20 MODFIY_TYPE
        nvarchar_19 DATE
        nvarchar_100 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_UNI_TEA {
        nvarchar_12 UNI_TEA_KEY
        int UNI_TEA_SERIAL_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 TEACHER_KEY
        nvarchar_12 REGULAR
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_UNI_UNIT {
        nvarchar_12 UNI_UNIT_KEY PK
        int UNI_UNIT_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 CUSTOMIEZ_UNIT_ID
        nvarchar_40 UNIT_NAME
        nvarchar_12 UNIT_TYPE
        nvarchar_1 INDEPENDENT_ENGAGE
        nvarchar_1 INDEPENDENT_RESEARCH
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_USER {
        int RPT_SEQ PK
        varchar_12 USER_KEY
        int USER_SERIAL_KEY
        varchar_40 USER_ID
        nvarchar_80 USER_NAME
        varchar_40 JOB_TITLE
        varchar_255 ACCOUT_SECRETKEY
        varchar_100 PASSWORD
        varchar_100 E_MAIL
        varchar_40 TELEPHONE
        varchar_40 EXTENSION
        varchar_40 IP_ADR
        varchar_40 MOBILE_PHONE
        varchar_1 FIRST_TIME
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_8 ORGAN_ID
        varchar_100 ORGAN_NAME
        varchar_100 PWD
        int ERROR_TIMES
    }

    SYS_B_USER_GROUP {
        int RPT_SEQ PK
        varchar_12 USER_GROUP_KEY
        int USER_GROUP_SERIAL_KEY
        varchar_40 USER_GROUP_ID
        varchar_80 USER_GROUP_NAME
        varchar_200 USER_GROUP_DESC
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_USER_GROUP_FUNCTION {
        int RPT_SEQ PK
        varchar_12 USER_GROUP_FUN_KEY
        int USER_GROUP_FUN_SERIAL_KEY
        varchar_12 USER_GROUP_KEY
        varchar_12 FUNCTION_KEY
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_USER_GROUP_MATCH {
        int RPT_SEQ PK
        varchar_12 USER_GROUP_MATCH_KEY
        int USER_GROUP_MATCH_SERIAL_KEY
        varchar_12 USER_KEY
        varchar_12 USER_GROUP_KEY
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_DEP_TEACHER_WRONG {
        nvarchar_12 DEP_T_WRONG_KEY PK
        int DEP_T_WRONG_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_ID
        nvarchar_12 P_COLLEGE_KEY
        nvarchar_12 P_DEPARTMENT_KEY
        nvarchar_80 TEACHER_NAME
        nvarchar_40 JOB_TITLE
        nvarchar_40 RANK
        nvarchar_100 ORGAN
        nvarchar_100 EXPERTISE
        nvarchar_100 EDUCATION
        nvarchar_100 EDUCATION_RANK
        nvarchar_100 OFFICE
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_100 PHONE
        nvarchar_100 EXTENSION
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_100 FAX
        nvarchar_100 EMAIL
        nvarchar_100 TRANSFER
        nvarchar_100 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_PAPER_ERROR_LIST {
        nvarchar_12 ERROR_KEY PK
        int ERROR_SERIAL_KEY PK
        nvarchar_50 UNIVERSITY_KEY
        nvarchar_12 ERROR_KIND
        nvarchar_12 ERROR_ID
        nvarchar_200 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_QUERY_EDU_SYSTEM {
        nvarchar_12 EDU_SYSTEM_KEY PK
        int EDU_SYSTEM_SERIAL_KEY PK
        nvarchar_100 QUERY_EDU_SYSTEM
        nvarchar_100 QUERY_EDU_SYSTEM_NAME
        nvarchar_12 BASIC_EDU_SYSTEM
        int SORING_CODE
        nvarchar_12 LEVEL
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_TEACHER_QUERY_TEMP {
        nvarchar_12 TEACHER_QUERY_KEY PK
        int TEACHER_QUERY_SERIAL_KEY PK
        int YEAR
        nvarchar_12 UKIND
        nvarchar_12 UTYPE
        nvarchar_12 UNIVERSITY_ID
        nvarchar_20 UNIVERSITY_KIND
        nvarchar_20 UNIVERSITY_TYPE
        nvarchar_100 UNIVERSITY_NAME
        nvarchar_6 DEPARTMENT_ID
        nvarchar_200 DEPARTMENT_NAME
        nvarchar_12 TEACHER_KEY
        nvarchar_100 TEACHER_NAME
        nvarchar_8 REGULAR
        nvarchar_8 POSITION
        nvarchar_20 TRANSFER
        nvarchar_8 RANKNO
        nvarchar_20 RANK
        nvarchar_250 EXPERTISE
        nvarchar_200 WEB_ADDRESS
        nvarchar_20 IMPORT_TYPE
        nvarchar_1 CHECK_STATUS
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_UNIVERSITY {
        varchar_12 UNIVERSITY_LIST_KEY PK
        int UNIVERSITY_LIST_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_KIND
        nvarchar_12 UNIVERSITY_TYPE
        nvarchar_12 UNIVERSITY_SORT
        varchar_12 UNIVERSITY_ID
        varchar_100 UNIVERSITY_NAME
        varchar_1 IS_OLD
        varchar_4 DATABASE_UNIVERSITY_ID
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_SEQ {
        varchar_20 ID PK
        varchar_50 DESCRIPTION
        bigint NOW_VALUE
        int START_VAL
        bigint MAX_VAL
        int ID_LEN
    }

    SYS_SYSTEM_DET {
        varchar_12 SYSTEM_DET_KEY PK
        int SYSTEM_DET_SERIAL_KEY
        varchar_12 UNIVERSITY_TYPE
        varchar_12 SCHOOL_SYSTEM
        varchar_40 SYSTEM_NAME
        varchar_12 SYSTEM_TYPE
        varchar_12 DATA_ID
        varchar_12 STATIC_DNS
        varchar_12 STATIC_LEVEL
        varchar_12 DATABASE_DATA_CODE
        int SORTING
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    TEST {
        nvarchar_150 TEACHER_NAME
        nvarchar_150 EXPERTISE
    }

    ULIST_ORGANIZE {
        int RPT_SEQ PK
        varchar_12 ORGANIZE_KEY
        int ORGANIZE_SERIAL_KEY
        varchar_12 PROFILE_KEY
        varchar_12 ORGANIZE_FATHER_KEY
        varchar_12 ORGANIZE_ID
        varchar_100 EXTERNAL_ORGANIZE_ID
        varchar_100 ORGANIZE_NAME
        varchar_25 ORGANIZE_CATEGORY
        varchar_10 ORGANIZE_TYPE
        int ORGANIZE_LEVEL
        nvarchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ULIST_ORGANIZE_CONTACT {
        int RPT_SEQ PK
        varchar_12 ORGANIZE_CONTACT_KEY
        int ORGANIZE_CONTACT_SERIAL_KEY
        varchar_12 ORGANIZE_KEY
        nvarchar_100 E_MAIL
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_20 FAX
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_20 PHONE
        nvarchar_20 EXTENSION
        nvarchar_100 WEB_ADDRESS
        nvarchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ULIST_ORGANIZE_INFO {
        int RPT_SEQ PK
        varchar_12 ORGANIZE_INFO_KEY
        int ORGANIZE_INFO_SERIAL_KEY
        varchar_12 ORGANIZE_KEY
        nvarchar_1 HAVE_SELF_ENGAGE_TEACHER
        nvarchar_1 HAVE_SELF_RESEARCH_RESULT
        nvarchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ULIST_SCHOOL_SYSTEM {
        int RPT_SEQ PK
        varchar_12 SCHOOL_SYSTEM_KEY
        int SCHOOL_SYSTEM_SERIAL_KEY
        varchar_12 ORGANIZE_KEY
        nvarchar_12 SCHOOL_SYSTEM_ID
        nvarchar_100 CLASS_NAME
        numeric_18_0 MAX_REQUIRED_CREDIT
        numeric_18_0 REQUIRED_CREDIT
        numeric_18_0 MAX_REQUIRED_YEAR
        numeric_18_0 REQUIRED_YEAR
        nvarchar_800 REMARK
        nvarchar_1 STATUS
        nvarchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ULIST_SEARCH_RESULT {
        int Year
        nvarchar_12 BuildTypeId
        varchar_800 BuildTypeName
        nvarchar_12 InstitutionTypeId
        varchar_800 institutionTypeName
        nvarchar_12 id
        nvarchar_12 StatId
        nvarchar_80 ChtName
        nvarchar_12 CountyId
        varchar_800 CountyName
        nvarchar_200 Address
        nvarchar_100 WebSite
        nvarchar_40 CollegeName
        nvarchar_12 DepartmentKey
        nvarchar_2 board
        nvarchar_35 boardName
        nvarchar_3 narrow
        nvarchar_35 narrowName
        nvarchar_4 detailed
        nvarchar_35 detailedName
        nvarchar_5 moredetailed
        nvarchar_35 moredetailedName
        nvarchar_12 IscedId
        nvarchar_50 DepartmentName
        nvarchar_250 DepartmentWebSite
        nvarchar_100 EducationSystem
        varchar_12 Degree
        int Sorting
    }

    ULIST_SEARCH_SIMPLE_RESULT {
        nvarchar_12 Id
        nvarchar_12 StatId
        nvarchar_12 BuildTypeId
        varchar_800 BuildTypeName
        nvarchar_12 InstitutionTypeId
        varchar_800 InstitutionTypeName
        nvarchar_80 ChtName
        nvarchar_100 EngName
        nvarchar_12 CountyId
        varchar_800 CountyName
        nvarchar_200 ADDRESS
        nvarchar_100 WebSite
    }

    ULIST_STAFF {
        int RPT_SEQ PK
        nvarchar_12 STAFF_KEY
        int STAFF_SERIAL_KEY
        nvarchar_12 STAFF_ID
        nvarchar_12 EXTERNAL_STAFF_ID
        nvarchar_120 STAFF_TYPE
        nvarchar_100 NAME
        nvarchar_12 GENDER
        nvarchar_12 CONTRACK_RANK
        nvarchar_50 EXPERTISIE
        nvarchar_50 EDUCATION_SCHOOL
        nvarchar_50 EDUCATION_DEPARTMENT
        nvarchar_50 EDUCATION_DEGREE
        nvarchar_50 EMPLOYED_STATE
        nvarchar_50 TRANSFER_STATE
        nvarchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ULIST_STAFF_POSTION {
        int RPT_SEQ PK
        nvarchar_12 STAFF_POSTION_KEY
        int STAFF_POSTION_SERIAL_KEY
        nvarchar_12 ORGANIZE_KEY
        nvarchar_12 STAFF_KEY
        nvarchar_120 STAFF_TYPE
        nvarchar_12 JOB_TITLE
        nvarchar_1 IS_AGENT
        nvarchar_100 AGENT_NAME
        nvarchar_100 E_MAIL
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_20 FAX
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_20 PHONE
        nvarchar_20 EXTENSION
        nvarchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ULIST_UNIVERSITY_ADDRESS {
        int RPT_SEQ PK
        nvarchar_12 ADDRESS_KEY
        int ADDRESS_SERIAL_KEY
        nvarchar_12 PROFILE_KEY
        nvarchar_80 AREA_NAME
        nvarchar_1 AREA_TYPE
        nvarchar_12 COUNTY_ID
        nvarchar_12 THIRD_DISTRICT
        nvarchar_12 ADDRESS_NUMBER
        nvarchar_200 ADDRESS
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_100 PHONE
        nvarchar_100 WEB_ADDRESS
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_100 FAX
        nvarchar_100 EXTENSION
        nvarchar_1 IS_PLACE_OF_DELIVERY
        nvarchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ULIST_UNIVERSITY_HISTORY {
        int RPT_SEQ PK
        nvarchar_12 HISTORY_KEY
        int HISTORY_SERIAL_KEY
        nvarchar_12 PROFILE_KEY
        nvarchar_30 MILESTONE
        nvarchar_19 DATE
        nvarchar_50 REMARK
        nvarchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    ULIST_UNIVERSITY_PROFILE {
        int RPT_SEQ PK
        nvarchar_12 PROFILE_KEY
        int PROFILE_SERIAL_KEY
        nvarchar_12 PERIOD_KEY
        nvarchar_12 SECTION
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_120 WEB_ADDRESS
        nvarchar_1800 INTRODUCTION
        nvarchar_1 HAVE_DATA
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    UNITWEBADDRESSERROR {
        int Id
        nvarchar_50 UniversityId
        nvarchar_150 UniversityName
        nvarchar_50 UnitId
        nvarchar_150 UnitName
        nvarchar_250 WebAddress
        nvarchar_50 IsAccess
        int year
        nvarchar_10 datasource
        nvarchar_50 reason
    }

    UNIVERSITYWEBADDRESSERROR {
        int Id
        nvarchar_50 UniversityId
        nvarchar_150 UniversityName
        nvarchar_250 WebAddress
        nvarchar_50 IsAccess
        int year
        nvarchar_10 datasource
        nvarchar_50 reason
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [DEPARTMENTWEBADDRESSERROR](../tables/DEPARTMENTWEBADDRESSERROR.md) | 13 |
| 2 | [ORAGAN_RELATION](../tables/ORAGAN_RELATION.md) | 12 |
| 3 | [QA_OPENDATA_STAT_AUDIT_FORM](../tables/QA_OPENDATA_STAT_AUDIT_FORM.md) | 12 |
| 4 | [QA_OPENDATA_STAT_AUDIT_NOTIFY](../tables/QA_OPENDATA_STAT_AUDIT_NOTIFY.md) | 13 |
| 5 | [QA_OPENDATA_STAT_AUDIT_RESULT](../tables/QA_OPENDATA_STAT_AUDIT_RESULT.md) | 11 |
| 6 | [QA_OPENDATA_STAT_AUDIT_SIGNATURE](../tables/QA_OPENDATA_STAT_AUDIT_SIGNATURE.md) | 13 |
| 7 | [QA_OPENDATA_STAT_FORM](../tables/QA_OPENDATA_STAT_FORM.md) | 14 |
| 8 | [QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT_TABLE](../tables/QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT_TABLE.md) | 13 |
| 9 | [QCT_EXPERTISE_ERROR](../tables/QCT_EXPERTISE_ERROR.md) | 11 |
| 10 | [QC_TEACHER_EXPERTISE](../tables/QC_TEACHER_EXPERTISE.md) | 14 |
| 11 | [SBRD_UNIVERSITY_MTL](../tables/SBRD_UNIVERSITY_MTL.md) | 16 |
| 12 | [SBRM_STEP](../tables/SBRM_STEP.md) | 14 |
| 13 | [SBRM_STEP_USER](../tables/SBRM_STEP_USER.md) | 10 |
| 14 | [SBR_REPORT_DISPLAY](../tables/SBR_REPORT_DISPLAY.md) | 17 |
| 15 | [SBR_REPORT_DISPLAY_CONTACT](../tables/SBR_REPORT_DISPLAY_CONTACT.md) | 12 |
| 16 | [SBR_REPORT_DISPLAY_FORM](../tables/SBR_REPORT_DISPLAY_FORM.md) | 10 |
| 17 | [SBR_REPORT_GROUP](../tables/SBR_REPORT_GROUP.md) | 12 |
| 18 | [SBR_REPORT_IMPORT](../tables/SBR_REPORT_IMPORT.md) | 11 |
| 19 | [SBR_REPORT_OPERATOR](../tables/SBR_REPORT_OPERATOR.md) | 12 |
| 20 | [SQCM_UNIVERSITY](../tables/SQCM_UNIVERSITY.md) | 18 |
| 21 | [SSYS_COMBOBOX_LIST](../tables/SSYS_COMBOBOX_LIST.md) | 13 |
| 22 | [SSYS_COMBOBOX_LIST_TYPE](../tables/SSYS_COMBOBOX_LIST_TYPE.md) | 12 |
| 23 | [STAT_ISCED](../tables/STAT_ISCED.md) | 19 |
| 24 | [SWIP_ENTITY](../tables/SWIP_ENTITY.md) | 16 |
| 25 | [SYS_B_DEP_DET_WRONG](../tables/SYS_B_DEP_DET_WRONG.md) | 25 |
| 26 | [SYS_B_DOWLOAD_DET](../tables/SYS_B_DOWLOAD_DET.md) | 12 |
| 27 | [SYS_B_DOWNLOAD](../tables/SYS_B_DOWNLOAD.md) | 9 |
| 28 | [SYS_B_FILE](../tables/SYS_B_FILE.md) | 12 |
| 29 | [SYS_B_FUNCTION](../tables/SYS_B_FUNCTION.md) | 17 |
| 30 | [SYS_B_NOTICE](../tables/SYS_B_NOTICE.md) | 15 |
| 31 | [SYS_B_PERIOD](../tables/SYS_B_PERIOD.md) | 9 |
| 32 | [SYS_B_POSTAL_CODE](../tables/SYS_B_POSTAL_CODE.md) | 10 |
| 33 | [SYS_B_UNIT](../tables/SYS_B_UNIT.md) | 20 |
| 34 | [SYS_B_UNIVERSITY_AREA](../tables/SYS_B_UNIVERSITY_AREA.md) | 21 |
| 35 | [SYS_B_UNIVERSITY_DETAIL](../tables/SYS_B_UNIVERSITY_DETAIL.md) | 11 |
| 36 | [SYS_B_UNI_TEA](../tables/SYS_B_UNI_TEA.md) | 10 |
| 37 | [SYS_B_UNI_UNIT](../tables/SYS_B_UNI_UNIT.md) | 12 |
| 38 | [SYS_B_USER](../tables/SYS_B_USER.md) | 22 |
| 39 | [SYS_B_USER_GROUP](../tables/SYS_B_USER_GROUP.md) | 10 |
| 40 | [SYS_B_USER_GROUP_FUNCTION](../tables/SYS_B_USER_GROUP_FUNCTION.md) | 9 |
| 41 | [SYS_B_USER_GROUP_MATCH](../tables/SYS_B_USER_GROUP_MATCH.md) | 9 |
| 42 | [SYS_DEP_TEACHER_WRONG](../tables/SYS_DEP_TEACHER_WRONG.md) | 24 |
| 43 | [SYS_PAPER_ERROR_LIST](../tables/SYS_PAPER_ERROR_LIST.md) | 10 |
| 44 | [SYS_QUERY_EDU_SYSTEM](../tables/SYS_QUERY_EDU_SYSTEM.md) | 11 |
| 45 | [SYS_RPT_TEACHER_QUERY_TEMP](../tables/SYS_RPT_TEACHER_QUERY_TEMP.md) | 26 |
| 46 | [SYS_RPT_UNIVERSITY](../tables/SYS_RPT_UNIVERSITY.md) | 13 |
| 47 | [SYS_SEQ](../tables/SYS_SEQ.md) | 6 |
| 48 | [SYS_SYSTEM_DET](../tables/SYS_SYSTEM_DET.md) | 15 |
| 49 | [TEST](../tables/TEST.md) | 2 |
| 50 | [ULIST_ORGANIZE](../tables/ULIST_ORGANIZE.md) | 16 |
| 51 | [ULIST_ORGANIZE_CONTACT](../tables/ULIST_ORGANIZE_CONTACT.md) | 16 |
| 52 | [ULIST_ORGANIZE_INFO](../tables/ULIST_ORGANIZE_INFO.md) | 11 |
| 53 | [ULIST_SCHOOL_SYSTEM](../tables/ULIST_SCHOOL_SYSTEM.md) | 17 |
| 54 | [ULIST_SEARCH_RESULT](../tables/ULIST_SEARCH_RESULT.md) | 28 |
| 55 | [ULIST_SEARCH_SIMPLE_RESULT](../tables/ULIST_SEARCH_SIMPLE_RESULT.md) | 12 |
| 56 | [ULIST_STAFF](../tables/ULIST_STAFF.md) | 20 |
| 57 | [ULIST_STAFF_POSTION](../tables/ULIST_STAFF_POSTION.md) | 20 |
| 58 | [ULIST_UNIVERSITY_ADDRESS](../tables/ULIST_UNIVERSITY_ADDRESS.md) | 22 |
| 59 | [ULIST_UNIVERSITY_HISTORY](../tables/ULIST_UNIVERSITY_HISTORY.md) | 12 |
| 60 | [ULIST_UNIVERSITY_PROFILE](../tables/ULIST_UNIVERSITY_PROFILE.md) | 13 |
| 61 | [UNITWEBADDRESSERROR](../tables/UNITWEBADDRESSERROR.md) | 10 |
| 62 | [UNIVERSITYWEBADDRESSERROR](../tables/UNIVERSITYWEBADDRESSERROR.md) | 8 |


