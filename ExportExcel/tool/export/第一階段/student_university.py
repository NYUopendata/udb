"""
學生類報表生成工具 - 支援按學校匯出
從資料庫查詢學生類資料並匯出 Excel 檔案
"""

import sys
import os

# 將父目錄加入路徑以使用共用模組
sys.path.insert(0, os.path.dirname(os.path.dirname(__file__)))

from db_service import DatabaseConnection, DatabaseConfig, ReportDataService
from excel_generator import ExcelGenerator, DefinitionLoader
import re
from datetime import datetime
from student import STUDENT_REPORTS, load_report_definitions, get_export_path, clean_filename, load_config


def get_university_list(config_dict: dict) -> list:
    """
    從資料庫取得學校清單
    
    Args:
        config_dict: 配置字典
        
    Returns:
        學校清單 [(university_id, university_name, university_key, university_type_name), ...]
    """
    # 建立 HEIP 資料庫連線（使用評鑑系統的資料表）
    heip_config = DatabaseConfig(
        server=config_dict['DATABASE_SERVER'],
        database=config_dict.get('HEIP_DATABASE', 'HEIP_114_PRODUCTION'),
        username=config_dict['DATABASE_USERNAME'],
        password=config_dict['DATABASE_PASSWORD']
    )
    
    try:
        with DatabaseConnection(heip_config) as conn:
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
            
            rows = conn.execute_query(query)
            universities = [(row['UNIVERSITY_ID'], row['UNIVERSITY_NAME'], 
                           row['UNIVERSITY_KEY'], row.get('UNIVERSITY_TYPE_NAME', '')) 
                          for row in rows]
            
            print(f"✅ 查詢到 {len(universities)} 所學校")
            return universities
            
    except Exception as e:
        print(f"❌ 查詢學校清單失敗: {e}")
        return None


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
    
    try:
        # 建立 IP 資料庫連線
        ip_config = DatabaseConfig(
            server=app_config['DATABASE_SERVER'],
            database=app_config.get('IP_DATABASE', 'IP_114_PRODUCTION'),
            username=app_config['DATABASE_USERNAME'],
            password=app_config['DATABASE_PASSWORD']
        )
        
        with DatabaseConnection(ip_config) as db:
            # 查詢表頭定義
            query = """
            SELECT SHEET_COLUMN, SHEET_HEADER, SHEET_SEQ
            FROM [dbo].[SBR_REPORT_DISPLAY_FORM]
            WHERE REPORT_ID = ? AND ACTIVE = 'Y' AND STATUS = 'NOW'
            ORDER BY SHEET_SEQ
            """
            
            results = db.execute_query(query, (report_id,))
            
            if results:
                columns = [row['SHEET_COLUMN'] for row in results]
                headers = [row['SHEET_HEADER'] for row in results]
                print(f"   ✅ 從資料庫查到 {len(columns)} 個表頭定義")
                
                # 顯示前幾個對應關係
                print("   📊 資料庫表頭定義:")
                for i, (col, header) in enumerate(zip(columns[:5], headers[:5]), 1):
                    print(f"      {i}. {col} -> {header}")
                if len(columns) > 5:
                    print(f"      ... 還有 {len(columns) - 5} 個欄位")
                    
                return columns, headers
            else:
                print(f"   ⚠️  資料庫中未找到 {report_id} 的表頭定義")
                return None
                
    except Exception as e:
        print(f"   ❌ 查詢表頭定義失敗: {e}")
        return None


def query_student_data(db_connection, db_view: str, limit: int = 1000, university_id: str = None, university_key: str = None):
    """
    查詢學生類資料
    
    Args:
        db_connection: 資料庫連接
        db_view: 視圖名稱
        limit: 最大筆數
        university_id: 學校ID（可選）
        university_key: 學校KEY（可選，優先使用）
        
    Returns:
        資料列表
    """
    # 優先使用 UNIVERSITY_KEY 查詢
    if university_key:
        query = f"""
        SELECT TOP {limit} *
        FROM {db_view}
        WHERE UNIVERSITY_KEY = ?
        ORDER BY YEAR DESC, UNIVERSITY_ID
        """
        results = db_connection.execute_query(query, (university_key,))
    elif university_id:
        query = f"""
        SELECT TOP {limit} *
        FROM {db_view}
        WHERE UNIVERSITY_ID = ?
        ORDER BY YEAR DESC, UNIVERSITY_ID
        """
        results = db_connection.execute_query(query, (university_id,))
    else:
        # 查詢所有資料
        query = f"""
        SELECT TOP {limit} *
        FROM {db_view}
        ORDER BY UNIVERSITY_ID
        """
        results = db_connection.execute_query(query)
    
    return results


