# STUDENT21_DETAIL_VIEW

> Schema: `dbo` | Type: `VIEW`
> Generated: 2026-02-12T18:08:28

## Table Schema

```mermaid
erDiagram
    STUDENT21_DETAIL_VIEW {
    int YEAR
    int SEMESTER
    nvarchar_12 UNIVERSITY_ID
    nvarchar_12 UKIND
    nvarchar_12 UTYPE
    varchar_4 DID
    varchar_8 DID1
    varchar_12 DEPARTMENT_ID
    varchar_12 STATIC_DNS
    nvarchar_1 STATIC_LV
    varchar_800 D_1_COUNT
    varchar_800 D_2_COUNT
    nvarchar_80 D_3_COUNT
    varchar_200 D_5_COUNT
    varchar_800 D_4_COUNT
    varchar_800 D_6_COUNT
    int D_7_COUNT
    int D_8_COUNT
    int D_9_COUNT
    int D_10_COUNT
    int D_11_COUNT
    int D_12_COUNT
    int D_13_COUNT
    int D_14_COUNT
    int D_15_COUNT
    }
```


## CREATE VIEW


```sql




CREATE VIEW [dbo].[STUDENT21_Detail_VIEW]
AS
SELECT TOP (100) PERCENT YEAR,
                         SEMESTER,
                         UNIVERSITY_ID,
                         UKIND,
                         UTYPE,
                         Substring(DEPARTMENT_ID, 1, 2)                                      AS DID,
                         Substring(DEPARTMENT_ID, 1, 4)                                      AS DID1,
                         DEPARTMENT_ID,
                         STATIC_DNS,
                         LEVEL                                                               AS STATIC_LV,
                         UNIVERSITY_KIND                                                     AS D_1_COUNT,
                         UNIVERSITY_TYPE                                                     AS D_2_COUNT,
                         UNIVERSITY_NAME                                                     AS D_3_COUNT,
                         DEPARTMENT_NAME                                                     AS D_5_COUNT,
                         DNS                                                                 AS D_4_COUNT,
                         LEVEL1                                                              AS D_6_COUNT,
                         Sum(Isnull(T_Male, 0))                       AS D_7_COUNT,
                         Sum(Isnull(T_Female, 0))                     AS D_8_COUNT,
                         Sum(Isnull(T_Male, 0) + Isnull(T_Female, 0)) AS D_9_COUNT,
                         Sum(Isnull(N_Male, 0))                       AS D_10_COUNT,
                         Sum(Isnull(N_Female, 0))                     AS D_11_COUNT,
                         Sum(Isnull(N_Male, 0) + Isnull(N_Female, 0)) AS D_12_COUNT,
                         Sum(Isnull(O_Male, 0))                       AS D_13_COUNT,
                         Sum(Isnull(O_Female, 0))                     AS D_14_COUNT,
                         Sum(Isnull(O_Male, 0) + Isnull(O_Female, 0)) AS D_15_COUNT
FROM   (SELECT RM.YEAR,
               RM.SEMESTER,
               U.UNIVERSITY_ID,
               U.UNIVERSITY_KIND AS UKIND,
               U.UNIVERSITY_TYPE AS UTYPE,
               S14.DEPARTMENT_ID,
               S14.DNS           AS STATIC_DNS,
               S14. LEVEL,
               SL.DATA_NAME      AS UNIVERSITY_KIND,
               SL1.DATA_NAME     AS UNIVERSITY_TYPE,
               U.UNIVERSITY_NAME,
               S14.DEPARTMENT_NAME,
               SL2.DATA_NAME     AS DNS,
               SL3.DATA_NAME     AS LEVEL1,
               CASE
                 WHEN S14.STATUS = 'Total'
                      AND S14.GENDER = 'Male' THEN Sum(S14.COUNT)
               END               AS T_Male,
               CASE
                 WHEN S14.STATUS = 'Total'
                      AND S14.GENDER = 'Female' THEN Sum(S14.COUNT)
               END               AS T_Female,
               CASE
                 WHEN S14.STATUS = 'Native'
                      AND S14.GENDER = 'Male' THEN Sum(S14.COUNT)
               END               AS N_Male,
               CASE
                 WHEN S14.STATUS = 'Native'
                      AND S14.GENDER = 'Female' THEN Sum(S14.COUNT)
               END               AS N_Female,
               CASE
                 WHEN S14.STATUS = 'Overseas'
                      AND S14.GENDER = 'Male' THEN Sum(S14.COUNT)
               END               AS O_Male,
               CASE
                 WHEN S14.STATUS = 'Overseas'
                      AND S14.GENDER = 'Female' THEN Sum(S14.COUNT)
               END               AS O_Female
        FROM   SYS_RPT_STUDENT14 S14
               INNER JOIN SYS_RPT_MST AS RM
                       ON RM.RPT_MST_KEY = S14.RPT_MST_KEY
               INNER JOIN SYS_B_UNIVERSITY U
                       ON S14.UNIVERSITY_KEY = U.UNIVERSITY_KEY
               INNER JOIN SSYS_COMBOBOX_LIST SL
                       ON Upper(U.UNIVERSITY_KIND) = SL.DATA_ID
                          AND SL.DATA_TYPE = 'BUILD_TYPE'
               INNER JOIN SSYS_COMBOBOX_LIST SL1
                       ON U.UNIVERSITY_TYPE = SL1.DATA_ID
                          AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
               LEFT JOIN SSYS_COMBOBOX_LIST SL2
                      ON S14.DNS = SL2.DATA_ID
                         AND SL2.DATA_TYPE = 'STATIC_DNS'
               INNER JOIN SSYS_COMBOBOX_LIST SL3
                       ON S14. LEVEL = SL3.DATA_ID
                          AND SL3.DATA_TYPE = 'STATIC_LEVEL'
        WHERE  S14.ACTIVE = 'Y'
               AND U.ACTIVE = 'Y'
               AND SL.ACTIVE = 'Y'
               AND SL1.ACTIVE = 'Y'
               AND SL3.ACTIVE = 'Y'
        GROUP  BY SL.DATA_NAME,
                  SL1.DATA_NAME,
                  U.UNIVERSITY_NAME,
                  S14.DEPARTMENT_NAME,
                  S14. LEVEL,
                  S14.STATUS,
                  S14.GENDER,
                  SL2.DATA_NAME,
                  S14.DNS,
                  SL3.DATA_NAME,
                  U.UNIVERSITY_ID,
                  U.UNIVERSITY_KIND,
                  U.UNIVERSITY_TYPE,
                  S14.DEPARTMENT_ID,
                  RM.YEAR,
                  RM.SEMESTER) A
GROUP  BY UNIVERSITY_ID,
          UKIND,
          UTYPE,
          DEPARTMENT_ID,
          LEVEL,
          LEVEL1,
          UNIVERSITY_KIND,
          UNIVERSITY_TYPE,
          UNIVERSITY_NAME,
          DEPARTMENT_NAME,
          DNS,
          STATIC_DNS,
          YEAR,
          SEMESTER
ORDER  BY UNIVERSITY_ID 






```



