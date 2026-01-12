# -*- coding: utf-8 -*-
"""檢查 SQL Server 備份歷史保留設定"""
import pyodbc

SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'

conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)
cursor = conn.cursor()

print("=" * 100)
print("SQL Server 備份歷史保留設定檢查")
print("=" * 100)
print()

# 1. 檢查 sp_delete_backuphistory 的執行記錄
print("1. 檢查最近的歷史清理作業:")
print("-" * 100)
cursor.execute("""
SELECT TOP 10
    job_name = j.name,
    run_date = CONVERT(VARCHAR(10), 
        CAST(CAST(h.run_date AS VARCHAR(8)) AS DATETIME), 120),
    run_time = STUFF(STUFF(RIGHT('000000' + CAST(h.run_time AS VARCHAR(6)), 6), 5, 0, ':'), 3, 0, ':'),
    run_status = CASE h.run_status
        WHEN 0 THEN '失敗'
        WHEN 1 THEN '成功'
        WHEN 2 THEN '重試'
        WHEN 3 THEN '取消'
        WHEN 4 THEN '進行中'
    END,
    message = h.message
FROM msdb.dbo.sysjobs j
INNER JOIN msdb.dbo.sysjobhistory h ON j.job_id = h.job_id
WHERE j.name LIKE '%backup%history%' OR j.name LIKE '%清理%'
ORDER BY h.run_date DESC, h.run_time DESC
""")
rows = cursor.fetchall()
if rows:
    for row in rows:
        print(f"作業: {row[0]}")
        print(f"  執行日期: {row[1]} {row[2]}")
        print(f"  狀態: {row[3]}")
        print(f"  訊息: {row[4][:100] if row[4] else 'N/A'}")
        print()
else:
    print("  未找到相關的清理作業記錄")
print()

# 2. 檢查系統設定的保留天數
print("2. 檢查備份歷史保留設定:")
print("-" * 100)
cursor.execute("""
EXEC sp_configure 'show advanced options', 1;
RECONFIGURE;
""")
cursor.execute("""
SELECT 
    name,
    value_in_use as '目前值',
    description as '說明'
FROM sys.configurations
WHERE name LIKE '%backup%' OR name LIKE '%history%'
""")
config_rows = cursor.fetchall()
if config_rows:
    for row in config_rows:
        print(f"設定: {row[0]}")
        print(f"  值: {row[1]}")
        print(f"  說明: {row[2]}")
        print()
else:
    print("  未找到相關設定")
print()

# 3. 檢查維護計畫
print("3. 檢查維護計畫中的歷史清理設定:")
print("-" * 100)
cursor.execute("""
SELECT 
    p.name AS '維護計畫名稱',
    s.subplan_name AS '子計畫名稱',
    j.name AS '作業名稱',
    j.enabled AS '是否啟用',
    j.date_created AS '建立日期',
    j.date_modified AS '修改日期'
FROM msdb.dbo.sysmaintplan_plans p
LEFT JOIN msdb.dbo.sysmaintplan_subplans s ON p.id = s.plan_id
LEFT JOIN msdb.dbo.sysmaintplan_log l ON s.subplan_id = l.subplan_id
LEFT JOIN msdb.dbo.sysjobs j ON s.job_id = j.job_id
ORDER BY j.date_modified DESC
""")
maint_rows = cursor.fetchall()
if maint_rows:
    for row in maint_rows:
        print(f"計畫: {row[0]}")
        print(f"  子計畫: {row[1]}")
        print(f"  作業: {row[2]}")
        print(f"  啟用: {'是' if row[3] == 1 else '否'}")
        print(f"  最後修改: {row[5]}")
        print()
else:
    print("  未找到維護計畫")
print()

# 4. 檢查被刪除的記錄範圍
print("4. 目前資料庫中的記錄範圍:")
print("-" * 100)
cursor.execute("""
SELECT 
    '備份記錄' AS '類型',
    COUNT(*) AS '記錄數',
    MIN(backup_start_date) AS '最早時間',
    MAX(backup_finish_date) AS '最晚時間'
FROM msdb.dbo.backupset
UNION ALL
SELECT 
    '還原記錄' AS '類型',
    COUNT(*) AS '記錄數',
    MIN(restore_date) AS '最早時間',
    MAX(restore_date) AS '最晚時間'
FROM msdb.dbo.restorehistory
""")
for row in cursor.fetchall():
    print(f"{row[0]}: {row[1]} 筆, 範圍: {row[2]} ~ {row[3]}")

print()
print("=" * 100)
print("建議:")
print("  如果要保留更長時間的備份歷史，可以調整 SQL Agent 作業的清理設定")
print("  預設保留時間通常是 30-90 天")
print("=" * 100)

conn.close()
