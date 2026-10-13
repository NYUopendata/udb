# 教20-2 共源決策

使用者裁定：「20-2 不需要處理匯入，跳過，這兩張表是同源。」本輪不建立教20-2 專屬 CLI／raw writer，不執行 Gate 2–4 或隔離 view 驗收。這是**跳過獨立匯入**的決策，並非宣稱衍生報表已驗收完成。

舊流程由 `ImportExcel/OpenData/Teacher/FrmRegularTeacherTeachingHoursGreaterThanRules.cs` 匯入教20-1 系所 raw 表 `sird_regular_teacher_teaching_hours_greater_then_rules`；正式 `OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW` 依年度、學期、學校、職級把四種原因加總為教20-2 校級欄位；`SirdUniversityActualTeachingMoreThanBasicTeachHoursService` 唯讀該 view，按 `ACTIVE` 篩選。沒有教20-2 專屬舊匯入入口或獨立 raw 表。

Gate 1 唯讀盤點保留作決策證據：[重播腳本](oracle/gate1_readonly.py)與[摘要](gate1-readonly-evidence.json)。11210 高教司同一本原件含教20-1 系所 8,849 列及教20-2 校級 520 列；系所按年度／學期／校碼／校名／職級聚合後，520 鍵四原因逐鍵零差，合計 2,444／18,505／4,624／0。與正式 `HEIP_114_PRODUCTION` view 按年度／學期／校碼／職級比，這 520 鍵的四原因也逐鍵零差，但來源校名與現行參照產生的 view 名稱有 19 列／3 校差異；另有 584 個 view 鍵不屬於此高教司原件。正式庫只執行 SELECT 並 rollback，寫入 0。

教20-1 的 11410 遷移仍有未完成 Gate 4；不能因此把教20-2 的衍生 view 驗收標完成。112 的來源對帳僅是上述有限的唯讀事實。Gate 2 曾短暫產生兩表共用 Python 平面產物，但在使用者裁定後已移除，未完成獨立原件對帳；沒有教20-2 CLI JSON、隔離 view 逐欄驗收或正式發布。112 原件及 inventory profile 保留，供日後若明示要求衍生報表驗收時另定範圍。
