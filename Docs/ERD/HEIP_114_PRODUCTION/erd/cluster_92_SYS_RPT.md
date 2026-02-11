# ERD Cluster #92 — SYS_RPT

> Tables: 118
> Generated: 2026-02-11T10:28:51

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_RPT_ABORIGINAL_STUDENT_STAT {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UKIND
        nvarchar_12 UNIVERSITY_KIND
        varchar_12 UTYPE
        nvarchar_12 UNIVERSITY_TYPE
        varchar_4 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        varchar_2 DISCIPLINE_ID
        varchar_4 CLASS_ID
        nvarchar_6 DEPARTMENT_ID
        nvarchar_100 DEPARTMENT_NAME
        varchar_10 SYSTEM_ID
        nvarchar_30 SYSTEM_NAME
        int SYSTEM_SORTING_CODE
        int GRADE_ID
        nvarchar_10 GRADE_NAME
        varchar_2 RACE_ID
        nvarchar_30 RACE_NAME
        int MALE_COUNT
        int FEMALE_COUNT
        int TOTAL_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_EMPLOYMENT_COUNSELOR {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 SERVICE_KIND
        varchar_1 HAVE_LICENSE
        int COUNSELOR
        int EMPLOYMENT_COUNSELOR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FINANCIAL1 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 REPORT_KIND
        varchar_100 ACCOUNTING_TITLE
        varchar_12 BUDGET_KIND
        money DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FINANCIAL2 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DONATE_KIND
        int DOLLAR
        varchar_200 COMMENT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FINANCIAL3 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 ITEM_NAME
        int DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FINANCIAL4 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 ITEM_NAME
        int DOLLAR
        int COUNT
        int PERCENTAGE
        varchar_200 COMMENT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FINANCIAL4_DET {
        varchar_12 RPT_DET_KEY PK
        int RPT_DET_SERIAL_KEY PK
        varchar_12 RPT_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 ITEM_NAME
        int DOLLAR
        varchar_200 COMMENT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FINANCIAL5 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 ITEM_NAME
        int DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FINANCIAL6 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 ITEM_NAME
        int DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FINANCIAL7 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 ITEM_NAME
        int DOLLAR
        varchar_200 COMMENT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FINANCIAL8 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 ITEM_NAME
        varchar_12 BUDGET_TYPE
        money DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_FOREIGN_STUDENT_STAT {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UKIND
        nvarchar_12 UNIVERSITY_KIND
        varchar_12 UTYPE
        nvarchar_12 UNIVERSITY_TYPE
        varchar_4 UNIVERSITY_ID
        nvarchar_150 UNIVERSITY_NAME
        varchar_2 DISCIPLINE_ID
        varchar_4 CLASS_ID
        varchar_8 DEPARTMENT_ID
        nvarchar_100 DEPARTMENT_NAME
        varchar_10 SYSTEM_ID
        nvarchar_30 SYSTEM_NAME
        int SYSTEM_SORTING_CODE
        int GRADE_ID
        nvarchar_10 GRADE_NAME
        varchar_12 ISLAND
        nvarchar_12 ISLAND_NAME
        varchar_12 NATION_ID
        nvarchar_30 NATION_NAME
        int FOREIGN_MALE
        int FOREIGN_FEMALE
        int FOREIGN_TOTAL
        int ABORAD_MALE
        int ABORAD_FEMALE
        int ABORAD_TOTAL
        int DOMESTIC_MALE
        int DOMESTIC_FEMALE
        int DOMESTIC_TOTAL
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_GRADUATE_STAT {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UKIND
        varchar_12 UNIVERSITY_KIND
        varchar_12 UTYPE
        varchar_12 UNIVERSITY_TYPE
        varchar_4 UNIVERSITY_ID
        varchar_100 UNIVERSITY_NAME
        char_20 DISCIPLINE_ID
        char_20 CLASS_ID
        char_20 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_10 SYSTEM_ID
        varchar_30 SYSTEM_NAME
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
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 CHINA_MALE
        varchar_12 CHINA_FEMALE
        varchar_12 CHINA_TOTAL
    }

    SYS_RPT_JOB1 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DNS
        varchar_12 HIRE_KIND
        varchar_100 JOB_TYPE
        varchar_12 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_JOB2 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_300 DEPARTMENT_NAME
        varchar_12 RESEARCH_LEVEL
        varchar_12 IS_PAY
        varchar_12 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_12 NATION
        varchar_12 ISCED_ID
    }

    SYS_RPT_JOB3 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DATA_TYPE
        varchar_80 UNIT
        varchar_80 JOB_TITLE
        varchar_80 NAME
        varchar_12 GENDER
        varchar_80 PHONE
        varchar_80 EXTENSION
        varchar_80 FAX
        varchar_80 EMAIL
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_JOB4 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_12 SERVICE_KIND
        int NormalCOUNT_Y
        int NormalCOUNT_N
        int JobCOUNT_Y
        int JobCOUNT_N
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_MST {
        varchar_12 RPT_MST_KEY PK
        int RPT_MST_SERIAL_KEY PK
        int YEAR
        int SEMESTER
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_R20_SUM_VIEW {
        int YEAR
        nvarchar_12 UNIVERSITY_ID
        nvarchar_12 UKIND
        nvarchar_12 UTYPE
        varchar_800 D_1_COUNT
        varchar_800 D_2_COUNT
        nvarchar_80 D_3_COUNT
        nvarchar_150 D_4_COUNT
        nvarchar_20 D_5_COUNT
        nvarchar_19 D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        int D_19_COUNT
        int D_20_COUNT
        int D_21_COUNT
        int D_22_COUNT
        int D_23_COUNT
        int D_24_COUNT
        int D_25_COUNT
        int D_26_COUNT
        int D_27_COUNT
        int D_28_COUNT
        int D_29_COUNT
        int D_30_COUNT
        int D_31_COUNT
        int D_32_COUNT
        int D_33_COUNT
        varchar_39 D_34_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_RESEARCH1 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_100 THESIS
        int COUNT
        int QUOTE_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH10 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 ORGANIZE
        int DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH11 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        int TECH_TRANSFER
        int N_TECH_TRANSFER
        int Y_TECH_TRANSFER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH12 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 KIND
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH13 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        nvarchar_100 TEACHER_NAME
        varchar_200 SEQUENCE
        nvarchar_400 THESIS_NAME
        nvarchar_400 PERIODICAL_NAME
        varchar_150 PUBLISH_COUNT
        varchar_150 PUBLISH_PERIOD
        varchar_19 PUBLISH_DATE
        varchar_12 PUBLISH_KIND
        varchar_12 PUBLISH_NATION
        varchar_12 EXAMINE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH14 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        nvarchar_100 TEACHER_NAME
        varchar_100 SEQUENCE
        nvarchar_800 THESIS_NAME
        nvarchar_800 DISCUSSION_NAME
        varchar_19 BEGIN_DATE
        varchar_19 END_DATE
        varchar_12 NATION
        varchar_12 EXAMINE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH15 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        nvarchar_200 TEACHER_NAME
        nvarchar_800 BOOK_NAME
        varchar_12 BOOK_KIND
        varchar_12 LANGUAGE
        varchar_19 PUBLISH_DATE
        varchar_200 PRESS_NAME
        nvarchar_1 HAVE_ISBN
        varchar_1 IS_AUTHOR
        varchar_1 IS_EXAMINE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH16 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        nvarchar_200 TEACHER_NAME
        nvarchar_800 DISPLAY_NAME
        varchar_800 DISPLAY_UNIT
        varchar_12 DISPLAY_NATION
        varchar_19 BEGIN_DATE
        varchar_19 END_DATE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH17 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        int A1
        int A2
        int A3
        int B1
        int B2
        int B3
        int C1
        int C2
        int D
        int E1
        int E2
        nvarchar_120 F1
        int F2
        int F3
        int F4
        int F5
        int F6
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH18 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        nvarchar_250 NAME
        int NTD
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH19 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        nvarchar_150 TYPE
        nvarchar_150 NAME
        nvarchar_20 UNICODE
        nvarchar_19 B_DATE
        int T1_COUNT
        int T2_COUNT
        int T3_COUNT
        int S1_COUNT
        int S3_COUNT
        int S3
        nvarchar_1 YN_RESEARCH
        nvarchar_1 YN_S_SUBSIDY
        nvarchar_10 SUBSIDY_KIND
        nvarchar_1 YN_SUBSIDY
        nvarchar_150 PROJECT_NAME
        nvarchar_1 YN_STUDY
        nvarchar_1 YN_UNIT
        nvarchar_150 UNIT_NAME
        nvarchar_19 UNIT_B_DATE
        nvarchar_19 UNIT_E_DATE
        nvarchar_1 YN_CONTRACT
        int YN_NTD
        int YN_STOCK
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH19_DET {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        nvarchar_150 NAME
        nvarchar_20 UNICODE
        varchar_12 UNIVERSITY_KEY
        nvarchar_150 UNIT_NAME
        nvarchar_19 UNIT_B_DATE
        nvarchar_19 UNIT_E_DATE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH2 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        int NATIONAL_SCIENCE
        int INTERNATIONAL_SCIENCE
        int NATIONAL_OTHER
        int INTERNATIONAL_OTHER
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH20 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        nvarchar_150 NAME
        nvarchar_20 UNICODE
        nvarchar_19 B_DATE
        int T1_COUNT
        int T2_COUNT
        int T3_COUNT
        int S1_COUNT
        int S3_COUNT
        int S3
        int OTHER_COUNT
        int A1
        int A2
        int A3
        int A4
        int A5
        varchar_1 YN_UNIT
        varchar_19 UNIT_B_DATE
        varchar_19 UNIT_E_DATE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH3 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        int FELLOW_COUNT
        int ACADEMICIAN_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_200 UNIT
    }

    SYS_RPT_RESEARCH4 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_250 DEPARTMENT_NAME
        varchar_12 DEPARTMENT_ID
        varchar_20 DIRECTOR_TYPE
        varchar_100 DIRECTOR
        varchar_200 PROJECT_ID
        nvarchar_800 PROJECT_NAME
        int G_DOLLAR
        int E_DOLLAR
        int O_DOLLAR
        int S_DOLLAR
        int TOTAL_DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH5 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 EXHIBITION_MODE
        varchar_12 AREA
        nvarchar_300 CONFERENCE_NAME
        varchar_19 BEGIN_DATE
        varchar_19 END_DATE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH6 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 AREA
        int ALLIANCE_COUNT
        int TRANSNATIONAL_COUNT
        int OTHER_COUNT
        int OTHER_DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH7 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 FUND_CATEGORY
        varchar_12 PROJECT_CATEGORY
        numeric_18_0 DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH8 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 TYPE
        varchar_12 PROJECT_KIND
        varchar_12 OBJECT
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH9 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        int T_COUNT
        int A_COUNT
        int O_COUNT
        int TOTAL
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH_AUTHORIZATION {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 INVESTIGATE
        varchar_12 TYPE
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH_SEMINAR_DETIAL {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        int YEAR
        varchar_12 UKIND
        varchar_12 UNIVERSITY_KIND
        varchar_12 UTYPE
        varchar_12 UNIVERSITY_TYPE
        varchar_4 UNIVERSITY_ID
        varchar_100 UNIVERSITY_NAME
        varchar_6 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 ISLAND
        varchar_12 ISLAND_NAME
        varchar_12 NATION_ID
        varchar_30 NATION_NAME
        varchar_600 THESIS_NAME
        varchar_600 DISCUSSION_NAME
        varchar_19 BEGIN_DATE
        varchar_19 END_DATE
        nvarchar_2 IS_REVIEW
        nvarchar_2 IS_REVIEW_NAME
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_RESEARCH_SEMINAR_STAT {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        int YEAR
        varchar_12 UKIND
        varchar_12 UNIVERSITY_KIND
        varchar_12 UTYPE
        varchar_12 UNIVERSITY_TYPE
        varchar_4 UNIVERSITY_ID
        varchar_100 UNIVERSITY_NAME
        varchar_12 ISLAND
        varchar_12 ISLAND_NAME
        varchar_12 NATION_ID
        varchar_30 NATION_NAME
        nvarchar_2 IS_REVIEW
        nvarchar_2 IS_REVIEW_NAME
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_S10_SUM_VIEW {
        varchar_12 S10_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 NATION
        varchar_12 DateType
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        varchar_400 D_8_COUNT
        varchar_400 D_9_COUNT
        varchar_400 D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S11_SUM_VIEW {
        varchar_12 S11_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 GENDER
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_20 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        nvarchar_20 HEIP_EDU_SYSTEM_NAME
        nvarchar_12 D_1_COUNT
        nvarchar_100 D_2_COUNT
        nvarchar_50 D_3_COUNT
        nvarchar_12 D_4_COUNT
        nvarchar_50 D_5_COUNT
        nvarchar_20 D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S12_SUM_VIEW {
        varchar_12 S12_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 TAREA
        varchar_12 PROOFDATA
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        decimal_13_2 D_10_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S13_SUM_VIEW {
        varchar_12 S13_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 GENDER
        varchar_12 ISRACE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        varchar_100 D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        varchar_12 D_11_COUNT
        varchar_12 D_12_COUNT
        varchar_12 D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        int D_19_COUNT
        int D_20_COUNT
        int D_21_COUNT
        int D_22_COUNT
        int D_23_COUNT
        int D_24_COUNT
        int D_25_COUNT
        varchar_12 D_26_COUNT
        varchar_12 D_27_COUNT
        varchar_12 D_28_COUNT
        int D_29_COUNT
        int D_30_COUNT
        int D_31_COUNT
        int D_32_COUNT
        int D_33_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S14_SUM_VIEW {
        varchar_12 S14_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 GENDER
        varchar_12 ISRACE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        varchar_100 D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        varchar_12 D_16_COUNT
        varchar_12 D_17_COUNT
        int D_18_COUNT
        int D_19_COUNT
        int D_20_COUNT
        int D_21_COUNT
        int D_22_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S15_SUM_VIEW {
        varchar_12 S15_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        int GRADE
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 GENDER
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_100 D_4_COUNT
        int D_5_COUNT
        varchar_100 D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        int D_19_COUNT
        int D_20_COUNT
        int D_21_COUNT
        int D_22_COUNT
        int D_23_COUNT
        int D_24_COUNT
        int D_25_COUNT
        int D_26_COUNT
        int D_27_COUNT
        int D_28_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S16_SUM_VIEW {
        varchar_12 S16_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 STUDYTYPE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        int D_7_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S17_SUM_VIEW {
        varchar_12 S17_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 STUDYTYPE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_400 D_7_COUNT
        varchar_12 D_8_COUNT
        int D_9_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S18_SUM_VIEW {
        varchar_12 S18_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 STUDYTYPE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        nvarchar_250 D_7_COUNT
        varchar_100 D_8_COUNT
        int D_9_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S19_SUM_VIEW {
        varchar_12 S19_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 STUDYTYPE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_400 D_7_COUNT
        varchar_100 D_8_COUNT
        int D_9_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S1_SUM_VIEW {
        varchar_12 S1_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_300 GRADE
        varchar_12 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_300 D_4_COUNT
        varchar_300 D_5_COUNT
        int D_6_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S20_SUM_VIEW {
        varchar_12 S20_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        int D_5_COUNT
        int D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S21_SUM_VIEW {
        varchar_12 S21_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        nvarchar_1 STATIC_DNS
        nvarchar_1 STATIC_LV
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        varchar_100 D_5_COUNT
        varchar_400 D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S22_SUM_VIEW {
        varchar_12 S22_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_100 STATIC_DNS
        varchar_12 STATIC_LV
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        varchar_100 D_5_COUNT
        varchar_400 D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S2_SUM_VIEW {
        varchar_12 S2_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        int GRADE
        varchar_12 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_300 D_4_COUNT
        varchar_300 D_5_COUNT
        varchar_100 D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S3_SUM_VIEW {
        varchar_12 S3_SUM_VIEW_KEY PK
        int YEAR
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        int GRADE
        varchar_12 STATIC_DNS
        varchar_100 STATIC_LV
        varchar_2 RACE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_300 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_300 D_7_COUNT
        varchar_12 D_8_COUNT
        varchar_100 D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S4_SUM_VIEW {
        varchar_12 S4_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        int GRADE
        varchar_12 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 NATION
        varchar_12 STATUS
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_300 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_12 D_7_COUNT
        varchar_100 D_8_COUNT
        varchar_100 D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S5_SUM_VIEW {
        varchar_12 S5_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 STATIC_LV
        varchar_12 FILTER
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_300 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S7_SUM_VIEW {
        varchar_12 S7_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        int GRADE
        varchar_12 STATIC_LV
        varchar_12 FILTER
        varchar_100 NATION
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_300 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_12 D_7_COUNT
        varchar_100 D_8_COUNT
        varchar_100 D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S8_SUM_VIEW {
        varchar_12 S8_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_12 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 NATION
        varchar_12 DEGREE
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_400 D_3_COUNT
        varchar_400 D_4_COUNT
        varchar_400 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        varchar_400 D_8_COUNT
        varchar_400 D_9_COUNT
        varchar_100 D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        int D_19_COUNT
        int D_20_COUNT
        int D_21_COUNT
        int D_22_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_S9_SUM_VIEW {
        varchar_12 S9_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 DISCIPLINE_ID
        varchar_12 CLASS_ID
        varchar_12 DEPARTMENT_ID
        varchar_100 DEP_DET_TYPE
        varchar_12 HEIP_EDU_SYSTEM
        varchar_100 HEIP_EDU_SYSTEM_NAME
        varchar_12 NATION
        varchar_12 DateType
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_100 D_3_COUNT
        varchar_40 D_4_COUNT
        varchar_100 D_5_COUNT
        varchar_100 D_6_COUNT
        varchar_100 D_7_COUNT
        varchar_400 D_8_COUNT
        varchar_400 D_9_COUNT
        varchar_100 D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        varchar_1 ACTIVE
    }

    SYS_RPT_SCHOOL1 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_100 ARCHITECTRUE_SITE
        varchar_200 UNIVERSITY_AREA
        varchar_100 ARCHITECTRUE_KIND
        nvarchar_250 ARCHITECTRUE_NAME
        decimal_10_2 AREA_TYPE_A
        decimal_10_2 AREA_TYPE_B
        decimal_10_2 AREA_TYPE_C
        decimal_10_2 AREA_TYPE_D
        decimal_10_2 AREA_TYPE_E
        nvarchar_250 COMMENT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_20 RENT_STATUS
        nvarchar_20 ARCHITECTRUE_TYPE
    }

    SYS_RPT_SCHOOL10 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_1 IS_CREDIT_POINT
        int CLASS
        int CREDIT_POINT
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_SCHOOL2 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 COUNTY
        varchar_100 ARCHITECTRUE_TYPE
        decimal_10_2 AREA
        decimal_10_2 COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_SCHOOL3 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 COUNTY
        varchar_12 DORMITORY_KIND
        varchar_200 DORMITORY_NAME
        decimal_10_2 DORMITORY_AREA
        varchar_100 GENDER
        int COUNT
        decimal_13_2 MAX_OUTLAYS
        decimal_13_2 MIN_OUTLAYS
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_SCHOOL4 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_200 ARCHITECTRUE_NAME
        varchar_200 PROPRIETOR
        decimal_10_2 RENT_YEAR
        varchar_1 IS_NOTARIZE
        decimal_10_2 MUNIMENT_AREA
        decimal_10_2 LICENSE_NAME
        varchar_19 BEGIN_DATE
        varchar_19 END_DATE
        int MAX_OUTLAYS
        int MIN_OUTLAYS
        int BUNK_FEMALE
        int BUNK_MALE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 CITY
    }

    SYS_RPT_SCHOOL5 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 COUNTY
        varchar_100 DORMITORY_TYPE
        varchar_12 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 RESIDENT_IDENTIFICATION
    }

    SYS_RPT_SCHOOL6 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_100 MIDEA
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_SCHOOL7 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_100 CATEGORY
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_SCHOOL8 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_100 KIND
        varchar_12 TYPE
        varchar_12 GENDER
        int COUNT
        int DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_SCHOOL9 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_100 MEASURES_KIND
        int COUNT
        decimal_18_2 MOE_DOLLAR
        decimal_18_2 SCHOOL_DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_40 GENDER
    }

    SYS_RPT_STUDENT1 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_KEY
        varchar_12 DEP_DET_KEY
        varchar_12 STATUS
        int GRADE
        varchar_40 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT10 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_1 STATUS
        varchar_40 GENDER
        varchar_12 FACTOR
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT11 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEP_DET_ID
        varchar_12 AGE
        varchar_40 GENDER
        int GRADE
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT12 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        int PERSON_COUNT
        int PERSON_TOTAL
        int GROUP_COUNT
        int GROUP_TOTAL
        int CLASS_COUNT
        int CLASS_TOTAL
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT13 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 CUSTOM_DEP_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_12 STUDY_SITUATION
        varchar_12 EXAM_TYPE
        varchar_200 EXAM_NAME
        varchar_1 IS_CEFB1
        varchar_400 RANK
        int COUNT
        int TOTAL_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT14 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        nvarchar_1 LEVEL
        varchar_12 DNS
        varchar_12 STATUS
        varchar_40 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT15 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_40 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT17 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEP_DET_ID
        varchar_40 GENDER
        varchar_12 COUNTY_ID
        varchar_100 AREA
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT18 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_100 DISCIPLINE_NAME
        varchar_100 COLLEGE_NAME
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 GET_JOB
        varchar_12 KIND
        varchar_12 JOB_TYPE
        varchar_12 G_TYPE
        decimal_10_2 AVG_G_YEAR
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT19 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        int NEW_STUDENT_ALLOWED_COUNT
        int KEEP_QUALIFICATION_COUNT
        int REGISTER_COUNT
        decimal_10_2 REGISTER_PERCENT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT2 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        varchar_12 LEVEL
        varchar_12 DNS
        varchar_12 NATICE_RACE
        int GRADE
        varchar_40 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT20 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_100 COLLEGE_NAME
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_100 KIND
        int AUDITION_COUNT
        int EXAMINATION_COUNT
        int PHD_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT21 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_100 COLLEGE_NAME
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_10 GENDER
        varchar_1 STATUS
        int DELAY_TIME
        varchar_2 FACTOR
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT21_DET {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_1 CONTROL_ITEM
        varchar_200 WEB_ADDRESS
        varchar_80 CONTROL_DESC
        varchar_1 IMPLEMENT
        varchar_800 COMMENT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT3 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_12 STATUS
        int GRADE
        varchar_40 COLONY
        int MATRICULATION
        varchar_40 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT4 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_200 DEPARTMENT_NAME
        varchar_12 LEVEL
        varchar_12 DNS
        varchar_12 CONTINENT
        varchar_12 AREA
        varchar_12 ABROAD_KIND
        varchar_12 GRADE
        varchar_40 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT5 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_12 AREA
        varchar_100 COOPERATION_NAME
        varchar_100 COOPERATION_E_NAME
        varchar_12 DEGREE
        varchar_12 GENDER
        int NATIVE_COUNT
        int OPPOSITE_COUNT
        int T_NATIVE_COUNT
        int T_OPPOSITE_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT5_1 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_20 COLLEGE_NAME
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_12 AREA
        nvarchar_150 COOPERATION_NAME
        nvarchar_150 COOPERATION_E_NAME
        varchar_12 DEGREE
        varchar_12 GENDER
        int NATIVE_COUNT
        int OPPOSITE_COUNT
        int T_NATIVE_COUNT
        int T_OPPOSITE_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT6 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_50 COLLEGE_NAME
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_12 NATION
        varchar_12 OPPOSITE_AREA
        nvarchar_200 COOPERATION_NAME
        nvarchar_200 COOPERATION_E_NAME
        varchar_12 DATE_TYPE
        varchar_1 LEARN_CHINESE
        int GRADE
        varchar_40 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT6_2 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_50 COLLEGE_NAME
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_12 NATION
        varchar_12 OPPOSITE_AREA
        varchar_200 COOPERATION_NAME
        varchar_200 COOPERATION_E_NAME
        varchar_12 DATE_TYPE
        varchar_1 LEARN_CHINESE
        int GRADE
        varchar_40 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT7 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_30 STUDEY_KIND
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT7_1 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_30 STUDEY_KIND
        varchar_30 GENDER
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT8 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_12 TRAINING_AREA
        varchar_12 PROOF_DATA
        int FULL_COUNT
        int PART_COUNT
        decimal_10_2 HOURS
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 NATION
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT8_DET {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_12 TRAINING_AREA
        varchar_12 PROOF_DATA
        decimal_10_2 HOURS
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT9 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 SEMESTER
        varchar_12 UNIVERSITY_KEY
        varchar_12 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 DEP_DET_ID
        varchar_1 STATUS
        varchar_40 GENDER
        varchar_12 TERM
        varchar_12 FACTOR
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        varchar_12 ISCED_ID
    }

    SYS_RPT_STUDENT_FIELDWORK_STAT {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        int YEAR
        varchar_12 UKIND
        varchar_12 UNIVERSITY_KIND
        varchar_12 UTYPE
        varchar_12 UNIVERSITY_TYPE
        varchar_4 UNIVERSITY_ID
        varchar_100 UNIVERSITY_NAME
        varchar_2 DISCIPLINE_ID
        varchar_4 CLASS_ID
        varchar_6 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_10 SYSTEM_ID
        varchar_30 SYSTEM_NAME
        int SYSTEM_SORTING_CODE
        varchar_12 FIELDWORK_TYPE_ID
        varchar_12 PROOF_DATA_ID
        varchar_100 FIELDWORK_TYPE_NAME
        varchar_100 PROOF_DATA_NAME
        int FULL_COUNT
        int PRAT_COUNT
        decimal_13_2 TOTAL_HOUR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_STUDENT_IDENTITY_STAT {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_10 DEPARTMENT_ID
        varchar_100 DEPARTMENT_NAME
        varchar_12 SYSTEM_DET_ID
        varchar_2 LEVEL
        varchar_2 DNS
        varchar_20 SITUATION
        varchar_12 IDENTITY_TYPE
        varchar_12 ADMISSION
        varchar_12 NATION
        varchar_12 ETHNIC_GROUP
        int GRADE
        varchar_10 GENDER
        int COUNT
        varchar_12 DATA_TYPE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_T1_AGE_SUM_VIEW {
        varchar_12 RPT_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UKIND
        varchar_12 UNIVERSITY_KIND
        varchar_12 UTYPE
        varchar_12 UNIVERSITY_TYPE
        varchar_8 KIND
        varchar_6 AREA_ID
        varchar_30 AREA_NAME
        varchar_6 DISCIPLINE_ID
        varchar_30 DISCIPLINE_NAME
        varchar_8 CONDITION
        int COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_T1_OLD_SUM_VIEW {
        int YEAR
        nvarchar_12 UKIND
        nvarchar_12 UTYPE
        nvarchar_20 三分類
        varchar_12 AREA_ID
        varchar_40 AREA_NAME
        varchar_12 學門代碼
        varchar_40 學門
        varchar_800 D_1_count
        varchar_800 D_2_COUNT
        varchar_3 D_3_COUNT
        int D_4_COUNT
    }

    SYS_RPT_T1_SECONDMENT_SUM_VIEW {
        varchar_12 RPT_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 INOUT
        varchar_1 IS_TAIWAN
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_12 D_4_COUNT
        varchar_12 D_5_COUNT
        int D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_T1_SUM_VIEW {
        varchar_12 T1_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        int RANK
        varchar_12 POSITION
        varchar_12 IN_OUT
        varchar_12 CHT_IN_OUT
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_100 D_4_COUNT
        varchar_12 D_5_COUNT
        varchar_12 D_6_COUNT
        varchar_100 D_7_COUNT
        varchar_100 D_8_COUNT
        varchar_12 D_9_COUNT
        varchar_300 D_10_COUNT
        varchar_300 D_11_COUNT
        varchar_100 D_12_COUNT
        varchar_100 D_13_COUNT
        varchar_300 D_14_COUNT
        varchar_300 D_15_COUNT
        varchar_300 D_16_COUNT
        varchar_100 D_17_COUNT
        int D_18_COUNT
        int D_19_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_T1_TEACH_HOUR_SUM_VIEW {
        varchar_12 RPT_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 POSITION
        varchar_12 TEACH_HOUR
        varchar_12 IN_OUT
        varchar_1 IS_TAIWAN
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_100 D_4_COUNT
        varchar_50 CHT_IN_OUT
        varchar_12 D_5_COUNT
        varchar_12 NATION
        varchar_12 D_6_COUNT
        varchar_12 D_7_COUNT
        varchar_12 D_8_COUNT
        varchar_12 D_9_COUNT
        varchar_12 D_10_COUNT
        varchar_12 D_11_COUNT
        varchar_12 D_12_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_T1_TYPE_SUM_VIEW {
        varchar_12 RPT_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UKIND
        varchar_12 UNIVERSITY_KIND
        varchar_12 UTYPE
        varchar_12 UNIVERSITY_TYPE
        int FULL_A
        int FULL_B
        int FULL_C
        int FULL_D
        int FULL_E
        int FULL_G
        int FULL_F
        int PART_A
        int PART_B
        int PART_C
        int PART_D
        int PART_E
        int PART_G
        int PART_F
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_T2_SUM_VIEW {
        varchar_12 T2_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 POSITION
        varchar_12 IN_OUT
        varchar_1 IS_TAIWAN
        varchar_12 D_1_COUNT
        varchar_12 D_2_COUNT
        varchar_150 D_3_COUNT
        varchar_20 D_4_COUNT
        varchar_12 D_5_COUNT
        varchar_12 D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        int D_19_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_T3_SUM_VIEW {
        varchar_12 T3_SUM_VIEW_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 POSITION
        varchar_12 IN_OUT
        varchar_1 IS_TAIWAN
        varchar_12 D_1_COUNT
        varchar_12 D_2_COUNT
        varchar_150 D_3_COUNT
        varchar_20 D_4_COUNT
        varchar_10 D_5_COUNT
        varchar_10 D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        int D_11_COUNT
        int D_12_COUNT
        int D_13_COUNT
        int D_14_COUNT
        int D_15_COUNT
        int D_16_COUNT
        int D_17_COUNT
        int D_18_COUNT
        int D_19_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_TEACHER1 {
        nvarchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        nvarchar_12 RPT_MST_KEY PK
        nvarchar_12 SEMESTER
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_200 NAME
        nvarchar_12 GENDER
        nvarchar_19 BIRTH_DATE
        nvarchar_12 NATION
        nvarchar_400 POSITION
        nvarchar_12 HOST_HIRES_ID
        nvarchar_400 HOST_HIRES
        nvarchar_100 GATHERS_HIRES_ID
        nvarchar_400 GATHERS_HIRES
        nvarchar_400 TEACHER_KIND
        nvarchar_400 CONTRACT_RANK
        nvarchar_400 CONTRACT_ID
        nvarchar_400 HIGHEST_BACKGROUND
        nvarchar_400 HIGHEST_DEPARTMENT
        nvarchar_400 HIGHEST_DEGREE
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        decimal_18_2 CLASS_HOUR
        nvarchar_1 ELASTICITY_PAY
        nvarchar_12 STATUS
        nvarchar_1 FIRST_FULL_A
        nvarchar_1 IS_NATIVE
        nvarchar_20 IN_OUT
        nvarchar_20 TEMPORARILY
        nvarchar_1 IS_MANAGER
        nvarchar_1 IS_BOOK
        nvarchar_2 QUALIFY
        nvarchar_20 EDU_RANK
        nvarchar_1 HAVE_PERMANENT_JOB
        nvarchar_12 SUBJECT_CLASSIFICATION
        nvarchar_12 ADJUNT_TEACHER_APPOINTMENT_STATUS
        nvarchar_12 LANGUAGE_OF_TEACHING
        nvarchar_1 ONLY_TEACHING_DCE
        varchar_12 ISCED_ID
    }

    SYS_RPT_TEACHER2 {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        varchar_200 NAME
        varchar_12 GENDER
        varchar_1 IS_AGENCY
        varchar_1 IS_NATIVE
        varchar_200 PHONE
        varchar_200 EXTENSION
        varchar_200 FAX
        varchar_200 EMAIL
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_TEACHER3 {
        nvarchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        nvarchar_12 RPT_MST_KEY PK
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 DATA_TYPE
        nvarchar_1 IS_AGENCY
        nvarchar_1 IS_NATIVE
        nvarchar_400 UNIT
        nvarchar_400 JOB_TITLE
        nvarchar_80 NAME
        nvarchar_12 GENDER
        nvarchar_400 PHONE
        nvarchar_400 EXTENSION
        nvarchar_400 FAX
        nvarchar_400 EMAIL
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_400 COMMENT
    }

    SYS_RPT_TEACHER4 {
        nvarchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        nvarchar_12 RPT_MST_KEY PK
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_1 PAY
        nvarchar_12 ORG
        nvarchar_12 GENDER
        int COUNT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_12 NATION
        nvarchar_12 STATUS
    }

    SYS_RPT_TEACHER_RESEARCH_SPONSOR {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY PK
        varchar_12 UNIVERSITY_KEY
        nvarchar_80 DEPARTMENT_NAME
        varchar_12 DEPARTMENT_ID
        varchar_20 DIRECTOR_TYPE
        varchar_50 DIRECTOR
        varchar_100 PROJECT_ID
        nvarchar_250 PROJECT_NAME
        varchar_12 SPONSOR
        int DOLLAR
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_UNIVERSITY {
        varchar_12 RPT_UNIVERSITY_KEY PK
        int RPT_UNIVERSITY_SERIAL_KEY PK
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_KEY
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_UNIVERSITY_DEPARTMENT_STAT {
        varchar_12 RPT_KEY PK
        int RPT_SERIAL_KEY
        int YEAR
        varchar_12 UKIND
        varchar_12 UNIVERSITY_KIND
        varchar_12 UTYPE
        varchar_12 UNIVERSITY_TYPE
        varchar_4 UNIVERSITY_ID
        varchar_100 UNIVERSITY_NAME
        int D_5_COUNT
        int D_6_COUNT
        int D_7_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_UNIVERSITY_HISTORY {
        varchar_12 UNIVERSITY_KEY PK
        int UNIVERSITY_SERIAL_KEY PK
        varchar_12 UNIVERSITY_MST_KEY
        varchar_12 RPT_MST_KEY
        varchar_12 UNIVERSITY_ID
        varchar_100 UNIVERSITY_NAME
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_WORK_STATUS_SUM {
        varchar_12 RPT_KEY PK
        int YEAR
        int SEMESTER
        varchar_12 UNIVERSITY_ID
        varchar_12 UKIND
        varchar_12 UTYPE
        varchar_12 IN_OUT
        varchar_1 IS_TAIWAN
        varchar_12 D_1_COUNT
        varchar_100 D_2_COUNT
        varchar_300 D_3_COUNT
        varchar_20 D_4_COUNT
        varchar_12 D_5_COUNT
        int D_6_COUNT
        int D_7_COUNT
        int D_8_COUNT
        int D_9_COUNT
        int D_10_COUNT
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_FINANCIAL8 : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_RESEARCH_AUTHORIZATION : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_RESEARCH19_DET : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_SCHOOL8 : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_STUDENT_IDENTITY_STAT : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_STUDENT15 : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_STUDENT17 : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_STUDENT18 : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_STUDENT19 : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_STUDENT20 : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_STUDENT21 : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_STUDENT21_DET : "RPT_MST_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_UNIVERSITY : "RPT_MST_KEY"
    SYS_RPT_ABORIGINAL_STUDENT_STAT }o--|| SYS_RPT_UNIVERSITY_DEPARTMENT_STAT : "RPT_SERIAL_KEY"
    SYS_RPT_EMPLOYMENT_COUNSELOR }o--|| SYS_RPT_UNIVERSITY_HISTORY : "RPT_MST_KEY"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_RPT_ABORIGINAL_STUDENT_STAT](../tables/SYS_RPT_ABORIGINAL_STUDENT_STAT.md) | 28 |
| 2 | [SYS_RPT_EMPLOYMENT_COUNSELOR](../tables/SYS_RPT_EMPLOYMENT_COUNSELOR.md) | 12 |
| 3 | [SYS_RPT_FINANCIAL1](../tables/SYS_RPT_FINANCIAL1.md) | 12 |
| 4 | [SYS_RPT_FINANCIAL2](../tables/SYS_RPT_FINANCIAL2.md) | 11 |
| 5 | [SYS_RPT_FINANCIAL3](../tables/SYS_RPT_FINANCIAL3.md) | 10 |
| 6 | [SYS_RPT_FINANCIAL4](../tables/SYS_RPT_FINANCIAL4.md) | 13 |
| 7 | [SYS_RPT_FINANCIAL4_DET](../tables/SYS_RPT_FINANCIAL4_DET.md) | 11 |
| 8 | [SYS_RPT_FINANCIAL5](../tables/SYS_RPT_FINANCIAL5.md) | 10 |
| 9 | [SYS_RPT_FINANCIAL6](../tables/SYS_RPT_FINANCIAL6.md) | 10 |
| 10 | [SYS_RPT_FINANCIAL7](../tables/SYS_RPT_FINANCIAL7.md) | 11 |
| 11 | [SYS_RPT_FINANCIAL8](../tables/SYS_RPT_FINANCIAL8.md) | 11 |
| 12 | [SYS_RPT_FOREIGN_STUDENT_STAT](../tables/SYS_RPT_FOREIGN_STUDENT_STAT.md) | 36 |
| 13 | [SYS_RPT_GRADUATE_STAT](../tables/SYS_RPT_GRADUATE_STAT.md) | 36 |
| 14 | [SYS_RPT_JOB1](../tables/SYS_RPT_JOB1.md) | 13 |
| 15 | [SYS_RPT_JOB2](../tables/SYS_RPT_JOB2.md) | 16 |
| 16 | [SYS_RPT_JOB3](../tables/SYS_RPT_JOB3.md) | 17 |
| 17 | [SYS_RPT_JOB4](../tables/SYS_RPT_JOB4.md) | 14 |
| 18 | [SYS_RPT_MST](../tables/SYS_RPT_MST.md) | 8 |
| 19 | [SYS_RPT_R20_SUM_VIEW](../tables/SYS_RPT_R20_SUM_VIEW.md) | 39 |
| 20 | [SYS_RPT_RESEARCH1](../tables/SYS_RPT_RESEARCH1.md) | 11 |
| 21 | [SYS_RPT_RESEARCH10](../tables/SYS_RPT_RESEARCH10.md) | 10 |
| 22 | [SYS_RPT_RESEARCH11](../tables/SYS_RPT_RESEARCH11.md) | 12 |
| 23 | [SYS_RPT_RESEARCH12](../tables/SYS_RPT_RESEARCH12.md) | 10 |
| 24 | [SYS_RPT_RESEARCH13](../tables/SYS_RPT_RESEARCH13.md) | 20 |
| 25 | [SYS_RPT_RESEARCH14](../tables/SYS_RPT_RESEARCH14.md) | 18 |
| 26 | [SYS_RPT_RESEARCH15](../tables/SYS_RPT_RESEARCH15.md) | 19 |
| 27 | [SYS_RPT_RESEARCH16](../tables/SYS_RPT_RESEARCH16.md) | 16 |
| 28 | [SYS_RPT_RESEARCH17](../tables/SYS_RPT_RESEARCH17.md) | 25 |
| 29 | [SYS_RPT_RESEARCH18](../tables/SYS_RPT_RESEARCH18.md) | 10 |
| 30 | [SYS_RPT_RESEARCH19](../tables/SYS_RPT_RESEARCH19.md) | 31 |
| 31 | [SYS_RPT_RESEARCH19_DET](../tables/SYS_RPT_RESEARCH19_DET.md) | 13 |
| 32 | [SYS_RPT_RESEARCH2](../tables/SYS_RPT_RESEARCH2.md) | 12 |
| 33 | [SYS_RPT_RESEARCH20](../tables/SYS_RPT_RESEARCH20.md) | 26 |
| 34 | [SYS_RPT_RESEARCH3](../tables/SYS_RPT_RESEARCH3.md) | 13 |
| 35 | [SYS_RPT_RESEARCH4](../tables/SYS_RPT_RESEARCH4.md) | 19 |
| 36 | [SYS_RPT_RESEARCH5](../tables/SYS_RPT_RESEARCH5.md) | 13 |
| 37 | [SYS_RPT_RESEARCH6](../tables/SYS_RPT_RESEARCH6.md) | 13 |
| 38 | [SYS_RPT_RESEARCH7](../tables/SYS_RPT_RESEARCH7.md) | 11 |
| 39 | [SYS_RPT_RESEARCH8](../tables/SYS_RPT_RESEARCH8.md) | 12 |
| 40 | [SYS_RPT_RESEARCH9](../tables/SYS_RPT_RESEARCH9.md) | 12 |
| 41 | [SYS_RPT_RESEARCH_AUTHORIZATION](../tables/SYS_RPT_RESEARCH_AUTHORIZATION.md) | 11 |
| 42 | [SYS_RPT_RESEARCH_SEMINAR_DETIAL](../tables/SYS_RPT_RESEARCH_SEMINAR_DETIAL.md) | 25 |
| 43 | [SYS_RPT_RESEARCH_SEMINAR_STAT](../tables/SYS_RPT_RESEARCH_SEMINAR_STAT.md) | 20 |
| 44 | [SYS_RPT_S10_SUM_VIEW](../tables/SYS_RPT_S10_SUM_VIEW.md) | 27 |
| 45 | [SYS_RPT_S11_SUM_VIEW](../tables/SYS_RPT_S11_SUM_VIEW.md) | 24 |
| 46 | [SYS_RPT_S12_SUM_VIEW](../tables/SYS_RPT_S12_SUM_VIEW.md) | 24 |
| 47 | [SYS_RPT_S13_SUM_VIEW](../tables/SYS_RPT_S13_SUM_VIEW.md) | 47 |
| 48 | [SYS_RPT_S14_SUM_VIEW](../tables/SYS_RPT_S14_SUM_VIEW.md) | 36 |
| 49 | [SYS_RPT_S15_SUM_VIEW](../tables/SYS_RPT_S15_SUM_VIEW.md) | 40 |
| 50 | [SYS_RPT_S16_SUM_VIEW](../tables/SYS_RPT_S16_SUM_VIEW.md) | 21 |
| 51 | [SYS_RPT_S17_SUM_VIEW](../tables/SYS_RPT_S17_SUM_VIEW.md) | 23 |
| 52 | [SYS_RPT_S18_SUM_VIEW](../tables/SYS_RPT_S18_SUM_VIEW.md) | 23 |
| 53 | [SYS_RPT_S19_SUM_VIEW](../tables/SYS_RPT_S19_SUM_VIEW.md) | 23 |
| 54 | [SYS_RPT_S1_SUM_VIEW](../tables/SYS_RPT_S1_SUM_VIEW.md) | 23 |
| 55 | [SYS_RPT_S20_SUM_VIEW](../tables/SYS_RPT_S20_SUM_VIEW.md) | 16 |
| 56 | [SYS_RPT_S21_SUM_VIEW](../tables/SYS_RPT_S21_SUM_VIEW.md) | 29 |
| 57 | [SYS_RPT_S22_SUM_VIEW](../tables/SYS_RPT_S22_SUM_VIEW.md) | 26 |
| 58 | [SYS_RPT_S2_SUM_VIEW](../tables/SYS_RPT_S2_SUM_VIEW.md) | 29 |
| 59 | [SYS_RPT_S3_SUM_VIEW](../tables/SYS_RPT_S3_SUM_VIEW.md) | 25 |
| 60 | [SYS_RPT_S4_SUM_VIEW](../tables/SYS_RPT_S4_SUM_VIEW.md) | 31 |
| 61 | [SYS_RPT_S5_SUM_VIEW](../tables/SYS_RPT_S5_SUM_VIEW.md) | 20 |
| 62 | [SYS_RPT_S7_SUM_VIEW](../tables/SYS_RPT_S7_SUM_VIEW.md) | 31 |
| 63 | [SYS_RPT_S8_SUM_VIEW](../tables/SYS_RPT_S8_SUM_VIEW.md) | 37 |
| 64 | [SYS_RPT_S9_SUM_VIEW](../tables/SYS_RPT_S9_SUM_VIEW.md) | 31 |
| 65 | [SYS_RPT_SCHOOL1](../tables/SYS_RPT_SCHOOL1.md) | 20 |
| 66 | [SYS_RPT_SCHOOL10](../tables/SYS_RPT_SCHOOL10.md) | 12 |
| 67 | [SYS_RPT_SCHOOL2](../tables/SYS_RPT_SCHOOL2.md) | 12 |
| 68 | [SYS_RPT_SCHOOL3](../tables/SYS_RPT_SCHOOL3.md) | 16 |
| 69 | [SYS_RPT_SCHOOL4](../tables/SYS_RPT_SCHOOL4.md) | 21 |
| 70 | [SYS_RPT_SCHOOL5](../tables/SYS_RPT_SCHOOL5.md) | 13 |
| 71 | [SYS_RPT_SCHOOL6](../tables/SYS_RPT_SCHOOL6.md) | 10 |
| 72 | [SYS_RPT_SCHOOL7](../tables/SYS_RPT_SCHOOL7.md) | 10 |
| 73 | [SYS_RPT_SCHOOL8](../tables/SYS_RPT_SCHOOL8.md) | 13 |
| 74 | [SYS_RPT_SCHOOL9](../tables/SYS_RPT_SCHOOL9.md) | 13 |
| 75 | [SYS_RPT_STUDENT1](../tables/SYS_RPT_STUDENT1.md) | 17 |
| 76 | [SYS_RPT_STUDENT10](../tables/SYS_RPT_STUDENT10.md) | 17 |
| 77 | [SYS_RPT_STUDENT11](../tables/SYS_RPT_STUDENT11.md) | 14 |
| 78 | [SYS_RPT_STUDENT12](../tables/SYS_RPT_STUDENT12.md) | 15 |
| 79 | [SYS_RPT_STUDENT13](../tables/SYS_RPT_STUDENT13.md) | 20 |
| 80 | [SYS_RPT_STUDENT14](../tables/SYS_RPT_STUDENT14.md) | 16 |
| 81 | [SYS_RPT_STUDENT15](../tables/SYS_RPT_STUDENT15.md) | 14 |
| 82 | [SYS_RPT_STUDENT17](../tables/SYS_RPT_STUDENT17.md) | 13 |
| 83 | [SYS_RPT_STUDENT18](../tables/SYS_RPT_STUDENT18.md) | 19 |
| 84 | [SYS_RPT_STUDENT19](../tables/SYS_RPT_STUDENT19.md) | 16 |
| 85 | [SYS_RPT_STUDENT2](../tables/SYS_RPT_STUDENT2.md) | 17 |
| 86 | [SYS_RPT_STUDENT20](../tables/SYS_RPT_STUDENT20.md) | 17 |
| 87 | [SYS_RPT_STUDENT21](../tables/SYS_RPT_STUDENT21.md) | 18 |
| 88 | [SYS_RPT_STUDENT21_DET](../tables/SYS_RPT_STUDENT21_DET.md) | 13 |
| 89 | [SYS_RPT_STUDENT3](../tables/SYS_RPT_STUDENT3.md) | 18 |
| 90 | [SYS_RPT_STUDENT4](../tables/SYS_RPT_STUDENT4.md) | 18 |
| 91 | [SYS_RPT_STUDENT5](../tables/SYS_RPT_STUDENT5.md) | 21 |
| 92 | [SYS_RPT_STUDENT5_1](../tables/SYS_RPT_STUDENT5_1.md) | 23 |
| 93 | [SYS_RPT_STUDENT6](../tables/SYS_RPT_STUDENT6.md) | 23 |
| 94 | [SYS_RPT_STUDENT6_2](../tables/SYS_RPT_STUDENT6_2.md) | 22 |
| 95 | [SYS_RPT_STUDENT7](../tables/SYS_RPT_STUDENT7.md) | 14 |
| 96 | [SYS_RPT_STUDENT7_1](../tables/SYS_RPT_STUDENT7_1.md) | 16 |
| 97 | [SYS_RPT_STUDENT8](../tables/SYS_RPT_STUDENT8.md) | 18 |
| 98 | [SYS_RPT_STUDENT8_DET](../tables/SYS_RPT_STUDENT8_DET.md) | 14 |
| 99 | [SYS_RPT_STUDENT9](../tables/SYS_RPT_STUDENT9.md) | 18 |
| 100 | [SYS_RPT_STUDENT_FIELDWORK_STAT](../tables/SYS_RPT_STUDENT_FIELDWORK_STAT.md) | 27 |
| 101 | [SYS_RPT_STUDENT_IDENTITY_STAT](../tables/SYS_RPT_STUDENT_IDENTITY_STAT.md) | 22 |
| 102 | [SYS_RPT_T1_AGE_SUM_VIEW](../tables/SYS_RPT_T1_AGE_SUM_VIEW.md) | 18 |
| 103 | [SYS_RPT_T1_OLD_SUM_VIEW](../tables/SYS_RPT_T1_OLD_SUM_VIEW.md) | 12 |
| 104 | [SYS_RPT_T1_SECONDMENT_SUM_VIEW](../tables/SYS_RPT_T1_SECONDMENT_SUM_VIEW.md) | 25 |
| 105 | [SYS_RPT_T1_SUM_VIEW](../tables/SYS_RPT_T1_SUM_VIEW.md) | 33 |
| 106 | [SYS_RPT_T1_TEACH_HOUR_SUM_VIEW](../tables/SYS_RPT_T1_TEACH_HOUR_SUM_VIEW.md) | 28 |
| 107 | [SYS_RPT_T1_TYPE_SUM_VIEW](../tables/SYS_RPT_T1_TYPE_SUM_VIEW.md) | 25 |
| 108 | [SYS_RPT_T2_SUM_VIEW](../tables/SYS_RPT_T2_SUM_VIEW.md) | 32 |
| 109 | [SYS_RPT_T3_SUM_VIEW](../tables/SYS_RPT_T3_SUM_VIEW.md) | 32 |
| 110 | [SYS_RPT_TEACHER1](../tables/SYS_RPT_TEACHER1.md) | 41 |
| 111 | [SYS_RPT_TEACHER2](../tables/SYS_RPT_TEACHER2.md) | 16 |
| 112 | [SYS_RPT_TEACHER3](../tables/SYS_RPT_TEACHER3.md) | 20 |
| 113 | [SYS_RPT_TEACHER4](../tables/SYS_RPT_TEACHER4.md) | 14 |
| 114 | [SYS_RPT_TEACHER_RESEARCH_SPONSOR](../tables/SYS_RPT_TEACHER_RESEARCH_SPONSOR.md) | 16 |
| 115 | [SYS_RPT_UNIVERSITY](../tables/SYS_RPT_UNIVERSITY.md) | 8 |
| 116 | [SYS_RPT_UNIVERSITY_DEPARTMENT_STAT](../tables/SYS_RPT_UNIVERSITY_DEPARTMENT_STAT.md) | 16 |
| 117 | [SYS_RPT_UNIVERSITY_HISTORY](../tables/SYS_RPT_UNIVERSITY_HISTORY.md) | 10 |
| 118 | [SYS_RPT_WORK_STATUS_SUM](../tables/SYS_RPT_WORK_STATUS_SUM.md) | 22 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SYS_RPT_FINANCIAL8 | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_RESEARCH_AUTHORIZATION | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_RESEARCH19_DET | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_SCHOOL8 | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_STUDENT_IDENTITY_STAT | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_STUDENT15 | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_STUDENT17 | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_STUDENT18 | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_STUDENT19 | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_STUDENT20 | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_STUDENT21 | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_STUDENT21_DET | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_UNIVERSITY | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |
| SYS_RPT_UNIVERSITY_DEPARTMENT_STAT | RPT_SERIAL_KEY | SYS_RPT_ABORIGINAL_STUDENT_STAT | inferred_uk |
| SYS_RPT_UNIVERSITY_HISTORY | RPT_MST_KEY | SYS_RPT_EMPLOYMENT_COUNSELOR | inferred_uk |

