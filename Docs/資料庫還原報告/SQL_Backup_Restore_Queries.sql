-- ============================================================================
-- SQL Server 備份與還原記錄查詢語法集
-- ============================================================================
-- 建立日期: 2026-01-12
-- 資料庫: msdb (SQL Server 系統資料庫)
-- 用途: 查詢備份與還原歷史記錄，用於 RTO/RPO 監控與稽核
-- ============================================================================

USE msdb;
GO

-- ============================================================================
-- 一、備份記錄查詢
-- ============================================================================

-- 1. 查詢最近的備份記錄（TOP 50）
-- 用途: 快速檢視最近的備份狀態
-- ----------------------------------------------------------------------------
SELECT TOP 50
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
WHERE bs.database_name LIKE '%PRODUCTION%'  -- 可修改篩選條件
ORDER BY bs.backup_start_date DESC;
GO


-- 2. 備份統計摘要（按資料庫彙總）
-- 用途: 了解各資料庫的備份頻率和規模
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


-- 3. 查詢特定日期範圍的備份記錄
-- 用途: 分析特定時間段的備份狀況
-- ----------------------------------------------------------------------------
DECLARE @StartDate DATETIME = '2025-01-01';
DECLARE @EndDate DATETIME = '2026-01-12';

SELECT 
    bs.database_name AS [資料庫],
    bs.backup_start_date AS [備份時間],
    CASE bs.type
        WHEN 'D' THEN '完整備份'
        WHEN 'I' THEN '差異備份'
        WHEN 'L' THEN '記錄備份'
    END AS [類型],
    bs.backup_size / 1024 / 1024 AS [大小_MB],
    bmf.physical_device_name AS [檔案位置],
    bs.user_name AS [執行人員]
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE bs.database_name LIKE '%PRODUCTION%'
  AND bs.backup_start_date BETWEEN @StartDate AND @EndDate
ORDER BY bs.backup_start_date DESC;
GO


-- 4. 檢查最後一次成功備份（各類型）
-- 用途: 監控備份是否正常執行
-- ----------------------------------------------------------------------------
SELECT 
    d.name AS [資料庫名稱],
    d.recovery_model_desc AS [復原模式],
    MAX(CASE WHEN bs.type = 'D' THEN bs.backup_finish_date END) AS [最後完整備份],
    MAX(CASE WHEN bs.type = 'I' THEN bs.backup_finish_date END) AS [最後差異備份],
    MAX(CASE WHEN bs.type = 'L' THEN bs.backup_finish_date END) AS [最後記錄備份],
    DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) AS [距今小時數]
FROM sys.databases d
LEFT JOIN msdb.dbo.backupset bs ON d.name = bs.database_name
WHERE d.name LIKE '%PRODUCTION%'
  AND d.state_desc = 'ONLINE'
GROUP BY d.name, d.recovery_model_desc
ORDER BY DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) DESC;
GO


-- 5. 備份失敗記錄查詢
-- 用途: 識別備份作業的問題
-- ----------------------------------------------------------------------------
SELECT 
    bmf.physical_device_name AS [備份設備],
    COUNT(*) AS [失敗次數],
    MAX(bs.backup_start_date) AS [最後失敗時間]
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE bs.database_name LIKE '%PRODUCTION%'
  AND bs.backup_finish_date IS NULL  -- 未完成的備份
GROUP BY bmf.physical_device_name
ORDER BY COUNT(*) DESC;
GO


-- 6. 備份大小趨勢分析
-- 用途: 預測儲存空間需求
-- ----------------------------------------------------------------------------
SELECT 
    database_name AS [資料庫],
    CONVERT(DATE, backup_start_date) AS [日期],
    COUNT(*) AS [備份次數],
    AVG(backup_size / 1024 / 1024) AS [平均大小_MB],
    MAX(backup_size / 1024 / 1024) AS [最大大小_MB]
FROM msdb.dbo.backupset
WHERE database_name LIKE '%PRODUCTION%'
  AND type = 'D'  -- 只看完整備份
  AND backup_start_date >= DATEADD(MONTH, -3, GETDATE())  -- 最近3個月
GROUP BY database_name, CONVERT(DATE, backup_start_date)
ORDER BY database_name, CONVERT(DATE, backup_start_date) DESC;
GO


