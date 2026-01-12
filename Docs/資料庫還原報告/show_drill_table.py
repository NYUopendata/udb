# -*- coding: utf-8 -*-
"""查詢並顯示備份/還原演練紀錄表資訊"""
import pyodbc
import pandas as pd
from datetime import datetime

SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'

print("=" * 120)
print("備份/還原演練紀錄表（含 RTO/RPO）")
print("=" * 120)
print()

# 連接資料庫
conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)

# 查詢還原記錄
query = """
SELECT 
    rh.restore_date AS '還原時間',
    rh.destination_database_name AS '目標資料庫',
    rh.user_name AS '執行人員',
    bs.backup_start_date AS '備份開始時間',
    bs.backup_finish_date AS '備份完成時間',
    DATEDIFF(MINUTE, bs.backup_finish_date, rh.restore_date) AS '備份到還原分鐘數',
    DATEDIFF(HOUR, bs.backup_finish_date, rh.restore_date) AS '備份到還原小時數'
FROM msdb.dbo.restorehistory rh
LEFT JOIN msdb.dbo.backupset bs ON rh.backup_set_id = bs.backup_set_id
ORDER BY rh.restore_date DESC
"""

df = pd.read_sql(query, conn)
conn.close()

print(f"找到 {len(df)} 筆還原記錄\n")

# 生成表格資料
for idx, row in df.iterrows():
    print("=" * 120)
    print(f"【演練記錄 {idx + 1}】")
    print("=" * 120)
    
    restore_date = row['還原時間'].strftime('%Y-%m-%d %H:%M:%S')
    db_name = row['目標資料庫']
    
    # 判斷系統層級
    if 'HEIP' in db_name:
        tier = "Tier 2"
        rto_target = "8 小時"
        rpo_target = "4 小時"
        rpo_target_hours = 4
    else:
        tier = "Tier 1"
        rto_target = "4 小時"
        rpo_target = "1 小時"
        rpo_target_hours = 1
    
    # 計算實測 RPO
    rpo_actual_hours = row['備份到還原小時數'] if pd.notna(row['備份到還原小時數']) else 0
    rpo_actual_minutes = row['備份到還原分鐘數'] if pd.notna(row['備份到還原分鐘數']) else 0
    
    if rpo_actual_hours > 0:
        rpo_actual = f"{rpo_actual_hours} 小時 {rpo_actual_minutes % 60} 分鐘"
    else:
        rpo_actual = f"{rpo_actual_minutes} 分鐘"
    
    # 判斷結果
    if rpo_actual_hours <= rpo_target_hours:
        result = "✓ 通過"
        result_color = ""
        issues = "無"
    else:
        result = "⚠ 超過目標"
        result_color = "[警告]"
        issues = f"RPO 超過目標 {rpo_actual_hours - rpo_target_hours} 小時"
    
    print(f"演練日期:     {restore_date}")
    print(f"演練情境:     {tier} 系統資料庫還原測試")
    print(f"還原範圍:     {db_name}")
    print()
    print(f"RTO (目標):   {rto_target}")
    print(f"RTO (實測):   未記錄 (需手動填寫還原耗時)")
    print()
    print(f"RPO (目標):   {rpo_target}")
    print(f"RPO (實測):   {rpo_actual}")
    print()
    print(f"結果:         {result_color} {result}")
    print(f"問題與改善:   {issues}")
    print()
    
    if pd.notna(row['備份完成時間']):
        print(f"備份時間:     {row['備份完成時間'].strftime('%Y-%m-%d %H:%M:%S')}")
    print(f"執行人員:     {row['執行人員']}")
    print()

print("=" * 120)
print("RTO/RPO 目標說明:")
print("=" * 120)
print("Tier 1 系統 (IP_*_PRODUCTION):")
print("  - RTO 目標: 4 小時 (從故障到恢復服務的最大時間)")
print("  - RPO 目標: 1 小時 (可接受的最大資料遺失時間)")
print()
print("Tier 2 系統 (HEIP_*_PRODUCTION):")
print("  - RTO 目標: 8 小時")
print("  - RPO 目標: 4 小時")
print()
print("備註:")
print("  1. RTO (實測) 需要記錄實際完成還原所需的時間")
print("  2. RPO (實測) 已根據備份完成時間到還原時間自動計算")
print("  3. 建議每季至少進行一次完整的還原演練")
print("=" * 120)
