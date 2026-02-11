# ERD Cluster #2 — SYS_B

> Tables: 12
> Generated: 2026-02-11T10:25:32

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_B_COLLEGE {
        nvarchar_12 COLLEGE_KEY
        int COLLEGE_SERIAL_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 CUSTOMIEZ_COLLEGE_ID
        nvarchar_40 COLLEGE_NAME
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_COLLEGE_GROUP {
        nvarchar_12 COLLEGE_GROUP_KEY
        int COLLEGE_GROUP_SERIAL_KEY
        nvarchar_12 COLLEGE_KEY
        nvarchar_12 DEPARTMENT_KEY
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_COLLEGE_WRONG {
        nvarchar_12 COLLEGE_KEY PK
        int COLLEGE_SERIAL_KEY PK
        nvarchar_12 DATA_SOURCE
        nvarchar_12 CUSTOMIEZ_UNIVERSITY_ID
        nvarchar_12 CUSTOMIEZ_COLLEGE_ID
        nvarchar_40 COLLEGE_NAME
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_COL_TEA {
        nvarchar_12 COL_TEA_KEY
        int COL_TEA_SERIAL_KEY
        nvarchar_12 COLLEGE_KEY
        nvarchar_12 TEACHER_KEY
        nvarchar_12 REGULAR
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_DEPARTMENT {
        nvarchar_12 DEPARTMENT_KEY
        int DEPARTMENT_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_50 CUSTOMIEZ_DEPARTMENT_ID
        nvarchar_12 DEPARTMENT_ID
        nvarchar_50 DEPARTMENT_NAME
        nvarchar_100 E_MAIL
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_20 FAX
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_20 PHONE
        nvarchar_20 EXTENSION
        nvarchar_250 WEB_ADDRESS
        nvarchar_10 IMPORT_TYPE
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
        nvarchar_12 ISCED_ID
    }

    SYS_B_DEPARTMENT_WRONG {
        nvarchar_12 DEPARTMENT_KEY PK
        int DEPARTMENT_SERIAL_KEY PK
        nvarchar_12 DATA_SOURCE
        nvarchar_12 CUSTOMIEZ_UNIVERSITY_ID
        nvarchar_12 CUSTOMIEZ_COLLEGE_ID
        nvarchar_12 CUSTOMIEZ_DEPARTMENT_ID
        nvarchar_12 DEPARTMENT_ID
        nvarchar_200 DEPARTMENT_NAME
        nvarchar_250 E_MAIL
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_100 FAX
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_100 PHONE
        nvarchar_100 EXTENSION
        nvarchar_250 WEB_ADDRESS
        nvarchar_100 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_DEP_DEP {
        nvarchar_12 DEP_DEP_KEY PK
        int DEP_DEP_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 DEPARTMENT_KEY
        nvarchar_12 DEP_DEPARTMENT_KEY
        nvarchar_100 DEP_NAME
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_DEP_DET {
        nvarchar_12 DEP_DET_KEY
        int DEP_DET_SERIAL_KEY
        nvarchar_12 CUSTOMIEZ_SYSTEM_ID
        nvarchar_12 DEPARTMENT_KEY
        nvarchar_12 DEP_DET_ID
        nvarchar_100 DEP_CLASS_NAME
        nvarchar_100 DEP_DET_NAME
        nvarchar_12 STATUS
        int DEGREE
        int TOTAL_CLASS
        numeric_18_0 MAX_REQUIRED_CREDIT
        numeric_18_0 REQUIRED_CREDIT
        numeric_18_0 MAX_REQUIRED_YEAR
        numeric_18_0 REQUIRED_YEAR
        nvarchar_800 COMMENT
        nvarchar_100 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
        nvarchar_150 Additional
        nvarchar_20 SchoolSystemType
    }

    SYS_B_DEP_TEA {
        nvarchar_12 DEP_TEA_KEY
        int DEP_TEA_SERIAL_KEY
        nvarchar_12 DEPARTMENT_KEY
        nvarchar_12 TEACHER_KEY
        nvarchar_40 REGULAR
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_TEACHER {
        nvarchar_12 TEACHER_KEY
        int TEACHER_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_200 CUSTOMIEZ_TEACHER_ID
        nvarchar_12 TEACHER_TYPE
        nvarchar_80 TEACHER_NAME
        nvarchar_40 JOB_TITLE
        nvarchar_40 RANK
        nvarchar_100 ORGAN
        nvarchar_450 EXPERTISE
        nvarchar_200 EDUCATION_SCHOOL
        nvarchar_200 EDUCATION_DEPARTMENT
        nvarchar_250 EDUCATION_RANK
        nvarchar_100 OFFICE
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_100 PHONE
        nvarchar_100 EXTENSION
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_100 FAX
        nvarchar_100 EMAIL
        nvarchar_100 TRANSFER
        nvarchar_10 IMPORT_TYPE
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
        nvarchar_12 GENDER
        nvarchar_20 EMPLOYED_STATE
        nvarchar_1 IS_AGENT
        nvarchar_80 AGENT_NAME
    }

    SYS_B_TEACHER_WRONG {
        nvarchar_12 TEACHER_WRONG_KEY PK
        int TEACHER_WRONG_SERIAL_KEY PK
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 DATA_SOURCE
        nvarchar_12 CUSTOMIEZ_UNIVERSITY_ID
        nvarchar_12 CUSTOMIEZ_COLLEGE_ID
        nvarchar_12 CUSTOMIEZ_DEPARTMENT_ID
        nvarchar_200 CUSTOMIEZ_TEACHER_ID
        nvarchar_12 TEACHER_TYPE
        nvarchar_80 TEACHER_NAME
        nvarchar_40 JOB_TITLE
        nvarchar_40 RANK
        nvarchar_100 ORGAN
        nvarchar_100 EXPERTISE
        nvarchar_200 EDUCATION_SCHOOL
        nvarchar_200 EDUCATION_DEPARTMENT
        nvarchar_100 EDUCATION_RANK
        nvarchar_100 OFFICE
        nvarchar_6 AREA_PHONE_NUMBER
        nvarchar_100 PHONE
        nvarchar_100 EXTENSION
        nvarchar_6 AREA_FAX_NUMBER
        nvarchar_100 FAX
        nvarchar_100 EMAIL
        nvarchar_100 TRANSFER
        nvarchar_100 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_12 GENDER
        nvarchar_20 EMPLOYED_STATE
        int RPT_SEQ PK
        nvarchar_40 CUSTOMIEZ_COLLEGE_NAME
        nvarchar_40 CUSTOMIEZ_DEPARTMENT_NAME
        nvarchar_12 CUSTOMIEZ_UNIT_ID
        nvarchar_40 CUSTOMIEZ_UNIT_NAME
    }

    SYS_B_UNIVERSITY {
        nvarchar_12 UNIVERSITY_KEY
        int UNIVERSITY_SERIAL_KEY
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 CUSTOMIEZ_UNIVERSITY_ID
        nvarchar_12 UNIVERSITY_ID
        nvarchar_12 UNIVERSITY_TYPE
        nvarchar_12 UNIVERSITY_KIND
        nvarchar_12 UNIVERSITY_SORT
        nvarchar_12 IMPORT_TYPE
        nvarchar_80 UNIVERSITY_NAME
        nvarchar_40 SHORT_NAME
        nvarchar_100 ENGLISH_NAME
        nvarchar_100 WEB_ADDRESS
        nvarchar_1800 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        int RPT_SEQ PK
    }

    SYS_B_COLLEGE_WRONG }o--|| SYS_B_COL_TEA : "COLLEGE_KEY"
    SYS_B_COLLEGE_WRONG }o--|| SYS_B_COLLEGE : "COLLEGE_KEY"
    SYS_B_COLLEGE_WRONG }o--|| SYS_B_COLLEGE : "COLLEGE_SERIAL_KEY"
    SYS_B_COLLEGE_WRONG }o--|| SYS_B_COLLEGE_GROUP : "COLLEGE_KEY"
    SYS_B_DEPARTMENT_WRONG }o--|| SYS_B_COLLEGE_GROUP : "DEPARTMENT_KEY"
    SYS_B_DEPARTMENT_WRONG }o--|| SYS_B_DEP_DEP : "DEPARTMENT_KEY"
    SYS_B_DEPARTMENT_WRONG }o--|| SYS_B_DEP_DET : "DEPARTMENT_KEY"
    SYS_B_DEPARTMENT_WRONG }o--|| SYS_B_DEP_TEA : "DEPARTMENT_KEY"
    SYS_B_DEPARTMENT_WRONG }o--|| SYS_B_DEPARTMENT : "DEPARTMENT_KEY"
    SYS_B_DEPARTMENT_WRONG }o--|| SYS_B_DEPARTMENT : "DEPARTMENT_SERIAL_KEY"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_B_COLLEGE](../tables/SYS_B_COLLEGE.md) | 10 |
