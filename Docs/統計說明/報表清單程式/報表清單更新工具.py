"""
報表清單更新工具（統一版）

功能：從資料庫查詢報表資訊，自動更新到指定年度的所有 JSON 檔案
用途：在生成 JSON 後執行，為每個檔案加入 report_id 和 report_name

使用方式：
  python 報表清單更新工具.py                    # 互動式選擇年度和連線方式
  python 報表清單更新工具.py --year 114          # 快速執行 114 年度
  python 報表清單更新工具.py --year 113          # 快速執行 113 年度
  python 報表清單更新工具.py --year 114 -i       # 114 年度互動式連線
  python 報表清單更新工具.py --year 113 -i       # 113 年度互動式連線

詳細說明請參考：Docs/統計說明JSON管理完整指南.md
"""

import pyodbc
import json
import sys
import argparse
from pathlib import Path
from typing import Dict, List, Optional

# 預設資料庫連線設定
DEFAULT_DB_CONFIG = {
    'server': '140.125.243.100',
    'database': 'IP_114_PRODUCTION',
    'driver': '{ODBC Driver 17 for SQL Server}',
    'username': 'loyc',
    'password': 'qwer%TGB'
}

# 年度配置
YEAR_CONFIGS = {
    '113': {
        'json_dir': r'c:\code\udb\slnOpenInfo\Static\udata\json\113',
        'mode': 'scan_files',  # 掃描所有JSON檔案後查詢
        'description': '113 年度（掃描所有 JSON 檔案）'
    },
    '114': {
        'json_dir': r'c:\code\udb\slnOpenInfo\Static\udata\json\114',
        'mode': 'group_keys',  # 使用報表群組KEY查詢
        'group_keys': [
            '00001454CF77',  # 學生類 (4筆)
            '00001454CF78',  # 教職類 (20筆)
            '00001454CF7C',  # 研究類 (7筆)
            '00001454CF7E',  # 財務類 (5筆)
        ],
        'description': '114 年度（使用報表群組 KEY）'
    }
}

REPORT_TABLE = 'SBR_REPORT_DISPLAY'


def print_banner(title: str):
    """印出標題橫幅"""
    print("\n" + "=" * 60)
    print(title)
    print("=" * 60 + "\n")


