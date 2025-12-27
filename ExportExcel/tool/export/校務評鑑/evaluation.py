"""
校務評鑑報表生成工具
從資料庫查詢校務評鑑資料並匯出 Excel 檔案
"""

import sys
import os
import re
from datetime import datetime

# 將父目錄加入路徑以使用共用模組
sys.path.insert(0, os.path.dirname(os.path.dirname(__file__)))

from db_service import DatabaseConnection, DatabaseConfig, ReportDataService
from excel_generator import ExcelGenerator, DefinitionLoader


def load_report_definitions(config: dict) -> dict:
    """
    從資料庫載入報表定義
    
    Args:
        config: 配置字典
        
    Returns:
        報表定義字典 {report_id: {name, view, category}}
    """
    # 建立 IP 資料庫連線以讀取報表定義
    ip_config = DatabaseConfig(
        server=config['DATABASE_SERVER'],
        database=config.get('IP_DATABASE', 'IP_114_PRODUCTION'),
        username=config['DATABASE_USERNAME'],
        password=config['DATABASE_PASSWORD']
    )
    
    reports = {}
    
    try:
        with DatabaseConnection(ip_config) as conn:
            # 查詢報表定義
            query = """
            SELECT REPORT_ID, REPORT_NAME
            FROM SBR_REPORT_DISPLAY
            WHERE REPORT_ID LIKE 'InstitutionalEvaluation%'
            ORDER BY REPORT_ID
            """
            
            rows = conn.execute_query(query)
            
            for row in rows:
                report_id = row['REPORT_ID']
                report_name = row['REPORT_NAME']
                
                # 保留完整的報表名稱（包含編號）
                
                # 根據 report_id 決定對應的 view 和 category
                if 'Cycle1' in report_id and 'Tech' not in report_id:
                    view = 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE1_REPORT_VIEW'
                elif 'Cycle2' in report_id and 'Tech' not in report_id:
                    view = 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE2_REPORT_VIEW'
                elif 'Cycle3' in report_id:
                    view = 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE3_REPORT_VIEW'
                elif 'Tech1' in report_id:
                    view = 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE1_REPORT_VIEW'
                elif 'Tech2' in report_id:
                    view = 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW'
                else:
                    continue  # 跳過不認識的報表
                
                reports[report_id] = {
                    'name': report_name,
                    'view': view,
                    'category': '校務評鑑'
                }
    
    except Exception as e:
        print(f"❌ 載入報表定義失敗: {e}")
        print(f"   使用預設報表定義")
        # 如果失敗，返回預設定義
        return {
            'InstitutionalEvaluationCycle1': {
                'name': '大學校院校務評鑑第一週期(100年)認可結果',
                'view': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE1_REPORT_VIEW',
                'category': '校務評鑑'
            },
            'InstitutionalEvaluationCycle2': {
                'name': '大學校院校務評鑑第二週期(106至107年)認可結果',
                'view': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE2_REPORT_VIEW',
                'category': '校務評鑑'
            },
            'InstitutionalEvaluationCycle3': {
                'name': '大學校院校務評鑑第三週期(112至114年)評鑑認可結果',
                'view': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE3_REPORT_VIEW',
                'category': '校務評鑑'
            },
            'InstitutionalEvaluationCycleTech1': {
                'name': '技專校院校務評鑑新週期-第一週期(108至112學年度)評鑑結果',
                'view': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE1_REPORT_VIEW',
                'category': '校務評鑑'
            },
            'InstitutionalEvaluationCycleTech2': {
                'name': '技專校院校務評鑑新週期-第二週期(113至117學年度)評鑑結果',
                'view': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW',
                'category': '校務評鑑'
            }
        }
    
    print(f"✅ 從資料庫載入 {len(reports)} 個報表定義")
    for report_id, info in reports.items():
        print(f"   {report_id}: {info['name']}")
    
    return reports


