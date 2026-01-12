# -*- coding: utf-8 -*-
"""檢查資料庫中所有備份記錄"""
import pyodbc

SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'

conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)
cursor = conn.cursor()

# 總記錄數
cursor.execute('SELECT COUNT(*) FROM msdb.dbo.backupset')
total = cursor.fetchone()[0]
print(f'資料庫總備份記錄數: {total}')

# 資料庫數量
cursor.execute('SELECT COUNT(DISTINCT database_name) FROM msdb.dbo.backupset')
db_count = cursor.fetchone()[0]
print(f'備份過的資料庫數量: {db_count}')

# 各資料庫備份次數
cursor.execute('SELECT database_name, COUNT(*) as cnt FROM msdb.dbo.backupset GROUP BY database_name ORDER BY cnt DESC')
print('\n各資料庫備份次數:')
for row in cursor.fetchall():
    print(f'  {row[0]}: {row[1]} 筆')

# 最早和最晚的備份時間
cursor.execute('SELECT MIN(backup_start_date) as earliest, MAX(backup_finish_date) as latest FROM msdb.dbo.backupset')
row = cursor.fetchone()
print(f'\n備份記錄時間範圍:')
print(f'  最早: {row[0]}')
print(f'  最晚: {row[1]}')

conn.close()