def export_university_student_reports(university_id: str, university_name: str, university_key: str, limit: int = 1000):
    """
    匯出指定學校的所有學生類報表
    
    Args:
        university_id: 學校 ID
        university_name: 學校名稱
        university_key: 學校 KEY（用於處理改名學校）
        limit: 每個報表的資料筆數限制
    """
    print(f"\n{'='*80}")
    print(f"🏫 匯出學校: {university_id} - {university_name}")
    print(f"{'='*80}")
    
    # 載入配置
    config_dict = load_config()
    
    # 載入報表定義
    reports = load_report_definitions(config_dict)
    
    # 建立 HEIP 資料庫連線
    db_config = DatabaseConfig(
        server=config_dict['DATABASE_SERVER'],
        database=config_dict.get('HEIP_DATABASE', 'HEIP_114_PRODUCTION'),
        username=config_dict['DATABASE_USERNAME'],
        password=config_dict['DATABASE_PASSWORD']
    )
    
    # 取得匯出路徑
    export_path = get_export_path(config_dict)
    university_folder = os.path.join(export_path, f'{university_id}-{university_name}')
    os.makedirs(university_folder, exist_ok=True)
    
    print(f"📁 匯出目錄: {university_folder}")
    print(f"📊 共有 {len(reports)} 個學生類報表待匯出\n")
    
    success_count = 0
    skip_count = 0
    fail_count = 0
    
    try:
        with DatabaseConnection(db_config) as db:
            for i, (report_id, report_info) in enumerate(reports.items(), 1):
                report_name = report_info['name']
                db_view = report_info['view']
                
                print(f"\n{'─'*80}")
                print(f"進度: [{i}/{len(reports)}] {report_id}")
                print(f"報表: {report_name}")
                print(f"{'─'*80}")
                
                try:
                    # 查詢資料
                    print(f"🔍 查詢資料...")
                    data = query_student_data(db, db_view, limit, university_id, university_key)
                    
                    if not data:
                        print(f"⚠️  查無資料，跳過此報表")
                        skip_count += 1
                        continue
                    
                    print(f"✅ 查詢到 {len(data)} 筆資料")
                    
                    # 取得欄位名稱
                    data_columns = list(data[0].keys())
                    
                    # 從資料庫查詢表頭定義
                    header_info = get_report_headers_from_db(report_id, config_dict)
                    if header_info:
                        db_columns, headers = header_info
                        
                        # 只使用資料庫表頭定義中有的欄位，並按照資料庫定義的順序
                        columns = []
                        final_headers = []
                        missing_columns = []
                        
                        for db_col, db_header in zip(db_columns, headers):
                            if db_col in data_columns:
                                columns.append(db_col)
                                final_headers.append(db_header)
                            else:
                                missing_columns.append(db_col)
                        
                        if missing_columns:
                            print(f"   ⚠️  資料庫定義的欄位在資料中不存在: {missing_columns}")
                        
                        headers = final_headers
                        print(f"   ✅ 實際匯出 {len(columns)} 個欄位（按資料庫順序）")
                    else:
                        columns = data_columns
                        headers = columns
                    
                    # 載入統計說明
                    json_base_path = config_dict.get('JSON_BASE_PATH', '../../../slnOpenInfo/Static/udata/json')
                    academic_year = config_dict.get('ACADEMIC_YEAR', '114')
                    
                    json_file = os.path.join(
                        os.path.dirname(__file__),
                        json_base_path,
                        academic_year,
                        '學生類',
                        f'{report_id}.json'
                    )
                    
                    json_file = os.path.normpath(json_file)
                    
                    definitions = []
                    if os.path.exists(json_file):
                        definitions = DefinitionLoader.load_from_json(json_file)
                        print(f"✅ 載入 {len(definitions)} 條統計說明")
                    else:
                        definitions = [f"本表為{report_name}"]
                    
                    # 清理檔名並建立完整路徑
                    clean_name = clean_filename(report_name)
                    output_file = os.path.join(university_folder, f'{clean_name}.xlsx')
                    
                    # 生成 Excel
                    print(f"📝 生成 Excel: {clean_name}.xlsx")
                    generator = ExcelGenerator(report_name)
                    # 需要將報表名稱作為headers的第一個元素
                    full_headers = [report_name] + headers
                    wb = generator.generate_excel(
                        data=data,
                        headers=full_headers,
                        columns=columns,
                        definitions=definitions,
                        file_type="xlsx",
                        money_unit=""
                    )
                    generator.save(output_file)
                    
                    success_count += 1
                    print(f"✅ {report_id} 匯出成功")
                    
                except Exception as e:
                    fail_count += 1
                    print(f"❌ {report_id} 匯出失敗: {e}")
                    import traceback
                    traceback.print_exc()
    
    except Exception as e:
        print(f"❌ 資料庫連線失敗: {e}")
        return
    
    print(f"\n{'='*80}")
    print(f"🏫 學校 {university_id} - {university_name} 匯出完成")
    print(f"{'='*80}")
    print(f"✅ 成功: {success_count} 個報表")
    print(f"⚠️  跳過: {skip_count} 個報表（無資料）")
    print(f"❌ 失敗: {fail_count} 個報表")
    print(f"📁 匯出位置: {university_folder}")


