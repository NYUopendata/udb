-- ============================================================================
-- SQL Server 備份與還原記錄查詢語法
-- ============================================================================
-- 建立日期: 2026-01-12
-- 用途: 用於匯出備份檔記錄.xlsx 的完整查詢語法
-- 說明: 這些查詢會匯出到不同的 Excel 分頁
-- ============================================================================

USE msdb;
GO

-- ============================================================================
-- 分頁 1: SQL Server 全年度演練還原記錄總覽
-- ============================================================================
-- 顯示所有還原演練的詳細記錄，包含備份來源與還原目標資訊
-- ----------------------------------------------------------------------------
SELECT 
    rh.restore_date AS [還原時間],
    rh.destination_database_name AS [目標資料庫],
    rh.user_name AS [執行人員],
    CASE rh.restore_type
        WHEN 'D' THEN '完整資料庫還原'
        WHEN 'F' THEN '檔案還原'
        WHEN 'G' THEN '檔案群組還原'
        WHEN 'I' THEN '差異還原'
        WHEN 'L' THEN '記錄檔還原'
        WHEN 'V' THEN '僅驗證'
        ELSE '未知類型'
    END AS [還原類型],
    CASE WHEN rh.replace = 1 THEN '是' ELSE '否' END AS [覆蓋現有資料庫],
    CASE WHEN rh.recovery = 1 THEN '是' ELSE '否' END AS [還原完成],
    bs.backup_start_date AS [備份開始時間],
    bs.backup_finish_date AS [備份完成時間],
    DATEDIFF(MINUTE, bs.backup_start_date, bs.backup_finish_date) AS [備份耗時_分鐘],
    bs.backup_size / 1024 / 1024 AS [備份大小_MB],
    bmf.physical_device_name AS [備份檔案位置],
    bs.database_name AS [來源資料庫],
    DATEDIFF(DAY, bs.backup_finish_date, rh.restore_date) AS [備份到還原天數]
FROM msdb.dbo.restorehistory rh
LEFT JOIN msdb.dbo.backupset bs ON rh.backup_set_id = bs.backup_set_id
LEFT JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE YEAR(rh.restore_date) >= 2010  -- 2024年以後的記錄
ORDER BY rh.restore_date DESC;
GO


-- ============================================================================
-- 分頁 2: 備份記錄摘要
-- ============================================================================
-- 按資料庫彙總的備份統計資訊
-- ----------------------------------------------------------------------------
SELECT 
    database_name AS [資料庫],
    COUNT(*) AS [備份次數],
    MIN(backup_start_date) AS [最早備份],
    MAX(backup_start_date) AS [最近備份],
    DATEDIFF(DAY, MAX(backup_start_date), GETDATE()) AS [距今天數],
    SUM(CASE WHEN type = 'D' THEN 1 ELSE 0 END) AS [完整備份次數],
    SUM(CASE WHEN type = 'I' THEN 1 ELSE 0 END) AS [差異備份次數],
    SUM(CASE WHEN type = 'L' THEN 1 ELSE 0 END) AS [記錄備份次數],
    AVG(backup_size / 1024 / 1024) AS [平均備份大小_MB],
    MAX(backup_size / 1024 / 1024) AS [最大備份大小_MB]
FROM msdb.dbo.backupset
WHERE database_name LIKE '%PRODUCTION%'
GROUP BY database_name
ORDER BY MAX(backup_start_date) DESC;
GO


-- ============================================================================
-- 分頁 3: 最近備份記錄
-- ============================================================================
-- 最近 100 筆備份的詳細資訊
-- ----------------------------------------------------------------------------
SELECT TOP 100
    bs.database_name AS [資料庫名稱],
    bs.backup_start_date AS [備份開始時間],
    bs.backup_finish_date AS [備份完成時間],
    DATEDIFF(MINUTE, bs.backup_start_date, bs.backup_finish_date) AS [備份耗時_分鐘],
    CASE bs.type
        WHEN 'D' THEN '完整備份'
        WHEN 'I' THEN '差異備份'
        WHEN 'L' THEN '記錄備份'
        WHEN 'F' THEN '檔案備份'
        ELSE '其他'
    END AS [備份類型],
    bs.backup_size / 1024 / 1024 AS [備份大小_MB],
    bs.compressed_backup_size / 1024 / 1024 AS [壓縮後大小_MB],
    CAST(100.0 * bs.compressed_backup_size / NULLIF(bs.backup_size, 0) AS DECIMAL(5,2)) AS [壓縮率_%],
    bmf.physical_device_name AS [備份檔案位置],
    bs.user_name AS [執行人員],
    CASE bs.is_copy_only
        WHEN 1 THEN '是'
        ELSE '否'
    END AS [僅複製備份]
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE bs.database_name LIKE '%PRODUCTION%'
ORDER BY bs.backup_start_date DESC;
GO


