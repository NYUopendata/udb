"""
測試三個匯出程式的分類機制是否正常
直接從各檔案複製 get_report_category 函數來測試
"""
import sys
import os
from dotenv import load_dotenv

# 載入環境變數
env_path = os.path.join(os.path.dirname(__file__), '..', 'config', 'config.env')
load_dotenv(env_path)

# 加入資料庫服務路徑
sys.path.append(os.path.join(os.path.dirname(__file__), '..'))

from db_service import DatabaseConnection, DatabaseConfig

# 設定資料庫連線
ip_config = DatabaseConfig(
    server=os.getenv('DATABASE_SERVER'),
    database=os.getenv('IP_DATABASE'),
    username=os.getenv('DATABASE_USERNAME'),
    password=os.getenv('DATABASE_PASSWORD')
)

# 報表分類快取
_report_category_cache = {}

def get_report_category(report_id):
    """根據報表 REPORT_NAME 前綴判斷報表類別"""
    # 檢查快取
    if report_id in _report_category_cache:
        return _report_category_cache[report_id]
    
    # 從資料庫查詢 REPORT_NAME
    conn = DatabaseConnection(ip_config)
    conn.connect()
    
    try:
        query = "SELECT REPORT_NAME FROM SBR_REPORT_DISPLAY WHERE REPORT_ID = ?"
        results = conn.execute_query(query, (report_id,))
        conn.close()
        
        if not results or len(results) == 0:
            category = '未分類'
        else:
            report_name = results[0]['REPORT_NAME']
            
            # 根據 REPORT_NAME 前綴判斷分類
            if report_name.startswith('財'):
                category = '財務類'
            elif report_name.startswith('評'):
                category = '校務評鑑'
            elif report_name.startswith('教'):
                category = '教職類'
            elif report_name.startswith('校'):
                category = '校務類'
            elif report_name.startswith('學'):
                category = '學生類'
            elif report_name.startswith('研'):
                category = '研究類'
            else:
                category = '未分類'
        
        # 存入快取
        _report_category_cache[report_id] = category
        return category
        
    except Exception as e:
        print(f"⚠️  查詢報表分類失敗 ({report_id}): {e}")
        conn.close()
        return '未分類'

print("="*100)
print("測試三個匯出程式的分類機制 (統一版本測試)")
print("="*100)

# 測試報表範例
test_reports = [
    ('SirdRegularAdjunctTeacherRatio', '校務類'),   # 校17 - 應為「校務類」
    ('StatStudent', '學生類'),                      # 學生類
    ('StatRegularTeacher', '教職類'),              # 教職類
    ('AccountingPrivateBudgetBalance', '未分類'),  # 不存在的報表 → 未分類
    ('SirdSpinOutCompany', '未分類'),              # 不存在的報表 → 未分類
    ('InstitutionalEvaluationA1', '未分類'),       # 不存在的報表 → 未分類
    ('SirdCoursesAndRatio', '校務類'),             # 校務類
]

print("\n測試報表及預期分類:")
for i, (report_id, expected) in enumerate(test_reports, 1):
    print(f"{i}. {report_id:45s} (預期: {expected})")

print("\n" + "="*100)
print("執行分類測試")
print("="*100)

all_pass = True
for report_id, expected_category in test_reports:
    try:
        actual_category = get_report_category(report_id)
        
        if actual_category == expected_category:
            print(f"✅ {report_id:45s} → {actual_category:10s} (符合預期)")
        else:
            print(f"❌ {report_id:45s} → {actual_category:10s} (預期: {expected_category})")
            all_pass = False
            
    except Exception as e:
        print(f"❌ {report_id:45s} → 測試失敗: {e}")
        all_pass = False

# 顯示資料庫查詢結果
print("\n" + "="*100)
print("資料庫 REPORT_NAME 查詢結果")
print("="*100)

conn = DatabaseConnection(ip_config)
conn.connect()

for report_id, expected_category in test_reports:
    query = "SELECT REPORT_NAME FROM SBR_REPORT_DISPLAY WHERE REPORT_ID = ?"
    results = conn.execute_query(query, (report_id,))
    
    if results and len(results) > 0:
        report_name = results[0]['REPORT_NAME']
        prefix = report_name[0] if report_name else 'N/A'
        print(f"{report_id:45s} → 前綴: '{prefix}' | {report_name}")
    else:
        print(f"{report_id:45s} → ⚠️  找不到")

conn.close()

print("\n" + "="*100)
if all_pass:
    print("✅ 所有測試通過！分類機制運作正常")
else:
    print("❌ 部分測試失敗，請檢查")
print("="*100)

# 顯示快取內容
print("\n快取內容:")
for report_id, category in _report_category_cache.items():
    print(f"  {report_id:45s} → {category}")
