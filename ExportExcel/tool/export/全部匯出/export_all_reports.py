"""
匯出所有檢核報表（多執行緒版本）
不分階段，匯出所有 Processing 狀態的報表
"""
import sys
import os
from datetime import datetime
from concurrent.futures import ThreadPoolExecutor, as_completed
from threading import Lock

# 設定 stdout 編碼為 UTF-8
if sys.platform == 'win32':
    import codecs
    sys.stdout = codecs.getwriter('utf-8')(sys.stdout.buffer, 'strict')
    sys.stderr = codecs.getwriter('utf-8')(sys.stderr.buffer, 'strict')

sys.path.append(os.path.join(os.path.dirname(__file__), '..'))

from db_service import DatabaseConnection, DatabaseConfig
from excel_generator import ExcelGenerator, DefinitionLoader
from dotenv import load_dotenv

# 載入環境變數
env_path = os.path.join(os.path.dirname(__file__), '..', 'config', 'config.env')
load_dotenv(env_path)

# 載入報表 VIEW 對應
view_mapping_path = os.path.join(os.path.dirname(__file__), '..', 'config', 'report_view_mapping.env')
load_dotenv(view_mapping_path)

# 全域變數用於多執行緒
progress_lock = Lock()
success_count = 0
fail_count = 0

# 設定資料庫連線
ip_config = DatabaseConfig(
    server=os.getenv('DATABASE_SERVER'),
    database=os.getenv('IP_DATABASE'),
    username=os.getenv('DATABASE_USERNAME'),
    password=os.getenv('DATABASE_PASSWORD')
)

heip_config = DatabaseConfig(
    server=os.getenv('DATABASE_SERVER'),
    database=os.getenv('HEIP_DATABASE'),
    username=os.getenv('DATABASE_USERNAME'),
    password=os.getenv('DATABASE_PASSWORD')
)

def load_report_view_mapping():
    """從環境變數載入 REPORT_VIEW_MAPPING"""
    mapping = {}
    view_mapping_path = os.path.join(os.path.dirname(__file__), '..', 'config', 'report_view_mapping.env')
    
    if os.path.exists(view_mapping_path):
        with open(view_mapping_path, 'r', encoding='utf-8') as f:
            for line in f:
                line = line.strip()
                # 跳過註解和空行
                if line and not line.startswith('#'):
                    if '=' in line:
                        key, value = line.split('=', 1)
                        mapping[key.strip()] = value.strip()
    else:
        print(f"⚠️ 找不到配置檔: {view_mapping_path}")
    
    return mapping

# REPORT_ID 到 VIEW_NAME 的對應表（從配置檔載入）
REPORT_VIEW_MAPPING = load_report_view_mapping()




def get_next_version_number(base_path):
    """取得下一個版本號碼（v1, v2, v3...）"""
    if not os.path.exists(base_path):
        return "v1"
    
    max_version = 0
    if os.path.exists(base_path):
        for item in os.listdir(base_path):
            if item.startswith('v') and item[1:].isdigit():
                version_num = int(item[1:])
                max_version = max(max_version, version_num)
    
    return f"v{max_version + 1}"

# 報表分類快取（避免重複查詢資料庫）
_report_category_cache = {}

def get_report_category(report_id):
    """根據報表 REPORT_NAME 前綴判斷報表類別
    從資料庫 SBR_REPORT_DISPLAY 查詢 REPORT_NAME，根據前綴分類：
    - 財 → 財務類
    - 評 → 評鑑類 (校務評鑑)
    - 教 → 教職類
    - 校 → 校務類
    - 學 → 學生類
    - 研 → 研究類
    """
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
            # 找不到報表，使用預設分類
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
                # 無法從前綴判斷，使用預設分類
                category = '未分類'
        
        # 存入快取
        _report_category_cache[report_id] = category
        return category
        
    except Exception as e:
        print(f"⚠️  查詢報表分類失敗 ({report_id}): {e}")
        conn.close()
        # 發生錯誤時使用預設分類
        return '未分類'

def load_definitions(report_id, thread_prefix=""):
    """載入統計說明"""
    category = get_report_category(report_id)
    json_base_path = os.getenv('JSON_BASE_PATH', '../../../../slnOpenInfo/Static/udata/json')
    academic_year = os.getenv('ACADEMIC_YEAR', '114')
    
    json_file = os.path.join(
        os.path.dirname(__file__),
        json_base_path,
        academic_year,
        category,
        f'{report_id}.json'
    )
    
    json_file = os.path.normpath(json_file)
    
    definitions = []
    if os.path.exists(json_file):
        try:
            definitions = DefinitionLoader.load_from_json(json_file)
        except Exception as e:
            print(f"{thread_prefix}⚠️  載入統計說明失敗: {e}")
            definitions = [f"本表為{report_id}統計資料"]
    else:
        definitions = [f"本表為{report_id}統計資料"]
    
    return definitions

