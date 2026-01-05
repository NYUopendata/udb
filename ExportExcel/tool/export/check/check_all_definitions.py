"""
檢查所有報表的統計說明是否正確載入
"""
import sys
import os
sys.path.insert(0, os.path.join(os.path.dirname(__file__), '..'))

from export_first_stage_by_university import get_report_category, load_definitions, REPORT_VIEW_MAPPING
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

# 取得所有報表清單
conn = DatabaseConnection(ip_config)
conn.connect()

query = """
SELECT REPORT_ID, REPORT_NAME
FROM SBR_REPORT_DISPLAY
WHERE REPORT_ID IN ({})
ORDER BY REPORT_NAME
""".format(','.join(['?' for _ in REPORT_VIEW_MAPPING.keys()]))

results = conn.execute_query(query, tuple(REPORT_VIEW_MAPPING.keys()))
conn.close()

print(f"檢查 {len(results)} 個報表的統計說明載入情況\n")
print("="*100)

# 統計
total = len(results)
success_count = 0
warning_count = 0
error_count = 0

category_stats = {}

for report in results:
    report_id = report['REPORT_ID']
    report_name = report['REPORT_NAME']
    
    # 取得分類
    category = get_report_category(report_id)
    
    # 載入統計說明
    definitions = load_definitions(report_id)
    
    # 統計每個分類的報表數量
    if category not in category_stats:
        category_stats[category] = {'total': 0, 'success': 0, 'warning': 0, 'error': 0}
    category_stats[category]['total'] += 1
    
    # 檢查結果
    if len(definitions) == 1 and definitions[0].startswith('本表為'):
        # 使用 fallback 訊息
        print(f"❌ [{category}] {report_name}")
        print(f"   REPORT_ID: {report_id}")
        print(f"   統計說明: {definitions[0]}")
        print()
        error_count += 1
        category_stats[category]['error'] += 1
    elif len(definitions) < 5:
        # 統計說明太少，可能有問題
        print(f"⚠️  [{category}] {report_name}")
        print(f"   REPORT_ID: {report_id}")
        print(f"   統計說明數量: {len(definitions)} (可能偏少)")
        print(f"   第一筆: {definitions[0] if definitions else 'N/A'}")
        print()
        warning_count += 1
        category_stats[category]['warning'] += 1
    else:
        # 正常
        success_count += 1
        category_stats[category]['success'] += 1

print("="*100)
print("\n統計結果:")
print(f"總報表數: {total}")
print(f"✅ 正常: {success_count} ({success_count/total*100:.1f}%)")
print(f"⚠️  警告: {warning_count} ({warning_count/total*100:.1f}%)")
print(f"❌ 錯誤: {error_count} ({error_count/total*100:.1f}%)")

print("\n分類統計:")
for category, stats in sorted(category_stats.items()):
    print(f"\n{category}:")
    print(f"  總數: {stats['total']}")
    print(f"  ✅ 正常: {stats['success']}")
    print(f"  ⚠️  警告: {stats['warning']}")
    print(f"  ❌ 錯誤: {stats['error']}")