-- ============================================================================
-- 二、還原記錄查詢
-- ============================================================================

-- 7. 查詢所有還原記錄（詳細版）
-- 用途: 完整的還原歷史，包含備份來源資訊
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
WHERE YEAR(rh.restore_date) >= 2024  -- 可調整查詢年份
ORDER BY rh.restore_date DESC;
GO


-- 8. 還原記錄統計（按年度）
-- 用途: 了解災難演練或實際還原的頻率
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


-- 9. 特定資料庫的還原記錄
-- 用途: 追蹤特定資料庫的還原歷史
-- ----------------------------------------------------------------------------
SELECT 
    rh.restore_date AS [還原時間],
    rh.destination_database_name AS [目標資料庫],
    rh.user_name AS [執行人員],
    CASE rh.restore_type
        WHEN 'D' THEN '完整資料庫還原'
        WHEN 'F' THEN '檔案還原'
        WHEN 'I' THEN '差異還原'
        WHEN 'L' THEN '記錄檔還原'
    END AS [還原類型],
    bmf.physical_device_name AS [備份來源]
FROM msdb.dbo.restorehistory rh
LEFT JOIN msdb.dbo.backupset bs ON rh.backup_set_id = bs.backup_set_id
LEFT JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE rh.destination_database_name IN (
    'HEIP_114_PRODUCTION', 
    'HEIP_113_PRODUCTION', 
    'IP_113_PRODUCTION', 
    'IP_114_PRODUCTION'
)
ORDER BY rh.restore_date DESC;
GO


-- 10. 還原與備份配對查詢（演練驗證）
-- 用途: 驗證演練還原使用的備份檔案
-- ----------------------------------------------------------------------------
SELECT 
    rh.restore_date AS [還原時間],
    rh.destination_database_name AS [目標資料庫],
    bs.database_name AS [來源資料庫],
    bs.backup_start_date AS [備份時間],
    DATEDIFF(DAY, bs.backup_finish_date, rh.restore_date) AS [備份到還原天數],
    DATEDIFF(MINUTE, bs.backup_start_date, bs.backup_finish_date) AS [備份耗時_分鐘],
    bs.backup_size / 1024 / 1024 AS [備份大小_MB],
    bmf.physical_device_name AS [備份位置],
    rh.user_name AS [執行人員]
FROM msdb.dbo.restorehistory rh
INNER JOIN msdb.dbo.backupset bs ON rh.backup_set_id = bs.backup_set_id
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
ORDER BY rh.restore_date DESC;
GO


-- ============================================================================
-- 三、備份與還原整合查詢
-- ============================================================================

-- 11. RTO 監控查詢（最後備份時間檢查）
-- 用途: 確保備份符合 RPO 要求
-- 警告: 距今超過 RTO 目標一半的資料庫需要注意
-- ----------------------------------------------------------------------------
SELECT 
    d.name AS [資料庫名稱],
    d.recovery_model_desc AS [復原模式],
    MAX(bs.backup_finish_date) AS [最後備份時間],
    DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) AS [距今小時數],
    CASE 
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) <= 4 THEN '✅ 正常'
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) <= 8 THEN '⚠️ 注意'
        ELSE '🔴 超時'
    END AS [狀態],
    CASE 
        WHEN d.name LIKE '%114%' THEN '4小時'
        WHEN d.name LIKE '%113%' THEN '8小時'
        ELSE '未定義'
    END AS [RTO目標]
FROM sys.databases d
LEFT JOIN msdb.dbo.backupset bs ON d.name = bs.database_name
WHERE d.name LIKE '%PRODUCTION%'
  AND d.state_desc = 'ONLINE'
GROUP BY d.name, d.recovery_model_desc
ORDER BY DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) DESC;
GO


-- 12. 備份與還原配對分析（完整報表）
-- 用途: 生成完整的備份還原稽核報告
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


-- 13. 檢查備份鏈完整性
-- 用途: 確保差異備份和記錄備份鏈條完整
-- ----------------------------------------------------------------------------
SELECT 
    database_name AS [資料庫],
    CASE type
        WHEN 'D' THEN '完整備份'
        WHEN 'I' THEN '差異備份'
        WHEN 'L' THEN '記錄備份'
    END AS [備份類型],
    backup_start_date AS [備份時間],
    first_lsn AS [起始LSN],
    last_lsn AS [結束LSN],
    database_backup_lsn AS [資料庫備份LSN]
