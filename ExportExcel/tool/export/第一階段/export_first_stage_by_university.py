"""
第一階段檢核報表 - 按學校匯出工具
參考 evaluation_university.py，支援單校或全校批次匯出
"""
import sys
import os
from datetime import datetime
from concurrent.futures import ThreadPoolExecutor, as_completed
from threading import Lock
import re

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
    """從 report_view_mapping.env 載入 REPORT_ID 到 VIEW_NAME 的對應表"""
    mapping = {}
    mapping_file = os.path.join(os.path.dirname(__file__), '..', 'config', 'report_view_mapping.env')
    
    if not os.path.exists(mapping_file):
        print(f"⚠️  找不到 report_view_mapping.env 檔案: {mapping_file}")
        return mapping
    
    try:
        with open(mapping_file, 'r', encoding='utf-8') as f:
            for line in f:
                line = line.strip()
                # 跳過空行和註解
                if not line or line.startswith('#'):
                    continue
                # 解析 KEY=VALUE 格式
                if '=' in line:
                    key, value = line.split('=', 1)
                    mapping[key.strip()] = value.strip()
        print(f"✅ 成功載入 {len(mapping)} 個 VIEW 對應")
    except Exception as e:
        print(f"❌ 載入 report_view_mapping.env 失敗: {e}")
    
    return mapping

# 從外部設定檔載入 REPORT_ID 到 VIEW_NAME 的對應表
REPORT_VIEW_MAPPING = load_report_view_mapping()



def clean_filename(filename: str) -> str:
    """清理檔名，移除不適合的特殊字符"""
    filename = re.sub(r'[<>:"/\\|?*]', '_', filename)
    filename = re.sub(r'[\s_]+', '_', filename)
    filename = filename.strip('_')
    if len(filename) > 100:
        filename = filename[:100]
    return filename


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
            if not definitions:
                print(f"{thread_prefix}⚠️  JSON 檔案為空: {json_file}")
                definitions = [f"本表為{report_id}統計資料"]
        except Exception as e:
            print(f"{thread_prefix}⚠️  載入統計說明失敗 ({json_file}): {e}")
            definitions = [f"本表為{report_id}統計資料"]
    else:
        print(f"{thread_prefix}⚠️  找不到 JSON 檔案: {json_file}")
        definitions = [f"本表為{report_id}統計資料"]
    
    return definitions


def get_university_list():
    """
    取得學校清單
    
    Returns:
        學校清單（包含 UNIVERSITY_ID, UNIVERSITY_NAME, UNIVERSITY_KEY）
    """
    print("📋 查詢學校清單...")
    
    conn = DatabaseConnection(heip_config)
    conn.connect()
    
    try:
        query = """
        SELECT 
            u.STAT_UNIVERSITY_ID AS UNIVERSITY_ID,
            u.UNIVERSITY_CHT_NAME AS UNIVERSITY_NAME,
            u.UNIVERSITY_TYPE,
            CASE 
                WHEN u.UNIVERSITY_TYPE = 'Reg' THEN '一般大學'
                WHEN u.UNIVERSITY_TYPE = 'Tech' THEN '技專校院'
                WHEN u.UNIVERSITY_TYPE = 'Junior' THEN '專科學校'
                WHEN u.UNIVERSITY_TYPE = 'Seminary' THEN '宗教研修學院'
                ELSE u.UNIVERSITY_TYPE
            END AS UNIVERSITY_TYPE_NAME,
            CASE 
                WHEN u.UNIVERSITY_STATE != 'Current' THEN u.UNIVERSITY_GROUP_KEY 
                ELSE u.UNIVERSITY_KEY 
            END AS UNIVERSITY_KEY,
            ISNULL(u.BUILD_TYPE, 'Public') AS SCHOOL_TYPE,
            -- 查詢合併學校的所有類型（包含當前學校本身 + 所有合併到此學校的其他學校）
            (
                SELECT STRING_AGG(u2.UNIVERSITY_TYPE, ',') WITHIN GROUP (ORDER BY u2.UNIVERSITY_TYPE)
                FROM (
                    SELECT DISTINCT UNIVERSITY_TYPE
                    FROM OPENDATA_B_SBRD_UNIVERSITY_MTL u2
                    WHERE (u2.UNIVERSITY_KEY = u.UNIVERSITY_KEY OR u2.UNIVERSITY_GROUP_KEY = u.UNIVERSITY_KEY)
                    AND u2.UNIVERSITY_TYPE != 'air'
                ) u2
            ) AS ALL_UNIVERSITY_TYPES
        FROM OPENDATA_B_SBRD_UNIVERSITY_MTL u
        WHERE u.UNIVERSITY_STATE = 'Current' AND u.UNIVERSITY_TYPE != 'air'
        ORDER BY u.STAT_UNIVERSITY_ID
        """
        
        results = conn.execute_query(query)
        print(f"   找到 {len(results)} 所學校")
        conn.close()
        return results
        
    except Exception as e:
        print(f"❌ 查詢學校清單失敗: {e}")
        conn.close()
        return None


