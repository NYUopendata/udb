# -*- coding: utf-8 -*-
"""停用 SQL Server 備份歷史自動清理作業"""
import pyodbc

SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'

conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)
cursor = conn.cursor()

print("=" * 100)
print("停用備份歷史自動清理作業")
print("=" * 100)
print()

# 1. 檢查作業目前狀態
print("1. 檢查作業目前狀態:")
print("-" * 100)
cursor.execute("""
SELECT 
    name AS '作業名稱',
    enabled AS '啟用狀態',
    description AS '說明'
FROM msdb.dbo.sysjobs
WHERE name = 'syspolicy_purge_history'
""")
row = cursor.fetchone()
if row:
    print(f"作業名稱: {row[0]}")
    print(f"目前狀態: {'啟用' if row[1] == 1 else '停用'}")
    print(f"說明: {row[2]}")
else:
    print("未找到該作業")
    conn.close()
    exit()
print()

# 2. 停用作業
print("2. 正在停用作業...")
print("-" * 100)
try:
    cursor.execute("""
    EXEC msdb.dbo.sp_update_job 
        @job_name = N'syspolicy_purge_history',
        @enabled = 0
    """)
    conn.commit()
    print("✓ 作業已成功停用")
except Exception as e:
    print(f"✗ 停用失敗: {str(e)}")
    conn.rollback()
print()

# 3. 確認停用狀態
print("3. 確認停用後狀態:")
print("-" * 100)
cursor.execute("""
SELECT 
    name AS '作業名稱',
    enabled AS '啟用狀態',
    date_modified AS '修改時間'
FROM msdb.dbo.sysjobs
WHERE name = 'syspolicy_purge_history'
""")
row = cursor.fetchone()
if row:
    print(f"作業名稱: {row[0]}")
    print(f"目前狀態: {'啟用' if row[1] == 1 else '停用'}")
    print(f"修改時間: {row[2]}")
else:
    print("未找到該作業")
print()

print("=" * 100)
print("重要提醒:")
print("  1. 停用自動清理後，msdb 資料庫會持續累積歷史記錄")
print("  2. 可能會增加 msdb 資料庫的大小")
print("  3. 建議定期監控 msdb 資料庫的空間使用")
print("  4. 如需恢復自動清理，執行:")
print("     EXEC msdb.dbo.sp_update_job @job_name = 'syspolicy_purge_history', @enabled = 1")
print("=" * 100)

conn.close()
