/*
目的
  補登 2026-07-14 已完成之 20 筆舊校務評鑑重複資料停用的異動前快照。

重要：這不是正常 Update log，而是歷史漏記的 Backfill。
  - 本次原始停用已完成，當時未寫入 log，故本檔不更新主表。
  - 只有目前 20 筆仍為 ACTIVE = 'N'、TRX_USER_SERIAL_KEY = 2，且沒有既有 log 時才可補登。
  - 依已完成作業的事前檢查，異動前狀態為 ACTIVE = 'Y'、TRX_USER_SERIAL_KEY = 1。
  - 其餘快照欄位取自目前主表，因原始停用未修改這些欄位。
  - log_trx_date 是實際補登時間，trx_mode = 'Backfill' 明示其非即時稽核性質。

SQLCMD 變數
  - PatchId（必填）：本次補登的唯一識別，例如 20260714-institutional-evaluation-deactivation-audit-backfill-001。

安全呼叫範例（預設回滾）：

  PatchId="20260714-institutional-evaluation-deactivation-audit-backfill-001" sqlcmd ... -b -i 20260714_sird_institutional_evaluation_deactivation_audit_backfill.sql

首次執行請將本檔最後一行 ROLLBACK 改為 COMMIT 前，先確認三個 result set 均為 20 筆。
*/

DECLARE @patch_id varchar(50) = '$(PatchId)';
DECLARE @log_trx_date varchar(19) = CONVERT(varchar(19), GETDATE(), 120);

IF NULLIF(LTRIM(RTRIM(@patch_id)), '') IS NULL
    THROW 52000, 'SQLCMD variable PatchId is required.', 1;

BEGIN TRANSACTION;

DECLARE @Target TABLE
(
    rpt_seq int NOT NULL PRIMARY KEY
);

INSERT INTO @Target (rpt_seq)
VALUES
    (3715), (3717), (3720), (3721), (3723),
    (3749), (3752), (3754), (3763), (3789),
    (3791), (3793), (3796), (3797), (3799),
    (3825), (3828), (3830), (3839), (3865);

SELECT
    N'precheck' AS check_stage,
    20 AS expected_rows,
    COUNT(*) AS actual_rows,
    SUM(CASE WHEN ie.active = 'N' THEN 1 ELSE 0 END) AS active_n_rows,
    SUM(CASE WHEN ie.trx_user_serial_key = 2 THEN 1 ELSE 0 END) AS serial_key_2_rows,
    SUM(CASE WHEN ie.cycle_seq = 3 AND ie.cycle_start = 112 AND ie.cycle_end = 114 AND ie.data_source = 'HEDB' THEN 1 ELSE 0 END) AS expected_cycle_source_rows,
    SUM(CASE WHEN log_row.rpt_seq IS NULL THEN 1 ELSE 0 END) AS no_existing_log_rows
FROM @Target AS target
LEFT JOIN dbo.sird_institutional_evaluation AS ie WITH (UPDLOCK, HOLDLOCK)
    ON ie.rpt_seq = target.rpt_seq
LEFT JOIN dbo.sird_institutional_evaluation_log AS log_row WITH (UPDLOCK, HOLDLOCK)
    ON log_row.rpt_seq = target.rpt_seq;

IF (SELECT COUNT(*) FROM dbo.sird_institutional_evaluation AS ie INNER JOIN @Target AS target ON target.rpt_seq = ie.rpt_seq) <> 20
    THROW 52001, 'The target row count does not match 20.', 1;

IF EXISTS
(
    SELECT 1
    FROM dbo.sird_institutional_evaluation AS ie
    INNER JOIN @Target AS target ON target.rpt_seq = ie.rpt_seq
    WHERE ie.active <> 'N'
       OR ie.trx_user_serial_key <> 2
       OR ie.cycle_seq <> 3
       OR ie.cycle_start <> 112
       OR ie.cycle_end <> 114
       OR ie.data_source <> 'HEDB'
)
    THROW 52002, 'Current main-table state does not match the verified post-deactivation state.', 1;

IF EXISTS
(
    SELECT 1
    FROM dbo.sird_institutional_evaluation_log AS log_row WITH (UPDLOCK, HOLDLOCK)
    INNER JOIN @Target AS target ON target.rpt_seq = log_row.rpt_seq
)
    THROW 52003, 'One or more target rows already have an audit-log record; do not backfill duplicates.', 1;

IF EXISTS
(
    SELECT 1
    FROM dbo.sird_institutional_evaluation_log WITH (UPDLOCK, HOLDLOCK)
    WHERE patch_id = @patch_id
)
    THROW 52004, '@patch_id already exists in sird_institutional_evaluation_log.', 1;

INSERT INTO dbo.sird_institutional_evaluation_log
(
    rpt_seq, institutional_evaluation_key, version, cycle_start, cycle_end, cycle_seq, data_source, university_key,
    category, value, have_data, active, trx_date, trx_user_key, trx_user_serial_key, name,
    institutional_evaluation_log_key, trx_mode, patch_id, log_trx_date
)
SELECT
    ie.rpt_seq, ie.institutional_evaluation_key, ie.version, ie.cycle_start, ie.cycle_end, ie.cycle_seq, ie.data_source, ie.university_key,
    ie.category, ie.value, ie.have_data, 'Y', ie.trx_date, ie.trx_user_key, 1, ie.name,
    SUBSTRING(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 1, 12),
    'Backfill', @patch_id, @log_trx_date
FROM dbo.sird_institutional_evaluation AS ie
INNER JOIN @Target AS target ON target.rpt_seq = ie.rpt_seq;

IF @@ROWCOUNT <> 20
    THROW 52005, 'The audit-backfill row count does not match 20.', 1;

SELECT
    N'postcheck' AS check_stage,
    20 AS expected_rows,
    COUNT(*) AS audit_rows,
    SUM(CASE WHEN active = 'Y' THEN 1 ELSE 0 END) AS reconstructed_active_y_rows,
    SUM(CASE WHEN trx_user_serial_key = 1 THEN 1 ELSE 0 END) AS reconstructed_serial_key_1_rows,
    MIN(rpt_seq) AS min_rpt_seq,
    MAX(rpt_seq) AS max_rpt_seq,
    @patch_id AS patch_id,
    MIN(log_trx_date) AS log_trx_date,
    MAX(log_trx_date) AS max_log_trx_date
FROM dbo.sird_institutional_evaluation_log
WHERE patch_id = @patch_id
  AND trx_mode = 'Backfill';

SELECT
    ie.rpt_seq,
    ie.category,
    log_row.active AS reconstructed_before_active,
    ie.active AS current_after_active,
    log_row.trx_user_serial_key AS reconstructed_before_serial_key,
    ie.trx_user_serial_key AS current_after_serial_key,
    log_row.trx_mode,
    log_row.patch_id,
    log_row.log_trx_date
FROM dbo.sird_institutional_evaluation AS ie
INNER JOIN @Target AS target ON target.rpt_seq = ie.rpt_seq
INNER JOIN dbo.sird_institutional_evaluation_log AS log_row
    ON log_row.rpt_seq = ie.rpt_seq
   AND log_row.patch_id = @patch_id
   AND log_row.trx_mode = 'Backfill'
ORDER BY ie.rpt_seq;

ROLLBACK TRANSACTION;
GO
