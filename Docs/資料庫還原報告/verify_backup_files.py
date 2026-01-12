# -*- coding: utf-8 -*-
"""
備份檔案與資料庫記錄比對工具
比對 \\140.125.243.83\Backup 路徑下的實際檔案與資料庫記錄是否一致
"""

import pyodbc
import pandas as pd
from pathlib import Path
from datetime import datetime
import os

# 資料庫連線設定
SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'

# 備份檔案路徑
BACKUP_PATH = r'\\140.125.243.83\Backup'

def get_database_backup_records():
    """從資料庫取得備份記錄"""
    conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
    conn = pyodbc.connect(conn_str)
    
    query = """
    SELECT 
        bs.database_name AS '資料庫名稱',
        bmf.physical_device_name AS '備份檔案路徑',
        bs.backup_finish_date AS '備份完成時間',
        CAST(bs.backup_size/1024/1024 AS DECIMAL(10,2)) AS '備份大小MB',
        bs.type AS '類型代碼',
        CASE bs.type
            WHEN 'D' THEN '完整備份'
            WHEN 'I' THEN '差異備份'
            WHEN 'L' THEN '交易記錄備份'
            ELSE '其他'
        END AS '備份類型'
    FROM msdb.dbo.backupset bs
    INNER JOIN msdb.dbo.backupmediafamily bmf ON bs.media_set_id = bmf.media_set_id
    WHERE bmf.physical_device_name LIKE '%140.125.243.83%'
    ORDER BY bs.backup_finish_date DESC
    """
    
    df = pd.read_sql(query, conn)
    conn.close()
    
    # 從完整路徑中提取檔案名稱
    df['檔案名稱'] = df['備份檔案路徑'].apply(lambda x: os.path.basename(x))
    
    return df

def get_actual_backup_files():
    """取得實際的備份檔案清單"""
    backup_path = Path(BACKUP_PATH)
    
    files_data = []
    for file in backup_path.glob('*'):
        if file.is_file():
            stat = file.stat()
            files_data.append({
                '檔案名稱': file.name,
                '檔案大小Bytes': stat.st_size,
                '檔案大小MB': round(stat.st_size / 1024 / 1024, 2),
                '建立時間': datetime.fromtimestamp(stat.st_ctime),
                '修改時間': datetime.fromtimestamp(stat.st_mtime)
            })
    
    return pd.DataFrame(files_data)