def clean_filename(filename: str) -> str:
    """
    清理檔名，移除不適合的特殊字符
    
    Args:
        filename: 原始檔名
        
    Returns:
        清理後的檔名
    """
    # 移除不適合檔名的字符
    filename = re.sub(r'[<>:"/\\|?*]', '_', filename)
    # 移除連續的空白和特殊字符
    filename = re.sub(r'[\s_]+', '_', filename)
    # 移除前後的下劃線
    filename = filename.strip('_')
    # 限制長度
    if len(filename) > 100:
        filename = filename[:100]
    return filename


def get_export_path(config_dict: dict) -> str:
    """
    從配置取得實際的匯出路徑（處理日期變數）
    
    Args:
        config_dict: 配置字典
        
    Returns:
        實際的匯出路徑
    """
    export_base_path = config_dict.get('EXPORT_BASE_PATH', 'output')
    
    # 如果包含日期變數，則替換為當前日期
    if '{yyyyMMdd}' in export_base_path:
        current_date = datetime.now().strftime('%Y%m%d')
        export_path = export_base_path.replace('{yyyyMMdd}', current_date)
    else:
        export_path = export_base_path
        
    return export_path


def load_config():
    """載入配置檔案"""
    config_dict = {}
    
    # 載入 env 配置檔（從父目錄）
    env_file = os.path.join(os.path.dirname(os.path.dirname(__file__)), "config.env")
    if os.path.exists(env_file):
        print(f"📋 載入配置檔案: {env_file}")
        with open(env_file, 'r', encoding='utf-8') as f:
            for line in f:
                line = line.strip()
                if line and not line.startswith('#') and '=' in line:
                    key, value = line.split('=', 1)
                    config_dict[key] = value
        print(f"   載入 {len(config_dict)} 個配置項目")
    else:
        print(f"⚠️  找不到配置檔案: {env_file}，使用預設值")
    
    return config_dict


def load_db_config(app_config: dict):
    """載入資料庫配置 – 返回 HEIP 資料庫配置"""
    # 優先使用 env 配置，否則回退到 db_config.txt
    if all(k in app_config for k in ['DATABASE_SERVER', 'DATABASE_USERNAME', 'DATABASE_PASSWORD']):
        print("✅ 使用 config.env 中的資料庫配置")
        
        # HEIP 資料庫配置 (查詢實際資料)
        return DatabaseConfig(
            server=app_config['DATABASE_SERVER'],
            database=app_config.get('HEIP_DATABASE', 'HEIP_114_PRODUCTION'),
            username=app_config['DATABASE_USERNAME'],
            password=app_config['DATABASE_PASSWORD']
        )
    
    else:
        print("⚠️  env 配置不完整，回退到 db_config.txt")
        config_file = "db_config.txt"
        
        if not os.path.exists(config_file):
            print(f"❌ 找不到配置檔案: {config_file}")
            return None
        
        config_dict = {}
        with open(config_file, 'r') as f:
            for line in f:
                line = line.strip()
                if '=' in line:
                    key, value = line.split('=', 1)
                    config_dict[key] = value
        
        # HEIP 資料庫配置
        return DatabaseConfig(
            server=config_dict.get('server', ''),
            database=config_dict.get('heip_database', ''),
            username=config_dict.get('username', ''),
            password=config_dict.get('password', '')
        )


def load_ip_db_config(app_config):
    """載入 IP 資料庫配置 - 用於查詢表頭定義"""
    if not app_config:
        print("❌ 應用程式配置未載入")
        return None
    
    return DatabaseConfig(
        server=app_config.get('DATABASE_SERVER', ''),
        database=app_config.get('IP_DATABASE', ''),  # 使用 IP 資料庫
        username=app_config.get('DATABASE_USERNAME', ''),
        password=app_config.get('DATABASE_PASSWORD', '')
    )