def get_first_stage_report_list():
    """取得第一階段檢核報表清單"""
    conn = DatabaseConnection(ip_config)
    conn.connect()
    
    # 共同排除的報表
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
    
    filtered_results = []
    for r in results:
        report_id = r['REPORT_ID']
        if report_id not in un_export_report:
            filtered_results.append(r)
    
    return filtered_results


def get_public_excluded_reports():
    """取得公立學校排除的報表清單（私立學校專用）"""
    return [
        "MoePrivateUniversityInsideRegularTeacherPayAndRate",
        "AccountingPrivateCashFlowsStatement",
        "AccountingPrivateTuitionsFeesIncome",
        "AccountingPrivateBalanceSheet",
        "StatUniversityPartTimeTeacherHourlyFee",
        "SirdUniversityRetirePrivateSchool",
        "SirdUniversityPaymentOfAcademic",
        "SirdPrivateUniversityBackPay",
        "SirdMemberOfTheBoardRelativesByBlood"
    ]


def get_private_excluded_reports():
    """取得私立學校排除的報表清單（公立學校專用）"""
    return [
        "AccountingCashFlowsStatement",
        "AccountingTuitionsFeesIncome",
        "AccountingBalanceSheet"
    ]


def get_tech_excluded_reports():
    """取得技專校院排除的報表清單（一般大學評鑑報表）"""
    return [
        "InstitutionalEvaluationCycle1",
        "InstitutionalEvaluationCycle2",
        "InstitutionalEvaluationCycle3"
    ]


def get_reg_excluded_reports():
    """取得一般大學排除的報表清單（技專校院評鑑報表）"""
    return [
        "InstitutionalEvaluationCycleTech1",
        "InstitutionalEvaluationCycleTech2"
    ]


def filter_reports_by_school_type(reports, school_type, university_type, all_university_types=None):
    """根據學校公私立屬性和學校類型過濾報表清單
    
    Args:
        reports: 報表清單
        school_type: 學校公私立屬性 (Public/Private)
        university_type: 主要學校類型 (Reg/Tech/Junior/Seminary)
        all_university_types: 所有相關學校類型（處理合併學校，如 'Reg,Tech'）
    """
    excluded = []
    
    # 根據公私立排除財務報表
    if school_type == 'Public':
        excluded.extend(get_public_excluded_reports())
    else:  # Private
        excluded.extend(get_private_excluded_reports())
    
    # 根據學校類型排除評鑑報表
    # 特殊處理：如果學校同時具有 Tech 和 Reg/Rel（合併學校），則不排除任何評鑑報表
    if all_university_types:
        types_list = all_university_types.split(',')
        has_tech = 'Tech' in types_list
        has_reg_or_rel = any(t in types_list for t in ['Reg', 'Rel'])
        
        if has_tech and has_reg_or_rel:
            # 合併學校：同時具有技專和一般大學，兩種評鑑報表都需要，不排除
            pass
        elif has_tech:
            # 純技專校院：排除一般大學評鑑報表
            excluded.extend(get_tech_excluded_reports())
        elif has_reg_or_rel:
            # 純一般大學：排除技專校院評鑑報表
            excluded.extend(get_reg_excluded_reports())
    else:
        # 無合併資訊時，使用原本的邏輯
        if university_type == 'Tech':
            excluded.extend(get_tech_excluded_reports())
        elif university_type in ['Reg', 'Rel']:
            excluded.extend(get_reg_excluded_reports())
    
    return [r for r in reports if r['REPORT_ID'] not in excluded]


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