def get_all_report_list():
    """取得所有檢核報表清單（不分階段）"""
    conn = DatabaseConnection(ip_config)
    conn.connect()
    
    # 排除清單（舊版本報表）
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
        WHERE q.CHECK_STATUS = 'Processing'
        ORDER BY q.SECTION, s.REPORT_ID
    """
    
    results = conn.execute_query(query)
    conn.close()
    
    # 過濾排除清單
    filtered_results = []
    for r in results:
        report_id = r['REPORT_ID']
        if report_id not in un_export_report:
            filtered_results.append(r)
    
    return filtered_results

def get_report_view_name(report_id):
    """根據 REPORT_ID 取得對應的 VIEW 名稱"""
    return REPORT_VIEW_MAPPING.get(report_id, None)

def get_report_headers_from_db(report_id):
    """從資料庫取得報表的欄位定義和表頭"""
    conn = DatabaseConnection(ip_config)
    conn.connect()
    
    query = """
        SELECT SHEET_COLUMN, SHEET_HEADER, SHEET_SEQ
        FROM [dbo].[SBR_REPORT_DISPLAY_FORM]
        WHERE REPORT_ID = ? AND ACTIVE = 'Y' AND STATUS = 'NOW'
        ORDER BY SHEET_SEQ
    """
    
    results = conn.execute_query(query, (report_id,))
    conn.close()
    
    if not results:
        return None, None, None
    
    report_name = report_id
    columns = [row['SHEET_COLUMN'] for row in results]
    headers = [row['SHEET_HEADER'] for row in results]
    
    return report_name, columns, headers

def export_report(report_id, report_name, output_base_path, thread_id=None):
    """
    匯出單一報表（多執行緒版本，每個執行緒建立自己的連線）
    
    Args:
        report_id: 報表 ID
        report_name: 報表名稱
        output_base_path: 輸出基礎路徑
        thread_id: 執行緒 ID（用於顯示）
    """
    thread_prefix = f"[執行緒{thread_id}] " if thread_id else ""
    
    # 取得 VIEW 名稱
    view_name = get_report_view_name(report_id)
    if not view_name:
        print(f"{thread_prefix}❌ 找不到 VIEW_NAME: {report_id}")
        return False
    
    # 取得表頭定義
    db_report_name, db_columns, db_headers = get_report_headers_from_db(report_id)
    if not db_columns:
        print(f"{thread_prefix}❌ 找不到欄位定義: {report_id}")
        return False
    
    # 每個執行緒建立自己的資料庫連線
    heip_conn = DatabaseConnection(heip_config)
    heip_conn.connect()
    
    # 根據 DATA_ACTIVE_STATUS 設定過濾資料
    # Y: 匯出 ACTIVE='Y' 的資料（已公開）
    # N: 匯出 ACTIVE='N' 的資料（未公開）
    data_active_status = os.getenv('DATA_ACTIVE_STATUS', 'Y')
    
    # 特殊處理：研6 和 研7 使用同一個 VIEW，需要用 CATEGORY 區分
    category_filter = ""
    if report_id == 'SirdDerivatives':
        category_filter = " AND CATEGORY = '1'"
    elif report_id == 'SirdSpinOutAndCooperativeEmployees':
        category_filter = " AND CATEGORY = '2'"
    
    # 檢查報表名稱是否包含「XXX年起」或「XXX學年度起」，如果有則加入年度過濾
    year_filter = ""
    if "年起" in report_name or "學年度起" in report_name:
        import re
        # 提取「XXX年起」或「XXX學年度起」中的年份數字
        match = re.search(r'(\d+)(?:年起|學年度起)', report_name)
        if match:
            start_year = int(match.group(1))
            year_filter = f" AND YEAR > {start_year - 1}"
            print(f"{thread_prefix}   偵測到「{start_year}學年度起」，將過濾 YEAR > {start_year - 1}")
    
    query = f"SELECT * FROM {view_name} WHERE ACTIVE = '{data_active_status}'{category_filter}{year_filter}"
    data = None
    
    try:
        data = heip_conn.execute_query(query)
        
        if not data or len(data) == 0:
            print(f"{thread_prefix}⚠️  無資料: {report_id}")
            heip_conn.close()
            return False
        
        print(f"{thread_prefix}   查詢到資料: {len(data)} 筆")
        
        # 取得實際資料的欄位
        if isinstance(data[0], dict):
            data_columns = list(data[0].keys())
        else:
            print(f"{thread_prefix}⚠️  資料格式為 list/tuple，無法取得欄位名稱")
            heip_conn.close()
            return False
            
        # 智能欄位過濾：只匯出資料庫定義中存在的欄位
        filtered_columns = []
        filtered_headers = []
        for col, header in zip(db_columns, db_headers):
            if col in data_columns:
                filtered_columns.append(col)
                filtered_headers.append(header)
        
        # 關閉資料庫連接
        heip_conn.close()
        
        # 資料排序：依照年度和統計處代碼排序
        try:
            # 確定排序欄位（年度）
            year_col = None
            for col in ['YEAR', 'ACADEMIC_YEAR', 'SCHOOL_YEAR']:
                if col in data_columns:
                    year_col = col
                    break
            
            # 確定排序欄位（統計處代碼 - UNIVERSITY_ID）
            code_col = None
            for col in ['UNIVERSITY_ID', 'UNIVERSITY_CODE', 'SCHOOL_CODE', 'SCHOOL_ID', 'CODE']:
                if col in data_columns:
                    code_col = col
                    break
            
            # 執行排序
            if year_col or code_col:
                def sort_key(row):
                    year_val = str(row.get(year_col, '')) if year_col else ''
                    code_val = str(row.get(code_col, '')) if code_col else ''
                    return (year_val, code_val)
                
                data = sorted(data, key=sort_key)
        except Exception as e:
            print(f"{thread_prefix}⚠️  排序失敗，使用原始順序: {e}")
        
        # 載入統計說明
        definitions = load_definitions(report_id, thread_prefix)
        
        # 使用傳入的完整路徑
        export_path = output_base_path
        
        # 建立檔案名稱（移除不合法的字元）
        safe_report_name = report_name.replace('/', '_').replace('\\', '_').replace('#', '')
        
        # 匯出三種格式：XLSX, ODS, CSV
        file_formats = [
            ('xlsx', 'AllReports'),
            ('ods', 'AllReports_ODS'),
            ('csv', 'AllReports_CSV')
        ]
        
        for file_format, dir_name in file_formats:
            # 建立各格式的匯出目錄
            output_dir = os.path.join(export_path, dir_name)
            os.makedirs(output_dir, exist_ok=True)
            
            output_file = os.path.join(output_dir, f"{safe_report_name}.{file_format}")
            
            # 建立報表
            generator = ExcelGenerator(report_name)
            generator.generate_excel(
                data=data,
                headers=[report_name] + filtered_headers,
                columns=filtered_columns,
                definitions=definitions,
                file_type=file_format,
                money_unit=""
            )
            generator.save(output_file, file_type=file_format)
        
        print(f"{thread_prefix}✅ 三種格式檔案已儲存 (XLSX/ODS/CSV)")
        return True
        
    except Exception as e:
        print(f"{thread_prefix}❌ 匯出失敗: {report_id}")
        print(f"{thread_prefix}錯誤訊息: {str(e)}")
        import traceback
        traceback.print_exc()
        try:
            heip_conn.close()
        except:
            pass
        return False

def export_report_wrapper(args):
    """執行緒包裝函數"""
    global success_count, fail_count
    
    report_id, report_name, section, export_path, thread_id, current_index, total = args
    
    with progress_lock:
        print(f"\n[{current_index}/{total}] [執行緒{thread_id}] [{section}] {report_name}")
    
    result = export_report(report_id, report_name, export_path, thread_id)
    
    with progress_lock:
        if result:
            success_count += 1
        else:
            fail_count += 1
    
    return result

def export_all_reports():
    """匯出所有檢核報表（多執行緒版本）"""
    global success_count, fail_count
    
    # 讀取要匯出的類別設定
    export_categories = os.getenv('EXPORT_CATEGORIES', 'ALL').strip()
    
    # 讀取特定報表匯出設定
    export_specific_reports = os.getenv('EXPORT_SPECIFIC_REPORTS', '').strip()
    
    print("\n" + "="*80)
    if export_specific_reports:
        print("所有檢核報表匯出工具 (多執行緒版本) - 特定報表")
        print(f"特定報表關鍵字: {export_specific_reports}")
    elif export_categories == 'ALL':
        print("所有檢核報表匯出工具 (多執行緒版本) - 全部類別")
    else:
        print(f"所有檢核報表匯出工具 (多執行緒版本) - {export_categories}")
    print("="*80)
    
    # 取得報表清單
    all_reports = get_all_report_list()
    
    # 根據配置過濾報表
    reports = []
    
    if export_specific_reports:
        # 使用特定報表關鍵字過濾
        target_report_keywords = [kw.strip() for kw in export_specific_reports.split(',') if kw.strip()]
        for report in all_reports:
            report_name = report['REPORT_NAME']
            # 檢查報表名稱是否包含任一關鍵字
            if any(keyword in report_name for keyword in target_report_keywords):
                reports.append(report)
    elif export_categories == 'ALL':
        # 匯出所有報表
        reports = all_reports
    else:
        # 根據類別過濾
        target_categories = [cat.strip() for cat in export_categories.split(',')]
        for report in all_reports:
            category = get_report_category(report['REPORT_ID'])
            if category in target_categories:
                reports.append(report)
    
    print(f"\n找到 {len(reports)} 個報表需要匯出（總共 {len(all_reports)} 個報表）")
    
    # 統計各類別和各階段報表數量
    category_counts = {}
    section_counts = {}
    for report in reports:
        category = get_report_category(report['REPORT_ID'])
        category_counts[category] = category_counts.get(category, 0) + 1
        
        section = report['SECTION']
        section_counts[section] = section_counts.get(section, 0) + 1
    
    print("\n各類別報表數量:")
    for category, count in sorted(category_counts.items()):
        print(f"  {category}: {count} 個")
    
    print("\n各階段報表數量:")
    for section, count in sorted(section_counts.items()):
        section_name = {
            'First': '第一階段',
            'Second': '第二階段',
            'Third': '第三階段'
        }.get(section, section)
        print(f"  {section_name}: {count} 個")
    
    # 取得匯出路徑並處理版本號
    now = datetime.now()
    export_path_template = os.getenv('EXPORT_BASE_PATH', '')
    export_path_with_date = export_path_template.replace('{yyyyMMdd}', now.strftime('%Y%m%d'))
    
    if '{v1}' in export_path_with_date:
        base_path = export_path_with_date.split('{v1}')[0]
        version = get_next_version_number(base_path)
        export_path = export_path_with_date.replace('{v1}', version)
        print(f"\n📌 自動版本號: {version}")
    else:
        export_path = export_path_with_date
    
    print(f"📁 匯出路徑: {export_path}\\公開全部表冊")
    
    # 重置計數器
    success_count = 0
    fail_count = 0
    
    # 建立任務列表
    tasks = []
    for i, report in enumerate(reports, 1):
        task = (
            report['REPORT_ID'], 
            report['REPORT_NAME'], 
            report['SECTION'],
            export_path, 
            None,  # thread_id
            i, 
            len(reports)
        )
        tasks.append(task)
    
    # 使用 30 個執行緒平行處理
    max_workers = 30
    print(f"\n🚀 啟動 {max_workers} 個執行緒平行匯出...")
    print("="*80)
    
    start_time = datetime.now()
    
    with ThreadPoolExecutor(max_workers=max_workers) as executor:
        futures = []
        for i, task in enumerate(tasks):
            task_with_thread = (
                task[0], task[1], task[2], task[3],
                (i % max_workers) + 1,  # thread_id
                task[5], task[6]
            )
            future = executor.submit(export_report_wrapper, task_with_thread)
            futures.append(future)
        
        for future in as_completed(futures):
            try:
                future.result()
            except Exception as e:
                print(f"❌ 執行緒發生錯誤: {e}")
    
    elapsed_time = datetime.now() - start_time
    
    # 顯示統計
    print("\n" + "="*80)
    print("匯出完成統計")
    print("="*80)
    print(f"總報表數: {len(reports)}")
    print(f"成功匯出: {success_count}")
    print(f"失敗: {fail_count}")
    print(f"總耗時: {elapsed_time}")
    print(f"平均速度: {len(reports) / elapsed_time.total_seconds():.2f} 個/秒")
    print(f"\n匯出路徑:")
    print(f"  XLSX: {export_path}\\AllReports")
    print(f"  ODS:  {export_path}\\AllReports_ODS")
    print(f"  CSV:  {export_path}\\AllReports_CSV")
    print("="*80)

if __name__ == '__main__':
    export_all_reports()
