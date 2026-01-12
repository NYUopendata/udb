# -*- coding: utf-8 -*-
"""比對 F:\ (資料庫記錄) 和 \\140.125.243.83\Backup (實際檔案) 的差異"""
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

print("=" * 100)
print("F:\\ (資料庫記錄) vs \\\\140.125.243.83\\Backup (實際檔案) 比對分析")
print("=" * 100)
print()

# 1. 取得資料庫記錄 (F:\)
conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)

query = """
SELECT 
    bs.database_name AS '資料庫名稱',
    bmf.physical_device_name AS '備份路徑',
    bs.backup_finish_date AS '備份完成時間',
    CAST(bs.backup_size/1024/1024 AS DECIMAL(10,2)) AS '備份大小MB'
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
WHERE bmf.physical_device_name LIKE 'F:%'
ORDER BY bs.backup_finish_date DESC
"""

db_records = pd.read_sql(query, conn)
conn.close()

# 提取檔案名稱
db_records['檔案名稱'] = db_records['備份路徑'].apply(lambda x: os.path.basename(x))

print(f">>> 資料庫記錄 (F:\\): {len(db_records)} 筆")
print()

# 2. 取得網路路徑檔案
backup_path = Path(BACKUP_PATH)
files_data = []
for file in backup_path.glob('*.bak'):
    if file.is_file():
        stat = file.stat()
        files_data.append({
            '檔案名稱': file.name,
            '檔案大小MB': round(stat.st_size / 1024 / 1024, 2),
            '修改時間': datetime.fromtimestamp(stat.st_mtime)
        })

network_files = pd.DataFrame(files_data)
print(f">>> 網路路徑 (\\\\140.125.243.83\\Backup): {len(network_files)} 個 .bak 檔案")
print()

# 3. 找出共同的檔案名稱
db_filenames = set(db_records['檔案名稱'])
network_filenames = set(network_files['檔案名稱'])
common_files = db_filenames & network_filenames

print("=" * 100)
print(f"分析結果")
print("=" * 100)
print(f"F:\\ 有記錄的檔案: {len(db_filenames)} 個")
print(f"網路路徑實際檔案: {len(network_filenames)} 個")
print(f"檔案名稱相同: {len(common_files)} 個")
print()

# 4. 最近的資料庫記錄
print("=" * 100)
print("最近 5 筆資料庫記錄 (F:\\)")
print("=" * 100)
for idx, row in db_records.head(5).iterrows():
    filename = row['檔案名稱']
    in_network = "✓ 網路路徑也有" if filename in network_filenames else "✗ 網路路徑沒有"
    print(f"{in_network}")
    print(f"  檔案: {filename}")
    print(f"  資料庫: {row['資料庫名稱']}")
    print(f"  備份時間: {row['備份完成時間']}")
    print(f"  大小: {row['備份大小MB']:.2f} MB")
    print()

# 5. 只在網路路徑有的檔案（最近的）
print("=" * 100)
print("只在網路路徑有的檔案 (最近 10 個)")
print("=" * 100)
only_network = network_filenames - db_filenames
only_network_df = network_files[network_files['檔案名稱'].isin(only_network)].sort_values('修改時間', ascending=False).head(10)

for idx, row in only_network_df.iterrows():
    print(f"✗ {row['檔案名稱']}")
    print(f"   大小: {row['檔案大小MB']:.2f} MB")
    print(f"   修改時間: {row['修改時間']}")
    print()

print("=" * 100)
print("結論:")
print("資料庫中記錄的備份位置是 F:\\ (本機磁碟)")
print("\\\\140.125.243.83\\Backup 中的檔案可能是:")
print("  1. 手動複製的備份副本")
print("  2. 使用其他備份工具建立的")
print("  3. 舊版本的備份檔案存檔")
print("=" * 100)
