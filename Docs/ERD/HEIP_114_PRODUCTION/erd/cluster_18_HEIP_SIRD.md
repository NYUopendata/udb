# ERD Cluster #18 — HEIP_SIRD

> Tables: 2
> Generated: 2026-02-11T10:18:21

## Entity Relationship Diagram

```mermaid
erDiagram
    HEIP_SIRD_DROP_OUT_OF_FACTOR_REPORT_VIEW {
        varchar_12 DROP_OUT_KEY PK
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
        varchar_12 D_17_COUNT
        varchar_12 D_18_COUNT
        varchar_12 D_19_COUNT
        varchar_12 D_20_COUNT
        varchar_12 D_21_COUNT
        varchar_12 D_22_COUNT
        int D_23_COUNT
        int D_24_COUNT
        int D_25_COUNT
        varchar_12 D_26_COUNT
        varchar_12 D_27_COUNT
        varchar_12 D_28_COUNT
        varchar_12 D_29_COUNT
        int D_30_COUNT
        int D_31_COUNT
        int D_32_COUNT
        varchar_12 D_33_COUNT
        varchar_12 D_34_COUNT
        varchar_12 D_35_COUNT
        int D_36_COUNT
        int D_37_COUNT
        int D_38_COUNT
        varchar_12 D_39_COUNT
        varchar_12 D_40_COUNT
        varchar_12 D_41_COUNT
        varchar_12 D_42_COUNT
        varchar_12 D_43_COUNT
        varchar_12 D_44_COUNT
        int D_45_COUNT
        int D_46_COUNT
        int SORTING_CODE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

    HEIP_SIRD_EXPEL_OF_FACTOR_REPORT_VIEW {
        varchar_12 EXPEL_KEY PK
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
        varchar_12 D_18_COUNT
        varchar_12 D_19_COUNT
        int D_20_COUNT
        int D_21_COUNT
        int D_22_COUNT
        int D_23_COUNT
        int D_24_COUNT
        int SORTING_CODE
        varchar_1 ACTIVE
        varchar_19 TRX_DATE
        varchar_12 TRX_USER_KEY
        int TRX_USER_SERIAL_KEY
    }

```

## Tables in This Cluster

| # | Table | Columns |
|---|-------|---------|
| 1 | [HEIP_SIRD_DROP_OUT_OF_FACTOR_REPORT_VIEW](../tables/HEIP_SIRD_DROP_OUT_OF_FACTOR_REPORT_VIEW.md) | 64 |
| 2 | [HEIP_SIRD_EXPEL_OF_FACTOR_REPORT_VIEW](../tables/HEIP_SIRD_EXPEL_OF_FACTOR_REPORT_VIEW.md) | 42 |


