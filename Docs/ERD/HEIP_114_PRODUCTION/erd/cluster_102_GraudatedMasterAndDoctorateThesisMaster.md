# ERD Cluster #102 — GraudatedMasterAndDoctorateThesisMaster

> Tables: 4
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    GraudatedMasterAndDoctorateThesisMaster {
        int RptSeq PK
        varchar_12 GraudatedThesisMasterKey
        int GraudatedThesisMasterSerialKey
        varchar_12 Year
        varchar_12 DataSource
        varchar_12 UniversityKey
        nvarchar_50 CollegeName
        nvarchar_12 DepartmentId
        nvarchar_100 DepartmentName
        nvarchar_12 EduSystemId
        nvarchar_50 Grouping
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_FULL_TEACHER_ARREARS {
        int RptSeq PK
        varchar_12 FullTeacherArrearsKey
        int FullTeacherArrearsSerialKey
        varchar_12 PeriodKey PK
        varchar_12 DataSource PK
        varchar_12 UniversityKey PK
        varchar_8 DepartmentId PK
        varchar_150 DepartmentName
        varchar_150 Name PK
        varchar_1 HasBackPay
        varchar_12 Date PK
        varchar_150 Reason
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_PART_TIME_TEACHER_HOURLY_FARE {
        int RptSeq PK
        varchar_12 PartTimeTeacherHourlyFareKey
        int PartTimeTeacherHourlyFareSerialKey
        varchar_12 PeriodKey
        varchar_12 DataSource
        varchar_12 UniversityKey
        varchar_80 Timings
        varchar_1 SameAsPublicUniversity
        varchar_10 Date
        varchar_20 Rank
        int Salary
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS {
        int RptSeq PK
        varchar_12 StudyProgramingKey PK
        int StudyProgramingSerialKey
        varchar_12 PeriodKey
        varchar_12 DataSource
        varchar_12 UniversityKey
        varchar_12 DepartmentId
        varchar_100 DepartmentName
        varchar_12 EduSystemId
        varchar_15 DataItem
        int Count
        varchar_1 HAVE_DATA
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    SIRD_FULL_TEACHER_ARREARS }o--|| GraudatedMasterAndDoctorateThesisMaster : "DataSource"
    SIRD_FULL_TEACHER_ARREARS }o--|| GraudatedMasterAndDoctorateThesisMaster : "UniversityKey"
    SIRD_FULL_TEACHER_ARREARS }o--|| GraudatedMasterAndDoctorateThesisMaster : "DepartmentId"
    SIRD_FULL_TEACHER_ARREARS }o--|| SIRD_PART_TIME_TEACHER_HOURLY_FARE : "PeriodKey"
    SIRD_FULL_TEACHER_ARREARS }o--|| SIRD_PART_TIME_TEACHER_HOURLY_FARE : "DataSource"
    SIRD_FULL_TEACHER_ARREARS }o--|| SIRD_PART_TIME_TEACHER_HOURLY_FARE : "UniversityKey"
    SIRD_FULL_TEACHER_ARREARS }o--|| SIRD_PART_TIME_TEACHER_HOURLY_FARE : "Date"
    SIRD_FULL_TEACHER_ARREARS }o--|| SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS : "PeriodKey"
    SIRD_FULL_TEACHER_ARREARS }o--|| SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS : "DataSource"
    SIRD_FULL_TEACHER_ARREARS }o--|| SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS : "UniversityKey"
    SIRD_FULL_TEACHER_ARREARS }o--|| SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS : "DepartmentId"
```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [GraudatedMasterAndDoctorateThesisMaster](../tables/GraudatedMasterAndDoctorateThesisMaster.md) | 16 |
| 2 | [SIRD_FULL_TEACHER_ARREARS](../tables/SIRD_FULL_TEACHER_ARREARS.md) | 17 |
| 3 | [SIRD_PART_TIME_TEACHER_HOURLY_FARE](../tables/SIRD_PART_TIME_TEACHER_HOURLY_FARE.md) | 16 |
| 4 | [SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS](../tables/SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS.md) | 16 |


## Relationships

| Child Table | Column | Parent Table | Type |
|-------------|--------|--------------|------|
| GraudatedMasterAndDoctorateThesisMaster | DataSource | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| GraudatedMasterAndDoctorateThesisMaster | UniversityKey | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| GraudatedMasterAndDoctorateThesisMaster | DepartmentId | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| SIRD_PART_TIME_TEACHER_HOURLY_FARE | PeriodKey | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| SIRD_PART_TIME_TEACHER_HOURLY_FARE | DataSource | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| SIRD_PART_TIME_TEACHER_HOURLY_FARE | UniversityKey | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| SIRD_PART_TIME_TEACHER_HOURLY_FARE | Date | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS | PeriodKey | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS | DataSource | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS | UniversityKey | SIRD_FULL_TEACHER_ARREARS | inferred_uk |
| SIRD_STUDY_PROGRAMING_SITUATION_STATISTICS | DepartmentId | SIRD_FULL_TEACHER_ARREARS | inferred_uk |