def test_connection(server: str, database: str, driver: str, use_windows_auth: bool = False, 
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


def get_interactive_connection_config() -> Optional[Dict]:
    """互動式取得連線設定"""
    print_banner("SQL Server 連線設定")
    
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
    server = input("\n請輸入 SQL Server 名稱 [140.125.243.100]: ").strip() or "140.125.243.100"
    
    # Database
    database = input(f"請輸入資料庫名稱 [IP_114_PRODUCTION]: ").strip() or "IP_114_PRODUCTION"
    
    # 驗證方式
    auth_choice = input("\n使用 Windows 驗證? (y/N) [N]: ").strip().lower() or "n"
    use_windows_auth = auth_choice in ['y', 'yes']
    
    username = None
    password = None
    if not use_windows_auth:
        username = input(f"請輸入使用者名稱 [loyc]: ").strip() or "loyc"
        password = input(f"請輸入密碼 [qwer%TGB]: ").strip() or "qwer%TGB"
    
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
    if config.get('use_windows_auth'):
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


def find_all_json_files(json_root_dir: str) -> List[str]:
    """找出指定年度的所有 JSON 檔案名稱"""
    json_root = Path(json_root_dir)
    report_ids = []
    
    for category_dir in json_root.iterdir():
        if category_dir.is_dir():
            for json_file in category_dir.glob("*.json"):
                report_ids.append(json_file.stem)
    
    return sorted(report_ids)


def fetch_reports_by_ids(config: Dict, report_ids: List[str]) -> List[Dict[str, str]]:
    """根據報表 ID 清單從資料庫查詢報表資訊（用於 113 年度）"""
    if not report_ids:
        return []
    
    placeholders = ','.join('?' * len(report_ids))
    query = f"""
        SELECT REPORT_ID, REPORT_NAME
        FROM [dbo].[{REPORT_TABLE}]
        WHERE REPORT_ID IN ({placeholders})
        ORDER BY REPORT_ID
    """
    
    try:
        conn = get_db_connection(config)
        cursor = conn.cursor()
        cursor.execute(query, report_ids)
        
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


def fetch_reports_by_group_keys(config: Dict, group_keys: List[str]) -> List[Dict[str, str]]:
    """根據報表群組 KEY 從資料庫查詢報表資訊（用於 114 年度）"""
    query = f"""
        SELECT REPORT_ID, REPORT_NAME
        FROM [dbo].[{REPORT_TABLE}]
        WHERE REPORT_GROUP_KEY IN ({','.join('?' * len(group_keys))})
        ORDER BY REPORT_ID
    """
    
    try:
        conn = get_db_connection(config)
        cursor = conn.cursor()
        cursor.execute(query, group_keys)
        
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


def find_json_file(json_root_dir: str, report_id: str) -> Optional[Path]:
    """根據 REPORT_ID 尋找對應的 JSON 檔案"""
    json_root = Path(json_root_dir)
    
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
            return None  # 返回 None 表示跳過
        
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


def process_year(year: str, db_config: Dict):
    """處理指定年度的更新作業"""
    year_config = YEAR_CONFIGS[year]
    json_root_dir = year_config['json_dir']
    
    print_banner(f"處理 {year_config['description']}")
    
    # 根據年度模式取得報表清單
    if year_config['mode'] == 'scan_files':
        # 113 年度：掃描所有 JSON 檔案
        print("📁 正在掃描 JSON 檔案...")
        report_ids = find_all_json_files(json_root_dir)
        print(f"✅ 找到 {len(report_ids)} 個 JSON 檔案\n")
        
        print("📊 正在查詢資料庫...")
        reports = fetch_reports_by_ids(db_config, report_ids)
        
        # 建立報表字典
        report_dict = {r['report_id']: r['report_name'] for r in reports}
        
    else:  # group_keys
        # 114 年度：使用群組 KEY
        print("📊 正在查詢資料庫...")
        reports = fetch_reports_by_group_keys(db_config, year_config['group_keys'])
        report_dict = {r['report_id']: r['report_name'] for r in reports}
        report_ids = list(report_dict.keys())
    
    if not reports:
        print("⚠️  未查詢到任何報表資料")
        return
    
    print()
    
    # 更新 JSON 檔案
    print("📝 正在更新 JSON 檔案...\n")
    
    success_count = 0
    skip_count = 0
    not_found_count = 0
    fail_count = 0
    not_found_reports = []
    
    for report_id in report_ids:
        # 檢查資料庫中是否有此報表（對 113 年度很重要）
        if report_id not in report_dict:
            print(f"  ⚠️  {report_id} - 資料庫中找不到此報表")
            not_found_count += 1
            not_found_reports.append(report_id)
            continue
        
        report_name = report_dict[report_id]
        json_path = find_json_file(json_root_dir, report_id)
        
        if json_path:
            result = update_json_file(json_path, report_id, report_name)
            if result is True:
                success_count += 1
            elif result is None:
                skip_count += 1
            else:
                fail_count += 1
        else:
            # 114 年度可能有報表在資料庫但沒有 JSON
            if year_config['mode'] != 'scan_files':
                not_found_count += 1
    
    # 顯示結果摘要
    print_banner("📊 執行結果摘要")
    print(f"{year} 年度處理總數: {len(report_ids)}")
    print(f"✅ 更新成功: {success_count}")
    print(f"ℹ️  資料已最新 (跳過): {skip_count}")
    print(f"⚠️  資料庫找不到/檔案不存在: {not_found_count}")
    print(f"❌ 更新失敗: {fail_count}")
    
    if not_found_reports and len(not_found_reports) <= 10:
        print(f"\n資料庫中找不到的報表:")
        for report_id in not_found_reports:
            print(f"  - {report_id}")
    elif not_found_reports:
        print(f"\n資料庫中找不到的報表（顯示前10個）:")
        for report_id in not_found_reports[:10]:
            print(f"  - {report_id}")
        print(f"  ... 還有 {len(not_found_reports) - 10} 個")
    
    print()
    
    if success_count > 0:
        print(f"✨ 已成功更新 {year} 年度的 JSON 檔案！\n")


def main():
    """主程式"""
    parser = argparse.ArgumentParser(
        description='報表清單更新工具 - 更新 JSON 檔案的 report_id 和 report_name',
        formatter_class=argparse.RawDescriptionHelpFormatter,
        epilog="""
使用範例:
  python 報表清單更新工具.py                    # 互動式選擇
  python 報表清單更新工具.py --year 114          # 快速執行 114 年度
  python 報表清單更新工具.py --year 113          # 快速執行 113 年度
  python 報表清單更新工具.py --year 114 -i       # 114 年度互動式連線
        """
    )
    parser.add_argument('--year', '-y', choices=['113', '114'], 
                       help='指定年度 (113 或 114)')
    parser.add_argument('--interactive', '-i', action='store_true',
                       help='使用互動式連線設定（預設使用內建連線資訊）')
    
    args = parser.parse_args()
    
    print_banner("報表清單更新工具（統一版）")
    
    # 決定年度
    year = args.year
    if not year:
        print("請選擇年度:")
        print("  1. 113 年度")
        print("  2. 114 年度")
        choice = input("\n請輸入選項 (1-2) [2]: ").strip() or "2"
        year = '113' if choice == '1' else '114'
        print()
    
    # 決定連線方式
    if args.interactive:
        db_config = get_interactive_connection_config()
        if not db_config:
            print("連線設定失敗，程式結束")
            sys.exit(1)
    else:
        db_config = DEFAULT_DB_CONFIG.copy()
        print(f"使用預設連線: {db_config['server']} / {db_config['database']}\n")
    
    # 執行更新
    try:
        process_year(year, db_config)
    except Exception as e:
        print(f"\n❌ 執行錯誤: {e}")
        import traceback
        traceback.print_exc()
        sys.exit(1)


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\n\n⚠️  使用者中斷程式")
        sys.exit(0)
