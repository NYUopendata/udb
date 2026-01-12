# -*- coding: utf-8 -*-
"""以表格化方式顯示備份/還原演練紀錄"""
import pyodbc
import pandas as pd
from tabulate import tabulate

SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'

# 連接資料庫
conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)

# 查詢還原記錄
query = """
SELECT 
    CONVERT(VARCHAR(10), rh.restore_date, 120) AS '演練日期',
    rh.destination_database_name AS '還原範圍',
    CASE 
        WHEN rh.destination_database_name LIKE '%HEIP%' THEN 'Tier 2 系統還原測試'
        ELSE 'Tier 1 系統還原測試'
    END AS '演練情境',
    CASE 
        WHEN rh.destination_database_name LIKE '%HEIP%' THEN '8 小時'
        ELSE '4 小時'
    END AS 'RTO目標',
    '需填寫' AS 'RTO實測',
    CASE 
        WHEN rh.destination_database_name LIKE '%HEIP%' THEN '4 小時'
        ELSE '1 小時'
    END AS 'RPO目標',
    CASE 
        WHEN DATEDIFF(HOUR, bs.backup_finish_date, rh.restore_date) > 0 
        THEN CAST(DATEDIFF(HOUR, bs.backup_finish_date, rh.restore_date) AS VARCHAR) + ' 小時 ' +
             CAST(DATEDIFF(MINUTE, bs.backup_finish_date, rh.restore_date) % 60 AS VARCHAR) + ' 分'
        ELSE CAST(DATEDIFF(MINUTE, bs.backup_finish_date, rh.restore_date) AS VARCHAR) + ' 分鐘'
    END AS 'RPO實測',
    CASE 
        WHEN DATEDIFF(HOUR, bs.backup_finish_date, rh.restore_date) <= 
             CASE WHEN rh.destination_database_name LIKE '%HEIP%' THEN 4 ELSE 1 END
        THEN '✓ 通過'
        ELSE '⚠ 超標'
    END AS '結果',
    '無' AS '問題與改善'
FROM msdb.dbo.restorehistory rh
LEFT JOIN msdb.dbo.backupset bs ON rh.backup_set_id = bs.backup_set_id
ORDER BY rh.restore_date DESC
"""

df = pd.read_sql(query, conn)
conn.close()

print()
print("╔" + "═" * 138 + "╗")
print("║" + " " * 48 + "備份/還原演練紀錄表（含 RTO/RPO）" + " " * 46 + "║")
print("╚" + "═" * 138 + "╝")
print()

if len(df) > 0:
    # 使用 tabulate 生成美觀的表格
    table = tabulate(df, headers='keys', tablefmt='grid', showindex=False, 
                     maxcolwidths=[12, 25, 20, 10, 10, 10, 12, 10, 15])
    print(table)
else:
    print("沒有找到還原記錄")

print()
print("=" * 140)
print("說明:")
print("  • Tier 1 系統 (IP): RTO 目標 4 小時 / RPO 目標 1 小時")
print("  • Tier 2 系統 (HEIP): RTO 目標 8 小時 / RPO 目標 4 小時")
print("  • RTO (實測) 需要手動填寫實際完成還原所需的時間")
print("  • RPO (實測) 已自動計算（備份完成時間到還原時間的差距）")
print("=" * 140)
