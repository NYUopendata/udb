# -*- coding: utf-8 -*-
"""檢查 msdb 資料庫是否有被清理的痕跡"""
import pyodbc
import pandas as pd

SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'

conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)

print("=" * 100)
print("備份歷史記錄分析")
print("=" * 100)
print()

# 1. 目前的記錄範圍
print("1. 目前保留的備份記錄:")
print("-" * 100)
query1 = """
SELECT 
    database_name AS '資料庫',
    COUNT(*) AS '記錄數',
    MIN(backup_start_date) AS '最早備份',
    MAX(backup_finish_date) AS '最晚備份',
    DATEDIFF(DAY, MIN(backup_start_date), GETDATE()) AS '最早記錄距今天數'
FROM msdb.dbo.backupset
GROUP BY database_name
ORDER BY MAX(backup_finish_date) DESC
"""
df1 = pd.read_sql(query1, conn)
print(df1.to_string(index=False))
print()

# 2. 還原記錄範圍
print("2. 還原記錄:")
print("-" * 100)
query2 = """
SELECT 
    destination_database_name AS '資料庫',
    COUNT(*) AS '記錄數',
    MIN(restore_date) AS '最早還原',
    MAX(restore_date) AS '最晚還原',
    DATEDIFF(DAY, MIN(restore_date), GETDATE()) AS '最早記錄距今天數'
FROM msdb.dbo.restorehistory
GROUP BY destination_database_name
ORDER BY MAX(restore_date) DESC
"""
df2 = pd.read_sql(query2, conn)
if len(df2) > 0:
    print(df2.to_string(index=False))
else:
    print("  無還原記錄")
print()

# 3. 檢查系統維護作業
print("3. 系統維護作業（可能包含清理歷史）:")
print("-" * 100)
query3 = """
SELECT 
    name AS '作業名稱',
    enabled AS '啟用',
    date_created AS '建立日期',
    date_modified AS '最後修改'
FROM msdb.dbo.sysjobs
WHERE name LIKE '%maintenance%' 
   OR name LIKE '%cleanup%' 
   OR name LIKE '%history%'
   OR name LIKE '%清理%'
   OR name LIKE '%維護%'
ORDER BY date_modified DESC
"""
df3 = pd.read_sql(query3, conn)
if len(df3) > 0:
    print(df3.to_string(index=False))
else:
    print("  未找到相關作業")
print()

# 4. 檢查最近作業執行歷史
print("4. 最近執行的維護作業:")
print("-" * 100)
query4 = """
SELECT TOP 20
    j.name AS '作業名稱',
    CONVERT(VARCHAR(10), CAST(CAST(h.run_date AS VARCHAR(8)) AS DATETIME), 120) AS '執行日期',
    CASE h.run_status
        WHEN 0 THEN '失敗'
        WHEN 1 THEN '成功'
        WHEN 2 THEN '重試'
        WHEN 3 THEN '取消'
        WHEN 4 THEN '進行中'
    END AS '狀態'
FROM msdb.dbo.sysjobs j
INNER JOIN msdb.dbo.sysjobhistory h ON j.job_id = h.job_id
WHERE j.name LIKE '%maintenance%' 
   OR j.name LIKE '%cleanup%' 
   OR j.name LIKE '%history%'
ORDER BY h.run_date DESC, h.run_time DESC
"""
df4 = pd.read_sql(query4, conn)
if len(df4) > 0:
    print(df4.to_string(index=False))
else:
    print("  未找到執行記錄")
print()

print("=" * 100)
print("結論:")
print(f"  目前 msdb 只保留了 {df1['最早記錄距今天數'].max()} 天內的備份記錄")
print("  這可能是因為:")
print("    1. SQL Server 預設的歷史清理政策（通常 30-90 天）")
print("    2. 維護計畫中設定的自動清理")
print("    3. 手動執行過 sp_delete_backuphistory")
print("=" * 100)

conn.close()
