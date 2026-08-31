/*
目的
  建立 dbo.usp_SirdInstitutionalEvaluationActivate。
  將指定批次由 ACTIVE = 'N' 啟用為 ACTIVE = 'Y'，並在同一交易中
  將異動前完整快照寫入 dbo.sird_institutional_evaluation_log。

安全規則
  - 本檔僅建立或更新 stored procedure；不會執行資料更新。
  - procedure 只可在呼叫端已開啟的交易中執行，且不會自行 COMMIT 或 ROLLBACK。
  - @rpt_seq 為批次起始 RPT_SEQ；目標範圍為 @rpt_seq 至 @rpt_seq + @cnt - 1。
  - 目標列必須恰好為 @cnt 筆，且更新前全部為 ACTIVE = 'N'，否則 THROW。
  - @patch_id 是本次作業的唯一識別；已存在於 log 時拒絕重複執行。
  - 稽核快照、主表更新與檢核都在同一交易內，任一失敗由呼叫端回滾。

安全呼叫範例（預設回滾，請先檢查四個 result set）：

  BEGIN TRANSACTION;

  EXEC dbo.usp_SirdInstitutionalEvaluationActivate
      @cnt = 20,
      @rpt_seq = 3867,
      @cyc_seq = 3,
      @cycle_start = 112,
      @cycle_end = 114,
      @data_source = 'HEDB',
      @patch_id = '20260714-institutional-evaluation-activate-001',
      @trx_user_key = 'Robot';

  ROLLBACK TRANSACTION;

確認 precheck、audit 與 postcheck 均為 20 筆，且逐筆結果為 N -> Y、
serial/version +1 後，才將 ROLLBACK TRANSACTION 改為 COMMIT TRANSACTION 再次執行。
*/

