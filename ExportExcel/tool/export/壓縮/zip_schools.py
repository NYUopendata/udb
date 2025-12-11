"""
壓縮學校資料夾工具
將匯出的學校資料夾壓縮成以學校名稱命名的 ZIP 檔案
"""
import os
import sys
import zipfile
from datetime import datetime
from pathlib import Path
import re

# 設定 stdout 編碼為 UTF-8
if sys.platform == 'win32':
    import codecs
    sys.stdout = codecs.getwriter('utf-8')(sys.stdout.buffer, 'strict')
    sys.stderr = codecs.getwriter('utf-8')(sys.stderr.buffer, 'strict')

sys.path.append(os.path.join(os.path.dirname(__file__), '..'))

from db_service import DatabaseConnection, DatabaseConfig
from dotenv import load_dotenv

# 載入環境變數
env_path = os.path.join(os.path.dirname(__file__), '..', 'config', 'config.env')
load_dotenv(env_path)

# 設定資料庫連線
ip_config = DatabaseConfig(
    server=os.getenv('DATABASE_SERVER'),
    database=os.getenv('IP_DATABASE'),
    username=os.getenv('DATABASE_USERNAME'),
    password=os.getenv('DATABASE_PASSWORD')
)

def get_school_list():
    """取得學校清單 (學校代碼、學校名稱)"""
    # 不使用資料庫查詢，改為從資料夾名稱解析
    # 因為資料夾已經包含學校代碼和名稱
    return None

def create_zip_file(source_folder, zip_file_path, school_name):
    """
    將資料夾壓縮成 ZIP 檔案
    
    Args:
        source_folder: 來源資料夾路徑
        zip_file_path: ZIP 檔案輸出路徑
        school_name: 學校名稱 (用於顯示進度)
    """
    if not os.path.exists(source_folder):
        print(f"⚠️  資料夾不存在: {source_folder}")
        return False
    
    try:
        # 計算資料夾中的檔案數量
        file_count = sum([len(files) for _, _, files in os.walk(source_folder)])
        
        if file_count == 0:
            print(f"⚠️  資料夾為空: {school_name}")
            return False
        
        print(f"📦 壓縮 {school_name} ({file_count} 個檔案)...")
        
        # 建立 ZIP 檔案
        with zipfile.ZipFile(zip_file_path, 'w', zipfile.ZIP_DEFLATED) as zipf:
            # 遍歷資料夾中的所有檔案
            for root, dirs, files in os.walk(source_folder):
                for file in files:
                    file_path = os.path.join(root, file)
                    # 計算相對路徑（在 ZIP 中的路徑）
                    arcname = os.path.relpath(file_path, os.path.dirname(source_folder))
                    zipf.write(file_path, arcname)
        
        # 取得壓縮後的檔案大小
        zip_size_mb = os.path.getsize(zip_file_path) / (1024 * 1024)
        print(f"✅ 完成: {school_name} ({zip_size_mb:.2f} MB)")
        return True
        
    except Exception as e:
        print(f"❌ 壓縮失敗: {school_name}")
        print(f"   錯誤訊息: {str(e)}")
        return False