def export_report(report_id, report_name, output_dir, university_id, university_key, thread_id=None):
    """
    匯出單一報表（單校版本）
    
    Args:
        report_id: 報表 ID
        report_name: 報表名稱
        output_dir: 輸出目錄
        university_id: 學校代碼
        university_key: 學校KEY（處理改名學校）
        thread_id: 執行緒 ID
    """
    thread_prefix = f"[執行緒{thread_id}] " if thread_id else ""
    
    view_name = get_report_view_name(report_id)
    if not view_name:
        print(f"{thread_prefix}❌ 找不到 VIEW_NAME: {report_id}")
        return False
    
    db_report_name, db_columns, db_headers = get_report_headers_from_db(report_id)
    if not db_columns:
        print(f"{thread_prefix}❌ 找不到欄位定義: {report_id}")
        return False
    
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
    
    # 優先使用 UNIVERSITY_KEY 查詢（處理改名學校）
    if university_key:
        query = f"""
        SELECT * FROM {view_name} 
        WHERE ACTIVE = '{data_active_status}' 
          AND UNIVERSITY_KEY = ?{category_filter}
        """
        params = (university_key,)
    else:
        query = f"""
        SELECT * FROM {view_name} 
        WHERE ACTIVE = '{data_active_status}' 
          AND UNIVERSITY_ID = ?{category_filter}
        """
        params = (university_id,)
    
    try:
        data = heip_conn.execute_query(query, params)
        
        # 去重處理（修正研6、研7、校11等報表資料重複問題）
        if data and len(data) > 0:
            original_count = len(data)
            # 將資料轉為可 hash 的格式進行去重
            seen = set()
            unique_data = []
            for row in data:
                # 將 row 轉為 tuple 進行比對（排序以確保一致性）
                row_tuple = tuple(sorted(row.items()))
                if row_tuple not in seen:
                    seen.add(row_tuple)
                    unique_data.append(row)
            
            if len(unique_data) < original_count:
                dup_count = original_count - len(unique_data)
                print(f"{thread_prefix}⚠️  偵測到重複資料: {report_id} 原{original_count}筆 -> 去重後{len(unique_data)}筆 (移除{dup_count}筆)")
                data = unique_data
        
        if not data or len(data) == 0:
            print(f"{thread_prefix}⚠️  無資料: {report_id} (學校: {university_id})")
            heip_conn.close()
            
            # 建立無資料的 Excel 檔案，使用原本的表頭結構
            definitions = load_definitions(report_id, thread_prefix)
            safe_report_name = report_name.replace('/', '_').replace('\\', '_')
            output_file = os.path.join(output_dir, f"{safe_report_name}.xlsx")
            
            # 建立一筆空資料，使用資料庫定義的欄位
            empty_row = {col: "無相關統計資料" if idx == 0 else "" for idx, col in enumerate(db_columns)}
            empty_data = [empty_row]
            
            generator = ExcelGenerator(report_name)
            generator.generate_excel(
                data=empty_data,
                headers=[report_name] + db_headers,
                columns=db_columns,
                definitions=definitions,
                file_type="xlsx",
                money_unit=""
            )
            generator.save(output_file)
            print(f"{thread_prefix}✅ 檔案已儲存 (無資料): {output_file}")
            return True
        
        print(f"{thread_prefix}   查詢到資料: {len(data)} 筆")
        
        if isinstance(data[0], dict):
            data_columns = list(data[0].keys())
        else:
            heip_conn.close()
            return False
        
        filtered_columns = []
        filtered_headers = []
        for col, header in zip(db_columns, db_headers):
            if col in data_columns:
                filtered_columns.append(col)
                filtered_headers.append(header)
        
        heip_conn.close()
        
        definitions = load_definitions(report_id, thread_prefix)
        
        safe_report_name = report_name.replace('/', '_').replace('\\', '_')
        output_file = os.path.join(output_dir, f"{safe_report_name}.xlsx")
        
        generator = ExcelGenerator(report_name)
        generator.generate_excel(
            data=data,
            headers=[report_name] + filtered_headers,
            columns=filtered_columns,
            definitions=definitions,
            file_type="xlsx",
            money_unit=""
        )
        generator.save(output_file)
        
        return True
        
    except Exception as e:
        print(f"{thread_prefix}❌ 匯出失敗: {report_id} - {str(e)}")
        try:
            heip_conn.close()
        except:
            pass
        return False