def get_report_headers_from_db(report_id: str, app_config):
    """
    從 SBR_REPORT_DISPLAY_FORM 表查詢報表表頭定義
    
    Args:
        report_id: 報表 ID
        app_config: 應用程式配置
        
    Returns:
        tuple: (columns, headers) 或 None
    """
    print(f"   正在從資料庫查詢 {report_id} 的表頭定義...")
    
    # 報表 ID 對應關係
    report_id_map = {
        'InstitutionalEvaluationCycle1': 'InstitutionalEvaluationRegCycle1',
        'InstitutionalEvaluationCycle2': 'InstitutionalEvaluationRegCycle2', 
        'InstitutionalEvaluationCycle3': 'InstitutionalEvaluationRegCycle3',
        'InstitutionalEvaluationCycleTech1': 'InstitutionalEvaluationTvedbCycle1',
        'InstitutionalEvaluationCycleTech2': 'InstitutionalEvaluationTvedbCycle2'
    }
    
    db_report_id = report_id_map.get(report_id, report_id)
    
    try:
        # 載入 IP 資料庫配置
        ip_config = load_ip_db_config(app_config)
        if not ip_config:
            print("   ❌ 無法載入 IP 資料庫配置")
            return None
            
        with DatabaseConnection(ip_config) as db:
            # 查詢表頭定義
            query = """
            SELECT SHEET_COLUMN, SHEET_HEADER, SHEET_SEQ
            FROM [dbo].[SBR_REPORT_DISPLAY_FORM]
            WHERE REPORT_ID = ? AND ACTIVE = 'Y' AND STATUS = 'NOW'
            ORDER BY SHEET_SEQ
            """
            
            results = db.execute_query(query, (db_report_id,))
            
            if results:
                columns = [row['SHEET_COLUMN'] for row in results]
                headers = [row['SHEET_HEADER'] for row in results]
                print(f"   ✅ 從資料庫查到 {len(columns)} 個表頭定義")
                
                # 顯示對應關係
                print("   📊 資料庫表頭定義:")
                for i, (col, header) in enumerate(zip(columns[:5], headers[:5]), 1):
                    print(f"      {i}. {col} -> {header}")
                if len(columns) > 5:
                    print(f"      ... 還有 {len(columns) - 5} 個欄位")
                    
                return columns, headers
            else:
                print(f"   ⚠️  資料庫中未找到 {db_report_id} 的表頭定義")
                return None
                
    except Exception as e:
        print(f"   ❌ 查詢表頭定義失敗: {e}")
        return None


def query_evaluation_data(db_connection, db_view: str, limit: int = 1000, university_id: str = None, university_key: str = None):
    """
    查詢校務評鑑資料
    
    Args:
        db_connection: 資料庫連接
        db_view: 視圖名稱
        limit: 最大筆數
        university_id: 學校ID（可選，優先使用 university_key）
        university_key: 學校KEY（可選，用於處理改名學校）
        
    Returns:
        資料列表
    """
    # 優先使用 UNIVERSITY_KEY 查詢（處理改名學校）
    if university_key:
        query = f"""
        SELECT TOP {limit} *
        FROM {db_view}
        WHERE UNIVERSITY_KEY = ?
        ORDER BY UNIVERSITY_ID
        """
        results = db_connection.execute_query(query, (university_key,))
    elif university_id:
        query = f"""
        SELECT TOP {limit} *
        FROM {db_view}
        WHERE UNIVERSITY_ID = ?
        ORDER BY UNIVERSITY_ID
        """
        results = db_connection.execute_query(query, (university_id,))
    else:
        query = f"""
        SELECT TOP {limit} *
        FROM {db_view}
        ORDER BY UNIVERSITY_ID
        """
        results = db_connection.execute_query(query)
    
    return results


