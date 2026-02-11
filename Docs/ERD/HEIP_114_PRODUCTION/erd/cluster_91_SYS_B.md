# ERD Cluster #91 — SYS_B

> Tables: 13
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    SYS_B_AREA_GROUP {
        nvarchar_12 AREA_GROUP_KEY PK
        int AREA_GROUP_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_AREA_KEY
        nvarchar_12 COLLEGE_KEY
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_COLLEGE {
        nvarchar_12 COLLEGE_KEY PK
        int COLLEGE_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_ID
        nvarchar_80 COLLEGE_ID
        nvarchar_40 COLLEGE_NAME
        nvarchar_100 PHONE
        nvarchar_100 WEB_ADDRESS
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_COLLEGE_GROUP {
        nvarchar_12 COLLEGE_GROUP_KEY PK
        int COLLEGE_GROUP_SERIAL_KEY PK
        nvarchar_12 COLLEGE_KEY
        nvarchar_12 DEPARTMENT_KEY
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_COL_TEA {
        nvarchar_12 COL_TEA_KEY PK
        int COL_TEA_SERIAL_KEY PK
        nvarchar_12 COLLEGE_KEY
        nvarchar_12 TEACHER_KEY
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_DEPARTMENT {
        nvarchar_12 DEPARTMENT_KEY PK
        int DEPARTMENT_SERIAL_KEY PK
        nvarchar_12 DEPARTMENT_ID
        nvarchar_200 DEPARTMENT_NAME
        nvarchar_100 E_MAIL
        nvarchar_100 FAX
        nvarchar_100 PHONE
        nvarchar_100 WEB_ADDRESS
        nvarchar_100 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_DEP_DEP {
        nvarchar_12 DEP_DET_KEY PK
        int DEP_DET_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 DEPARTMENT_KEY
        nvarchar_100 DEP_NAME
    }

    SYS_B_DEP_DET {
        nvarchar_12 DEP_DET_KEY PK
        int DEP_DET_SERIAL_KEY PK
        nvarchar_12 DEPARTMENT_KEY
        nvarchar_12 DEP_DET_ID
        nvarchar_100 DEP_DET_NAME
        int DEGREE
        int TOTAL_CLASS
        numeric_18_0 REQUIRED_CREDIT
        numeric_18_0 REQUIRED_YEAR
        nvarchar_100 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_DEP_TEA {
        nvarchar_12 DEP_TEA_KEY PK
        int DEP_TEA_SERIAL_KEY PK
        nvarchar_12 DEPARTMENT_KEY
        nvarchar_12 TEACHER_KEY
        nvarchar_40 REGULAR
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_TEACHER {
        nvarchar_12 TEACHER_KEY PK
        int TEACHER_SERIAL_KEY PK
        nvarchar_12 TEACHER_TYPE
        nvarchar_80 TEACHER_NAME
        nvarchar_40 JOB_TITLE
        nvarchar_40 RANK
        nvarchar_100 ORGAN
        nvarchar_400 EXPERTISE
        nvarchar_400 EDUCATION
        nvarchar_400 EDUCATION_RANK
        nvarchar_100 OFFICE
        nvarchar_100 PHONE
        nvarchar_100 EXTENSION
        nvarchar_100 FAX
        nvarchar_100 EMAIL
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_UNIVERSITY {
        nvarchar_12 UNIVERSITY_KEY PK
        int UNIVERSITY_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_ID
        nvarchar_80 UNIVERSITY_NAME
        nvarchar_40 SHORT_NAME
        nvarchar_100 ENGLISH_NAME
        nvarchar_12 UNIVERSITY_TYPE
        nvarchar_12 UNIVERSITY_SORT
        nvarchar_12 UNIVERSITY_KIND
        nvarchar_100 WEB_ADDRESS
        nvarchar_800 COMMENT
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
        nvarchar_1 IS_OLD
        nvarchar_12 CUSTOMIEZ_UNIVERSITY_ID
    }

    SYS_B_UNIVERSITY_AREA {
        nvarchar_12 UNIVERSITY_AREA_KEY PK
        int UNIVERSITY_AREA_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_80 AREA_NAME
        nvarchar_1 UNIVERSITY_TYPE
        nvarchar_200 ADDRESS
        nvarchar_100 PHONE
        nvarchar_100 WEB_ADDRESS
        nvarchar_12 COUNTY_ID
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_UNIVERSITY_HISTORY {
        nvarchar_12 HIS_KEY PK
        int HIS_SERIAL_KEY PK
        nvarchar_12 RPT_MST_KEY
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 HIS_UNIVERSITY_KEY
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_UNI_TEA {
        nvarchar_12 UNI_TEA_KEY PK
        int UNI_TEA_SERIAL_KEY PK
        nvarchar_12 UNIVERSITY_KEY
        nvarchar_12 TEACHER_KEY
        nvarchar_1 ACTIVE
        nvarchar_19 TRX_DATE
        nvarchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SYS_B_UNIVERSITY_AREA }o--|| SYS_B_AREA_GROUP : "UNIVERSITY_AREA_KEY"
    SYS_B_COLLEGE }o--|| SYS_B_AREA_GROUP : "COLLEGE_KEY"
    SYS_B_COLLEGE }o--|| SYS_B_COL_TEA : "COLLEGE_KEY"
    SYS_B_TEACHER }o--|| SYS_B_COL_TEA : "TEACHER_KEY"
    SYS_B_COLLEGE }o--|| SYS_B_COLLEGE_GROUP : "COLLEGE_KEY"
    SYS_B_DEPARTMENT }o--|| SYS_B_COLLEGE_GROUP : "DEPARTMENT_KEY"
    SYS_B_UNIVERSITY }o--|| SYS_B_DEP_DEP : "UNIVERSITY_KEY"
    SYS_B_DEPARTMENT }o--|| SYS_B_DEP_DEP : "DEPARTMENT_KEY"
    SYS_B_DEPARTMENT }o--|| SYS_B_DEP_DET : "DEPARTMENT_KEY"
    SYS_B_DEPARTMENT }o--|| SYS_B_DEP_TEA : "DEPARTMENT_KEY"
    SYS_B_TEACHER }o--|| SYS_B_DEP_TEA : "TEACHER_KEY"
    SYS_B_UNIVERSITY }o--|| SYS_B_UNI_TEA : "UNIVERSITY_KEY"
    SYS_B_TEACHER }o--|| SYS_B_UNI_TEA : "TEACHER_KEY"
    SYS_B_UNIVERSITY }o--|| SYS_B_UNIVERSITY_AREA : "UNIVERSITY_KEY"
    SYS_B_UNIVERSITY }o--|| SYS_B_UNIVERSITY_HISTORY : "UNIVERSITY_KEY"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [SYS_B_AREA_GROUP](../tables/SYS_B_AREA_GROUP.md) | 8 |
