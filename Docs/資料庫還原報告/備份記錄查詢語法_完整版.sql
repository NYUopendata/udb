-- ============================================================================
-- SQL Server 備份與還原記錄查詢語法 - 完整版（所有資料庫）
-- ============================================================================
-- 建立日期: 2026-01-12
-- 用途: 查詢所有資料庫的備份與還原記錄（不限定 PRODUCTION）
-- 說明: 這些查詢會匯出所有系統和使用者資料庫的記錄
-- ============================================================================

USE msdb;
GO

-- ============================================================================
-- 分頁 1: SQL Server 全年度演練還原記錄總覽（所有資料庫）
-- ============================================================================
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
WHERE YEAR(rh.restore_date) >= 2024
ORDER BY rh.restore_date DESC;
GO


-- ============================================================================
-- 分頁 2: 備份記錄摘要（所有資料庫）
-- ============================================================================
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
GROUP BY database_name
ORDER BY MAX(backup_start_date) DESC;
GO


-- ============================================================================
-- 分頁 3: 最近備份記錄（所有資料庫，TOP 200）
-- ============================================================================
SELECT TOP 200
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
ORDER BY bs.backup_start_date DESC;
GO


-- ============================================================================
-- 分頁 4: 還原記錄統計（按年度）
-- ============================================================================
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
-- 分頁 5: 備份與還原配對分析（所有資料庫）
-- ============================================================================
WITH BackupStats AS (
    SELECT 
        database_name,
        COUNT(*) AS total_backups,
        MAX(backup_finish_date) AS last_backup,
        AVG(backup_size / 1024 / 1024) AS avg_size_mb
    FROM msdb.dbo.backupset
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
-- 分頁 6: 備份健康檢查（所有資料庫）
-- ============================================================================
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
GROUP BY d.name, d.state_desc, d.recovery_model_desc
ORDER BY ISNULL(DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()), 9999) DESC;
GO


-- ============================================================================
-- 額外查詢 1: 所有資料庫的完整備份記錄
-- ============================================================================
SELECT 
    bs.database_name AS [資料庫名稱],
    bs.backup_start_date AS [備份開始時間],
    bs.backup_finish_date AS [備份完成時間],
    DATEDIFF(MINUTE, bs.backup_start_date, bs.backup_finish_date) AS [備份耗時_分鐘],
    DATEDIFF(DAY, bs.backup_finish_date, GETDATE()) AS [距今天數],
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
    bs.server_name AS [伺服器名稱],
    bs.database_version AS [資料庫版本],
    CASE bs.is_copy_only
        WHEN 1 THEN '是'
        ELSE '否'
    END AS [僅複製備份],
    CASE bs.is_snapshot
        WHEN 1 THEN '是'
        ELSE '否'
    END AS [快照備份]
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
ORDER BY bs.backup_start_date DESC;
GO


-- ============================================================================
-- 額外查詢 2: 所有資料庫的還原記錄（完整版）
-- ============================================================================
SELECT 
    rh.restore_date AS [還原時間],
    DATEDIFF(DAY, rh.restore_date, GETDATE()) AS [距今天數],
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
    DATEDIFF(DAY, bs.backup_finish_date, rh.restore_date) AS [備份到還原天數],
    bs.backup_size / 1024 / 1024 AS [備份大小_MB],
    bmf.physical_device_name AS [備份檔案位置],
    bs.database_name AS [來源資料庫]
FROM msdb.dbo.restorehistory rh
LEFT JOIN msdb.dbo.backupset bs ON rh.backup_set_id = bs.backup_set_id
LEFT JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
ORDER BY rh.restore_date DESC;
GO


-- ============================================================================
-- 額外查詢 3: 按資料庫類型分類的備份統計
-- ============================================================================
SELECT 
    CASE 
        WHEN database_name IN ('master', 'model', 'msdb', 'tempdb') THEN '系統資料庫'
        WHEN database_name LIKE '%PRODUCTION%' THEN '正式環境'
        WHEN database_name LIKE '%TEST%' OR database_name LIKE '%DEV%' THEN '測試環境'
        ELSE '其他資料庫'
    END AS [資料庫類型],
    COUNT(DISTINCT database_name) AS [資料庫數量],
    COUNT(*) AS [總備份次數],
    SUM(CASE WHEN type = 'D' THEN 1 ELSE 0 END) AS [完整備份次數],
    SUM(CASE WHEN type = 'I' THEN 1 ELSE 0 END) AS [差異備份次數],
    SUM(CASE WHEN type = 'L' THEN 1 ELSE 0 END) AS [記錄備份次數],
    MIN(backup_start_date) AS [最早備份],
    MAX(backup_start_date) AS [最近備份],
    AVG(backup_size / 1024 / 1024) AS [平均備份大小_MB],
    SUM(backup_size) / 1024 / 1024 / 1024 AS [總備份大小_GB]
FROM msdb.dbo.backupset
GROUP BY 
    CASE 
        WHEN database_name IN ('master', 'model', 'msdb', 'tempdb') THEN '系統資料庫'
        WHEN database_name LIKE '%PRODUCTION%' THEN '正式環境'
        WHEN database_name LIKE '%TEST%' OR database_name LIKE '%DEV%' THEN '測試環境'
        ELSE '其他資料庫'
    END
ORDER BY COUNT(*) DESC;
GO


