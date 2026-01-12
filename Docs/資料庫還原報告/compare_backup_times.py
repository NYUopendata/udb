# -*- coding: utf-8 -*-
"""比對資料庫記錄時間與實際檔案時間"""
import pyodbc
import pandas as pd
from pathlib import Path
from datetime import datetime
import os

SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'
BACKUP_PATH = r'\\140.125.243.83\Backup'

print("=" * 120)
print("資料庫記錄時間 vs 實際檔案時間 比對")
print("=" * 120)
print()

# 1. 取得資料庫記錄
conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)

query = """
SELECT 
    bs.database_name AS '資料庫名稱',
    bmf.physical_device_name AS '備份路徑',
    bs.backup_start_date AS '備份開始時間',
    bs.backup_finish_date AS '備份完成時間',
    CAST(bs.backup_size/1024/1024 AS DECIMAL(10,2)) AS '備份大小MB'
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE bmf.physical_device_name LIKE 'F:%'
ORDER BY bs.backup_finish_date DESC
"""

db_records = pd.read_sql(query, conn)
conn.close()

db_records['檔案名稱'] = db_records['備份路徑'].apply(lambda x: os.path.basename(x))

# 2. 取得網路路徑檔案
backup_path = Path(BACKUP_PATH)
files_data = []
for file in backup_path.glob('*.bak'):
    if file.is_file():
        stat = file.stat()
        files_data.append({
            '檔案名稱': file.name,
            '檔案大小MB': round(stat.st_size / 1024 / 1024, 2),
            '檔案修改時間': datetime.fromtimestamp(stat.st_mtime),
            '檔案建立時間': datetime.fromtimestamp(stat.st_ctime)
        })

network_files = pd.DataFrame(files_data)

# 3. 合併比對
merged = db_records.merge(network_files, on='檔案名稱', how='inner')

print(f"找到 {len(merged)} 個檔名相同的檔案，進行時間比對:")
print("=" * 120)
print()

for idx, row in merged.iterrows():
    db_time = row['備份完成時間']
    file_time = row['檔案修改時間']
    
    # 計算時間差（秒）
    time_diff = abs((file_time - db_time).total_seconds())
    time_diff_minutes = time_diff / 60
    
    # 判斷是否匹配（允許5分鐘誤差）
    match_status = "✓ 時間吻合" if time_diff < 300 else f"⚠ 時間差 {time_diff_minutes:.1f} 分鐘"
    
    print(f"{'='*120}")
    print(f"檔案: {row['檔案名稱']}")
    print(f"資料庫: {row['資料庫名稱']}")
    print(f"")
    print(f"  資料庫記錄:")
    print(f"    備份開始: {row['備份開始時間']}")
    print(f"    備份完成: {row['備份完成時間']}")
    print(f"    記錄大小: {row['備份大小MB']:.2f} MB")
    print(f"")
    print(f"  實際檔案:")
    print(f"    修改時間: {row['檔案修改時間']}")
    print(f"    檔案大小: {row['檔案大小MB']:.2f} MB")
    print(f"")
    print(f"  {match_status}")
    
    # 大小比對
    size_diff_percent = abs(row['備份大小MB'] - row['檔案大小MB']) / row['備份大小MB'] * 100
    if size_diff_percent < 1:
        print(f"  ✓ 大小吻合 (誤差 {size_diff_percent:.2f}%)")
    else:
        print(f"  ⚠ 大小差異 {size_diff_percent:.2f}%")
    print()

print("=" * 120)
print("統計:")
print(f"  檔名相同: {len(merged)} 個")
time_matched = sum(abs((row['檔案修改時間'] - row['備份完成時間']).total_seconds()) < 300 for idx, row in merged.iterrows())
print(f"  時間吻合 (±5分鐘): {time_matched} 個")
print(f"  時間不符: {len(merged) - time_matched} 個")
print("=" * 120)