def export_report_wrapper(args):
    """執行緒包裝函數"""
    global success_count, fail_count
    
    report_id, report_name, output_dir, university_id, university_key, thread_id, current_index, total = args
    
    with progress_lock:
        print(f"\n[{current_index}/{total}] [執行緒{thread_id}] {report_name}")
    
    result = export_report(report_id, report_name, output_dir, university_id, university_key, thread_id)
    
    with progress_lock:
        if result:
            success_count += 1
        else:
            fail_count += 1
    
    return result


def generate_university_first_stage_reports(university_id, base_output_dir=None):
    """
    生成單一學校的所有第一階段檢核報表
    
    Args:
        university_id: 學校代碼
        base_output_dir: 輸出基礎目錄
    """
    global success_count, fail_count
    
    print("\n" + "="*80)
    print(f"第一階段檢核報表 - 按學校匯出 ({university_id})")
    print("="*80)
    
    # 取得學校資訊
    universities = get_university_list()
    if not universities:
        print("❌ 無法取得學校清單")
        return
    
    university_info = next((u for u in universities if u['UNIVERSITY_ID'] == university_id), None)
    if not university_info:
        print(f"❌ 找不到學校 ID: {university_id}")
        return
    
    university_name = university_info['UNIVERSITY_NAME']
    university_key = university_info.get('UNIVERSITY_KEY', None)
    school_type = university_info.get('SCHOOL_TYPE', 'Public')
    university_type = university_info.get('UNIVERSITY_TYPE', 'Reg')
    all_university_types = university_info.get('ALL_UNIVERSITY_TYPES', None)
    
    print(f"🏠 學校: {university_name} ({university_id})")
    print(f"🏫 學校類型: {'公立' if school_type == 'Public' else '私立'}")
    university_type_display = university_info.get('UNIVERSITY_TYPE_NAME', university_type)
    print(f"🎓 學校體系: {university_type_display}")
    
    # 顯示合併學校資訊
    if all_university_types and ',' in all_university_types:
        types_display = all_university_types.replace('Tech', '技專').replace('Reg', '一般').replace('Rel', '宗教')
        print(f"🔀 合併學校類型: {types_display}（兩種評鑑報表都需匯出）")
    
    # 設定輸出路徑（單校匯出時才計算版本號）
    if base_output_dir is None:
        now = datetime.now()
        export_path_template = os.getenv('EXPORT_BASE_PATH', '')
        export_path_with_date = export_path_template.replace('{yyyyMMdd}', now.strftime('%Y%m%d'))
        
        if '{v1}' in export_path_with_date:
            base_path = export_path_with_date.split('{v1}')[0]
            version = get_next_version_number(base_path)
            base_output_dir = export_path_with_date.replace('{v1}', version)
            print(f"📌 版本號: {version}")
        else:
            base_output_dir = export_path_with_date
    
    # 建立學校專屬目錄
    folder_name = f"{university_id}-{clean_filename(university_name)}"
    university_output_dir = os.path.join(base_output_dir, folder_name)
    os.makedirs(university_output_dir, exist_ok=True)
    
    print(f"📁 輸出目錄: {university_output_dir}\n")
    
    # 取得報表清單並根據學校類型過濾
    reports = get_first_stage_report_list()
    reports = filter_reports_by_school_type(reports, school_type, university_type, all_university_types)
    school_type_text = '公立' if school_type == 'Public' else '私立'
    university_type_text = university_info.get('UNIVERSITY_TYPE_NAME', university_type)
    print(f"📊 報表數量: {len(reports)} ({school_type_text}{university_type_text}適用)\n")
    
    # 重置計數器
    success_count = 0
    fail_count = 0
    
    # 建立任務列表
    tasks = []
    for i, report in enumerate(reports, 1):
        task = (
            report['REPORT_ID'], 
            report['REPORT_NAME'], 
            university_output_dir,
            university_id,
            university_key,
            None,  # thread_id
            i, 
            len(reports)
        )
        tasks.append(task)
    
    # 使用 30 個執行緒平行處理
    max_workers = 30
    print(f"🚀 啟動 {max_workers} 個執行緒平行匯出...")
    print("="*80)
    
    start_time = datetime.now()
    
    with ThreadPoolExecutor(max_workers=max_workers) as executor:
        futures = []
        for i, task in enumerate(tasks):
            task_with_thread = (
                task[0], task[1], task[2], task[3], task[4],
                (i % max_workers) + 1,  # thread_id
                task[6], task[7]
            )
            future = executor.submit(export_report_wrapper, task_with_thread)
            futures.append(future)
        
        for future in as_completed(futures):
            try:
                future.result()
            except Exception as e:
                print(f"❌ 執行緒發生錯誤: {e}")
    
    elapsed_time = datetime.now() - start_time
    
    print("\n" + "="*80)
    print("匯出完成統計")
    print("="*80)
    print(f"🏠 學校: {university_name} ({university_id})")
    print(f"📊 總報表數: {len(reports)}")
    print(f"✅ 成功: {success_count}")
    print(f"❌ 失敗: {fail_count}")
    print(f"⏱️  總耗時: {elapsed_time}")
    print(f"📁 輸出目錄: {university_output_dir}")
    print("="*80)


