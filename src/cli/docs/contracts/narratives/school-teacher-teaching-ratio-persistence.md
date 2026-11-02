# Contract Narrative: SCHOOL_TEACHER_TEACHING_RATIO_PERSISTENCE

Document metadata:
- Version: 1.0.0
- Status: implemented
- Last updated: 2026-05-20
- Contract binding: `../school-teacher-teaching-ratio-persistence.contract.yaml`
- Changelog:
  - 1.0.0 / 2026-05-20: Established 校17 dual-table persistence contract from ERD DDL.

## Version 1.0.0

ERD SSOT 顯示校17匯入會寫入兩張 HEIP 表：`SIRD_REGULAR_ADJUNCT_TEACHER_RATIO` 與 `SIRD_REGULAR_COURSE_TEACHING_ALLOCATION`。Legacy DataTable 使用 ordinal bulk insert，因此程式中的 `TRX_USER_KEY` 名稱可對上實體欄位 `trx_user`；CLI 的 SqlBulkCopy 使用 name mapping，DataTable 欄位必須採用 ERD 實際欄名 `trx_user`。

## Column Bindings

主表欄位順序依 `Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_adjunct_teacher_ratio.md`：

`rpt_seq`, `serial_number`, `id`, `data_source`, `period_key`, `university_key`, `full_time_teacher_teaching_ratio`, `part_time_teacher_teaching_ratio`, `active`, `trx_date`, `trx_user`, `trx_user_serial_key`。

明細表欄位順序依 `Docs/ERD/HEIP_114_PRODUCTION/tables/sird_regular_course_teaching_allocation.md`：

`rpt_seq`, `serial_number`, `teacher_course_id`, `teacher_type`, `course_type`, `allocation`, `active`, `trx_date`, `trx_user`, `trx_user_serial_key`。

## Provider Bindings

JSON provider 只產出 artifact，不造成資料庫 side effect。MSSQL provider 必須在單一 transaction 中 bulk insert 主表與明細表。


## Version 1.1.0

雙表exact schema/identity1_1/capacity/CP950/provider guard，兩表先materialize再任一bulk；JSON CreateNew不碰source/manifest。兩identity是synthetic overlay、正式未驗/nonidentity不支援，不消耗SEQ，真rollbackgap不reseed。
