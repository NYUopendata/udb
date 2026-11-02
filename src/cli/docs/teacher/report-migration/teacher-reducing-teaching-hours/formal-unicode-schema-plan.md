# 教21-1 正式 Unicode schema 變更草案（未授權執行）

使用者已核定來源系名保留原字，只去頭尾空白。正式 `HEIP_114_PRODUCTION.dbo.sird_regular_teacher_reducing_teaching_hours.department_name` 仍為 `varchar(150)`，會將六個核定來源列的相容字轉成另一碼點。以下是供 DBA、view 與下游負責人審查的方案；**本輪沒有正式 DDL、正式資料修正或正式匯入授權**。本機 `UMAIN`/`UTRANS` 隔離庫驗收不代表正式已變更。

## 影響與前置查核

- 正式表 14 欄、`rpt_seq int IDENTITY`、`hours decimal(10,2)`；唯一鍵 `(serial_number,period_key,data_source,university_key,isced_id,department_name,class,reasons)`。只擬將 `department_name varchar(150) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL` 改成 `nvarchar(150)`；最大欄位位元組由 150 成 300。此唯一鍵宣告最大值約 386 bytes（含兩個 int），低於 SQL Server 舊版常見 900 bytes 上限，仍須由目標版本實際 DDL 驗證。
- 正式 `sys.sql_expression_dependencies` 顯示兩個直接依賴 raw 的 view：`OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW`、`OPENDATA_T_SIRD_UNIVERSITY_REDUCE_TEACHING_HOURS_REPORT_VIEW`。系所 view 的 `ISCED_NAME` 目前是 `varchar(150)`，由 `department_name AS ISCED_NAME` 投影；轉型與 `sp_refreshview` 後將成 `nvarchar(150)`，需審下游匯出/API/欄位契約。校級 view 同源但不輸出系名。唯讀盤點 `/tmp/udb-teacher21-gate3/gate4-unicode-dependencies.json`，隔離 metadata 比對 `/tmp/udb-teacher21-gate3/gate4-unicode-schema-comparison.json`。
- 正式全部既存 raw 以 `CONVERT(nvarchar(150),department_name)` 依新唯一鍵分組，唯讀盤點 collision groups 為 **0**；上線前須在鎖定快照重新計算，不能沿用本次快照。證據 `/tmp/udb-teacher21-gate3/gate4-unicode-existing-collision-check.json`。
- 正式已有與六個來源鍵對應的 **48 筆完整八原因、ACTIVE=Y**，但系名字形已被 `varchar` 轉換。六組八原因值逐筆與原件相同，均為現行校鍵；`rpt_seq`、ACTIVE、稽核欄必須保留。唯讀證據 `/tmp/udb-teacher21-gate3/gate4-unicode-formal-six-values.json`。單獨 `ALTER COLUMN` 不會恢復字形；若不逐鍵修復，原字形匯入會與既存轉換字形並存，造成邏輯重複。
- 先鎖定核定原件 SHA、六組原始及現有系名字串、期間/來源/校鍵/系碼/職級/八原因及其 `rpt_seq`。確認不存在第二組同來源鍵、舊校鍵碰撞或非預期差值；任一不同，停止執行，重新裁定。現有 0007/1036 舊校鍵需保留，schema 變更不得順便重建校鍵或改 ACTIVE/稽核欄。

## 候選交易（僅審查草案）

在維護窗取得一致性備份、停止該 raw 表寫入並重查以上前提後，單一交易內考慮下列順序；具體鎖定、索引選項、備份與發布腳本需由 DBA 定稿。沒有核准前不得在正式庫執行。

```sql
BEGIN TRANSACTION;
-- 驗證正式 catalog/schema/唯一鍵/六組 48 列/來源與參照快照；任何一項不同即 THROW 並 ROLLBACK。
DROP INDEX uk_sird_regular_teacher_reducing_teaching_hours
  ON dbo.sird_regular_teacher_reducing_teaching_hours;
ALTER TABLE dbo.sird_regular_teacher_reducing_teaching_hours
  ALTER COLUMN department_name nvarchar(150) COLLATE Chinese_Taiwan_Stroke_CI_AS NOT NULL;
-- 以已審核的六組來源鍵和原始碼點，逐 rpt_seq 更新 48 筆 department_name；
-- WHERE 同時約束原有轉換後字形、其餘唯一鍵、八原因與原值，逐筆核對 @@ROWCOUNT=1。
-- 不更新 rpt_seq / active / trx_date / trx_user / trx_user_serial_key / university_key。
CREATE UNIQUE INDEX uk_sird_regular_teacher_reducing_teaching_hours
  ON dbo.sird_regular_teacher_reducing_teaching_hours
  (serial_number,period_key,data_source,university_key,isced_id,
   department_name,class,reasons);
EXEC sys.sp_refreshview N'dbo.OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW';
EXEC sys.sp_refreshview N'dbo.OPENDATA_T_SIRD_UNIVERSITY_REDUCE_TEACHING_HOURS_REPORT_VIEW';
-- 交易內重查 48 筆原字碼點、唯一鍵無碰撞、全表列數/時數/identity/稽核不變，
-- 兩個 view metadata 及代表性數值；全部通過後才由 DBA 決定 COMMIT，否則 ROLLBACK。
```

此草案省略刻意應由審查後產生的六組 `UPDATE` 精確參數與 COMMIT，避免把未核准資料修復寫成可直接執行腳本。隔離 `UTRANS` 實驗先複製正式 48 筆（含 identity/audit/ACTIVE/校鍵），只改系名字形，再經公開 CLI 匯入完整 92,896 筆：原有 48 筆 ignored、其餘 92,848 筆新增；原件到 SQL 92,896/92,896 逐值一致，48 筆的非系名欄及 identity SHA 在修復、重匯前後相同。見 [Gate4 Unicode 驗收](gate4-unicode-acceptance.md)與 `/tmp/udb-teacher21-gate3/gate4-unicode-transition-*.json`。

## 停止與回退

交易前若 metadata、既存 48 筆、來源值、索引碰撞或 view 依賴與盤點不同，停止；交易內任一步失敗立即 rollback，確認唯一鍵、view metadata、列數及 48 筆仍為前狀。已提交後不可直接把 `nvarchar` 降回 `varchar`：新匯入的相容漢字會再次改碼點。若發布後需回退，須停止寫入、以一致性備份及交易日誌制定資料恢復方案，並處理期間新資料與下游 view 版本；不得用盲目逆向 ALTER 代替回復。正式 DDL、資料修復、下游契約變更及正式重匯均需另行授權與驗收。
