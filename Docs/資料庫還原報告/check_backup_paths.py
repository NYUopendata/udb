# -*- coding: utf-8 -*-
"""檢查資料庫中記錄的所有備份路徑"""
import pyodbc
import pandas as pd

SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'

conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)

# 查詢所有不同的備份路徑
query = """
SELECT DISTINCT 
    LEFT(bmf.physical_device_name, 50) AS '備份路徑前50字',
    COUNT(*) AS '記錄數'
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
GROUP BY LEFT(bmf.physical_device_name, 50)
ORDER BY COUNT(*) DESC
"""

print("=" * 100)
print("資料庫中記錄的備份路徑統計")
print("=" * 100)
df = pd.read_sql(query, conn)
print(df.to_string(index=False))

# 查詢完整路徑範例
print("\n" + "=" * 100)
print("完整備份路徑範例（最近5筆）")
print("=" * 100)
query2 = """
SELECT TOP 5
    bmf.physical_device_name AS '完整備份路徑',
    bs.database_name AS '資料庫',
    bs.backup_finish_date AS '備份時間'
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
ORDER BY bs.backup_finish_date DESC
"""
df2 = pd.read_sql(query2, conn)
print(df2.to_string(index=False))

conn.close()