def zip_all_schools(source_base_path, version=None):
    """
    壓縮所有學校的資料夾
    
    Args:
        source_base_path: 來源基礎路徑（不含版本號）
        version: 版本號 (如 v13)，如果不指定則自動偵測最新版本
    """
    print("\n" + "="*80)
    print("學校資料夾壓縮工具")
    print("="*80)
    
    # 如果沒有指定版本，自動偵測最新版本
    if not version:
        max_version = 0
        if os.path.exists(source_base_path):
            for item in os.listdir(source_base_path):
                if item.startswith('v') and item[1:].isdigit():
                    version_num = int(item[1:])
                    max_version = max(max_version, version_num)
        
        if max_version == 0:
            print("❌ 找不到任何版本資料夾")
            return
        
        version = f"v{max_version}"
    
    # 完整的來源路徑
    source_path = os.path.join(source_base_path, version)
    
    if not os.path.exists(source_path):
        print(f"❌ 來源路徑不存在: {source_path}")
        return
    
    print(f"📂 來源路徑: {source_path}")
    print(f"📌 版本號: {version}")
    
    # 建立 ZIP 輸出目錄
    zip_output_template = os.getenv('ZIP_OUTPUT_PATH', '')
    now = datetime.now()
    zip_output_path = zip_output_template.replace('{yyyyMMdd}', now.strftime('%Y%m%d')).replace('{v1}', version)
    
    if not zip_output_path:
        # 如果環境變數未設定，使用預設路徑
        zip_output_path = os.path.join(source_path, 'Zip')
    
    os.makedirs(zip_output_path, exist_ok=True)
    print(f"📁 壓縮輸出路徑: {zip_output_path}")
    
    # 不再使用資料庫查詢，直接從資料夾解析
    # 取得學校清單
    # print("\n📋 查詢學校清單...")
    # schools = get_school_list()
    # print(f"找到 {len(schools)} 所學校")
    
    # 建立學校代碼到名稱的對應表
    # school_map = {school['UNIVERSITY_ID']: school['UNIVERSITY_NAME'] for school in schools}
    school_map = {}  # 不使用資料庫對應表，直接使用資料夾名稱
    
    # 統計
    success_count = 0
    fail_count = 0
    skip_count = 0
    
    print("\n" + "="*80)
    print("開始壓縮...")
    print("="*80 + "\n")
    
    start_time = datetime.now()
    
    # 遍歷來源路徑中的資料夾
    if not os.path.exists(source_path):
        print(f"❌ 路徑不存在: {source_path}")
        return
    
    folders = [f for f in os.listdir(source_path) if os.path.isdir(os.path.join(source_path, f))]
    
    for i, folder_name in enumerate(folders, 1):
        # 特殊處理 AllReports 資料夾
        if folder_name == 'AllReports':
            print(f"[{i}/{len(folders)}] 處理: AllReports - 所有報表")
            source_folder = os.path.join(source_path, folder_name)
            zip_filename = f"AllReports.zip"
            zip_file_path = os.path.join(zip_output_path, zip_filename)
            
            if create_zip_file(source_folder, zip_file_path, "AllReports"):
                success_count += 1
            else:
                fail_count += 1
            print()
            continue
        
        # 跳過 Zip 資料夾本身
        if folder_name == 'Zip':
            print(f"[{i}/{len(folders)}] ⚠️  跳過: Zip (輸出目錄)")
            skip_count += 1
            continue
        
        # 解析資料夾名稱 (格式: 0001-學校名稱 或 1R02-學校名稱)
        match = re.match(r'([0-9A-Z]{4})-(.+)', folder_name)
        
        if not match:
            print(f"[{i}/{len(folders)}] ⚠️  跳過非標準格式資料夾: {folder_name}")
            skip_count += 1
            continue
        
        school_id = match.group(1)
        folder_school_name = match.group(2)
        
        # 直接使用資料夾名稱，不再從資料庫查詢
        school_name = folder_school_name
        
        # 來源資料夾路徑
        source_folder = os.path.join(source_path, folder_name)
        
        # ZIP 檔案名稱（只使用學校名稱，不包含代碼）
        zip_filename = f"{school_name}.zip"
        zip_file_path = os.path.join(zip_output_path, zip_filename)
        
        print(f"[{i}/{len(folders)}] 處理: {school_id} - {school_name}")
        
        # 壓縮
        if create_zip_file(source_folder, zip_file_path, school_name):
            success_count += 1
        else:
            fail_count += 1
        
        print()  # 空行分隔
    
    elapsed_time = datetime.now() - start_time
    
    # 顯示統計
    print("="*80)
    print("壓縮完成統計")
    print("="*80)
    print(f"總資料夾數: {len(folders)}")
    print(f"✅ 成功壓縮: {success_count}")
    print(f"❌ 失敗: {fail_count}")
    print(f"⚠️  跳過: {skip_count}")
    print(f"⏱️  總耗時: {elapsed_time}")
    print(f"📁 輸出目錄: {zip_output_path}")
    print("="*80)

def main():
    """主程式"""
    # 從命令列取得參數
    if len(sys.argv) > 1:
        # 如果有提供完整路徑
        source_path = sys.argv[1]
        version = sys.argv[2] if len(sys.argv) > 2 else None
        
        # 如果路徑包含版本號，分離出來
        if version is None:
            path_parts = source_path.split(os.sep)
            for part in reversed(path_parts):
                if part.startswith('v') and part[1:].isdigit():
                    version = part
                    source_path = source_path.replace(os.sep + version, '')
                    break
        
        zip_all_schools(source_path, version)
    else:
        # 使用預設路徑（從環境變數讀取）
        export_path_template = os.getenv('EXPORT_BASE_PATH', '')
        now = datetime.now()
        export_path = export_path_template.replace('{yyyyMMdd}', now.strftime('%Y%m%d'))
        
        # 移除路徑中的 {v1} 佔位符
        if '{v1}' in export_path:
            export_path = export_path.split('{v1}')[0].rstrip(os.sep)
        
        zip_all_schools(export_path)

if __name__ == '__main__':
    main()
