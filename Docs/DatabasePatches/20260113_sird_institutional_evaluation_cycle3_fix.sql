/*
SIRD 機構評鑑資料修正（cycle_seq=3）
- 目標學校：0002,0004,0005,0008,0012,0013,1001,1028,1035,1R08
- 更新規則（每校兩筆）：
  1) category = N'評鑑認可結果' -> value = N'通過-效期六年'
  2) category = N'備註'         -> value = N'-'
- 特性：更新前寫入 sird_institutional_evaluation_log、version+1、值不相同才更新
- patch_id 格式：yyyyMMdd-{patch_id}

注意：請先在非正式環境驗證，再於正式環境執行。
*/

/* =========================
Step 1) Create table（log）
========================= */

IF OBJECT_ID('dbo.sird_institutional_evaluation_log','U') IS NULL
BEGIN
    CREATE TABLE dbo.sird_institutional_evaluation_log
    (
        -- 原表欄位（沿用既有 schema）
        rpt_seq int NOT NULL,
        institutional_evaluation_key varchar(12) NOT NULL,
        version int NOT NULL,
        cycle_start int NOT NULL,
        cycle_end int NOT NULL,
        cycle_seq int NOT NULL,
        data_source varchar(12) NOT NULL,
        university_key varchar(12) NOT NULL,
        category nvarchar(64) NOT NULL,
        value nvarchar(250) NOT NULL,
        have_data varchar(1) NOT NULL,
        active varchar(1) NOT NULL,
        trx_date varchar(19) NOT NULL,
        trx_user_key varchar(12) NOT NULL,
        trx_user_serial_key int NOT NULL,
        name varchar(100) NULL,

        -- 新增欄位
        institutional_evaluation_log_key varchar(12) NOT NULL,
        trx_mode varchar(10) NOT NULL,
        patch_id varchar(50) NOT NULL,
        log_trx_date varchar(19) NOT NULL
    );
END;

/* =========================
Step 2) 本次更新（含 log、version+1、值不相同才更新）
========================= */

DECLARE @patch_id varchar(50) = CONVERT(char(8), GETDATE(), 112) + '-XXXX'; -- yyyyMMdd-{patch_id}
DECLARE @op_trx_date varchar(19) = CONVERT(varchar(19), GETDATE(), 120);    -- 主表 trx_date
DECLARE @op_user_key varchar(12) = 'Robot';
DECLARE @op_user_serial_key int = 1;

DECLARE @log_trx_date varchar(19) = CONVERT(varchar(19), GETDATE(), 120);   -- log_trx_date

-- 2-0) 事前檢核：預計會更新的筆數（值不相同才更新）
SELECT u.UNIVERSITY_ID, u.UNIVERSITY_NAME, e.category, COUNT(*) AS will_update_cnt
FROM sird_institutional_evaluation e
INNER JOIN SYS_B_UNIVERSITY u ON e.university_key = u.UNIVERSITY_KEY
WHERE e.cycle_seq = 3
  AND u.UNIVERSITY_ID IN ('0002','0004','0005','0008','0012','0013','1001','1028','1035','1R08')
  AND (
        (e.category = N'評鑑認可結果' AND e.value <> N'通過-效期六年')
     OR (e.category = N'備註'       AND e.value <> N'-')
  )
GROUP BY u.UNIVERSITY_ID, u.UNIVERSITY_NAME, e.category
ORDER BY u.UNIVERSITY_ID, e.category;

-- 2-1) 更新前：只記錄「確實會被更新」的列到 log
INSERT INTO dbo.sird_institutional_evaluation_log
(
    rpt_seq, institutional_evaluation_key, version, cycle_start, cycle_end, cycle_seq, data_source, university_key,
    category, value, have_data, active, trx_date, trx_user_key, trx_user_serial_key, name,
    institutional_evaluation_log_key, trx_mode, patch_id, log_trx_date
)
SELECT
    e.rpt_seq, e.institutional_evaluation_key, e.version, e.cycle_start, e.cycle_end, e.cycle_seq, e.data_source, e.university_key,
    e.category, e.value, e.have_data, e.active, e.trx_date, e.trx_user_key, e.trx_user_serial_key, e.name,
    SUBSTRING(REPLACE(CONVERT(varchar(36), NEWID()),'-',''),1,12) AS institutional_evaluation_log_key,
    'Update' AS trx_mode,
    @patch_id AS patch_id,
    @log_trx_date AS log_trx_date