| 2 | [SYS_B_COLLEGE_GROUP](../tables/SYS_B_COLLEGE_GROUP.md) | 9 |
| 3 | [SYS_B_COLLEGE_WRONG](../tables/SYS_B_COLLEGE_WRONG.md) | 11 |
| 4 | [SYS_B_COL_TEA](../tables/SYS_B_COL_TEA.md) | 10 |
| 5 | [SYS_B_DEPARTMENT](../tables/SYS_B_DEPARTMENT.md) | 20 |
| 6 | [SYS_B_DEPARTMENT_WRONG](../tables/SYS_B_DEPARTMENT_WRONG.md) | 20 |
| 7 | [SYS_B_DEP_DEP](../tables/SYS_B_DEP_DEP.md) | 10 |
| 8 | [SYS_B_DEP_DET](../tables/SYS_B_DEP_DET.md) | 22 |
| 9 | [SYS_B_DEP_TEA](../tables/SYS_B_DEP_TEA.md) | 10 |
| 10 | [SYS_B_TEACHER](../tables/SYS_B_TEACHER.md) | 31 |
| 11 | [SYS_B_TEACHER_WRONG](../tables/SYS_B_TEACHER_WRONG.md) | 37 |
| 12 | [SYS_B_UNIVERSITY](../tables/SYS_B_UNIVERSITY.md) | 19 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SYS_B_COL_TEA | COLLEGE_KEY | SYS_B_COLLEGE_WRONG | inferred_uk |
| SYS_B_COLLEGE | COLLEGE_KEY | SYS_B_COLLEGE_WRONG | inferred_uk |
| SYS_B_COLLEGE | COLLEGE_SERIAL_KEY | SYS_B_COLLEGE_WRONG | inferred_uk |
| SYS_B_COLLEGE_GROUP | COLLEGE_KEY | SYS_B_COLLEGE_WRONG | inferred_uk |
| SYS_B_COLLEGE_GROUP | DEPARTMENT_KEY | SYS_B_DEPARTMENT_WRONG | inferred_uk |
| SYS_B_DEP_DEP | DEPARTMENT_KEY | SYS_B_DEPARTMENT_WRONG | inferred_uk |
| SYS_B_DEP_DET | DEPARTMENT_KEY | SYS_B_DEPARTMENT_WRONG | inferred_uk |
| SYS_B_DEP_TEA | DEPARTMENT_KEY | SYS_B_DEPARTMENT_WRONG | inferred_uk |
| SYS_B_DEPARTMENT | DEPARTMENT_KEY | SYS_B_DEPARTMENT_WRONG | inferred_uk |
| SYS_B_DEPARTMENT | DEPARTMENT_SERIAL_KEY | SYS_B_DEPARTMENT_WRONG | inferred_uk |