def export_all_universities(limit: int = 1000):
    """
    匯出所有學校的學生類報表
    
    Args:
        limit: 每個報表的資料筆數限制
    """
    print(f"\n{'='*80}")
    print(f"📊 批次匯出所有學校的學生類報表")
    print(f"{'='*80}")
    
    # 載入配置
    config_dict = load_config()
    
    # 取得學校清單
    universities = get_university_list(config_dict)
    
    if not universities:
        print("❌ 無法取得學校清單")
        return
    
    print(f"\n📋 共有 {len(universities)} 所學校待處理")
    print(f"🔢 每個報表限制: {limit} 筆資料\n")
    
    total_success = 0
    total_fail = 0
    
    for i, (university_id, university_name, university_key, university_type) in enumerate(universities, 1):
        print(f"\n{'═'*80}")
        print(f"處理進度: [{i}/{len(universities)}]")
        print(f"{'═'*80}")
        
        try:
            export_university_student_reports(university_id, university_name, university_key, limit)
            total_success += 1
        except Exception as e:
            total_fail += 1
            print(f"❌ 學校 {university_id} 處理失敗: {e}")
            import traceback
            traceback.print_exc()
    
    print(f"\n{'='*80}")
    print(f"📊 批次匯出完成")
    print(f"{'='*80}")
    print(f"✅ 成功: {total_success} 所學校")
    print(f"❌ 失敗: {total_fail} 所學校")
    print(f"📁 匯出位置: {get_export_path(config_dict)}")


def list_universities():
    """列出所有學校"""
    print(f"\n{'='*80}")
    print(f"📋 學校清單")
    print(f"{'='*80}\n")
    
    config_dict = load_config()
    universities = get_university_list(config_dict)
    
    if not universities:
        print("❌ 無法取得學校清單")
        return
    
    print(f"{'學校代碼':<10} {'學校名稱':<30} {'學校KEY':<15} {'類型'}")
    print("─" * 80)
    
    for university_id, university_name, university_key, university_type in universities:
        print(f"{university_id:<10} {university_name:<30} {university_key:<15} {university_type}")
    
    print(f"\n共 {len(universities)} 所學校")


def main():
    """主程式入口"""
    if len(sys.argv) < 2:
        print("使用方式:")
        print("  python student_university.py university <university_id> [limit]")
        print("    # 匯出指定學校的所有學生類報表")
        print("")
        print("  python student_university.py all_universities [limit]")
        print("    # 匯出所有學校的學生類報表")
        print("")
        print("  python student_university.py list_universities")
        print("    # 列出所有學校清單")
        print("")
        print("範例:")
        print("  python student_university.py university 0001 100")
        print("    # 匯出國立政治大學的所有學生類報表，每個報表限制100筆")
        print("")
        print("  python student_university.py all_universities 50")
        print("    # 匯出所有學校的學生類報表，每個報表限制50筆")
        print("")
        print("  python student_university.py list_universities")
        print("    # 顯示所有可用的學校清單")
        return
    
    command = sys.argv[1]
    
    if command == 'list_universities':
        list_universities()
    elif command == 'university':
        if len(sys.argv) < 3:
            print("❌ 請指定學校 ID")
            print("   使用 'python student_university.py list_universities' 查看學校清單")
            return
        
        university_id = sys.argv[2]
        limit = int(sys.argv[3]) if len(sys.argv) > 3 else 1000
        
        # 取得學校資訊
        config_dict = load_config()
        universities = get_university_list(config_dict)
        
        # 找到對應的學校
        university_info = None
        for uid, uname, ukey, utype in universities:
            if uid == university_id:
                university_info = (uid, uname, ukey)
                break
        
        if not university_info:
            print(f"❌ 找不到學校: {university_id}")
            print("   使用 'python student_university.py list_universities' 查看學校清單")
            return
        
        export_university_student_reports(university_info[0], university_info[1], university_info[2], limit)
        
    elif command == 'all_universities':
        limit = int(sys.argv[2]) if len(sys.argv) > 2 else 1000
        export_all_universities(limit)
    else:
        print(f"❌ 未知命令: {command}")
        print("   使用 'python student_university.py' 查看使用說明")


if __name__ == '__main__':
    main()
