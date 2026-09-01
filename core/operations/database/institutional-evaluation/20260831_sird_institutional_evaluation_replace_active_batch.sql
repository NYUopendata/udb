/*
目的
  建立 dbo.usp_SirdInstitutionalEvaluationReplaceActiveBatch。
  將指定新批次的同一組業務鍵由 N -> Y，並將目前有效舊列由 Y -> N；
  兩側異動前快照均在同一明確交易內寫入 log。

安全規則
  - 本檔只建立或更新 stored procedure，不會直接異動校務評鑑資料。
  - 呼叫端必須已開啟交易；procedure 不自行 COMMIT 或 ROLLBACK。
  - 新批次以連續 RPT_SEQ 範圍識別，但舊列只以週期、來源、學校 key、分類等業務鍵配對。
  - 每一個新業務鍵必須恰有一筆 ACTIVE=Y 舊列；新列必須全為 ACTIVE=N，且新舊值必須不同。
  - @cnt 筆新列與 @cnt 筆舊列會各寫一筆異動前快照，因此 audit 預期為 2 * @cnt。
  - 相同 @patch_id 不得重複執行。

治理邊界
  此程序同時涵蓋新列發布與舊列停用，只有在 G3 與 G4 都明確核准、
  且 View 已可證明只輸出 ACTIVE='Y' 後才可呼叫。第一次呼叫必須 ROLLBACK 預覽。

預覽範例（RPT_SEQ 由 G2 正式寫入 receipt 提供）：

  BEGIN TRANSACTION;

  EXEC dbo.usp_SirdInstitutionalEvaluationReplaceActiveBatch
      @cnt = 100,
      @new_rpt_seq = <G2 寫入後的最小 RPT_SEQ>,
      @cyc_seq = 2,
      @cycle_start = 113,
      @cycle_end = 117,
      @data_source = 'TVEDB',
      @patch_id = 'IE-20260831-1150626-TVEDB-CYCLE2-01-replace-001',
      @trx_user_key = 'Robot';

  ROLLBACK TRANSACTION;
*/

