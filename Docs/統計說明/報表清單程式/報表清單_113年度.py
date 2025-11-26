"""
113 年度報表清單更新工具

功能：從資料庫查詢報表資訊，自動更新到 113 年度所有 JSON 檔案
用途：當資料庫報表名稱變更時執行，更新 report_id 和 report_name
執行：python 報表清單_113年度.py

詳細說明請參考：Docs/統計說明JSON管理完整指南.md
"""

import pyodbc
import json
from pathlib import Path
from typing import Dict, List, Optional

# 資料庫連線設定
DB_CONFIG = {
    'server': '140.125.243.100',
    'database': 'IP_114_PRODUCTION',  # 假設 113 年度資料也在此資料庫
    'driver': '{ODBC Driver 17 for SQL Server}',
    'username': 'loyc',
    'password': 'qwer%TGB'
}

# JSON 檔案根目錄 - 113 年度
JSON_ROOT_DIR = r'c:\code\udb\slnOpenInfo\Static\udata\json\113'

# 報表群組 KEY (113 年度應該也是這些群組，但 KEY 可能不同)
# 先查詢所有群組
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


def find_all_113_json_files() -> List[str]:
    """找出所有 113 年度的 JSON 檔案名稱"""
    json_root = Path(JSON_ROOT_DIR)
    report_ids = []
    
    for category_dir in json_root.iterdir():
        if category_dir.is_dir():
            for json_file in category_dir.glob("*.json"):
                report_ids.append(json_file.stem)
    
    return sorted(report_ids)


def fetch_reports_by_ids(report_ids: List[str]) -> List[Dict[str, str]]:
    """根據報表 ID 清單從資料庫查詢報表資訊"""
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
        conn = get_db_connection()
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
    print("113 年度報表清單更新程式")
    print("=" * 60)
    print()
    
    # 1. 找出所有 113 年度的 JSON 檔案
    print("📁 正在掃描 113 年度 JSON 檔案...")
    report_ids = find_all_113_json_files()
    print(f"✅ 找到 {len(report_ids)} 個 JSON 檔案")
    print()
    
    # 2. 從資料庫查詢這些報表的資訊
    print("📊 正在查詢資料庫...")
    reports = fetch_reports_by_ids(report_ids)
    
    if not reports:
        print("⚠️  未查詢到任何報表資料，程式結束")
        return
    
    print()
    
    # 3. 建立報表 ID 對應字典
    report_dict = {r['report_id']: r['report_name'] for r in reports}
    
    # 4. 更新 JSON 檔案
    print("📝 正在更新 JSON 檔案...")
    print()
    
    success_count = 0
    skip_count = 0
    not_found_count = 0
    fail_count = 0
    not_found_reports = []
    
    for report_id in report_ids:
        # 檢查資料庫中是否有此報表
        if report_id not in report_dict:
            print(f"  ⚠️  {report_id} - 資料庫中找不到此報表")
            not_found_count += 1
            not_found_reports.append(report_id)
            continue
        
        report_name = report_dict[report_id]
        json_path = find_json_file(report_id)
        
        if json_path:
            # 檢查是否需要更新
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
    
    # 5. 顯示結果摘要
    print()
    print("=" * 60)
    print("📊 執行結果摘要")
    print("=" * 60)
    print(f"113 年度檔案總數: {len(report_ids)}")
    print(f"✅ 更新成功: {success_count}")
    print(f"ℹ️  資料已最新 (跳過): {skip_count}")
    print(f"⚠️  資料庫找不到: {not_found_count}")
    print(f"❌ 更新失敗: {fail_count}")
    
    if not_found_reports:
        print(f"\n資料庫中找不到的報表:")
        for report_id in not_found_reports[:10]:
            print(f"  - {report_id}")
        if len(not_found_reports) > 10:
            print(f"  ... 還有 {len(not_found_reports) - 10} 個")
    
    print()
    
    if success_count > 0:
        print("✨ 已成功更新所有 113 年度的 JSON 檔案！")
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
