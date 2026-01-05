"""
檢查所有 ACTIVE='Y' AND DISPLAY_ON_OPENDATA='Current' 的報表
比對 REPORT_VIEW_MAPPING 是否完整
"""
import sys
import os

sys.path.append(os.path.join(os.path.dirname(__file__), '..'))

from db_service import DatabaseConnection, DatabaseConfig
from dotenv import load_dotenv
from export_all_reports import REPORT_VIEW_MAPPING

# 載入環境變數
env_path = os.path.join(os.path.dirname(__file__), '..', 'config.env')
load_dotenv(env_path)

# 設定資料庫連線
ip_config = DatabaseConfig(
    server=os.getenv('DATABASE_SERVER'),
    database=os.getenv('IP_DATABASE'),
    username=os.getenv('DATABASE_USERNAME'),
    password=os.getenv('DATABASE_PASSWORD')
)

def main():
    """主程式"""
    print("\n" + "="*80)
    print("檢查報表 VIEW 對應")
    print("="*80 + "\n")
    
    conn = DatabaseConnection(ip_config)
    conn.connect()
    
    # 查詢所有 ACTIVE='Y' AND DISPLAY_ON_OPENDATA='Current' 的報表
    query = """
        SELECT REPORT_ID, REPORT_NAME
        FROM SBR_REPORT_DISPLAY
        WHERE ACTIVE = 'Y' AND DISPLAY_ON_OPENDATA = 'Current'
        ORDER BY REPORT_ID
    """
    
    results = conn.execute_query(query)
    conn.close()
    
    print(f"資料庫中找到 {len(results)} 個報表\n")
    print(f"REPORT_VIEW_MAPPING 中有 {len(REPORT_VIEW_MAPPING)} 個對應\n")
    
    # 檢查缺少的對應
    missing = []
    for row in results:
        report_id = row['REPORT_ID']
        report_name = row['REPORT_NAME']
        
        if report_id not in REPORT_VIEW_MAPPING:
            missing.append((report_id, report_name))
    
    if missing:
        print("="*80)
        print(f"❌ 缺少 VIEW 對應的報表 ({len(missing)} 個):")
        print("="*80)
        for report_id, report_name in missing:
            print(f"  {report_id}: {report_name}")
        print("\n請到 C# 程式中確認這些報表的實際 VIEW 名稱")
    else:
        print("✅ 所有報表都有對應的 VIEW")
    
    # 檢查多餘的對應
    db_report_ids = {row['REPORT_ID'] for row in results}
    extra = []
    for report_id in REPORT_VIEW_MAPPING:
        if report_id not in db_report_ids:
            extra.append(report_id)
    
    if extra:
        print("\n" + "="*80)
        print(f"⚠️  REPORT_VIEW_MAPPING 中有但資料庫中沒有的報表 ({len(extra)} 個):")
        print("="*80)
        for report_id in extra:
            print(f"  {report_id}")
    
    print("\n" + "="*80)
    print("檢查完成")
    print("="*80)

if __name__ == '__main__':
    main()