def get_university_list():
    """
    取得學校清單
    
    Returns:
        學校清單（包含 UNIVERSITY_ID, UNIVERSITY_NAME, UNIVERSITY_TYPE_NAME, UNIVERSITY_KEY）
    """
    print("📋 步驟 0: 查詢學校清單...")
    
    app_config = load_config()
    config = load_db_config(app_config)
    if not config:
        return None
    
    try:
        with DatabaseConnection(config) as db:
            # 從 OPENDATA_B_SBRD_UNIVERSITY_MTL 查詢學校清單（處理改名/重組學校）
            query = """
            SELECT 
                STAT_UNIVERSITY_ID AS UNIVERSITY_ID,
                UNIVERSITY_CHT_NAME AS UNIVERSITY_NAME,
                CASE 
                    WHEN UNIVERSITY_TYPE = 'Reg' THEN '一般大學'
                    WHEN UNIVERSITY_TYPE = 'Tech' THEN '技專校院'
                    WHEN UNIVERSITY_TYPE = 'Junior' THEN '專科學校'
                    WHEN UNIVERSITY_TYPE = 'Seminary' THEN '宗教研修學院'
                    ELSE UNIVERSITY_TYPE
                END AS UNIVERSITY_TYPE_NAME,
                CASE 
                    WHEN UNIVERSITY_STATE != 'Current' THEN UNIVERSITY_GROUP_KEY 
                    ELSE UNIVERSITY_KEY 
                END AS UNIVERSITY_KEY
            FROM OPENDATA_B_SBRD_UNIVERSITY_MTL
            WHERE UNIVERSITY_STATE = 'Current' AND UNIVERSITY_TYPE != 'air'
            ORDER BY STAT_UNIVERSITY_ID
            """
            
            results = db.execute_query(query)
            print(f"   找到 {len(results)} 所學校")
            
            return results
            
    except Exception as e:
        print(f"❌ 查詢學校清單失敗: {e}")
        return None


# 校務評鑑報表定義
# 報表定義將從資料庫動態載入
EVALUATION_REPORTS = {}


def load_config():
    """載入配置檔案"""
    config_dict = {}
    
    # 載入 env 配置檔（從父目錄）
    env_file = os.path.join(os.path.dirname(os.path.dirname(__file__)), "config.env")
    if os.path.exists(env_file):
        with open(env_file, 'r', encoding='utf-8') as f:
            for line in f:
                line = line.strip()
                if line and not line.startswith('#') and '=' in line:
                    key, value = line.split('=', 1)
                    config_dict[key] = value
    
    return config_dict


def get_evaluation_json_path(report_id: str, config: dict = None):
    """
    取得校務評鑑 JSON 檔案路徑
    
    Args:
        report_id: 報表 ID
        config: 配置字典
        
    Returns:
        JSON 檔案路徑
    """
    if config is None:
        config = load_config()
    
    json_base_path = config.get('JSON_BASE_PATH', '../../../slnOpenInfo/Static/udata/json')
    academic_year = config.get('ACADEMIC_YEAR', '114')
    category = config.get('EVALUATION_CATEGORY', '校務評鑑')
    
    json_dir = f"{json_base_path}/{academic_year}/{category}"
    json_filename = f"{report_id}.json"
    return os.path.join(os.path.dirname(__file__), json_dir, json_filename)