| 2 | [SYS_B_COLLEGE](../tables/SYS_B_COLLEGE.md) | 11 |
| 3 | [SYS_B_COLLEGE_GROUP](../tables/SYS_B_COLLEGE_GROUP.md) | 8 |
| 4 | [SYS_B_COL_TEA](../tables/SYS_B_COL_TEA.md) | 8 |
| 5 | [SYS_B_DEPARTMENT](../tables/SYS_B_DEPARTMENT.md) | 12 |
| 6 | [SYS_B_DEP_DEP](../tables/SYS_B_DEP_DEP.md) | 5 |
| 7 | [SYS_B_DEP_DET](../tables/SYS_B_DEP_DET.md) | 13 |
| 8 | [SYS_B_DEP_TEA](../tables/SYS_B_DEP_TEA.md) | 9 |
| 9 | [SYS_B_TEACHER](../tables/SYS_B_TEACHER.md) | 19 |
| 10 | [SYS_B_UNIVERSITY](../tables/SYS_B_UNIVERSITY.md) | 17 |
| 11 | [SYS_B_UNIVERSITY_AREA](../tables/SYS_B_UNIVERSITY_AREA.md) | 13 |
| 12 | [SYS_B_UNIVERSITY_HISTORY](../tables/SYS_B_UNIVERSITY_HISTORY.md) | 9 |
| 13 | [SYS_B_UNI_TEA](../tables/SYS_B_UNI_TEA.md) | 8 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| SYS_B_AREA_GROUP | UNIVERSITY_AREA_KEY | SYS_B_UNIVERSITY_AREA | inferred_uk |
| SYS_B_AREA_GROUP | COLLEGE_KEY | SYS_B_COLLEGE | inferred_uk |
| SYS_B_COL_TEA | COLLEGE_KEY | SYS_B_COLLEGE | inferred_uk |
| SYS_B_COL_TEA | TEACHER_KEY | SYS_B_TEACHER | inferred_uk |
| SYS_B_COLLEGE_GROUP | COLLEGE_KEY | SYS_B_COLLEGE | inferred_uk |
| SYS_B_COLLEGE_GROUP | DEPARTMENT_KEY | SYS_B_DEPARTMENT | inferred_uk |
| SYS_B_DEP_DEP | UNIVERSITY_KEY | SYS_B_UNIVERSITY | inferred_uk |
| SYS_B_DEP_DEP | DEPARTMENT_KEY | SYS_B_DEPARTMENT | inferred_uk |
| SYS_B_DEP_DET | DEPARTMENT_KEY | SYS_B_DEPARTMENT | inferred_uk |
| SYS_B_DEP_TEA | DEPARTMENT_KEY | SYS_B_DEPARTMENT | inferred_uk |
| SYS_B_DEP_TEA | TEACHER_KEY | SYS_B_TEACHER | inferred_uk |
| SYS_B_UNI_TEA | UNIVERSITY_KEY | SYS_B_UNIVERSITY | inferred_uk |
| SYS_B_UNI_TEA | TEACHER_KEY | SYS_B_TEACHER | inferred_uk |
| SYS_B_UNIVERSITY_AREA | UNIVERSITY_KEY | SYS_B_UNIVERSITY | inferred_uk |
| SYS_B_UNIVERSITY_HISTORY | UNIVERSITY_KEY | SYS_B_UNIVERSITY | inferred_uk |

