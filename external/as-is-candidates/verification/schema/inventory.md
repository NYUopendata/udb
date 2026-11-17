# 靜態 Schema 欄位清冊

status: candidate；live DB: NOT_RUN。由 collect.py 產生。

欄位取自 EF SSDL，只代表模型快照；DDL 為既有文件。View 的模型 Key 不代表 DB 有 PK。

IN_USE 表示限定來源有引用；DEPENDENCY 表示人工走查 View 依賴；不得由此判定整個資料庫 UNUSED。

## QA_OPENDATA_STAT_AUDIT_FORM

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[QA_OPENDATA_STAT_AUDIT_FORM.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/QA_OPENDATA_STAT_AUDIT_FORM.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| QA_OPENDATA_STAT_KEY | nvarchar 12 | false | 未標示 |
| QA_OPENDATA_STAT_SERIAL_KEY | int  | false | 未標示 |
| PERIOD_KEY | nvarchar 12 | false | 未標示 |
| SECTION | nvarchar 12 | false | 未標示 |
| FORM_KEY | nvarchar 100 | false | 未標示 |
| CHECK_STATUS | nvarchar 15 | true | 未標示 |
| COMMENT | nvarchar 200 | true | 未標示 |
| ACTIVE | nvarchar 1 | false | 未標示 |
| TRX_DATE | nvarchar 19 | false | 未標示 |
| TRX_USER_KEY | nvarchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |

## QA_OPENDATA_STAT_AUDIT_RESULT

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[QA_OPENDATA_STAT_AUDIT_RESULT.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/QA_OPENDATA_STAT_AUDIT_RESULT.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| AUDIT_RESULT_KEY | nvarchar 12 | false | 未標示 |
| AUDIT_RESULT_SERIAL_KEY | int  | false | 未標示 |
| QA_OPENDATA_STAT_KEY | nvarchar 50 | false | 未標示 |
| ERROR_ID | nvarchar 12 | false | 未標示 |
| COMMENT | nvarchar 200 | true | 未標示 |
| ACTIVE | nvarchar 1 | false | 未標示 |
| TRX_DATE | nvarchar 19 | false | 未標示 |
| TRX_USER_KEY | nvarchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| UNIVERSITY_KEY | varchar 12 | true | 未標示 |

## QA_OPENDATA_STAT_AUDIT_SIGNATURE

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[QA_OPENDATA_STAT_AUDIT_SIGNATURE.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/QA_OPENDATA_STAT_AUDIT_SIGNATURE.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| AUDIT_SIGNATURE_KEY | nvarchar 12 | false | 未標示 |
| AUDIT_SIGNATURE_SERIAL_KEY | int  | false | 未標示 |
| PERIOD_KEY | nvarchar 12 | false | 未標示 |
| UNIVERSITY_KEY | nvarchar 50 | false | 未標示 |
| HAVE_FILE | nvarchar 1 | false | 未標示 |
| COMMENT | nvarchar 200 | true | 未標示 |
| ACTIVE | nvarchar 1 | false | 未標示 |
| TRX_DATE | nvarchar 19 | false | 未標示 |
| TRX_USER_KEY | nvarchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| SECTION | nvarchar 12 | true | 未標示 |
| ENTITY_STATUS | varchar 25 | true | 未標示 |

## QA_OPENDATA_STAT_AUDIT_NOTIFY

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[QA_OPENDATA_STAT_AUDIT_NOTIFY.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/QA_OPENDATA_STAT_AUDIT_NOTIFY.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| AUDIT_NOTIFY_KEY | nvarchar 12 | false | 未標示 |
| AUDIT_NOTIFY_SERIAL_KEY | int  | false | 未標示 |
| PERIOD_KEY | nvarchar 12 | false | 未標示 |
| SECTION | nvarchar 12 | false | 未標示 |
| UNIVERSTIY_KEY | varchar 12 | false | 未標示 |
| ITEM_TYPE | nvarchar 30 | false | 未標示 |
| NOTIFY_COUNT | int  | false | 未標示 |
| COMMENT | nvarchar 200 | true | 未標示 |
| ACTIVE | nvarchar 1 | false | 未標示 |
| TRX_DATE | nvarchar 19 | false | 未標示 |
| TRX_USER_KEY | nvarchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |

## QA_OPENDATA_STAT_AUDIT_FORM_LOG

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：既有 ERD 無此文件；需現行 DB 補齊

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| QA_OPENDATA_STAT_KEY | nvarchar 12 | false | 未標示 |
| QA_OPENDATA_STAT_SERIAL_KEY | int  | false | 未標示 |
| PERIOD_KEY | nvarchar 12 | false | 未標示 |
| SECTION | nvarchar 12 | false | 未標示 |
| FORM_KEY | nvarchar 100 | false | 未標示 |
| CHECK_STATUS | nvarchar 15 | true | 未標示 |
| COMMENT | nvarchar 200 | true | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_MODE | varchar 10 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| LOCAL_HOST_IP | varchar 15 | false | 未標示 |
| LOCAL_HOST_NAME | varchar 100 | false | 未標示 |

## QA_OPENDATA_STAT_AUDIT_RESULT_LOG

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：既有 ERD 無此文件；需現行 DB 補齊

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| AUDIT_RESULT_KEY | nvarchar 12 | false | 未標示 |
| AUDIT_RESULT_SERIAL_KEY | int  | false | 未標示 |
| QA_OPENDATA_STAT_KEY | nvarchar 50 | false | 未標示 |
| ERROR_ID | nvarchar 12 | false | 未標示 |
| COMMENT | nvarchar 200 | true | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_MODE | varchar 10 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| LOCAL_HOST_IP | varchar 15 | false | 未標示 |
| LOCAL_HOST_NAME | varchar 100 | false | 未標示 |
| UNIVERSITY_KEY | varchar 12 | true | 未標示 |

## QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：既有 ERD 無此文件；需現行 DB 補齊

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| AUDIT_SIGNATURE_KEY | nvarchar 12 | false | 未標示 |
| AUDIT_SIGNATURE_SERIAL_KEY | int  | false | 未標示 |
| PERIOD_KEY | nvarchar 12 | false | 未標示 |
| UNIVERSITY_KEY | nvarchar 50 | false | 未標示 |
| HAVE_FILE | nvarchar 1 | false | 未標示 |
| COMMENT | nvarchar 200 | true | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_MODE | varchar 10 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| LOCAL_HOST_IP | varchar 15 | false | 未標示 |
| LOCAL_HOST_NAME | varchar 100 | false | 未標示 |
| SECTION | nvarchar 12 | true | 未標示 |

## QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：既有 ERD 無此文件；需現行 DB 補齊

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| AUDIT_NOTIFY_KEY | nvarchar 12 | false | 未標示 |
| AUDIT_NOTIFY_SERIAL_KEY | int  | false | 未標示 |
| PERIOD_KEY | nvarchar 12 | false | 未標示 |
| SECTION | nvarchar 12 | false | 未標示 |
| UNIVERSTIY_KEY | varchar 12 | false | 未標示 |
| ITEM_TYPE | nvarchar 30 | false | 未標示 |
| NOTIFY_COUNT | int  | false | 未標示 |
| COMMENT | nvarchar 200 | true | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_MODE | varchar 10 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| LOCAL_HOST_IP | varchar 15 | false | 未標示 |
| LOCAL_HOST_NAME | varchar 100 | false | 未標示 |

## SYS_B_FILE

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[SYS_B_FILE.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SYS_B_FILE.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| FILE_KEY | varchar 12 | false | 未標示 |
| FILE_SERIAL_KEY | int  | false | 未標示 |
| DATA_KEY | varchar 12 | false | 未標示 |
| FILE_ID | varchar 100 | false | 未標示 |
| FILE_NAME | varchar 150 | false | 未標示 |
| FILE_PATH | varchar 250 | false | 未標示 |
| FILE_SIZE | int  | false | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |

## SYS_B_PERIOD

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[SYS_B_PERIOD.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SYS_B_PERIOD.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| PERIOD_KEY | varchar 12 | false | 未標示 |
| PERIOD_SERIAL_KEY | int  | false | 未標示 |
| YEAR | int  | false | 未標示 |
| SEMESTER | int  | false | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| RPT_SEQ | int  | false | Identity |

## SYS_B_USER

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[SYS_B_USER.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SYS_B_USER.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| USER_KEY | varchar 12 | false | 未標示 |
| USER_SERIAL_KEY | int  | false | 未標示 |
| USER_ID | varchar 40 | false | 未標示 |
| USER_NAME | nvarchar 80 | false | 未標示 |
| JOB_TITLE | varchar 40 | false | 未標示 |
| ACCOUT_SECRETKEY | varchar 255 | true | 未標示 |
| PASSWORD | varchar 100 | false | 未標示 |
| E_MAIL | varchar 100 | false | 未標示 |
| TELEPHONE | varchar 40 | true | 未標示 |
| EXTENSION | varchar 40 | true | 未標示 |
| IP_ADR | varchar 40 | false | 未標示 |
| MOBILE_PHONE | varchar 40 | true | 未標示 |
| FIRST_TIME | varchar 1 | false | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| ORGAN_ID | varchar 8 | true | 未標示 |
| ORGAN_NAME | varchar 100 | true | 未標示 |
| PWD | varchar 100 | true | 未標示 |
| ERROR_TIMES | int  | true | 未標示 |

## SYS_B_USER_GROUP

- 範圍內狀態：DEPENDENCY
- SSDL Key：RPT_SEQ
- DDL：[SYS_B_USER_GROUP.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SYS_B_USER_GROUP.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| USER_GROUP_KEY | varchar 12 | false | 未標示 |
| USER_GROUP_SERIAL_KEY | int  | false | 未標示 |
| USER_GROUP_ID | varchar 40 | false | 未標示 |
| USER_GROUP_NAME | varchar 80 | true | 未標示 |
| USER_GROUP_DESC | varchar 200 | true | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |

## SYS_B_USER_GROUP_MATCH

- 範圍內狀態：DEPENDENCY
- SSDL Key：RPT_SEQ
- DDL：[SYS_B_USER_GROUP_MATCH.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SYS_B_USER_GROUP_MATCH.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| USER_GROUP_MATCH_KEY | varchar 12 | false | 未標示 |
| USER_GROUP_MATCH_SERIAL_KEY | int  | false | 未標示 |
| USER_KEY | varchar 12 | false | 未標示 |
| USER_GROUP_KEY | varchar 12 | false | 未標示 |
| ACTIVE | varchar 1 | true | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |

## SBRD_UNIVERSITY_MTL

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[SBRD_UNIVERSITY_MTL.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SBRD_UNIVERSITY_MTL.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| UNIVERSITY_KEY | varchar 12 | false | 未標示 |
| UNIVERSITY_SERIAL_KEY | int  | false | 未標示 |
| STAT_UNIVERSITY_ID | varchar 12 | false | 未標示 |
| EXTERNAL_UNIVERSITY_ID | varchar 12 | false | 未標示 |
| UNIVERSITY_GROUP_KEY | varchar 12 | false | 未標示 |
| UNIVERSITY_CHT_NAME | varchar 120 | false | 未標示 |
| UNIVERSITY_ENG_NAME | varchar 120 | false | 未標示 |
| BUILD_TYPE | varchar 25 | false | 未標示 |
| UNIVERSITY_TYPE | varchar 25 | false | 未標示 |
| UNIVERSITY_STATE | varchar 25 | false | 未標示 |
| UNIVERSITY_VERSION | int  | false | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |

## SBR_REPORT_DISPLAY

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[SBR_REPORT_DISPLAY.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SBR_REPORT_DISPLAY.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| REPORT_DISPLAY_KEY | varchar 12 | false | 未標示 |
| REPORT_DISPLAY_SERIAL_KEY | int  | false | 未標示 |
| REPORT_ID | varchar 100 | true | 未標示 |
| REPORT_NAME | varchar 120 | false | 未標示 |
| REPORT_DESC | varchar 120 | false | 未標示 |
| REPORT_SEQ | int  | false | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| REPORT_GROUP_KEY | varchar 12 | true | 未標示 |
| DISPLAY_ON_OPENDATA | varchar 20 | true | 未標示 |
| COLLECTION_TIME | varchar 30 | true | 未標示 |
| LINE_WRAP | varchar 12 | true | 未標示 |
| DATA_YEAR | varchar 20 | true | 未標示 |
| DATA_UN_UPDATE | varchar 1 | true | 未標示 |

## SBR_REPORT_GROUP

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[SBR_REPORT_GROUP.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SBR_REPORT_GROUP.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| REPORT_GROUP_KEY | varchar 12 | false | 未標示 |
| REPORT_GROUP_SERIAL_KEY | int  | false | 未標示 |
| GROUP_ID | varchar 500 | true | 未標示 |
| GROUP_NAME | varchar 120 | false | 未標示 |
| GROUP_DESC | varchar 500 | true | 未標示 |
| GROUP_SEQ | int  | false | 未標示 |
| ACTIVE | varchar 1 | true | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |
| GROUP_TYPE | varchar 120 | true | 未標示 |

## SBR_REPORT_OPERATOR

- 範圍內狀態：DEPENDENCY
- SSDL Key：RPT_SEQ
- DDL：[SBR_REPORT_OPERATOR.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SBR_REPORT_OPERATOR.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| REPORT_OPERATOR_KEY | varchar 12 | false | 未標示 |
| REPORT_OPERATOR_SERIAL_KEY | int  | false | 未標示 |
| REPORT_DISPLAY_KEY | varchar 12 | false | 未標示 |
| OPERATOR_KEY | varchar 12 | false | 未標示 |
| OPERATOR_TYPE | varchar 12 | false | 未標示 |
| OPERATOR_STATUS | varchar 100 | false | 未標示 |
| REPORT_SEQ | int  | false | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |

## SBR_REPORT_DISPLAY_CONTACT

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ
- DDL：[SBR_REPORT_DISPLAY_CONTACT.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/tables/SBR_REPORT_DISPLAY_CONTACT.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | Identity |
| DISPLAY_CONTACT_KEY | varchar 12 | false | 未標示 |
| DISPLAY_CONTACT_SERIAL_KEY | int  | false | 未標示 |
| REPORT_DISPLAY_KEY | varchar 12 | false | 未標示 |
| CONTACT | varchar 100 | false | 未標示 |
| CONTACT_PHONE | varchar 100 | false | 未標示 |
| REPORT_SOURCE | varchar 400 | false | 未標示 |
| SEQ | int  | false | 未標示 |
| ACTIVE | varchar 1 | false | 未標示 |
| TRX_DATE | varchar 19 | false | 未標示 |
| TRX_USER_KEY | varchar 12 | false | 未標示 |
| TRX_USER_SERIAL_KEY | int  | false | 未標示 |

## QA_OPENDATA_STAT_AUDIT_FORM_VIEW

- 範圍內狀態：IN_USE
- SSDL Key：RPT_SEQ, QA_OPENDATA_STAT_KEY, QA_OPENDATA_STAT_SERIAL_KEY, SECTION, ACTIVE, PERIOD_KEY, YEAR, SEMESTER, USER_KEY, REPORT_DISPLAY_KEY, REPORT_NAME, REPORT_SEQ, GROUP_SEQ
- DDL：[QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_AUDIT_FORM_VIEW.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| RPT_SEQ | int  | false | 未標示 |
| QA_OPENDATA_STAT_KEY | nvarchar 12 | false | 未標示 |
| QA_OPENDATA_STAT_SERIAL_KEY | int  | false | 未標示 |
| SECTION | nvarchar 12 | false | 未標示 |
| ACTIVE | nvarchar 1 | false | 未標示 |
| PERIOD_KEY | varchar 12 | false | 未標示 |
| YEAR | int  | false | 未標示 |
| SEMESTER | int  | false | 未標示 |
| USER_KEY | varchar 12 | false | 未標示 |
| ORGAN_ID | varchar 8 | true | 未標示 |
| REPORT_DISPLAY_KEY | varchar 12 | false | 未標示 |
| REPORT_ID | varchar 100 | true | 未標示 |
| REPORT_NAME | varchar 120 | false | 未標示 |
| CHECK_STATUS | nvarchar 15 | true | 未標示 |
| REPORT_SEQ | int  | false | 未標示 |
| GROUP_SEQ | int  | false | 未標示 |

## QA_OPENDATA_STAT_FORM_CURRENT_STATUS

- 範圍內狀態：IN_USE
- SSDL Key：STATUS, SERIALNO
- DDL：[QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md](/home/cys/core/projects/udb/Docs/ERD/IP_114_PRODUCTION/views/QA_OPENDATA_STAT_FORM_CURRENT_STATUS.md)

| 欄位 | 型別／長度 | Nullable | 生成方式 |
|---|---|---|---|
| SERIALNO | bigint  | false | 未標示 |
| YEAR | int  | true | 未標示 |
| SEMESTER | int  | true | 未標示 |
| SECTION | nvarchar 12 | true | 未標示 |
| UNIVERSITY_TYPE | varchar 25 | true | 未標示 |
| UNIVERSITY_KEY | varchar 12 | true | 未標示 |
| STAT_UNIVERSITY_ID | varchar 12 | true | 未標示 |
| UNIVERSITY_CHT_NAME | varchar 120 | true | 未標示 |
| FINISH_COUNT | int  | true | 未標示 |
| UNDONE_COUNT | int  | true | 未標示 |
| NOTIFY_COUNT | int  | true | 未標示 |
| STATUS | varchar 1 | false | 未標示 |
| HAVE_FILE | nvarchar 1 | true | 未標示 |
