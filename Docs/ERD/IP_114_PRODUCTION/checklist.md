# Table Usage Checklist

> Generated: 2026-02-11T11:25:22

## Summary

| Status | Count | Description |
|--------|-------|-------------|
| ✅ IN_USE | 65 | DB 存在且程式碼有引用 |
| ⚠️ UNUSED | 22 | DB 存在但程式碼無引用（候選移除） |
| ❓ CODE_ONLY | 0 | 程式碼引用但 DB 無此表 |
| **Total** | **87** | |

## Detail

| Status | Table | DB Type | Ref Count | Referenced By Projects | Patterns |
|--------|-------|---------|-----------|------------------------|----------|
| ✅ IN_USE | DEPARTMENTWEBADDRESSERROR | BASE TABLE | 6 | ImportExcel | - |
| ✅ IN_USE | ORAGAN_RELATION | BASE TABLE | 12 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | QA_OPENDATA_STAT_AUDIT_FORM | BASE TABLE | 8 | IP_Web.Domain.ReportVerification, slnOpenInfo | - |
| ✅ IN_USE | QA_OPENDATA_STAT_AUDIT_NOTIFY | BASE TABLE | 6 | IP_Web.Domain.ReportVerification | - |
| ✅ IN_USE | QA_OPENDATA_STAT_AUDIT_RESULT | BASE TABLE | 8 | IP_Web.Domain.ReportVerification, slnOpenInfo | - |
| ✅ IN_USE | QA_OPENDATA_STAT_AUDIT_SIGNATURE | BASE TABLE | 8 | IP_Web.Domain.ReportVerification, slnOpenInfo | - |
| ⚠️ UNUSED | QA_OPENDATA_STAT_FORM | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT_TABLE | BASE TABLE | 0 | - | - |
| ✅ IN_USE | QCT_EXPERTISE_ERROR | BASE TABLE | 9 | IP_Web.Domain.ReportVerification, ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | QC_TEACHER_EXPERTISE | BASE TABLE | 14 | IP_Web.Domain.ReportVerification, ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SBRD_UNIVERSITY_MTL | BASE TABLE | 9 | IP_Web.Domain.System, ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SBRM_STEP | BASE TABLE | 9 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | SBRM_STEP_USER | BASE TABLE | 10 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | SBR_IMPORT_ERROR | BASE TABLE | 18 | IP_Web.Domain.ReportVerification, ImportExcel | - |
| ✅ IN_USE | SBR_REPORT_DISPLAY | BASE TABLE | 13 | IP_Web.Domain.ReportBase, slnOpenInfo | - |
| ✅ IN_USE | SBR_REPORT_DISPLAY_CONTACT | BASE TABLE | 8 | IP_Web.Domain.ReportBase, slnOpenInfo | - |
| ✅ IN_USE | SBR_REPORT_DISPLAY_FORM | BASE TABLE | 6 | IP_Web.Domain.ReportBase | - |
| ✅ IN_USE | SBR_REPORT_GROUP | BASE TABLE | 10 | IP_Web.Domain.ReportBase, slnOpenInfo | - |
| ✅ IN_USE | SBR_REPORT_IMPORT | BASE TABLE | 7 | IP_Web.Domain.ReportBase, slnOpenInfo | - |
| ✅ IN_USE | SBR_REPORT_OPERATOR | BASE TABLE | 8 | IP_Web.Domain.ReportBase, slnOpenInfo | - |
| ✅ IN_USE | SQCM_UNIVERSITY | BASE TABLE | 9 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | SSYS_COMBOBOX_LIST | BASE TABLE | 66 | IP_Web.Domain.System, ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SSYS_COMBOBOX_LIST_TYPE | BASE TABLE | 7 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | STAT_FOREIGN_STUDENT_STATISTICS | BASE TABLE | 15 | ImportExcel | - |
| ✅ IN_USE | STAT_ISCED | BASE TABLE | 9 | IP_Web.Domain.System, ImportExcel | - |
| ✅ IN_USE | SWIP_ENTITY | BASE TABLE | 9 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_COLLEGE | BASE TABLE | 37 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_COLLEGE_GROUP | BASE TABLE | 22 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_COLLEGE_WRONG | BASE TABLE | 1 | ImportExcel | - |
| ✅ IN_USE | SYS_B_COL_TEA | BASE TABLE | 20 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_DEPARTMENT | BASE TABLE | 43 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_DEPARTMENT_WRONG | BASE TABLE | 1 | ImportExcel | - |
| ✅ IN_USE | SYS_B_DEP_DEP | BASE TABLE | 1 | ImportExcel | - |
| ✅ IN_USE | SYS_B_DEP_DET | BASE TABLE | 31 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_DEP_DET_WRONG | BASE TABLE | 2 | ImportExcel | - |
| ✅ IN_USE | SYS_B_DEP_TEA | BASE TABLE | 23 | ImportExcel, slnOpenInfo | - |
| ⚠️ UNUSED | SYS_B_DOWLOAD_DET | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | SYS_B_DOWNLOAD | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | SYS_B_ERROR_LIST | BASE TABLE | 0 | - | - |
| ✅ IN_USE | SYS_B_FILE | BASE TABLE | 10 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_FUNCTION | BASE TABLE | 8 | IP_Web.Domain.System, slnOpenInfo | - |
| ⚠️ UNUSED | SYS_B_IMPORT_ERROR | BASE TABLE | 0 | - | - |
| ✅ IN_USE | SYS_B_LEVENSHTEIN | BASE TABLE | 1 | ImportExcel | - |
| ✅ IN_USE | SYS_B_LEVENSHTEIN_DET | BASE TABLE | 1 | ImportExcel | - |
| ✅ IN_USE | SYS_B_NOTICE | BASE TABLE | 7 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_PERIOD | BASE TABLE | 43 | IP_Web.Domain.System, ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_POSTAL_CODE | BASE TABLE | 11 | ImportExcel | - |
| ✅ IN_USE | SYS_B_TEACHER | BASE TABLE | 87 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_TEACHER_WRONG | BASE TABLE | 5 | ImportExcel | - |
| ✅ IN_USE | SYS_B_UNIT | BASE TABLE | 15 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_UNIVERSITY | BASE TABLE | 102 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_UNIVERSITY_AREA | BASE TABLE | 13 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_UNIVERSITY_DETAIL | BASE TABLE | 8 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_UNI_TEA | BASE TABLE | 44 | ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_UNI_UNIT | BASE TABLE | 1 | ImportExcel | - |
| ✅ IN_USE | SYS_B_USER | BASE TABLE | 19 | IP_Web.Domain.System, ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_USER_GROUP | BASE TABLE | 8 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_USER_GROUP_FUNCTION | BASE TABLE | 8 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | SYS_B_USER_GROUP_MATCH | BASE TABLE | 9 | IP_Web.Domain.System, slnOpenInfo | - |
| ✅ IN_USE | SYS_DEP_CODE | BASE TABLE | 2 | ImportExcel | - |
| ✅ IN_USE | SYS_DEP_CODE_DET | BASE TABLE | 2 | ImportExcel | - |
| ⚠️ UNUSED | SYS_DEP_TEACHER_WRONG | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | SYS_LINK_ERROR_LIST | BASE TABLE | 0 | - | - |
| ✅ IN_USE | SYS_PAPER_ERROR_LIST | BASE TABLE | 18 | slnOpenInfo | - |
| ✅ IN_USE | SYS_QUERY_EDU_SYSTEM | BASE TABLE | 5 | ImportExcel, slnOpenInfo | - |
| ⚠️ UNUSED | SYS_RPT_LINK_QUERY | BASE TABLE | 0 | - | - |
| ✅ IN_USE | SYS_RPT_MST | BASE TABLE | 4 | ImportExcel | - |
| ✅ IN_USE | SYS_RPT_TEACHER_QUERY | BASE TABLE | 5 | ImportExcel, slnOpenInfo | - |
| ⚠️ UNUSED | SYS_RPT_TEACHER_QUERY_HISTORY | BASE TABLE | 0 | - | - |
| ✅ IN_USE | SYS_RPT_TEACHER_QUERY_TEMP | BASE TABLE | 5 | slnOpenInfo | - |
| ⚠️ UNUSED | SYS_RPT_UNIVERSITY | BASE TABLE | 0 | - | - |
| ✅ IN_USE | SYS_SEQ | BASE TABLE | 12 | IP_Web.Domain.Common, IP_Web.Domain.System, ImportExcel | - |
| ✅ IN_USE | SYS_SYSTEM_DET | BASE TABLE | 38 | IP_Web.Domain.System, ImportExcel, slnOpenInfo | - |
| ✅ IN_USE | TEST | BASE TABLE | 7 | ImportExcel, slnOpenInfo | - |
| ⚠️ UNUSED | ULIST_ORGANIZE | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_ORGANIZE_CONTACT | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_ORGANIZE_INFO | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_SCHOOL_SYSTEM | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_SEARCH_RESULT | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_SEARCH_SIMPLE_RESULT | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_STAFF | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_STAFF_POSTION | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_UNIVERSITY_ADDRESS | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_UNIVERSITY_HISTORY | BASE TABLE | 0 | - | - |
| ⚠️ UNUSED | ULIST_UNIVERSITY_PROFILE | BASE TABLE | 0 | - | - |
| ✅ IN_USE | UNITWEBADDRESSERROR | BASE TABLE | 11 | ImportExcel | - |
| ✅ IN_USE | UNIVERSITYWEBADDRESSERROR | BASE TABLE | 11 | ImportExcel | - |