-- ============================================================================
-- 額外查詢 4: 備份檔案儲存位置分析
-- ============================================================================
SELECT 
    CASE 
        WHEN bmf.physical_device_name LIKE 'F:\%' THEN 'F 磁碟機'
        WHEN bmf.physical_device_name LIKE 'E:\%' THEN 'E 磁碟機'
        WHEN bmf.physical_device_name LIKE 'D:\%' THEN 'D 磁碟機'
        WHEN bmf.physical_device_name LIKE 'C:\%' THEN 'C 磁碟機'
        WHEN bmf.physical_device_name LIKE '\\%' THEN '網路路徑'
        ELSE '其他位置'
    END AS [儲存位置],
    COUNT(DISTINCT bs.backup_set_id) AS [備份檔案數],
    COUNT(DISTINCT bs.database_name) AS [資料庫數量],
    MIN(bs.backup_start_date) AS [最早備份],
    MAX(bs.backup_start_date) AS [最新備份],
    SUM(bs.backup_size) / 1024 / 1024 / 1024 AS [總大小_GB],
    AVG(bs.backup_size / 1024 / 1024) AS [平均大小_MB]
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
GROUP BY 
    CASE 
        WHEN bmf.physical_device_name LIKE 'F:\%' THEN 'F 磁碟機'
        WHEN bmf.physical_device_name LIKE 'E:\%' THEN 'E 磁碟機'
        WHEN bmf.physical_device_name LIKE 'D:\%' THEN 'D 磁碟機'
        WHEN bmf.physical_device_name LIKE 'C:\%' THEN 'C 磁碟機'
        WHEN bmf.physical_device_name LIKE '\\%' THEN '網路路徑'
        ELSE '其他位置'
    END
ORDER BY SUM(bs.backup_size) DESC;
GO


-- ============================================================================
-- 額外查詢 5: 最近 30 天的每日備份趨勢
-- ============================================================================
SELECT 
    CONVERT(DATE, backup_start_date) AS [日期],
    COUNT(*) AS [備份次數],
    COUNT(DISTINCT database_name) AS [資料庫數量],
    SUM(CASE WHEN type = 'D' THEN 1 ELSE 0 END) AS [完整備份],
    SUM(CASE WHEN type = 'I' THEN 1 ELSE 0 END) AS [差異備份],
    SUM(CASE WHEN type = 'L' THEN 1 ELSE 0 END) AS [記錄備份],
    AVG(DATEDIFF(SECOND, backup_start_date, backup_finish_date)) AS [平均耗時_秒],
    SUM(backup_size) / 1024 / 1024 / 1024 AS [總備份大小_GB]
FROM msdb.dbo.backupset
WHERE backup_start_date >= DATEADD(DAY, -30, GETDATE())
GROUP BY CONVERT(DATE, backup_start_date)
ORDER BY CONVERT(DATE, backup_start_date) DESC;
GO


-- ============================================================================
-- 額外查詢 6: 從未備份或很久沒備份的資料庫
-- ============================================================================
SELECT 
    d.name AS [資料庫名稱],
    d.state_desc AS [資料庫狀態],
    d.recovery_model_desc AS [復原模式],
    d.create_date AS [建立日期],
    DATEDIFF(DAY, d.create_date, GETDATE()) AS [存在天數],
    MAX(bs.backup_finish_date) AS [最後備份時間],
    CASE 
        WHEN MAX(bs.backup_finish_date) IS NULL THEN DATEDIFF(DAY, d.create_date, GETDATE())
        ELSE DATEDIFF(DAY, MAX(bs.backup_finish_date), GETDATE())
    END AS [距上次備份天數],
    CASE 
        WHEN MAX(bs.backup_finish_date) IS NULL THEN '從未備份'
        WHEN DATEDIFF(DAY, MAX(bs.backup_finish_date), GETDATE()) > 30 THEN '超過30天未備份'
        WHEN DATEDIFF(DAY, MAX(bs.backup_finish_date), GETDATE()) > 7 THEN '超過7天未備份'
        ELSE '正常'
    END AS [備份狀態]
FROM sys.databases d
LEFT JOIN msdb.dbo.backupset bs ON d.name = bs.database_name
WHERE d.name NOT IN ('tempdb')  -- 排除 tempdb
GROUP BY d.name, d.state_desc, d.recovery_model_desc, d.create_date
HAVING MAX(bs.backup_finish_date) IS NULL 
    OR DATEDIFF(DAY, MAX(bs.backup_finish_date), GETDATE()) > 7
ORDER BY 
    CASE 
        WHEN MAX(bs.backup_finish_date) IS NULL THEN DATEDIFF(DAY, d.create_date, GETDATE())
        ELSE DATEDIFF(DAY, MAX(bs.backup_finish_date), GETDATE())
    END DESC;
GO


-- ============================================================================
-- 使用說明
-- ============================================================================
-- 這些查詢涵蓋所有資料庫（系統 + 使用者資料庫）
-- 不限定 PRODUCTION，可以看到完整的備份還原記錄
-- 
-- 核心查詢（分頁 1-6）：用於 Excel 匯出
-- 額外查詢（1-6）：用於深入分析
-- 
-- 所有查詢都保留完整的「天數」欄位：
-- - 距今天數
-- - 備份到還原天數
-- - 距上次演練天數
-- - 距上次備份天數
-- ============================================================================