CREATE OR ALTER PROCEDURE dbo.usp_SirdInstitutionalEvaluationReplaceActiveBatch
    @cnt int,
    @new_rpt_seq int,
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
        THROW 53000, 'An explicit transaction is required. Begin a transaction before executing this procedure.', 1;

    IF @cnt IS NULL OR @cnt <= 0
        THROW 53001, '@cnt must be greater than zero.', 1;

    IF @new_rpt_seq IS NULL OR @new_rpt_seq < 0
        THROW 53002, '@new_rpt_seq must be a non-negative batch start value.', 1;

    IF @cyc_seq IS NULL OR @cycle_start IS NULL OR @cycle_end IS NULL
        THROW 53003, '@cyc_seq, @cycle_start and @cycle_end are required.', 1;

    IF @cycle_start > @cycle_end
        THROW 53004, '@cycle_start must be less than or equal to @cycle_end.', 1;

    IF NULLIF(LTRIM(RTRIM(@data_source)), '') IS NULL
        THROW 53005, '@data_source is required.', 1;

    IF NULLIF(LTRIM(RTRIM(@patch_id)), '') IS NULL
        THROW 53006, '@patch_id is required.', 1;

    IF NULLIF(LTRIM(RTRIM(@trx_user_key)), '') IS NULL
        THROW 53007, '@trx_user_key is required.', 1;

    DECLARE @last_new_rpt_seq bigint = CONVERT(bigint, @new_rpt_seq) + @cnt - 1;
    DECLARE @operation_trx_date varchar(19) = CONVERT(varchar(19), GETDATE(), 120);
    DECLARE @log_trx_date varchar(19) = CONVERT(varchar(19), GETDATE(), 120);

    IF @last_new_rpt_seq > 2147483647
        THROW 53008, 'The requested new RPT_SEQ range exceeds the int limit.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.sird_institutional_evaluation_log WITH (UPDLOCK, HOLDLOCK)
        WHERE patch_id = @patch_id
    )
        THROW 53009, '@patch_id already exists in sird_institutional_evaluation_log.', 1;

    DECLARE @NewTarget TABLE
    (
        rpt_seq int NOT NULL PRIMARY KEY,
        university_key varchar(12) NOT NULL,
        category nvarchar(64) NOT NULL,
        before_value nvarchar(250) NOT NULL,
        before_active varchar(1) NOT NULL,
        before_version int NOT NULL,
        before_trx_user_serial_key int NOT NULL
    );

    DECLARE @OldTarget TABLE
    (
        rpt_seq int NOT NULL PRIMARY KEY,
        new_rpt_seq int NOT NULL,
        university_key varchar(12) NOT NULL,
        category nvarchar(64) NOT NULL,
        before_value nvarchar(250) NOT NULL,
        before_active varchar(1) NOT NULL,
        before_version int NOT NULL,
        before_trx_user_serial_key int NOT NULL
    );

    DECLARE @Changed TABLE
    (
        target_role varchar(3) NOT NULL,
        rpt_seq int NOT NULL PRIMARY KEY,
        before_active varchar(1) NOT NULL,
        after_active varchar(1) NOT NULL,
        before_version int NOT NULL,
        after_version int NOT NULL,
        before_trx_user_serial_key int NOT NULL,
        after_trx_user_serial_key int NOT NULL
    );

    INSERT INTO @NewTarget
    (
        rpt_seq, university_key, category, before_value, before_active,
        before_version, before_trx_user_serial_key
    )
    SELECT
        ie.rpt_seq, ie.university_key, ie.category, ie.value, ie.active,
        ie.version, ie.trx_user_serial_key
    FROM dbo.sird_institutional_evaluation AS ie WITH (UPDLOCK, HOLDLOCK)
    WHERE ie.rpt_seq BETWEEN @new_rpt_seq AND CONVERT(int, @last_new_rpt_seq)
      AND ie.cycle_seq = @cyc_seq
      AND ie.cycle_start = @cycle_start
      AND ie.cycle_end = @cycle_end
      AND ie.data_source = @data_source;

    SELECT
        N'new-precheck' AS check_stage,
        @cnt AS expected_rows,
        COUNT(*) AS actual_rows,
        MIN(rpt_seq) AS min_rpt_seq,
        MAX(rpt_seq) AS max_rpt_seq,
        SUM(CASE WHEN before_active = 'N' THEN 1 ELSE 0 END) AS active_n_rows
    FROM @NewTarget;

    IF (SELECT COUNT(*) FROM @NewTarget) <> @cnt
        THROW 53010, 'The new target row count does not match @cnt.', 1;

    IF EXISTS (SELECT 1 FROM @NewTarget WHERE before_active <> 'N')
        THROW 53011, 'All new target rows must be ACTIVE = N before replacement.', 1;

    IF EXISTS
    (
        SELECT university_key, category
        FROM @NewTarget
        GROUP BY university_key, category
        HAVING COUNT(*) <> 1
    )
        THROW 53021, 'The new batch contains duplicate business keys.', 1;

    INSERT INTO @OldTarget
    (
        rpt_seq, new_rpt_seq, university_key, category, before_value, before_active,
        before_version, before_trx_user_serial_key
    )
    SELECT
        old.rpt_seq, new.rpt_seq, old.university_key, old.category, old.value, old.active,
        old.version, old.trx_user_serial_key
    FROM @NewTarget AS new
    INNER JOIN dbo.sird_institutional_evaluation AS old WITH (UPDLOCK, HOLDLOCK)
        ON old.cycle_seq = @cyc_seq
       AND old.cycle_start = @cycle_start
       AND old.cycle_end = @cycle_end
       AND old.data_source = @data_source
       AND old.university_key = new.university_key
       AND old.category = new.category
       AND old.active = 'Y'
       AND old.rpt_seq <> new.rpt_seq;

    SELECT
        N'old-precheck' AS check_stage,
        @cnt AS expected_rows,
        COUNT(*) AS actual_rows,
        SUM(CASE WHEN old.before_active = 'Y' THEN 1 ELSE 0 END) AS active_y_rows,
        SUM(CASE WHEN old.before_value <> new.before_value THEN 1 ELSE 0 END) AS changed_value_rows
    FROM @OldTarget AS old
    INNER JOIN @NewTarget AS new ON new.rpt_seq = old.new_rpt_seq;

    IF (SELECT COUNT(*) FROM @OldTarget) <> @cnt OR EXISTS
    (
        SELECT new.rpt_seq
        FROM @NewTarget AS new
        LEFT JOIN @OldTarget AS old ON old.new_rpt_seq = new.rpt_seq
        GROUP BY new.rpt_seq
        HAVING COUNT(old.rpt_seq) <> 1
    )
        THROW 53012, 'Every new business key must match exactly one active old row.', 1;

    IF EXISTS (SELECT 1 FROM @OldTarget WHERE before_active <> 'Y')
        THROW 53013, 'All old target rows must be ACTIVE = Y before replacement.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM @OldTarget AS old
        INNER JOIN @NewTarget AS new ON new.rpt_seq = old.new_rpt_seq
        WHERE old.before_value = new.before_value
    )
        THROW 53014, 'Every replacement business key must change value.', 1;

    IF EXISTS
    (
        SELECT 1 FROM @NewTarget
        WHERE before_version = 2147483647 OR before_trx_user_serial_key = 2147483647
        UNION ALL
        SELECT 1 FROM @OldTarget
        WHERE before_version = 2147483647 OR before_trx_user_serial_key = 2147483647
    )
        THROW 53015, 'VERSION or TRX_USER_SERIAL_KEY would overflow int after increment.', 1;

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
    INNER JOIN
    (
        SELECT rpt_seq FROM @NewTarget
        UNION ALL
        SELECT rpt_seq FROM @OldTarget
    ) AS target ON target.rpt_seq = ie.rpt_seq;

    IF @@ROWCOUNT <> @cnt * 2
        THROW 53016, 'The audit-log row count does not equal two times @cnt.', 1;

    UPDATE ie
    SET
        ie.active = 'N',
        ie.version = ie.version + 1,
        ie.trx_date = @operation_trx_date,
        ie.trx_user_key = @trx_user_key,
        ie.trx_user_serial_key = ie.trx_user_serial_key + 1
    OUTPUT
        'old', inserted.rpt_seq, deleted.active, inserted.active,
        deleted.version, inserted.version,
        deleted.trx_user_serial_key, inserted.trx_user_serial_key
    INTO @Changed
    (
        target_role, rpt_seq, before_active, after_active,
        before_version, after_version,
        before_trx_user_serial_key, after_trx_user_serial_key
    )
    FROM dbo.sird_institutional_evaluation AS ie
    INNER JOIN @OldTarget AS target ON target.rpt_seq = ie.rpt_seq;

    IF @@ROWCOUNT <> @cnt
        THROW 53017, 'The old-row deactivation count does not match @cnt.', 1;

    UPDATE ie
    SET
        ie.active = 'Y',
        ie.version = ie.version + 1,
        ie.trx_date = @operation_trx_date,
        ie.trx_user_key = @trx_user_key,
        ie.trx_user_serial_key = ie.trx_user_serial_key + 1
    OUTPUT
        'new', inserted.rpt_seq, deleted.active, inserted.active,
        deleted.version, inserted.version,
        deleted.trx_user_serial_key, inserted.trx_user_serial_key
    INTO @Changed
    (
        target_role, rpt_seq, before_active, after_active,
        before_version, after_version,
        before_trx_user_serial_key, after_trx_user_serial_key
    )
    FROM dbo.sird_institutional_evaluation AS ie
    INNER JOIN @NewTarget AS target ON target.rpt_seq = ie.rpt_seq;

    IF @@ROWCOUNT <> @cnt
        THROW 53018, 'The new-row activation count does not match @cnt.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM @Changed
        WHERE (target_role = 'old' AND (before_active <> 'Y' OR after_active <> 'N'))
           OR (target_role = 'new' AND (before_active <> 'N' OR after_active <> 'Y'))
           OR after_version <> before_version + 1
           OR after_trx_user_serial_key <> before_trx_user_serial_key + 1
    )
        THROW 53019, 'Post-update ACTIVE, VERSION or TRX_USER_SERIAL_KEY validation failed.', 1;

    IF EXISTS
    (
        SELECT new.university_key, new.category
        FROM @NewTarget AS new
        INNER JOIN dbo.sird_institutional_evaluation AS current_row WITH (UPDLOCK, HOLDLOCK)
            ON current_row.cycle_seq = @cyc_seq
           AND current_row.cycle_start = @cycle_start
           AND current_row.cycle_end = @cycle_end
           AND current_row.data_source = @data_source
           AND current_row.university_key = new.university_key
           AND current_row.category = new.category
           AND current_row.active = 'Y'
        GROUP BY new.university_key, new.category
        HAVING COUNT(*) <> 1
    )
        THROW 53020, 'Every replaced business key must have exactly one active row after replacement.', 1;

    SELECT
        N'audit' AS check_stage,
        @cnt * 2 AS expected_rows,
        COUNT(*) AS audit_rows,
        COUNT(DISTINCT rpt_seq) AS distinct_audit_rpt_seq,
        @patch_id AS patch_id
    FROM dbo.sird_institutional_evaluation_log
    WHERE patch_id = @patch_id
      AND trx_mode = 'Update';

    SELECT
        N'postcheck' AS check_stage,
        @cnt * 2 AS expected_changed_rows,
        COUNT(*) AS changed_rows,
        SUM(CASE WHEN target_role = 'old' AND after_active = 'N' THEN 1 ELSE 0 END) AS deactivated_old_rows,
        SUM(CASE WHEN target_role = 'new' AND after_active = 'Y' THEN 1 ELSE 0 END) AS activated_new_rows,
        SUM(CASE WHEN after_version = before_version + 1 THEN 1 ELSE 0 END) AS version_incremented_rows,
        SUM(CASE WHEN after_trx_user_serial_key = before_trx_user_serial_key + 1 THEN 1 ELSE 0 END) AS serial_key_incremented_rows
    FROM @Changed;

    SELECT
        old.rpt_seq AS old_rpt_seq,
        new.rpt_seq AS new_rpt_seq,
        new.university_key,
        new.category,
        old.before_value AS old_value,
        new.before_value AS new_value,
        old_change.before_active AS old_before_active,
        old_change.after_active AS old_after_active,
        new_change.before_active AS new_before_active,
        new_change.after_active AS new_after_active
    FROM @OldTarget AS old
    INNER JOIN @NewTarget AS new ON new.rpt_seq = old.new_rpt_seq
    INNER JOIN @Changed AS old_change ON old_change.rpt_seq = old.rpt_seq AND old_change.target_role = 'old'
    INNER JOIN @Changed AS new_change ON new_change.rpt_seq = new.rpt_seq AND new_change.target_role = 'new'
    ORDER BY new.rpt_seq;
END;
GO