FROM sird_institutional_evaluation e
INNER JOIN SYS_B_UNIVERSITY u ON e.university_key = u.UNIVERSITY_KEY
WHERE e.cycle_seq = 3
  AND u.UNIVERSITY_ID IN ('0002','0004','0005','0008','0012','0013','1001','1028','1035','1R08')
  AND (
        (e.category = N'評鑑認可結果' AND e.value <> N'通過-效期六年')
     OR (e.category = N'備註'       AND e.value <> N'-')
  );

-- 2-2) 更新主表：只更新「值不相同」的列（避免重複執行版本一直 +1）
UPDATE e
SET e.value =
        CASE
            WHEN e.category = N'評鑑認可結果' THEN N'通過-效期六年'
            WHEN e.category = N'備註'       THEN N'-'
            ELSE e.value
        END,
    e.version = e.version + 1,
    e.trx_date = @op_trx_date,
    e.trx_user_key = @op_user_key,
    e.trx_user_serial_key = @op_user_serial_key
FROM sird_institutional_evaluation e
INNER JOIN SYS_B_UNIVERSITY u ON e.university_key = u.UNIVERSITY_KEY
WHERE e.cycle_seq = 3
  AND u.UNIVERSITY_ID IN ('0002','0004','0005','0008','0012','0013','1001','1028','1035','1R08')
  AND (
        (e.category = N'評鑑認可結果' AND e.value <> N'通過-效期六年')
     OR (e.category = N'備註'       AND e.value <> N'-')
  );

-- patch_id（rollback 與 log 查詢都用它）
SELECT @patch_id AS patch_id;

/* =========================
Step 3) Rollback（先寫 rollback log，再用 patch_id 還原）
========================= */

-- 使用方式：將下方 @patch_id 改成 Step 2 輸出的 patch_id 再執行
--DECLARE @patch_id varchar(50) = 'yyyyMMdd-XXXX';
--DECLARE @rb_trx_date varchar(19) = CONVERT(varchar(19), GETDATE(), 120);
--DECLARE @rb_user_key varchar(12) = 'Robot';
--DECLARE @rb_user_serial_key int = 1;
--DECLARE @log_trx_date varchar(19) = CONVERT(varchar(19), GETDATE(), 120);
--
---- 3-1) rollback 前：把 rollback 當下狀態寫入 log（trx_mode='Rollback'）
--INSERT INTO dbo.sird_institutional_evaluation_log
--(
--    rpt_seq, institutional_evaluation_key, version, cycle_start, cycle_end, cycle_seq, data_source, university_key,
--    category, value, have_data, active, trx_date, trx_user_key, trx_user_serial_key, name,
--    institutional_evaluation_log_key, trx_mode, patch_id, log_trx_date
--)
--SELECT
--    e.rpt_seq, e.institutional_evaluation_key, e.version, e.cycle_start, e.cycle_end, e.cycle_seq, e.data_source, e.university_key,
--    e.category, e.value, e.have_data, e.active, e.trx_date, e.trx_user_key, e.trx_user_serial_key, e.name,
--    SUBSTRING(REPLACE(CONVERT(varchar(36), NEWID()),'-',''),1,12) AS institutional_evaluation_log_key,
--    'Rollback' AS trx_mode,
--    @patch_id AS patch_id,
--    @log_trx_date AS log_trx_date
--FROM sird_institutional_evaluation e
--INNER JOIN dbo.sird_institutional_evaluation_log b
--    ON b.institutional_evaluation_key = e.institutional_evaluation_key
--   AND b.patch_id = @patch_id
--   AND b.trx_mode = 'Update';
--
---- 3-2) 還原主表：用同 patch_id 的 Update 快照回填
--;WITH base AS
--(
--    SELECT
--        institutional_evaluation_key,
--        version, cycle_start, cycle_end, cycle_seq, data_source, university_key,
--        category, value, have_data, active, trx_user_key, trx_user_serial_key, name
--    FROM dbo.sird_institutional_evaluation_log
--    WHERE patch_id = @patch_id
--      AND trx_mode = 'Update'
--)
--UPDATE e
--SET e.version = base.version,
--    e.cycle_start = base.cycle_start,
--    e.cycle_end = base.cycle_end,
--    e.cycle_seq = base.cycle_seq,
--    e.data_source = base.data_source,
--    e.university_key = base.university_key,
--    e.category = base.category,
--    e.value = base.value,
--    e.have_data = base.have_data,
--    e.active = base.active,
--    e.trx_date = @rb_trx_date,
--    e.trx_user_key = @rb_user_key,
--    e.trx_user_serial_key = @rb_user_serial_key,
--    e.name = base.name
--FROM sird_institutional_evaluation e
--INNER JOIN base
--    ON base.institutional_evaluation_key = e.institutional_evaluation_key;

