# ERD Cluster #0 — ISOLATED

> Tables: 58
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    0225GRADETECH {
        int year
        nvarchar_50 code
        nvarchar_50 uname
        int count
    }

    0225GRADETECHDEP_DET {
        int year
        nvarchar_50 code
        nvarchar_50 uname
        nvarchar_50 dep_det
        int count
    }

    CITY_TRANSFER {
        nchar_10 HEDB_CITY
        nchar_10 HEIP_CITY
    }

    GRAUDATEDMASTERANDDOCTORATETHESISDETAIL {
        int RptSeq PK
        varchar_12 GraudatedThesisDetailKey
        int GraudatedThesisDetailSerialKey
        varchar_12 GraudatedThesisMasterKey
        varchar_80 DataType
        varchar_50 DataItem
        decimal_10_3 Value
    }

    HEDB_DEPARTMENT_TRANSFER {
        nvarchar_50 DEPARTMENT_ID
        nvarchar_250 DEPARTMENT_NAME
        nvarchar_50 STATIC_DEPARTMENT_ID
    }

    LEAVE_LOST {
        nvarchar_150 A
        nvarchar_150 B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
    }

    OPENDATA_AREA_NATION__REPORT_VIEW {
        varchar_3 AREA_ID
        varchar_12 AREA_CHT_NAME
        varchar_1 AREA_ENG_NAME
        varchar_12 NATION_ID
        varchar_100 NATION_CHT_NAME
        varchar_100 NATION_ENG_NAME
    }

    PARTICIPATE_COMPETITION_RESULT {
        int RPT_SEQ PK
        varchar_12 COMPETITION_RESULT_KEY
        int COMPETITION_RESULT_SERIAL_KEY
        varchar_12 STUDENT_PARTICIPATE_KEY
        varchar_12 AREA
        int TOTAL_PARTICIPANTS
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    PARTICIPATE_INTERNATIONAL_CONFERENCE_RESULT {
        int RPT_SEQ PK
        varchar_12 CONFERENCE_RESULT_KEY
        int CONFERENCE_RESULT_SERIAL_KEY
        varchar_12 STUDENT_PARTICIPATE_KEY
        varchar_12 AREA
        int NUMBER_OF_VISITED
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    PARTICIPATE_THESIS_RESULT {
        int RPT_SEQ PK
        varchar_12 THESIS_RESULT_KEY
        int THESIS_RESULT_SERIAL_KEY
        varchar_12 STUDENT_PARTICIPATE_KEY
        varchar_20 ARTICLES
        int COUNT
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    R4_MODIFY {
        nvarchar_350 OLD_PROJECT_NAME
        nvarchar_350 NEW_PROJECT_NAME
    }

    REG_LEAVE_TEST {
        nvarchar_150 A
        nvarchar_150 B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
        nvarchar_150 H
        nvarchar_150 I
        nvarchar_150 J
    }

    REG_RESET_OUTPUT_1128 {
        nvarchar_150 A
        nvarchar_150 B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
        nvarchar_150 H
        nvarchar_150 I
        nvarchar_150 J
        nvarchar_150 K
        nvarchar_150 L
        nvarchar_150 M
        nvarchar_150 N
        nvarchar_150 O
        nvarchar_150 P
        nvarchar_150 Q
        nvarchar_150 R
        nvarchar_150 S
        nvarchar_150 AK
        nvarchar_150 AL
        nvarchar_150 AM
        nvarchar_150 AN
        nvarchar_150 AO
        nvarchar_150 AP
        nvarchar_150 AQ
        nvarchar_150 AR
        nvarchar_150 AS
        nvarchar_150 AT
        nvarchar_150 AU
        nvarchar_150 AV
        nvarchar_150 AW
        nvarchar_150 AX
        nvarchar_150 AY
        nvarchar_150 AZ
        nvarchar_150 BA
        nvarchar_150 BB
        nvarchar_150 BC
        nvarchar_150 BD
    }

    REG_REST_TEST {
        nvarchar_150 A
        nvarchar_150 B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
        nvarchar_150 H
        nvarchar_150 I
        nvarchar_150 J
    }

    REST_LOST {
        nvarchar_150 A
        nvarchar_150 B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
    }

    REST_TEST {
        nvarchar_150 A
        nvarchar_150 B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
    }

    SCHOOLACTIVE {
        int 年度
        nvarchar_12 學校統計處代碼
        nvarchar_12 UKIND
        nvarchar_12 UTYPE
        varchar_800 學校類別
        varchar_800 學校體系
        nvarchar_80 學校名稱
        nvarchar_20 三分類
        varchar_12 學門代碼
        varchar_40 學門
        varchar_12 學類代碼
        varchar_40 學類
        varchar_200 單位名稱
        varchar_800 展演活動名稱
        varchar_800 展演主辦單位
        nvarchar_285 國別代碼
        varchar_100 ENGLISH_NAME
        varchar_100 展演活動辦理國別
        varchar_19 展演活動開始日期
        varchar_19 展演活動結束日期
    }

    SIRD_INSTITUTIONAL_EVALUATION {
        int rpt_seq PK
        varchar_12 institutional_evaluation_key
        int version
        int cycle_start
        int cycle_end
        int cycle_seq
        varchar_12 data_source
        varchar_12 university_key
        nvarchar_64 category
        nvarchar_250 value
        varchar_1 have_data
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user_key
        int trx_user_serial_key
        varchar_100 name
    }

    SIRD_MEMBER_OF_THE_BOARD_RELATIVES_BY_BLOOD {
        int rpt_seq PK
        int serial_number
        varchar_25 data_source
        int year
        varchar_25 university_key
        int count
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS {
        int rpt_seq PK
        int serial_number
        int year
        varchar_12 data_source
        varchar_12 university_key
        varchar_20 reasons
        int count
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_PART_TIME_TEACHER_RECRUITMENT {
        int rpt_seq PK
        int serial_number
        int year
        varchar_12 data_source
        varchar_12 university_key
        varchar_20 situation
        varchar_1 major_job
        int count
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_PAYMENT_OF_ACADEMIC_RESEARCH {
        int rpt_seq PK
        int serial_number
        varchar_12 period_key
        varchar_12 data_source
        varchar_12 university_key
        varchar_1 adjustment
        varchar_1 payment
        varchar_25 agreement
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_PAYMENT_OF_ACADEMIC_RESEARCH_AND_BACK_PAY {
        int rpt_seq PK
        int serial_number
        int year
        varchar_12 data_source
        varchar_12 university_key
        varchar_1 adjustment
        varchar_1 payment
        varchar_12 agreement
        varchar_1 back_pay
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_PRIVATE_UNIVERSITY_BACK_PAY {
        int rpt_seq PK
        int serial_number
        int year
        varchar_12 data_source
        varchar_12 university_key
        varchar_1 back_pay
        varchar_19 start_date
        varchar_19 last_date
        varchar_19 improvement_date
        varchar_400 reason
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_REGULAR_COURSE_TEACHING_ALLOCATION {
        int rpt_seq PK
        int serial_number
        varchar_50 teacher_course_id
        varchar_20 teacher_type
        varchar_20 course_type
        int allocation
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS {
        int rpt_seq PK
        int serial_number
        varchar_12 period_key
        varchar_12 data_source
        varchar_12 university_key
        varchar_12 isced_id
        varchar_150 department_name
        varchar_30 class
        int reasons
        decimal_10_2 hours
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS_TEMP {
        int year
        tinyint semester
        nvarchar_4 university_id
        nvarchar_100 university_name
        nchar_10 department_type
        nchar_10 department_id
        nvarchar_150 department_name
        nvarchar_100 teacher_name
        nchar_20 contract_rank
        decimal_18_2 parttime_admin
        decimal_18_2 advisor
        decimal_18_2 teaching_excellence
        decimal_18_2 new_or_seminar
        decimal_18_2 couse
        decimal_18_2 vacation
        decimal_18_2 seconded
        decimal_18_2 other
    }

    SIRD_REGULAR_TEACHER_TEACHING_HOURS {
        int rpt_seq PK
        int serial_number
        varchar_12 period_key
        varchar_12 data_source
        varchar_12 university_key
        varchar_30 class
        decimal_10_2 hours
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES {
        int rpt_seq PK
        int serial_number
        varchar_12 period_key
        varchar_12 data_source
        varchar_12 university_key
        varchar_12 isced_id
        varchar_150 department_name
        varchar_30 class
        varchar_2 reasons
        int count
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES_TEMP {
        int year
        tinyint semester
        nvarchar_4 university_id
        nvarchar_100 university_name
        nchar_10 department_type
        nchar_10 department_id
        nvarchar_150 department_name
        nvarchar_100 teacher_name
        nchar_20 contract_rank
        decimal_18_2 basic_hour
        decimal_18_2 actual_hour
        nchar_10 student
        nchar_10 internship
        nchar_10 advisor
        nvarchar_100 other
    }

    SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES {
        int rpt_seq PK
        int serial_number
        varchar_25 info_id
        varchar_15 employees
        int count
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_STUDENT_INTERNSHIP_EQUITY {
        int rpt_seq PK
        int serial_number
        varchar_70 internship_id
        varchar_15 equity
        varchar_15 item
        int count
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS {
        int rpt_seq PK
        int serial_number
        varchar_50 situation_id
        varchar_15 internship
        decimal_10_2 total_hour
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_STUDENT_INTERNSHIP_PERIOD_STATS {
        int rpt_seq PK
        int serial_number
        varchar_50 situation_id
        varchar_20 internship
        varchar_15 gender
        int count
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SIRD_WORKING_AFTER_RETIREMENT {
        int rpt_seq PK
        int serial_number
        int year
        varchar_12 data_source
        varchar_12 university_key
        varchar_20 position
        int count
        varchar_1 active
        varchar_19 trx_date
        varchar_12 trx_user
        int trx_user_serial_key
    }

    SSYS_COMBOBOX_LIST {
        varchar_12 COMBOBOX_KEY PK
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
        int RPT_SEQ PK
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
    }

    STAT_ISCED_MTL {
        int RPT_SEQ PK
        varchar_12 ISCED_MTL_KEY
        int ISCED_MTL_SERIAL_KEY
        nvarchar_12 STAT_UNIVERSITY_ID
        nvarchar_50 STAT_UNIVERSITY_NAME
        nvarchar_35 DETIAL_ID
        nvarchar_70 DETIAL_NAME
        int ISCED_MTL_VER
        varchar_40 GENCODE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_UNIVERSITY_DETAIL {
        nvarchar_12 DETAIL_KEY PK
        int DETAIL_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_ID
        nvarchar_20 MODFIY_TYPE
        nvarchar_19 DATE
        nvarchar_1000 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_FACTOR {
        varchar_12 FACTOR_KEY PK
        int FACTOR_SERIAL_KEY PK
        varchar_12 FACTOR_TYPE
        varchar_40 FACTOR_ID
        varchar_40 FACTOR_NAME
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_HEIP_EDU_SYSTEM {
        nvarchar_12 EDU_SYSTEM_KEY PK
        int EDU_SYSTEM_SERIAL_KEY PK
        nvarchar_12 HEIP_EDU_SYSTEM
        nvarchar_12 HEIP_EDU_SYSTEM_NAME
        nvarchar_12 BASIC_EDU_SYSTEM
        nvarchar_12 LEVEL
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int SORTING_CODE
    }

    SYS_NATION {
        varchar_12 SYS_NATION_KEY PK
        int SYS_NATION_SERIAL_KEY PK
        varchar_12 STATE
        varchar_12 NATION_ID
        varchar_100 NAME
        varchar_100 ENGLISH_NAME
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_NOTICE_BORAD {
        varchar_12 NOTICE_KEY PK
        int NOTICE_SERIAL_KEY PK
        varchar_200 NOTICE_TITLE
        varchar_600 NOTICE_CONTENT
        varchar_4000 CUSTOM_CONTENT
        varchar_12 NOTICE_GROUP
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_600 CONTENT_TITLE
        nvarchar_600 REGARDS
        nvarchar_600 UNIT
    }

    SYS_OPENINFO_NOTICE_BOARD {
        int Code
        varchar_12 NOTICE_KEY PK
        int NOTICE_SERIAL_KEY PK
        nvarchar_200 NOTICE_TITLE
        nvarchar_200 CONTENT_TITLE
        nvarchar_600 NOTICE_CONTENT
        nvarchar_600 REGARDS
        nvarchar_600 UNIT
        nvarchar_12 NOTICE_GROUP
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_200 FILE_NAME
    }

    SYS_RPT_FUNCTION {
        varchar_12 FUNCTION_KEY PK
        int FUNCTION_SERIAL_KEY PK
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

    SYS_RPT_INDEX {
        varchar_100 INDEX_TYPE
        varchar_100 UNIVERSITY_KIND
        int KIND
        int SORT
        varchar_200 S_NAME
        varchar_200 UNIVERSITY_SORT
        int COUNT
        int SEQ
    }

    SYS_RPT_SCHOOL1_DET {
        varchar_12 RPT_DET_KEY PK
        int RPT_DET_SERIAL_KEY PK
        varchar_12 RPT_KEY PK
        varchar_100 ARCHITECTRUE_CERT
        varchar_800 CERTIFICATE_NUMBER
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    TABLEAU_EX {
        int A
        int B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
        nvarchar_150 H
        nvarchar_150 I
        nvarchar_150 J
        int K
    }

    TABLEAU_EX1 {
        int A
        int B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
        nvarchar_150 H
        nvarchar_150 I
        nvarchar_150 J
        int K
    }

    TABLEAU_EX2 {
        int A
        int B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
        nvarchar_150 H
        nvarchar_150 I
        nvarchar_150 J
        int K
    }

    TABLE_1 {
        nvarchar_150 A
        nvarchar_150 B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
        nvarchar_150 H
        nvarchar_150 I
        nvarchar_150 J
    }

    TABLE_2 {
        int A
        nvarchar_150 B
        nvarchar_150 C
        nvarchar_150 D
        nvarchar_150 E
        nvarchar_150 F
        nvarchar_150 G
        nvarchar_150 H
        nvarchar_150 I
    }

    TABLE_3 {
        nvarchar_50 a
        nvarchar_50 b
        nvarchar_50 c
        nvarchar_50 d
        nvarchar_50 e
        nvarchar_50 f
        int g
        int h
    }

    TESTDEP {
        nvarchar_150 A
        nvarchar_150 B
        nvarchar_50 C
        nvarchar_150 D
    }

    TMP_EXCEL_IMPORT {
        nvarchar_5 AcademicYear
        nvarchar_10 UnivCode
        nvarchar_200 UnivName
        nvarchar_4 a_id
        nvarchar_20 a_name
        nvarchar_4 di_id
        nvarchar_20 di_name
        nvarchar_12 isced_id
        nvarchar_200 DeptName
        nvarchar_50 Degree
        int Cnt1
        int Cnt2
    }

    U_CODE {
        varchar_40 U_CODE
        varchar_40 S_CODE
    }

    WEB_HIT {
        nvarchar_550 cs-uri-stem
        nvarchar_50 date
        int Hits
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [0225GRADETECH](../tables/0225GRADETECH.md) | 4 |
| 2 | [0225GRADETECHDEP_DET](../tables/0225GRADETECHDEP_DET.md) | 5 |
| 3 | [CITY_TRANSFER](../tables/CITY_TRANSFER.md) | 2 |
| 4 | [GRAUDATEDMASTERANDDOCTORATETHESISDETAIL](../tables/GRAUDATEDMASTERANDDOCTORATETHESISDETAIL.md) | 7 |
| 5 | [HEDB_DEPARTMENT_TRANSFER](../tables/HEDB_DEPARTMENT_TRANSFER.md) | 3 |
| 6 | [LEAVE_LOST](../tables/LEAVE_LOST.md) | 7 |
| 7 | [OPENDATA_AREA_NATION__REPORT_VIEW](../tables/OPENDATA_AREA_NATION__REPORT_VIEW.md) | 6 |
| 8 | [PARTICIPATE_COMPETITION_RESULT](../tables/PARTICIPATE_COMPETITION_RESULT.md) | 11 |
| 9 | [PARTICIPATE_INTERNATIONAL_CONFERENCE_RESULT](../tables/PARTICIPATE_INTERNATIONAL_CONFERENCE_RESULT.md) | 11 |
| 10 | [PARTICIPATE_THESIS_RESULT](../tables/PARTICIPATE_THESIS_RESULT.md) | 11 |
| 11 | [R4_MODIFY](../tables/R4_MODIFY.md) | 2 |
| 12 | [REG_LEAVE_TEST](../tables/REG_LEAVE_TEST.md) | 10 |
| 13 | [REG_RESET_OUTPUT_1128](../tables/REG_RESET_OUTPUT_1128.md) | 39 |
| 14 | [REG_REST_TEST](../tables/REG_REST_TEST.md) | 10 |
| 15 | [REST_LOST](../tables/REST_LOST.md) | 7 |
| 16 | [REST_TEST](../tables/REST_TEST.md) | 7 |
| 17 | [SCHOOLACTIVE](../tables/SCHOOLACTIVE.md) | 20 |
| 18 | [SIRD_INSTITUTIONAL_EVALUATION](../tables/SIRD_INSTITUTIONAL_EVALUATION.md) | 16 |
| 19 | [SIRD_MEMBER_OF_THE_BOARD_RELATIVES_BY_BLOOD](../tables/SIRD_MEMBER_OF_THE_BOARD_RELATIVES_BY_BLOOD.md) | 10 |
| 20 | [SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS](../tables/SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS.md) | 11 |
| 21 | [SIRD_PART_TIME_TEACHER_RECRUITMENT](../tables/SIRD_PART_TIME_TEACHER_RECRUITMENT.md) | 12 |
| 22 | [SIRD_PAYMENT_OF_ACADEMIC_RESEARCH](../tables/SIRD_PAYMENT_OF_ACADEMIC_RESEARCH.md) | 12 |
| 23 | [SIRD_PAYMENT_OF_ACADEMIC_RESEARCH_AND_BACK_PAY](../tables/SIRD_PAYMENT_OF_ACADEMIC_RESEARCH_AND_BACK_PAY.md) | 13 |
| 24 | [SIRD_PRIVATE_UNIVERSITY_BACK_PAY](../tables/SIRD_PRIVATE_UNIVERSITY_BACK_PAY.md) | 14 |
| 25 | [SIRD_REGULAR_COURSE_TEACHING_ALLOCATION](../tables/SIRD_REGULAR_COURSE_TEACHING_ALLOCATION.md) | 10 |
| 26 | [SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS](../tables/SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS.md) | 14 |
| 27 | [SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS_TEMP](../tables/SIRD_REGULAR_TEACHER_REDUCING_TEACHING_HOURS_TEMP.md) | 17 |
| 28 | [SIRD_REGULAR_TEACHER_TEACHING_HOURS](../tables/SIRD_REGULAR_TEACHER_TEACHING_HOURS.md) | 11 |
| 29 | [SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES](../tables/SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES.md) | 14 |
| 30 | [SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES_TEMP](../tables/SIRD_REGULAR_TEACHER_TEACHING_HOURS_GREATER_THEN_RULES_TEMP.md) | 15 |
| 31 | [SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES](../tables/SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES.md) | 9 |
| 32 | [SIRD_STUDENT_INTERNSHIP_EQUITY](../tables/SIRD_STUDENT_INTERNSHIP_EQUITY.md) | 10 |
| 33 | [SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS](../tables/SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS.md) | 9 |
| 34 | [SIRD_STUDENT_INTERNSHIP_PERIOD_STATS](../tables/SIRD_STUDENT_INTERNSHIP_PERIOD_STATS.md) | 10 |
| 35 | [SIRD_WORKING_AFTER_RETIREMENT](../tables/SIRD_WORKING_AFTER_RETIREMENT.md) | 11 |
| 36 | [SSYS_COMBOBOX_LIST](../tables/SSYS_COMBOBOX_LIST.md) | 12 |
| 37 | [SSYS_COMBOBOX_LIST_TYPE](../tables/SSYS_COMBOBOX_LIST_TYPE.md) | 12 |
| 38 | [STAT_ISCED](../tables/STAT_ISCED.md) | 18 |
| 39 | [STAT_ISCED_MTL](../tables/STAT_ISCED_MTL.md) | 13 |
| 40 | [SYS_B_UNIVERSITY_DETAIL](../tables/SYS_B_UNIVERSITY_DETAIL.md) | 10 |
| 41 | [SYS_FACTOR](../tables/SYS_FACTOR.md) | 9 |
| 42 | [SYS_HEIP_EDU_SYSTEM](../tables/SYS_HEIP_EDU_SYSTEM.md) | 11 |
| 43 | [SYS_NATION](../tables/SYS_NATION.md) | 10 |
| 44 | [SYS_NOTICE_BORAD](../tables/SYS_NOTICE_BORAD.md) | 13 |
| 45 | [SYS_OPENINFO_NOTICE_BOARD](../tables/SYS_OPENINFO_NOTICE_BOARD.md) | 14 |
| 46 | [SYS_RPT_FUNCTION](../tables/SYS_RPT_FUNCTION.md) | 16 |
| 47 | [SYS_RPT_INDEX](../tables/SYS_RPT_INDEX.md) | 8 |
| 48 | [SYS_RPT_SCHOOL1_DET](../tables/SYS_RPT_SCHOOL1_DET.md) | 9 |
| 49 | [TABLEAU_EX](../tables/TABLEAU_EX.md) | 11 |
| 50 | [TABLEAU_EX1](../tables/TABLEAU_EX1.md) | 11 |
| 51 | [TABLEAU_EX2](../tables/TABLEAU_EX2.md) | 11 |
| 52 | [TABLE_1](../tables/TABLE_1.md) | 10 |
| 53 | [TABLE_2](../tables/TABLE_2.md) | 9 |
| 54 | [TABLE_3](../tables/TABLE_3.md) | 8 |
| 55 | [TESTDEP](../tables/TESTDEP.md) | 4 |
| 56 | [TMP_EXCEL_IMPORT](../tables/TMP_EXCEL_IMPORT.md) | 12 |
| 57 | [U_CODE](../tables/U_CODE.md) | 2 |
| 58 | [WEB_HIT](../tables/WEB_HIT.md) | 3 |