FROM msdb.dbo.backupset
WHERE database_name = 'IP_114_PRODUCTION'  -- 可修改目標資料庫
  AND backup_start_date >= DATEADD(DAY, -7, GETDATE())  -- 最近7天
ORDER BY backup_start_date DESC;
GO


-- 14. 磁碟空間使用分析
-- 用途: 預測備份檔案佔用空間
-- ----------------------------------------------------------------------------
SELECT 
    bmf.physical_device_name AS [備份位置],
    COUNT(DISTINCT bs.backup_set_id) AS [備份檔案數],
    SUM(bs.backup_size) / 1024 / 1024 / 1024 AS [總大小_GB],
    MIN(bs.backup_start_date) AS [最早備份],
    MAX(bs.backup_start_date) AS [最新備份],
    DATEDIFF(DAY, MIN(bs.backup_start_date), MAX(bs.backup_start_date)) AS [保留天數]
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE bs.database_name LIKE '%PRODUCTION%'
GROUP BY bmf.physical_device_name
ORDER BY SUM(bs.backup_size) DESC;
GO


-- 15. 備份效能分析
-- 用途: 找出效能瓶頸
-- ----------------------------------------------------------------------------
SELECT 
    database_name AS [資料庫],
    CASE type
        WHEN 'D' THEN '完整備份'
        WHEN 'I' THEN '差異備份'
        WHEN 'L' THEN '記錄備份'
    END AS [備份類型],
    COUNT(*) AS [備份次數],
    AVG(DATEDIFF(SECOND, backup_start_date, backup_finish_date)) AS [平均耗時_秒],
    MIN(DATEDIFF(SECOND, backup_start_date, backup_finish_date)) AS [最快_秒],
    MAX(DATEDIFF(SECOND, backup_start_date, backup_finish_date)) AS [最慢_秒],
    AVG(backup_size / 1024 / 1024) AS [平均大小_MB],
    AVG((backup_size / 1024 / 1024) / 
        NULLIF(DATEDIFF(SECOND, backup_start_date, backup_finish_date), 0)) AS [平均速度_MB/秒]
FROM msdb.dbo.backupset
WHERE database_name LIKE '%PRODUCTION%'
  AND backup_start_date >= DATEADD(MONTH, -1, GETDATE())  -- 最近1個月
GROUP BY database_name, type
ORDER BY database_name, type;
GO


-- ============================================================================
-- 四、監控與告警查詢
-- ============================================================================

-- 16. 超過 RPO 目標的資料庫（告警查詢）
-- 用途: 識別需要立即備份的資料庫
-- ----------------------------------------------------------------------------
SELECT 
    d.name AS [⚠️ 資料庫名稱],
    MAX(bs.backup_finish_date) AS [最後備份時間],
    DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) AS [已過小時],
    CASE 
        WHEN d.name LIKE '%114%' THEN 1  -- 114學年 RPO = 1小時
        WHEN d.name LIKE '%113%' THEN 4  -- 113學年 RPO = 4小時
        ELSE 24
    END AS [RPO目標_小時],
    '🔴 超過RPO目標，請立即備份！' AS [處理建議]
FROM sys.databases d
LEFT JOIN msdb.dbo.backupset bs ON d.name = bs.database_name
WHERE d.name LIKE '%PRODUCTION%'
  AND d.state_desc = 'ONLINE'
GROUP BY d.name
HAVING DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) > 
    CASE 
        WHEN d.name LIKE '%114%' THEN 1
        WHEN d.name LIKE '%113%' THEN 4
        ELSE 24
    END
ORDER BY DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) DESC;
GO


-- 17. 備份作業健康檢查
-- 用途: 綜合評估備份系統狀態
-- ----------------------------------------------------------------------------
SELECT 
    d.name AS [資料庫],
    d.state_desc AS [資料庫狀態],
    d.recovery_model_desc AS [復原模式],
    CASE 
        WHEN MAX(bs.backup_finish_date) IS NULL THEN '🔴 從未備份'
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) > 24 THEN '🔴 超過24小時'
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) > 8 THEN '⚠️ 超過8小時'
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) > 4 THEN '⚠️ 超過4小時'
        ELSE '✅ 正常'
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
-- 五、實用管理查詢
-- ============================================================================

