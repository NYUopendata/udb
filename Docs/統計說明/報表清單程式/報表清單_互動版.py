"""
報表清單更新工具 - 互動式版本

功能：引導使用者輸入 SQL Server 連線資訊，測試連線後執行更新
用途：首次使用、測試連線、或連線設定變更時使用
執行：python 報表清單_互動版.py

使用場景：
- 首次設定資料庫連線
- SQL Server 位址或帳密變更
- 測試不同資料庫環境
- 連線問題排查

詳細說明請參考：Docs/統計說明JSON管理完整指南.md
"""

import pyodbc
import json
import os
from pathlib import Path
from typing import Dict, List, Optional

# JSON 檔案根目錄
JSON_ROOT_DIR = r'c:\code\udb\slnOpenInfo\Static\udata\json\114'

# 報表群組 KEY
REPORT_GROUP_KEY = '00001454CF77'

# 資料庫表名
REPORT_TABLE = 'SBR_REPORT_DISPLAY'


def test_connection(server: str, database: str, driver: str, use_windows_auth: bool = True, 
                   username: str = None, password: str = None) -> bool:
    """測試資料庫連線"""
    try:
        if use_windows_auth:
            conn_str = (
                f"DRIVER={driver};"
                f"SERVER={server};"
                f"DATABASE={database};"
                f"Trusted_Connection=yes;"
            )
        else:
            conn_str = (
                f"DRIVER={driver};"
                f"SERVER={server};"
                f"DATABASE={database};"
                f"UID={username};"
                f"PWD={password};"
            )
        
        conn = pyodbc.connect(conn_str, timeout=5)
        conn.close()
        return True
    except Exception as e:
        print(f"❌ 連線失敗: {str(e)[:150]}")
        return False


def get_connection_config() -> Dict:
    """互動式取得連線設定"""
    print("=" * 60)
    print("SQL Server 連線設定")
    print("=" * 60)
    print()
    
    # 顯示可用的驅動程式
    drivers = [d for d in pyodbc.drivers() if "SQL Server" in d]
    print("可用的 SQL Server 驅動程式:")
    for i, driver in enumerate(drivers, 1):
        print(f"  {i}. {driver}")
    print()
    
    # 選擇驅動程式
    if len(drivers) == 1:
        driver = drivers[0]
        print(f"自動選擇: {driver}\n")
    else:
        while True:
            choice = input(f"請選擇驅動程式 (1-{len(drivers)}) [1]: ").strip() or "1"
            try:
                idx = int(choice) - 1
                if 0 <= idx < len(drivers):
                    driver = drivers[idx]
                    break
            except ValueError:
                pass
            print("❌ 無效的選擇，請重試")
    
    # Server 名稱
    print("\nSQL Server 名稱範例:")
    print("  - localhost 或 . (本機預設執行個體)")
    print("  - localhost\\SQLEXPRESS (本機具名執行個體)")
    print("  - 192.168.1.100 (遠端 IP)")
    print("  - SERVER\\INSTANCE (遠端具名執行個體)")
    server = input("\n請輸入 SQL Server 名稱: ").strip()
    
    # Database
    database = input(f"請輸入資料庫名稱 [IP_114_PRODUCTION]: ").strip() or "IP_114_PRODUCTION"
    
    # 驗證方式
    auth_choice = input("\n使用 Windows 驗證? (Y/n) [Y]: ").strip().lower() or "y"
    use_windows_auth = auth_choice in ['y', 'yes', '']
    
    username = None
    password = None
    if not use_windows_auth:
        username = input("請輸入使用者名稱: ").strip()
        password = input("請輸入密碼: ").strip()
    
    print("\n" + "=" * 60)
    print("測試連線中...")
    print("=" * 60)
    
    if test_connection(server, database, driver, use_windows_auth, username, password):
        print("✅ 連線測試成功！\n")
        return {
            'server': server,
            'database': database,
            'driver': driver,
            'use_windows_auth': use_windows_auth,
            'username': username,
            'password': password
        }
    else:
        print("\n❌ 連線失敗，請檢查設定後重試")
        return None


def get_db_connection(config: Dict):
    """建立資料庫連線"""
    if config['use_windows_auth']:
        conn_str = (
            f"DRIVER={config['driver']};"
            f"SERVER={config['server']};"
            f"DATABASE={config['database']};"
            f"Trusted_Connection=yes;"
        )
    else:
        conn_str = (
            f"DRIVER={config['driver']};"
            f"SERVER={config['server']};"
            f"DATABASE={config['database']};"
            f"UID={config['username']};"
            f"PWD={config['password']};"
        )
    return pyodbc.connect(conn_str)


def fetch_report_list(config: Dict) -> List[Dict[str, str]]:
    """從資料庫查詢報表清單"""
    query = f"""
        SELECT REPORT_ID, REPORT_NAME
        FROM [dbo].[{REPORT_TABLE}]
        WHERE REPORT_GROUP_KEY = ?
        ORDER BY REPORT_ID
    """
    
    try:
        conn = get_db_connection(config)
        cursor = conn.cursor()
        cursor.execute(query, (REPORT_GROUP_KEY,))
        
        reports = []
        for row in cursor.fetchall():
            reports.append({
                'report_id': row.REPORT_ID,
                'report_name': row.REPORT_NAME
            })
        
        conn.close()
        print(f"✅ 成功查詢到 {len(reports)} 筆報表資料")
        return reports
    
    except pyodbc.Error as e:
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
    
    except json.JSONDecodeError as e:
        print(f"  ❌ {json_path.name} - JSON 格式錯誤: {e}")
        return False
    except Exception as e:
        print(f"  ❌ {json_path.name} - 更新失敗: {e}")
        return False


def main():
    """主程式"""
    print("=" * 60)
    print("報表清單更新程式 (互動式版本)")
    print("=" * 60)
    print()
    
    # 1. 取得並測試連線設定
    config = get_connection_config()
    if not config:
        print("\n程式結束")
        return
    
    # 2. 查詢資料庫
    print("=" * 60)
    print("📊 正在查詢資料庫...")
    print("=" * 60)
    reports = fetch_report_list(config)
    
    if not reports:
        print("⚠️  未查詢到任何報表資料，程式結束")
        return
    
    print()
    
    # 3. 更新 JSON 檔案
    print("=" * 60)
    print("📝 正在更新 JSON 檔案...")
    print("=" * 60)
    print()
    
    success_count = 0
    not_found_count = 0
    fail_count = 0
    not_found_reports = []
    
    for report in reports:
        report_id = report['report_id']
        report_name = report['report_name']
        
        # 尋找對應的 JSON 檔案
        json_path = find_json_file(report_id)
        
        if json_path:
            if update_json_file(json_path, report_id, report_name):
                success_count += 1
            else:
                fail_count += 1
        else:
            print(f"  ⚠️  找不到對應的 JSON 檔案: {report_id}")
            not_found_count += 1
            not_found_reports.append(report_id)
    
    # 4. 顯示結果摘要
    print()
    print("=" * 60)
    print("📊 執行結果摘要")
    print("=" * 60)
    print(f"查詢報表總數: {len(reports)}")
    print(f"✅ 更新成功: {success_count}")
    print(f"⚠️  找不到檔案: {not_found_count}")
    print(f"❌ 更新失敗: {fail_count}")
    
    if not_found_reports:
        print(f"\n找不到的報表 ID:")
        for report_id in not_found_reports:
            print(f"  - {report_id}")
    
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
