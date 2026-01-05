"""
查詢第一階段檢核報表清單
"""
import sys
import os
sys.path.append(os.path.join(os.path.dirname(__file__), '..'))

from db_service import DatabaseConnection, DatabaseConfig
from dotenv import load_dotenv

# 載入環境變數
env_path = os.path.join(os.path.dirname(__file__), '..', 'config.env')
load_dotenv(env_path)

# 設定資料庫連線
config = DatabaseConfig(
    server=os.getenv('DATABASE_SERVER'),
    database=os.getenv('IP_DATABASE'),
    username=os.getenv('DATABASE_USERNAME'),
    password=os.getenv('DATABASE_PASSWORD')
)

def get_first_stage_reports():
    """查詢第一階段檢核報表清單"""
    conn = DatabaseConnection(config)
    conn.connect()
    
    # 排除清單（對應 C# 的 un_export_report）
    un_export_report = [
        "StatDropOutStudent",
        "StatUniversityDropOutStudent",
        "StatSuspendStudent",
        "StatUniversitySuspendStudent",
        "SirdUniversityOutsideTeacherAndRate",
        "SirdTuitionTollCollege",
        "AccountingPrivateFinanceRatioAndMonitoringIndicator",
        "AccountingPrivateFinanceRatio"
    ]
    
    query = """
        SELECT 
            s.REPORT_ID, 
            s.REPORT_NAME, 
            q.SECTION, 
            q.CHECK_STATUS
        FROM QA_OPENDATA_STAT_AUDIT_FORM q
        JOIN SBR_REPORT_DISPLAY s ON q.FORM_KEY = s.REPORT_DISPLAY_KEY
        WHERE q.SECTION = 'First' 
        AND q.CHECK_STATUS = 'Processing'
        ORDER BY s.REPORT_ID
    """
    
    results = conn.execute_query(query)
    conn.close()
    
    # 檢查結果格式
    if results and len(results) > 0:
        print(f"\n資料格式: {type(results[0])}")
        print(f"第一筆資料: {results[0]}")
    
    # 過濾排除清單
    filtered_results = []
    for r in results:
        report_id = r['REPORT_ID'] if isinstance(r, dict) else r[0]
        if report_id not in un_export_report:
            filtered_results.append(r)
    
    print('\n' + '='*100)
    print('第一階段檢核報表清單 (Processing)')
    print('='*100)
    print(f'{"REPORT_ID":<50} {"REPORT_NAME"}')
    print('-'*100)
    
    for row in filtered_results:
        if isinstance(row, dict):
            print(f'{row["REPORT_ID"]:<50} {row["REPORT_NAME"]}')
        else:
            print(f'{row[0]:<50} {row[1]}')
    
    print('-'*100)
    print(f'總計: {len(filtered_results)} 個報表')
    print('='*100)
    
    return filtered_results

if __name__ == '__main__':
    get_first_stage_reports()