def generate_all_university_first_stage_reports(base_output_dir=None):
    """
    批次生成所有學校的第一階段檢核報表
    
    Args:
        base_output_dir: 輸出基礎目錄
    """
    print("\n" + "="*80)
    print("第一階段檢核報表 - 全校批次匯出")
    print("="*80 + "\n")
    
    universities = get_university_list()
    if not universities:
        print("❌ 無法取得學校清單")
        return
    
    # 統一計算版本號（所有學校使用同一個版本號）
    if base_output_dir is None:
        now = datetime.now()
        export_path_template = os.getenv('EXPORT_BASE_PATH', '')
        export_path_with_date = export_path_template.replace('{yyyyMMdd}', now.strftime('%Y%m%d'))
        
        if '{v1}' in export_path_with_date:
            base_path = export_path_with_date.split('{v1}')[0]
            version = get_next_version_number(base_path)
            base_output_dir = export_path_with_date.replace('{v1}', version)
            print(f"📌 統一版本號: {version}")
        else:
            base_output_dir = export_path_with_date
        
        print(f"📁 匯出路徑: {base_output_dir}\n")
    
    total_universities = len(universities)
    success_universities = 0
    
    for i, university in enumerate(universities, 1):
        university_id = university['UNIVERSITY_ID']
        university_name = university['UNIVERSITY_NAME']
        school_type = university.get('SCHOOL_TYPE', 'Public')
        
        print(f"\n🔄 [{i}/{total_universities}] 處理學校: {university_name} ({university_id}) - {'公立' if school_type == 'Public' else '私立'}")
        
        try:
            generate_university_first_stage_reports(university_id, base_output_dir)
            success_universities += 1
            print(f"✅ 學校 {university_name} 處理完成\n")
        except Exception as e:
            print(f"❌ 學校 {university_name} 處理失敗: {e}\n")
    
    print("\n" + "="*80)
    print("整體結果摘要")
    print("="*80)
    print(f"🏠 處理學校: {success_universities}/{total_universities}")
    print("="*80)


def main():
    """主程式"""
    if len(sys.argv) < 2:
        print("\n第一階段檢核報表 - 按學校匯出工具")
        print("="*80)
        print("\n使用方式:")
        print("  python export_first_stage_by_university.py list")
        print("      → 顯示學校清單")
        print()
        print("  python export_first_stage_by_university.py university [university_id]")
        print("      → 匯出單一學校的所有報表")
        print()
        print("  python export_first_stage_by_university.py all")
        print("      → 批次匯出所有學校的報表")
        print()
        print("範例:")
        print("  python export_first_stage_by_university.py list")
        print("  python export_first_stage_by_university.py university 0001")
        print("  python export_first_stage_by_university.py all")
        print()
        return
    
    command = sys.argv[1]
    
    if command == "list":
        universities = get_university_list()
        if universities:
            print("\n學校清單:")
            print("="*80)
            for university in universities:
                print(f"  {university['UNIVERSITY_ID']}: {university['UNIVERSITY_NAME']} ({university['UNIVERSITY_TYPE_NAME']})")
        else:
            print("❌ 無法取得學校清單")
    
    elif command == "university":
        if len(sys.argv) < 3:
            print("❌ 請指定學校ID")
            print("使用: python export_first_stage_by_university.py university [university_id]")
            return
        
        university_id = sys.argv[2]
        generate_university_first_stage_reports(university_id)
    
    elif command == "all":
        generate_all_university_first_stage_reports()
    
    else:
        print(f"❌ 未知的命令: {command}")
        print("請使用: list, university, 或 all")


if __name__ == '__main__':
    main()