-- 18. 查詢備份檔案資訊（用於還原）
-- 用途: 準備還原作業前查詢可用的備份檔案
-- ----------------------------------------------------------------------------
DECLARE @BackupFile NVARCHAR(500) = 'F:\IP_114_PRODUCTION_20251230.bak';

-- 查看備份檔案包含的內容（標頭資訊）
RESTORE HEADERONLY 
FROM DISK = @BackupFile;

-- 查看備份檔案中的檔案清單
RESTORE FILELISTONLY 
FROM DISK = @BackupFile;

-- 驗證備份檔案完整性（如果備份有 CHECKSUM，加上 WITH CHECKSUM）
RESTORE VERIFYONLY 
FROM DISK = @BackupFile;
-- WITH CHECKSUM;  -- 僅在備份時有指定 CHECKSUM 時使用
GO


-- 19. 查詢舊的備份記錄（可用於清理前檢查）
-- 用途: 查詢超過指定天數的備份歷史記錄
-- 建議: 定期執行此查詢，決定是否需要清理
-- ----------------------------------------------------------------------------
-- 查詢 90 天前的備份歷史記錄
DECLARE @OldestDate DATETIME = DATEADD(DAY, -90, GETDATE());

SELECT 
    bs.database_name AS [資料庫],
    bs.backup_start_date AS [備份時間],
    CASE bs.type
        WHEN 'D' THEN '完整備份'
        WHEN 'I' THEN '差異備份'
        WHEN 'L' THEN '記錄備份'
    END AS [備份類型],
    DATEDIFF(DAY, bs.backup_finish_date, GETDATE()) AS [距今天數],
    bs.backup_size / 1024 / 1024 AS [大小_MB],
    bmf.physical_device_name AS [檔案位置]
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE bs.backup_start_date < @OldestDate
ORDER BY bs.backup_start_date;

-- 統計超過 90 天的記錄數
SELECT 
    COUNT(*) AS [總記錄數],
    COUNT(DISTINCT database_name) AS [資料庫數],
    MIN(backup_start_date) AS [最早記錄],
    MAX(backup_start_date) AS [最晚記錄]
FROM msdb.dbo.backupset
WHERE backup_start_date < @OldestDate;

/*
-- 如需清理，請取消註解以下指令（請謹慎執行）
-- EXEC msdb.dbo.sp_delete_backuphistory @oldest_date = @OldestDate;
*/
GO


-- 20. 產生每日備份報告（可用於 SQL Agent Job）
-- 用途: 自動化每日備份狀態報告
-- ----------------------------------------------------------------------------
SET NOCOUNT OFF;  -- 改為 OFF 才會顯示查詢結果

PRINT '========================================';
PRINT '每日備份狀態報告';
PRINT '報告時間: ' + CONVERT(VARCHAR, GETDATE(), 120);
PRINT '========================================';
PRINT '';

SELECT 
    d.name AS [資料庫],
    ISNULL(CONVERT(VARCHAR, MAX(bs.backup_finish_date), 120), '從未備份') AS [最後備份],
    ISNULL(CAST(DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) AS VARCHAR), 'N/A') AS [距今小時],
    CASE 
        WHEN MAX(bs.backup_finish_date) IS NULL THEN '🔴 警告'
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) > 24 THEN '🔴 異常'
        WHEN DATEDIFF(HOUR, MAX(bs.backup_finish_date), GETDATE()) > 8 THEN '⚠️ 注意'
        ELSE '✅ 正常'
    END AS [狀態]
FROM sys.databases d
LEFT JOIN msdb.dbo.backupset bs ON d.name = bs.database_name
WHERE d.name LIKE '%PRODUCTION%'
  AND d.state_desc = 'ONLINE'
GROUP BY d.name
ORDER BY d.name;

PRINT '';
PRINT '報告結束';
GO

-- ============================================================================
-- 使用說明
-- ============================================================================
-- 1. 定期執行查詢 11、16、17 進行監控
-- 2. 每月執行查詢 6、14、15 進行容量規劃
-- 3. 每季執行查詢 12 產生稽核報告
-- 4. 執行還原前使用查詢 18 驗證備份檔案
-- 5. 每季執行查詢 19 清理舊記錄
-- ============================================================================