def generate_evaluation_report(report_id: str, limit: int = 1000, output_dir: str = "output", university_id: str = None, university_key: str = None, evaluation_reports: dict = None):
    """
    生成校務評鑑報表
    
    Args:
        report_id: 報表 ID
        limit: 查詢資料筆數限制
        output_dir: 輸出目錄
        university_id: 學校ID（可選，優先使用 university_key）
        university_key: 學校KEY（可選，用於處理改名學校）
        evaluation_reports: 報表定義字典（可選）
    """
    print("=" * 80)
    print(f"  校務評鑑報表生成 - {report_id}")
    print("=" * 80)
    print()
    
    # 使用傳入的報表定義或全域變數
    reports = evaluation_reports if evaluation_reports is not None else EVALUATION_REPORTS
    
    # 1. 檢查報表定義
    if report_id not in reports:
        print(f"❌ 找不到報表定義: {report_id}")
        print("   可用的報表:")
        for rid, info in reports.items():
            print(f"     {rid}: {info['name']}")
        return
    
    report_info = reports[report_id]
    print(f"   報表名稱: {report_info['name']}")
    print(f"   資料視圖: {report_info['view']}")
    print("✅ 報表定義載入成功\n")
    
    # 2. 載入資料庫配置
    print("📋 步驟 1: 載入資料庫配置...")
    app_config = load_config()
    config = load_db_config(app_config)
    if not config:
        return
    print("✅ 配置載入成功\n")
    
    # 3. 連接資料庫並取得資料
    print("📋 步驟 2: 從資料庫查詢校務評鑑資料...")
    
    # 先從 SBR_REPORT_DISPLAY_FORM 查詢表頭定義
    print("📋 步驟 2.1: 查詢報表表頭定義...")
    header_result = get_report_headers_from_db(report_id, app_config)
    
    try:
        with DatabaseConnection(config) as db:
            print(f"✅ 成功連接到資料庫: {config.database}")
            
            # 查詢實際的資料庫欄位
            print("   正在檢查資料庫實際欄位...")
            sample_query = f"SELECT TOP 1 * FROM {report_info['view']}"
            sample_data = db.execute_query(sample_query)
            
            if not sample_data:
                print("❌ 無法取得欄位資訊")
                return
            
            # 取得實際的資料庫欄位
            actual_columns = list(sample_data[0].keys())
            print(f"   實際資料庫欄位: {len(actual_columns)} 個")
            
            if header_result:
                # 使用資料庫查詢的表頭定義
                defined_columns, defined_headers = header_result
                
                print(f"\n   📊 使用資料庫表頭定義 vs 實際欄位:")
                valid_columns = []
                valid_headers = []
                
                for col, header in zip(defined_columns, defined_headers):
                    if col in actual_columns:
                        valid_columns.append(col)
                        valid_headers.append(header)
                        print(f"      ✅ {col} -> {header}")
                    else:
                        print(f"      ❌ {col} (定義存在但實際資料庫無此欄位)")
                
                print(f"\n   📊 實際存在但未在表頭定義中的欄位:")
                for col in actual_columns:
                    if col not in defined_columns:
                        print(f"      ⚠️  {col} (建議新增到 SBR_REPORT_DISPLAY_FORM)")
                
                if valid_columns:
                    columns = valid_columns
                    headers = [report_info['name']] + valid_headers
                    print(f"\n   ✅ 使用 {len(valid_columns)} 個有效欄位")
                else:
                    print("   ❌ 沒有有效的欄位對應，使用回退方案")
                    columns = actual_columns
                    headers = [report_info['name']] + actual_columns
                    
            else:
                # 回退方案：使用所有實際欄位
                print("   使用回退方案：使用所有實際欄位...")
                columns = actual_columns
                headers = [report_info['name']] + actual_columns
            
            # 查詢實際資料
            if university_key:
                print(f"\n   正在查詢學校 {university_id} (KEY: {university_key}) 的資料 (TOP {limit})...")
            elif university_id:
                print(f"\n   正在查詢學校 {university_id} 的資料 (TOP {limit})...")
            else:
                print(f"\n   正在查詢資料 (TOP {limit})...")
            data = query_evaluation_data(db, report_info['view'], limit, university_id, university_key)
            
            print(f"   查詢到 {len(data)} 筆資料")
            
            if len(data) > 0:
                # 顯示資料範例（第一筆）
                print(f"\n   📊 資料範例（第一筆）:")
                first_row = data[0]
                for i, col in enumerate(columns[:8]):  # 顯示前8個欄位
                    value = first_row.get(col, "")
                    print(f"      {col}: {value}")
                if len(columns) > 8:
                    print(f"      ... 還有 {len(columns) - 8} 個欄位")
                
                print(f"   使用欄位數: {len(columns)} 個")
            else:
                print("❌ 查詢無資料")
                return
            
            print("✅ 資料查詢成功\n")
            
    except Exception as e:
        print(f"❌ 資料庫查詢失敗: {e}")
        import traceback
        traceback.print_exc()
        return
    
    # 4. 載入 JSON 統計定義
    print("📋 步驟 3: 載入統計說明...")
    try:
        json_path = get_evaluation_json_path(report_id, app_config)
        
        print(f"   JSON 路徑: {json_path}")
        
        if not os.path.exists(json_path):
            print(f"   ⚠️  JSON 檔案不存在")
            print("   將使用預設統計說明")
            definitions = [
                "統計說明",
                "一、資料來源：本資料由系統自動產生。",
                "二、統計範圍：包含所有參與校務評鑑之學校。",
                "三、統計時間：依各週期評鑑時程。"
            ]
        else:
            # 使用 DefinitionLoader 載入 JSON
            definitions = DefinitionLoader.load_from_json(json_path)
            print(f"   統計說明: {len(definitions)} 條")
        
        print("✅ 統計說明載入成功\n")
        
    except Exception as e:
        print(f"❌ 統計說明載入失敗: {e}")
        definitions = [
            "統計說明",
            "一、資料來源：本資料由系統自動產生。",
            "二、統計範圍：包含所有參與校務評鑑之學校。",
            "三、統計時間：依各週期評鑑時程。"
        ]
    
    # 5. 生成 Excel 報表
    print("📋 步驟 4: 生成 Excel 報表...")
    
    try:
        # 生成 Excel
        generator = ExcelGenerator(report_info['name'])
        wb = generator.generate_excel(
            data=data,
            headers=headers,
            columns=columns,
            definitions=definitions,
            file_type="xlsx",
            money_unit=""
        )
        
        # 儲存
        os.makedirs(output_dir, exist_ok=True)
        
        if university_id:
            # 使用中文報表名稱作為檔名（不加學校ID前綴）
            clean_report_name = clean_filename(report_info['name'])
            output_filename = f"{clean_report_name}.xlsx"
        else:
            # 使用中文報表名稱作為檔名
            clean_report_name = clean_filename(report_info['name'])
            output_filename = f"{clean_report_name}.xlsx"
            
        output_path = os.path.join(output_dir, output_filename)
        generator.save(output_path)
        
        print("✅ Excel 生成成功\n")
        
    except Exception as e:
        print(f"❌ Excel 生成失敗: {e}")
        import traceback
        traceback.print_exc()
        return
    
    # 6. 顯示結果摘要
    print("=" * 80)
    print("  生成結果摘要")
    print("=" * 80)
    print()
    print(f"📋 報表名稱: {report_info['name']}")
    print(f"📊 表頭欄位: {len(columns)} 個")
    print(f"📦 資料筆數: {len(data)} 筆")
    print(f"📝 統計說明: {len(definitions)} 條")
    print(f"📁 輸出檔案: {os.path.abspath(output_path)}")
    print()