def compare_backups():
    """比對資料庫記錄與實際檔案"""
    print("=" * 80)
    print("備份檔案與資料庫記錄比對分析")
    print(f"執行時間: {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}")
    print("=" * 80)
    print()
    
    # 1. 取得資料庫記錄
    print(">>> 正在讀取資料庫備份記錄...")
    db_records = get_database_backup_records()
    print(f"    資料庫記錄數: {len(db_records)} 筆")
    print()
    
    # 2. 取得實際檔案
    print(">>> 正在讀取實際備份檔案...")
    actual_files = get_actual_backup_files()
    print(f"    實際檔案數: {len(actual_files)} 筆")
    print()
    
    # 3. 比對分析
    print("=" * 80)
    print("比對結果分析")
    print("=" * 80)
    print()
    
    # 3.1 資料庫有記錄但檔案不存在
    db_filenames = set(db_records['檔案名稱'].unique())
    actual_filenames = set(actual_files['檔案名稱'].unique())
    
    missing_files = db_filenames - actual_filenames
    print(f"【1】資料庫有記錄但實際檔案不存在: {len(missing_files)} 筆")
    if missing_files:
        print("-" * 80)
        for filename in sorted(missing_files):
            record = db_records[db_records['檔案名稱'] == filename].iloc[0]
            print(f"  檔案: {filename}")
            print(f"    資料庫: {record['資料庫名稱']}")
            print(f"    備份時間: {record['備份完成時間']}")
            print(f"    類型: {record['備份類型']}")
            print()
    else:
        print("  ✓ 資料庫記錄的所有檔案都存在")
    print()
    
    # 3.2 檔案存在但資料庫無記錄
    extra_files = actual_filenames - db_filenames
    print(f"【2】實際檔案存在但資料庫無記錄: {len(extra_files)} 筆")
    if extra_files:
        print("-" * 80)
        for filename in sorted(extra_files):
            file_info = actual_files[actual_files['檔案名稱'] == filename].iloc[0]
            print(f"  檔案: {filename}")
            print(f"    大小: {file_info['檔案大小MB']:.2f} MB")
            print(f"    修改時間: {file_info['修改時間']}")
            print()
    else:
        print("  ✓ 所有實際檔案都有資料庫記錄")
    print()
    
    # 3.3 檔案大小比對（對於兩邊都有的檔案）
    common_files = db_filenames & actual_filenames
    print(f"【3】檔案大小比對（共同檔案）: {len(common_files)} 筆")
    print("-" * 80)
    
    size_mismatches = []
    for filename in sorted(common_files):
        db_size = db_records[db_records['檔案名稱'] == filename]['備份大小MB'].iloc[0]
        actual_size = actual_files[actual_files['檔案名稱'] == filename]['檔案大小MB'].iloc[0]
        
        # 容忍 1% 的誤差（因為單位換算可能有小數點誤差）
        diff_percent = abs(db_size - actual_size) / db_size * 100 if db_size > 0 else 0
        
        if diff_percent > 1:
            size_mismatches.append({
                '檔案名稱': filename,
                '資料庫大小MB': db_size,
                '實際大小MB': actual_size,
                '差異百分比': round(diff_percent, 2)
            })
    
    if size_mismatches:
        print(f"  ⚠ 發現 {len(size_mismatches)} 個檔案大小不符:")
        for mismatch in size_mismatches:
            print(f"\n  檔案: {mismatch['檔案名稱']}")
            print(f"    資料庫記錄: {mismatch['資料庫大小MB']:.2f} MB")
            print(f"    實際大小: {mismatch['實際大小MB']:.2f} MB")
            print(f"    差異: {mismatch['差異百分比']:.2f}%")
    else:
        print("  ✓ 所有共同檔案的大小都符合（誤差 < 1%）")
    print()
    
    # 4. 統計摘要
    print("=" * 80)
    print("統計摘要")
    print("=" * 80)
    print(f"資料庫記錄總數: {len(db_records)} 筆")
    print(f"資料庫記錄檔案數: {len(db_filenames)} 個")
    print(f"實際檔案數: {len(actual_filenames)} 個")
    print(f"完全匹配: {len(common_files)} 個")
    print(f"僅資料庫有: {len(missing_files)} 個")
    print(f"僅檔案系統有: {len(extra_files)} 個")
    print(f"大小不符: {len(size_mismatches)} 個")
    print()
    
    # 5. 最近的備份檔案
    print("=" * 80)
    print("最近 10 個備份檔案")
    print("=" * 80)
    recent_files = actual_files.nlargest(10, '修改時間')
    for idx, row in recent_files.iterrows():
        status = "✓" if row['檔案名稱'] in db_filenames else "✗"
        print(f"{status} {row['檔案名稱']}")
        print(f"   大小: {row['檔案大小MB']:.2f} MB")
        print(f"   修改時間: {row['修改時間']}")
        print()
    
    # 6. 資料庫備份類型統計
    if len(db_records) > 0:
        print("=" * 80)
        print("資料庫備份類型統計")
        print("=" * 80)
        backup_stats = db_records.groupby(['資料庫名稱', '備份類型']).size().reset_index(name='次數')
        for db_name in backup_stats['資料庫名稱'].unique():
            print(f"\n{db_name}:")
            db_stats = backup_stats[backup_stats['資料庫名稱'] == db_name]
            for _, row in db_stats.iterrows():
                print(f"  {row['備份類型']}: {row['次數']} 次")
    
    print()
    print("=" * 80)
    print("比對完成")
    print("=" * 80)

if __name__ == '__main__':
    try:
        compare_backups()
    except Exception as e:
        print(f"錯誤: {str(e)}")
        import traceback
        traceback.print_exc()