CREATE OR ALTER PROCEDURE dbo.usp_SirdInstitutionalEvaluationActivate
    @cnt int,
    @rpt_seq int,
    @cyc_seq int,
    @cycle_start int,
    @cycle_end int,
    @data_source varchar(12),
    @patch_id varchar(50),
    @trx_user_key varchar(12)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @@TRANCOUNT = 0
        THROW 51000, 'An explicit transaction is required. Begin a transaction before executing this procedure.', 1;

    IF @cnt IS NULL OR @cnt <= 0
        THROW 51001, '@cnt must be greater than zero.', 1;

    IF @rpt_seq IS NULL OR @rpt_seq < 0
        THROW 51002, '@rpt_seq must be a non-negative batch start value.', 1;

    IF @cyc_seq IS NULL OR @cycle_start IS NULL OR @cycle_end IS NULL
        THROW 51003, '@cyc_seq, @cycle_start and @cycle_end are required.', 1;

    IF @cycle_start > @cycle_end
        THROW 51004, '@cycle_start must be less than or equal to @cycle_end.', 1;

    IF NULLIF(LTRIM(RTRIM(@data_source)), '') IS NULL
        THROW 51005, '@data_source is required.', 1;

    IF NULLIF(LTRIM(RTRIM(@patch_id)), '') IS NULL
        THROW 51006, '@patch_id is required.', 1;

    IF NULLIF(LTRIM(RTRIM(@trx_user_key)), '') IS NULL
        THROW 51007, '@trx_user_key is required.', 1;

    DECLARE @last_rpt_seq bigint = CONVERT(bigint, @rpt_seq) + @cnt - 1;
    DECLARE @operation_trx_date varchar(19) = CONVERT(varchar(19), GETDATE(), 120);
    DECLARE @log_trx_date varchar(19) = CONVERT(varchar(19), GETDATE(), 120);

    IF @last_rpt_seq > 2147483647
        THROW 51008, 'The requested RPT_SEQ range exceeds the int limit.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.sird_institutional_evaluation_log WITH (UPDLOCK, HOLDLOCK)
        WHERE patch_id = @patch_id
    )
        THROW 51009, '@patch_id already exists in sird_institutional_evaluation_log.', 1;

    DECLARE @Target TABLE
    (
        rpt_seq int NOT NULL PRIMARY KEY,
        before_active varchar(1) NOT NULL,
        before_version int NOT NULL,
        before_trx_user_serial_key int NOT NULL
    );

    DECLARE @Changed TABLE
    (
        rpt_seq int NOT NULL PRIMARY KEY,
        before_active varchar(1) NOT NULL,
        after_active varchar(1) NOT NULL,
        before_version int NOT NULL,
        after_version int NOT NULL,
        before_trx_user_serial_key int NOT NULL,
        after_trx_user_serial_key int NOT NULL
    );

    INSERT INTO @Target
    (
        rpt_seq,
        before_active,
        before_version,
        before_trx_user_serial_key
    )
    SELECT
        ie.rpt_seq,
        ie.active,
        ie.version,
        ie.trx_user_serial_key
    FROM dbo.sird_institutional_evaluation AS ie WITH (UPDLOCK, HOLDLOCK)
    WHERE ie.rpt_seq BETWEEN @rpt_seq AND CONVERT(int, @last_rpt_seq)
      AND ie.cycle_seq = @cyc_seq
      AND ie.cycle_start = @cycle_start
      AND ie.cycle_end = @cycle_end
      AND ie.data_source = @data_source;

    SELECT
        N'precheck' AS check_stage,
        @cnt AS expected_rows,
        COUNT(*) AS actual_rows,
        MIN(rpt_seq) AS min_rpt_seq,
        MAX(rpt_seq) AS max_rpt_seq,
        SUM(CASE WHEN before_active = 'N' THEN 1 ELSE 0 END) AS active_n_rows,
        MIN(before_version) AS min_version,
        MAX(before_version) AS max_version,
        MIN(before_trx_user_serial_key) AS min_serial_key,
        MAX(before_trx_user_serial_key) AS max_serial_key
    FROM @Target;

    IF (SELECT COUNT(*) FROM @Target) <> @cnt
        THROW 51010, 'The target row count does not match @cnt.', 1;

    IF EXISTS (SELECT 1 FROM @Target WHERE before_active <> 'N')
        THROW 51011, 'All target rows must be ACTIVE = N before activation.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM @Target
        WHERE before_version = 2147483647
           OR before_trx_user_serial_key = 2147483647
    )
        THROW 51012, 'VERSION or TRX_USER_SERIAL_KEY would overflow int after increment.', 1;

    INSERT INTO dbo.sird_institutional_evaluation_log
    (
        rpt_seq, institutional_evaluation_key, version, cycle_start, cycle_end, cycle_seq, data_source, university_key,
        category, value, have_data, active, trx_date, trx_user_key, trx_user_serial_key, name,
        institutional_evaluation_log_key, trx_mode, patch_id, log_trx_date
    )
    SELECT
        ie.rpt_seq, ie.institutional_evaluation_key, ie.version, ie.cycle_start, ie.cycle_end, ie.cycle_seq, ie.data_source, ie.university_key,
        ie.category, ie.value, ie.have_data, ie.active, ie.trx_date, ie.trx_user_key, ie.trx_user_serial_key, ie.name,
        SUBSTRING(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 1, 12),
        'Update', @patch_id, @log_trx_date
    FROM dbo.sird_institutional_evaluation AS ie
    INNER JOIN @Target AS target ON target.rpt_seq = ie.rpt_seq;

    IF @@ROWCOUNT <> @cnt
        THROW 51013, 'The audit-log row count does not match @cnt.', 1;

    UPDATE ie
    SET
        ie.active = 'Y',
        ie.version = ie.version + 1,
        ie.trx_date = @operation_trx_date,
        ie.trx_user_key = @trx_user_key,
        ie.trx_user_serial_key = ie.trx_user_serial_key + 1
    OUTPUT
        inserted.rpt_seq,
        deleted.active,
        inserted.active,
        deleted.version,
        inserted.version,
        deleted.trx_user_serial_key,
        inserted.trx_user_serial_key
    INTO @Changed
    (
        rpt_seq,
        before_active,
        after_active,
        before_version,
        after_version,
        before_trx_user_serial_key,
        after_trx_user_serial_key
    )
    FROM dbo.sird_institutional_evaluation AS ie
    INNER JOIN @Target AS target ON target.rpt_seq = ie.rpt_seq;

    IF (SELECT COUNT(*) FROM @Changed) <> @cnt
        THROW 51014, 'The updated row count does not match @cnt.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM @Changed
        WHERE before_active <> 'N'
           OR after_active <> 'Y'
           OR after_version <> before_version + 1
           OR after_trx_user_serial_key <> before_trx_user_serial_key + 1
    )
        THROW 51015, 'Post-update ACTIVE, VERSION or TRX_USER_SERIAL_KEY validation failed.', 1;

    SELECT
        N'audit' AS check_stage,
        @cnt AS expected_rows,
        COUNT(*) AS audit_rows,
        MIN(rpt_seq) AS min_rpt_seq,
        MAX(rpt_seq) AS max_rpt_seq,
        @patch_id AS patch_id
    FROM dbo.sird_institutional_evaluation_log
    WHERE patch_id = @patch_id
      AND trx_mode = 'Update';

    SELECT
        N'postcheck' AS check_stage,
        @cnt AS expected_rows,
        COUNT(*) AS updated_rows,
        SUM(CASE WHEN after_active = 'Y' THEN 1 ELSE 0 END) AS active_y_rows,
        SUM(CASE WHEN after_version = before_version + 1 THEN 1 ELSE 0 END) AS version_incremented_rows,
        SUM(CASE WHEN after_trx_user_serial_key = before_trx_user_serial_key + 1 THEN 1 ELSE 0 END) AS serial_key_incremented_rows,
        MIN(rpt_seq) AS min_rpt_seq,
        MAX(rpt_seq) AS max_rpt_seq
    FROM @Changed;

    SELECT
        rpt_seq,
        before_active,
        after_active,
        before_version,
        after_version,
        before_trx_user_serial_key,
        after_trx_user_serial_key
    FROM @Changed
    ORDER BY rpt_seq;
END;
GO