def generate_all_evaluation_reports(limit: int = 1000, output_dir: str = None):
    """
    生成所有校務評鑑報表（統合報表，不分學校）
    
    Args:
        limit: 查詢資料筆數限制
        output_dir: 輸出目錄（如果為None則使用配置的網路路徑 + AllReports）
    """
    print("=" * 80)
    print("  批量生成所有校務評鑑報表")
    print("=" * 80)
    print()
    
    # 載入配置和報表定義
    app_config = load_config()
    evaluation_reports = load_report_definitions(app_config)
    
    # 如果沒有指定輸出目錄，使用配置的網路路徑 + AllReports
    if output_dir is None:
        base_path = get_export_path(app_config)
        output_dir = os.path.join(base_path, "AllReports")
    
    print(f"📁 統合報表匯出路徑: {output_dir}")
    print()
    
    for report_id, info in evaluation_reports.items():
        print(f"🔄 正在處理: {report_id}")
        try:
            generate_evaluation_report(report_id, limit, output_dir, evaluation_reports=evaluation_reports)
            print(f"✅ {report_id} 處理完成\n")
        except Exception as e:
            print(f"❌ {report_id} 處理失敗: {e}\n")
    
    print("🎉 所有報表處理完成！")


def generate_university_reports(university_id: str, limit: int = 1000, base_output_dir: str = "output"):
    """
    生成單學校所有校務評鑑報表
    
    Args:
        university_id: 學校ID
        limit: 查詢資料筆數限制  
        base_output_dir: 基本輸出目錄
    """
    print("=" * 80)
    print(f"  生成學校 {university_id} 的所有校務評鑑報表")
    print("=" * 80)
    print()
    
    # 先查詢學校名稱
    universities = get_university_list()
    if not universities:
        print("❌ 無法取得學校清單")
        return
    
    university_info = next((u for u in universities if u['UNIVERSITY_ID'] == university_id), None)
    if not university_info:
        print(f"❌ 找不到學校 ID: {university_id}")
        return
    
    university_name = university_info['UNIVERSITY_NAME']
    university_key = university_info.get('UNIVERSITY_KEY', None)  # 取得 UNIVERSITY_KEY
    folder_name = f"{university_id}-{university_name}"
    university_output_dir = os.path.join(base_output_dir, folder_name)
    
    print(f"🏠 學校: {university_name}")
    print(f"📁 輸出目錄: {university_output_dir}")
    print()
    
    # 建立目錄
    os.makedirs(university_output_dir, exist_ok=True)
    
    success_count = 0
    total_count = len(EVALUATION_REPORTS)
    
    for report_id, info in EVALUATION_REPORTS.items():
        print(f"🔄 正在處理: {report_id} - {info['name']}")
        try:
            generate_evaluation_report(report_id, limit, university_output_dir, university_id, university_key)
            print(f"   ✅ 成功\n")
            success_count += 1
        except Exception as e:
            print(f"   ❌ 失敗: {e}\n")
    
    print("=" * 80)
    print("  生成結果摘要")
    print("=" * 80)
    print()
    print(f"🏠 學校: {university_name} ({university_id})")
    print(f"📁 輸出目錄: {os.path.abspath(university_output_dir)}")
    print(f"📊 成功報表: {success_count}/{total_count}")
    print()