/* =========================
Step 4) 事後驗證比對（含校名比對 + 不符合清單）
========================= */

;WITH expected AS
(
    SELECT '0002' AS UNIVERSITY_ID, N'國立清華大學' AS EXPECTED_NAME UNION ALL
    SELECT '0004', N'國立臺灣師範大學' UNION ALL
    SELECT '0005', N'國立成功大學' UNION ALL
    SELECT '0008', N'國立中央大學' UNION ALL
    SELECT '0012', N'國立臺灣海洋大學' UNION ALL
    SELECT '0013', N'國立中正大學' UNION ALL
    SELECT '1001', N'東海大學' UNION ALL
    SELECT '1028', N'臺北醫學大學' UNION ALL
    SELECT '1035', N'中國醫藥大學' UNION ALL
    SELECT '1R08', N'中華福音神學研究學院'
),
agg AS
(
    SELECT
        u.UNIVERSITY_ID,
        u.UNIVERSITY_NAME,
        SUM(CASE WHEN e.category = N'評鑑認可結果' THEN 1 ELSE 0 END) AS acc_rows,
        SUM(CASE WHEN e.category = N'評鑑認可結果' AND e.value = N'通過-效期六年' THEN 1 ELSE 0 END) AS acc_ok_rows,
        SUM(CASE WHEN e.category = N'備註' THEN 1 ELSE 0 END) AS note_rows,
        SUM(CASE WHEN e.category = N'備註' AND e.value = N'-' THEN 1 ELSE 0 END) AS note_ok_rows
    FROM sird_institutional_evaluation e
    INNER JOIN SYS_B_UNIVERSITY u ON e.university_key = u.UNIVERSITY_KEY
    WHERE e.cycle_seq = 3
      AND u.UNIVERSITY_ID IN ('0002','0004','0005','0008','0012','0013','1001','1028','1035','1R08')
    GROUP BY u.UNIVERSITY_ID, u.UNIVERSITY_NAME
)
SELECT
    ex.UNIVERSITY_ID,
    ex.EXPECTED_NAME,
    a.UNIVERSITY_NAME AS DB_NAME,
    CASE WHEN a.UNIVERSITY_NAME = ex.EXPECTED_NAME THEN 'OK' ELSE 'DIFF' END AS NAME_MATCH,

    ISNULL(a.acc_rows, 0) AS acc_rows,
    ISNULL(a.acc_ok_rows, 0) AS acc_ok_rows,
    CASE WHEN ISNULL(a.acc_rows,0) = 1 AND ISNULL(a.acc_ok_rows,0) = 1 THEN 'OK' ELSE 'NG' END AS acc_check,

    ISNULL(a.note_rows, 0) AS note_rows,
    ISNULL(a.note_ok_rows, 0) AS note_ok_rows,
    CASE WHEN ISNULL(a.note_rows,0) = 1 AND ISNULL(a.note_ok_rows,0) = 1 THEN 'OK' ELSE 'NG' END AS note_check
FROM expected ex
LEFT JOIN agg a
    ON a.UNIVERSITY_ID = ex.UNIVERSITY_ID
ORDER BY ex.UNIVERSITY_ID;

-- 不符合預期的資料列（應為 0 筆）
SELECT e.*, u.UNIVERSITY_ID, u.UNIVERSITY_NAME
FROM sird_institutional_evaluation e
INNER JOIN SYS_B_UNIVERSITY u ON e.university_key = u.UNIVERSITY_KEY
WHERE e.cycle_seq = 3
  AND u.UNIVERSITY_ID IN ('0002','0004','0005','0008','0012','0013','1001','1028','1035','1R08')
  AND (
        (e.category = N'評鑑認可結果' AND e.value <> N'通過-效期六年')
     OR (e.category = N'備註'       AND e.value <> N'-')
  )
ORDER BY u.UNIVERSITY_ID, e.category, e.institutional_evaluation_key;