-- ============================================================================
-- 分頁 4: 還原記錄統計
-- ============================================================================
-- 按年度統計的還原記錄摘要
-- ----------------------------------------------------------------------------
SELECT 
    YEAR(restore_date) AS [年度],
    COUNT(*) AS [還原次數],
    COUNT(DISTINCT destination_database_name) AS [資料庫數量],
    COUNT(DISTINCT user_name) AS [執行人員數],
    MIN(restore_date) AS [最早還原],
    MAX(restore_date) AS [最近還原]
FROM msdb.dbo.restorehistory
GROUP BY YEAR(restore_date)
ORDER BY YEAR(restore_date) DESC;
GO


-- ============================================================================
-- 分頁 5: 備份與還原配對分析
-- ============================================================================
-- 完整的備份與還原關聯分析報告
-- ----------------------------------------------------------------------------
WITH BackupStats AS (
    SELECT 
        database_name,
        COUNT(*) AS total_backups,
        MAX(backup_finish_date) AS last_backup,
        AVG(backup_size / 1024 / 1024) AS avg_size_mb
    FROM msdb.dbo.backupset
    WHERE database_name LIKE '%PRODUCTION%'
    GROUP BY database_name
),
RestoreStats AS (
    SELECT 
        destination_database_name,
        COUNT(*) AS total_restores,
        MAX(restore_date) AS last_restore
    FROM msdb.dbo.restorehistory
    GROUP BY destination_database_name
)
SELECT 
    b.database_name AS [資料庫],
    b.total_backups AS [備份次數],
    b.last_backup AS [最後備份],
    ISNULL(r.total_restores, 0) AS [還原次數],
    r.last_restore AS [最後還原],
    DATEDIFF(DAY, r.last_restore, GETDATE()) AS [距上次演練天數],
    CAST(b.avg_size_mb AS DECIMAL(10,2)) AS [平均備份大小_MB]
FROM BackupStats b
LEFT JOIN RestoreStats r ON b.database_name = r.destination_database_name
ORDER BY b.database_name;
GO


-- ============================================================================
-- 分頁 6: 備份健康檢查
-- ============================================================================
-- 資料庫備份狀態健康檢查報告
-- ----------------------------------------------------------------------------
SELECT 
    d.name AS [資料庫],
    d.state_desc AS [資料庫狀態],
    d.recovery_model_desc AS [復原模式],
    CASE 
        WHEN MAX(bs.backup_finish_date) IS NULL THEN '從未備份'
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) > 24 THEN '超過24小時'
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) > 8 THEN '超過8小時'
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) > 4 THEN '超過4小時'
        ELSE '正常'
    END AS [備份狀態],
    MAX(bs.backup_finish_date) AS [最後備份],
    ISNULL(DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()), 9999) AS [距今小時]
FROM sys.databases d
LEFT JOIN msdb.dbo.backupset bs ON d.name = bs.database_name
WHERE d.name LIKE '%PRODUCTION%'
GROUP BY d.name, d.state_desc, d.recovery_model_desc
ORDER BY ISNULL(DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()), 9999) DESC;
GO

-- ============================================================================
-- 使用說明
-- ============================================================================
-- 這些查詢會由 Export-BackupRestoreReport.ps1 PowerShell 腳本自動執行
-- 並匯出至 Excel 檔案的不同分頁中
-- 
-- 執行順序：
-- 1. 演練還原記錄總覽（第一頁）
-- 2. 備份記錄摘要
-- 3. 最近備份記錄
-- 4. 還原記錄統計
-- 5. 備份與還原配對分析
-- 6. 備份健康檢查
-- ============================================================================