---

## DBA Action Guide

### UNUSED Tables (⚠️)

以下表在資料庫中存在，但程式碼中未發現任何引用。
請 DBA 確認是否可安全移除，或標記為保留（可能被外部系統使用）。
- [ ] `QA_OPENDATA_STAT_FORM` (BASE TABLE)
- [ ] `QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT_TABLE` (BASE TABLE)
- [ ] `SYS_B_DOWLOAD_DET` (BASE TABLE)
- [ ] `SYS_B_DOWNLOAD` (BASE TABLE)
- [ ] `SYS_B_ERROR_LIST` (BASE TABLE)
- [ ] `SYS_B_IMPORT_ERROR` (BASE TABLE)
- [ ] `SYS_DEP_TEACHER_WRONG` (BASE TABLE)
- [ ] `SYS_LINK_ERROR_LIST` (BASE TABLE)
- [ ] `SYS_RPT_LINK_QUERY` (BASE TABLE)
- [ ] `SYS_RPT_TEACHER_QUERY_HISTORY` (BASE TABLE)
- [ ] `SYS_RPT_UNIVERSITY` (BASE TABLE)
- [ ] `ULIST_ORGANIZE` (BASE TABLE)
- [ ] `ULIST_ORGANIZE_CONTACT` (BASE TABLE)
- [ ] `ULIST_ORGANIZE_INFO` (BASE TABLE)
- [ ] `ULIST_SCHOOL_SYSTEM` (BASE TABLE)
- [ ] `ULIST_SEARCH_RESULT` (BASE TABLE)
- [ ] `ULIST_SEARCH_SIMPLE_RESULT` (BASE TABLE)
- [ ] `ULIST_STAFF` (BASE TABLE)
- [ ] `ULIST_STAFF_POSTION` (BASE TABLE)
- [ ] `ULIST_UNIVERSITY_ADDRESS` (BASE TABLE)
- [ ] `ULIST_UNIVERSITY_HISTORY` (BASE TABLE)
- [ ] `ULIST_UNIVERSITY_PROFILE` (BASE TABLE)

### CODE_ONLY Tables (❓)

以下表在程式碼中被引用，但資料庫中不存在。
可能原因：跨資料庫引用、拼字錯誤、已移除但程式碼未清理。
