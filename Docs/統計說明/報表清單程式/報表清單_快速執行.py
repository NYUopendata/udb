"""
114 年度報表清單快速更新工具

功能：從資料庫查詢報表資訊，自動更新到 114 年度所有 JSON 檔案
用途：在生成 JSON 後執行，為每個檔案加入 report_id 和 report_name
執行：python 報表清單_快速執行.py

詳細說明請參考：Docs/統計說明JSON管理完整指南.md
"""

import pyodbc
import json
from pathlib import Path
from typing import Dict, List, Optional

# 資料庫連線設定 (使用剛才測試成功的設定)
DB_CONFIG = {
    'server': '140.125.243.100',
    'database': 'IP_114_PRODUCTION',
    'driver': '{ODBC Driver 17 for SQL Server}',
    'username': 'loyc',
    'password': 'qwer%TGB'
}

# JSON 檔案根目錄
JSON_ROOT_DIR = r'c:\code\udb\slnOpenInfo\Static\udata\json\114'

# 報表群組 KEY (114 年度包含 4 個群組)
REPORT_GROUP_KEYS = [
    '00001454CF77',  # 學生類 (4筆)
    '00001454CF78',  # 教職類 (20筆)
    '00001454CF7C',  # 研究類 (7筆)
    '00001454CF7E',  # 財務類 (5筆)
]

# 資料庫表名
REPORT_TABLE = 'SBR_REPORT_DISPLAY'


def get_db_connection():
    """建立資料庫連線"""
    conn_str = (
        f"DRIVER={DB_CONFIG['driver']};"
        f"SERVER={DB_CONFIG['server']};"
        f"DATABASE={DB_CONFIG['database']};"
        f"UID={DB_CONFIG['username']};"
        f"PWD={DB_CONFIG['password']};"
    )
    return pyodbc.connect(conn_str)


def fetch_report_list() -> List[Dict[str, str]]:
    """從資料庫查詢報表清單"""
    query = f"""
        SELECT REPORT_ID, REPORT_NAME
        FROM [dbo].[{REPORT_TABLE}]
        WHERE REPORT_GROUP_KEY IN ({','.join('?' * len(REPORT_GROUP_KEYS))})
        ORDER BY REPORT_ID
    """
    
    try:
        conn = get_db_connection()
        cursor = conn.cursor()
        cursor.execute(query, REPORT_GROUP_KEYS)
        
        reports = []
        for row in cursor.fetchall():
            reports.append({
                'report_id': row.REPORT_ID,
                'report_name': row.REPORT_NAME
            })
        
        conn.close()
        print(f"✅ 成功查詢到 {len(reports)} 筆報表資料")
        return reports
    
    except Exception as e:
        print(f"❌ 資料庫查詢錯誤: {e}")
        return []


def find_json_file(report_id: str) -> Optional[Path]:
    """根據 REPORT_ID 尋找對應的 JSON 檔案"""
    json_root = Path(JSON_ROOT_DIR)
    
    for category_dir in json_root.iterdir():
        if category_dir.is_dir():
            json_file = category_dir / f"{report_id}.json"
            if json_file.exists():
                return json_file
    
    return None


def update_json_file(json_path: Path, report_id: str, report_name: str) -> bool:
    """更新 JSON 檔案，加入 report_id 和 report_name"""
    try:
        # 讀取現有 JSON (支援 UTF-8 with BOM)
        with open(json_path, 'r', encoding='utf-8-sig') as f:
            data = json.load(f)
        
        # 檢查是否已存在且資料相同
        if 'report_id' in data and data['report_id'] == report_id and \
           'report_name' in data and data['report_name'] == report_name:
            print(f"  ℹ️  {json_path.name} - 資料已是最新，跳過")
            return True
        
        # 建立新的 JSON 結構（將 report_id 和 report_name 放在最前面）
        new_data = {
            'report_id': report_id,
            'report_name': report_name
        }
        
        # 加入其他原有欄位
        for key, value in data.items():
            if key not in ['report_id', 'report_name']:
                new_data[key] = value
        
        # 寫回檔案 (不使用 BOM)
        with open(json_path, 'w', encoding='utf-8') as f:
            json.dump(new_data, f, ensure_ascii=False, indent=4)
        
        action = "覆寫" if 'report_id' in data else "新增"
        print(f"  ✅ {json_path.name} - {action}成功")
        return True
    
    except Exception as e:
        print(f"  ❌ {json_path.name} - 更新失敗: {e}")
        return False


def main():
    """主程式"""
    print("=" * 60)
    print("報表清單更新程式 (快速執行版)")
    print("=" * 60)
    print()
    
    # 1. 查詢資料庫
    print("📊 正在查詢資料庫...")
    reports = fetch_report_list()
    
    if not reports:
        print("⚠️  未查詢到任何報表資料，程式結束")
        return
    
    print()
    
    # 2. 更新 JSON 檔案
    print("📝 正在更新 JSON 檔案...")
    print()
    
    success_count = 0
    skip_count = 0
    not_found_count = 0
    fail_count = 0
    
    for report in reports:
        report_id = report['report_id']
        report_name = report['report_name']
        
        # 尋找對應的 JSON 檔案
        json_path = find_json_file(report_id)
        
        if json_path:
            # 讀取檔案檢查是否需要更新
            try:
                with open(json_path, 'r', encoding='utf-8-sig') as f:
                    data = json.load(f)
                    if 'report_id' in data and data['report_id'] == report_id and \
                       'report_name' in data and data['report_name'] == report_name:
                        skip_count += 1
                        continue
            except:
                pass
            
            if update_json_file(json_path, report_id, report_name):
                success_count += 1
            else:
                fail_count += 1
        else:
            not_found_count += 1
    
    # 3. 顯示結果摘要
    print()
    print("=" * 60)
    print("📊 執行結果摘要")
    print("=" * 60)
    print(f"查詢報表總數: {len(reports)}")
    print(f"✅ 更新成功: {success_count}")
    print(f"ℹ️  資料已最新 (跳過): {skip_count}")
    print(f"⚠️  找不到檔案 (114年度未收錄): {not_found_count}")
    print(f"❌ 更新失敗: {fail_count}")
    print()
    
    if success_count > 0:
        print("✨ 已成功更新所有 114 年度的 JSON 檔案！")
        print()


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\n\n⚠️  使用者中斷程式")
    except Exception as e:
        print(f"\n\n❌ 程式執行錯誤: {e}")
        import traceback
        traceback.print_exc()