def generate_all_university_reports(limit: int = 1000, base_output_dir: str = "output"):
    """
    生成所有學校的校務評鑑報表
    
    Args:
        limit: 查詢資料筆數限制
        base_output_dir: 基本輸出目錄
    """
    print("=" * 80)
    print("  批量生成所有學校的校務評鑑報表")
    print("=" * 80)
    print()
    
    # 取得學校清單
    universities = get_university_list()
    if not universities:
        print("❌ 無法取得學校清單")
        return
    
    total_universities = len(universities)
    success_universities = 0
    
    for i, university in enumerate(universities, 1):
        university_id = university['UNIVERSITY_ID']
        university_name = university['UNIVERSITY_NAME']
        
        print(f"🔄 [{i}/{total_universities}] 處理學校: {university_name} ({university_id})")
        
        try:
            generate_university_reports(university_id, limit, base_output_dir)
            success_universities += 1
            print(f"✅ 學校 {university_name} 處理完成\n")
        except Exception as e:
            print(f"❌ 學校 {university_name} 處理失敗: {e}\n")
    
    print("=" * 80)
    print("  整體結果摘要")
    print("=" * 80)
    print()
    print(f"🏠 處理學校: {success_universities}/{total_universities}")
    print(f"📁 輸出目錄: {os.path.abspath(base_output_dir)}")
    print()
    print("🎉 所有學校處理完成！")


def main():
    """主程式"""
    import sys
    
    # 載入配置和報表定義
    app_config = load_config()
    evaluation_reports = load_report_definitions(app_config)
    
    if len(sys.argv) < 2:
        print("校務評鑑報表生成工具")
        print()
        print("使用方式:")
        print("  python evaluation.py [報表ID] [筆數]")
        print("  python evaluation.py all [筆數]        # 生成所有報表")
        print()
        print("範例:")
        print("  python evaluation.py InstitutionalEvaluationCycleTech2")
        print("  python evaluation.py InstitutionalEvaluationCycle1 500")
        print("  python evaluation.py all")
        print()
        print("可用報表:")
        for report_id, info in evaluation_reports.items():
            print(f"  {report_id}: {info['name']}")
        return
    
    if sys.argv[1] == "all":
        limit = int(sys.argv[2]) if len(sys.argv) > 2 else 1000
        generate_all_evaluation_reports(limit)
    else:
        report_id = sys.argv[1]
        limit = int(sys.argv[2]) if len(sys.argv) > 2 else 1000
        generate_evaluation_report(report_id, limit)


if __name__ == "__main__":
    main()