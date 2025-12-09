"""
學生類報表生成工具
從資料庫查詢學生類資料並匯出 Excel 檔案
"""

import sys
import os
import re
from datetime import datetime

# 將父目錄加入路徑以使用共用模組
sys.path.insert(0, os.path.dirname(os.path.dirname(__file__)))

from db_service import DatabaseConnection, DatabaseConfig, ReportDataService
from excel_generator import ExcelGenerator, DefinitionLoader


# 學生類報表定義 - 根據 Student.cs 中的報表和實際資料庫視圖名稱
STUDENT_REPORTS = {
    'StatStudent': {
        'name': '學1-1.正式學籍在學學生人數-以「系(所)」統計',
        'view': 'OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatUniversityStudent': {
        'name': '學1-2.正式學籍在學學生人數-以「校(含學制班別)」統計',
        'view': 'OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatGraduateStudent': {
        'name': '學2-1.畢業生人數-以「系(所)」統計',
        'view': 'OPENDATA_S_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatUniversityGraduateStudent': {
        'name': '學2-2.畢業生人數-以「校(含學制班別)」統計',
        'view': 'OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatStudentOverseasHK': {
        'name': '學3-1.境外學生(港澳生)人數-以「系(所)」統計',
        'view': 'OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatStudentChina': {
        'name': '學3-2.境外學生(陸生)人數-以「系(所)」統計',
        'view': 'OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdProlongedStudyStudent': {
        'name': '學4.延長修業學生人數',
        'view': 'OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdStudySituationInterscholastic': {
        'name': '學5-1.跨校修讀輔系、雙主修、學分學程人數',
        'view': 'OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdContinuingEducationAndExchangeStudent108': {
        'name': '學5-2.推廣教育及交換生人數',
        'view': 'OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_108_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdStudySituationMinor': {
        'name': '學5-3.學生修讀輔系人數',
        'view': 'OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdStudySituationDoubleMajor': {
        'name': '學5-4.學生修讀雙主修人數',
        'view': 'OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatDepartmentRegistrationRate': {
        'name': '學6-1.新生註冊率-以「系(所)」統計',
        'view': 'OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatSystemRegistrationRate': {
        'name': '學6-2.新生註冊率-以「學制」統計',
        'view': 'OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatUniversityRegistrationRate': {
        'name': '學6-3.新生註冊率-以「校」統計',
        'view': 'OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatDropOutStudent': {
        'name': '學7-1.退學學生人數-以「系(所)」統計',
        'view': 'OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatSuspendStudent': {
        'name': '學7-2.休學學生人數-以「系(所)」統計',
        'view': 'OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatUniversityDropOutStudent': {
        'name': '學7-3.退學學生人數-以「校(含學制班別)」統計',
        'view': 'OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatUniversitySuspendStudent': {
        'name': '學7-4.休學學生人數-以「校(含學制班別)」統計',
        'view': 'OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdUniversityParticipation': {
        'name': '學8.學生參與學校事務與公共事務',
        'view': 'OPENDATA_S_SIRD_UNIVERSITY_PARTICIPATION_REPORT_VIEW',
        'category': '學生類'
    },
    'StudbUniversityStudentSchoolAttendanceRate': {
        'name': '學9.學生出席率統計',
        'view': 'OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdCollegeGrandPeople': {
        'name': '學10.經濟弱勢學生人數',
        'view': 'OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW',
        'category': '學生類'
    },
    'StatForeignStudentGroupByIdentity': {
        'name': '學11-1.境外學生人數-以「系(所)」統計',
        'view': 'OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatOutlandStudent': {
        'name': '學11-2.境外學生人數-以「校」統計',
        'view': 'OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatForeignStudent': {
        'name': '學11-3.境外學生(外籍生)人數-以「系(所)」統計',
        'view': 'OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatForeignGraduateStudent108': {
        'name': '學11-4.境外學生(外籍生)畢業人數-以「系(所)」統計',
        'view': 'OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatUniversityForeignGraduateStudent108': {
        'name': '學11-5.境外學生(外籍生)畢業人數-以「校」統計',
        'view': 'OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdJointDualDegreeStudent108': {
        'name': '學12-1.雙聯學制學生人數',
        'view': 'OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_STUDENT_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdJointDualTransnationalDegree108': {
        'name': '學12-2.境外專班學生人數',
        'view': 'OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdJointDualDegreeCase108': {
        'name': '學12-3.雙聯學制合作案件數',
        'view': 'OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdGraudatedMasterAndDoctorateThesis': {
        'name': '學13-1.博碩士學位論文-以「系(所)」統計',
        'view': 'OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW',
        'category': '學生類'
    },
    'SirdUniversityGraudatedMasterAndDoctorateThesis': {
        'name': '學13-2.博碩士學位論文-以「校」統計',
        'view': 'OPENDATA_S_SIRD_UNIVERSITY_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW',
        'category': '學生類'
    },
    'SirdUniversityAdjunctAssistant': {
        'name': '學14-1.兼任助理人數',
        'view': 'OPENDATA_S_SIRD_UNIVERSITY_ADJUNCTASSISTANT_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdUniversityPartTimeStipendSituation': {
        'name': '學14-2.兼任助理時薪及平均工作時數',
        'view': 'OPENDATA_S_SIRD_UNIVERSITY_PARTTIME_STIPEND_SITUATION_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdUniversityAdjunctAssistantPaymentAmount': {
        'name': '學14-3.兼任助理年度支領金額',
        'view': 'OPENDATA_S_SIRD_UNIVERSITY_ADJUNCTASSISTANT_PAYMENT_AMOUNT_REPORT_VIEW',
        'category': '學生類'
    },
    'SirdInternshipSituation': {
        'name': '學15-1.學生校外實習情形',
        'view': 'OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW',
        'category': '學生類'
    },
    'SirdInternshipRightsProtection': {
        'name': '學15-2.學生校外實習權益保障',
        'view': 'OPENDATA_S_SIRD_INTERNSHIP_RIGHTS_PROTECTION_REPORT_VIEW',
        'category': '學生類'
    },
    'StatSuspendStudent_New': {
        'name': '學16-1.休學學生人數(新)-以「系(所)」統計',
        'view': 'OPENDATA_STAT_SUSPEND_STUDENT_AFTER111_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatUniversitySuspendStudent_New': {
        'name': '學16-2.休學學生人數(新)-以「校(含學制班別)」統計',
        'view': 'OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_AFTER111_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatDropOutStudent_New': {
        'name': '學17-1.退學學生人數(新)-以「系(所)」統計',
        'view': 'OPENDATA_STAT_DROP_OUT_STUDENT_AFTER_111_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    },
    'StatUniversityDropOutStudent_New': {
        'name': '學17-2.退學學生人數(新)-以「校(含學制班別)」統計',
        'view': 'OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_AFTER111_STATISTICS_REPORT_VIEW',
        'category': '學生類'
    }
}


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
            # 查詢學生類報表定義
            query = """
            SELECT REPORT_ID, REPORT_NAME
            FROM SBR_REPORT_DISPLAY
            WHERE REPORT_ID IN (
                'StatStudent', 'StatUniversityStudent', 'StatGraduateStudent', 
                'StatUniversityGraduateStudent', 'StatStudentOverseasHK', 'StatStudentChina',
                'SirdProlongedStudyStudent', 'SirdStudySituationInterscholastic',
                'SirdContinuingEducationAndExchangeStudent108', 'SirdStudySituationMinor',
                'SirdStudySituationDoubleMajor', 'StatDepartmentRegistrationRate',
                'StatSystemRegistrationRate', 'StatUniversityRegistrationRate',
                'StatDropOutStudent', 'StatSuspendStudent', 'StatUniversityDropOutStudent',
                'StatUniversitySuspendStudent', 'SirdUniversityParticipation',
                'StudbUniversityStudentSchoolAttendanceRate', 'SirdCollegeGrandPeople',
                'StatForeignStudentGroupByIdentity', 'StatOutlandStudent', 'StatForeignStudent',
                'StatForeignGraduateStudent108', 'StatUniversityForeignGraduateStudent108',
                'SirdJointDualDegreeStudent108', 'SirdJointDualTransnationalDegree108',
                'SirdJointDualDegreeCase108', 'SirdGraudatedMasterAndDoctorateThesis',
                'SirdUniversityGraudatedMasterAndDoctorateThesis', 'SirdUniversityAdjunctAssistant',
                'SirdUniversityPartTimeStipendSituation', 'SirdUniversityAdjunctAssistantPaymentAmount',
                'SirdInternshipSituation', 'SirdInternshipRightsProtection',
                'StatSuspendStudent_New', 'StatUniversitySuspendStudent_New',
                'StatDropOutStudent_New', 'StatUniversityDropOutStudent_New'
            )
            ORDER BY REPORT_ID
            """
            
            rows = conn.execute_query(query)
            
            for row in rows:
                report_id = row['REPORT_ID']
                report_name = row['REPORT_NAME']
                
                # 使用預設定義的 view 和 category
                if report_id in STUDENT_REPORTS:
                    reports[report_id] = {
                        'name': report_name,
                        'view': STUDENT_REPORTS[report_id]['view'],
                        'category': '學生類'
                    }
                    
            print(f"✅ 從資料庫載入 {len(reports)} 個學生類報表定義")
    
    except Exception as e:
        print(f"❌ 載入報表定義失敗: {e}")
        print(f"   使用預設報表定義")
        return STUDENT_REPORTS
    
    return reports if reports else STUDENT_REPORTS


def get_export_path(config_dict: dict) -> str:
    """
    取得匯出路徑，並替換日期變數
    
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
        print(f"⚠️  配置檔案不存在: {env_file}")
        
    return config_dict


def export_student_report(report_id: str, limit: int = 1000):
    """
    匯出學生類報表
    
    Args:
        report_id: 報表 ID
        limit: 資料筆數限制
    """
    print(f"\n{'='*80}")
    print(f"📊 匯出學生類報表: {report_id}")
    print(f"{'='*80}")
    
    # 載入配置
    config_dict = load_config()
    
    # 載入報表定義
    reports = load_report_definitions(config_dict)
    
    if report_id not in reports:
        print(f"❌ 找不到報表定義: {report_id}")
        print(f"   可用的報表: {', '.join(reports.keys())}")
        return
    
    report_info = reports[report_id]
    report_name = report_info['name']
    db_view = report_info['view']
    category = report_info['category']
    
    print(f"📋 報表名稱: {report_name}")
    print(f"📊 資料視圖: {db_view}")
    print(f"📂 報表類別: {category}")
    print(f"🔢 資料限制: {limit} 筆")
    
    # 建立 HEIP 資料庫連線
    db_config = DatabaseConfig(
        server=config_dict['DATABASE_SERVER'],
        database=config_dict.get('HEIP_DATABASE', 'HEIP_114_PRODUCTION'),
        username=config_dict['DATABASE_USERNAME'],
        password=config_dict['DATABASE_PASSWORD']
    )
    
    try:
        with DatabaseConnection(db_config) as db:
            # 查詢資料
            print(f"\n🔍 正在查詢資料...")
            query = f"SELECT TOP {limit} * FROM {db_view} ORDER BY UNIVERSITY_ID"
            data = db.execute_query(query)
            
            if not data:
                print(f"⚠️  查無資料")
                return
            
            print(f"✅ 查詢到 {len(data)} 筆資料")
            
            # 取得欄位名稱
            data_columns = list(data[0].keys())
            print(f"📋 資料欄位數: {len(data_columns)}")
            
            # 從資料庫查詢表頭定義
            header_info = get_report_headers_from_db(report_id, config_dict)
            if header_info:
                db_columns, headers = header_info
                print(f"   📊 資料庫定義欄位: {len(db_columns)} 個")
                
                # 只使用資料庫表頭定義中有的欄位，並按照資料庫定義的順序
                # 檢查資料庫定義的欄位是否都存在於實際資料中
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
                print(f"   ✅ 實際匯出欄位: {len(columns)} 個（按資料庫順序）")
            else:
                print("   使用原始欄位名稱作為表頭")
                columns = data_columns
                headers = columns
            
            # 載入統計說明
            json_base_path = config_dict.get('JSON_BASE_PATH', '../../../slnOpenInfo/Static/udata/json')
            academic_year = config_dict.get('ACADEMIC_YEAR', '114')
            
            # 學生類的 JSON 路徑
            json_file = os.path.join(
                os.path.dirname(__file__),
                json_base_path,
                academic_year,
                '學生類',
                f'{report_id}.json'
            )
            
            json_file = os.path.normpath(json_file)
            print(f"\n📄 統計說明檔案: {json_file}")
            
            definitions = []
            if os.path.exists(json_file):
                definitions = DefinitionLoader.load_from_json(json_file)
                print(f"✅ 載入 {len(definitions)} 條統計說明")
            else:
                print(f"⚠️  統計說明檔案不存在，使用預設說明")
                definitions = [f"本表為{report_name}"]
            
            # 取得匯出路徑
            export_path = get_export_path(config_dict)
            all_reports_path = os.path.join(export_path, 'AllReports')
            os.makedirs(all_reports_path, exist_ok=True)
            
            # 清理檔名並建立完整路徑
            clean_name = clean_filename(report_name)
            output_file = os.path.join(all_reports_path, f'{clean_name}.xlsx')
            
            print(f"\n📁 匯出路徑: {output_file}")
            
            # 生成 Excel
            print(f"\n📝 正在生成 Excel 檔案...")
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
            
            print(f"✅ Excel 檔案已生成")
            print(f"   檔案位置: {output_file}")
            
    except Exception as e:
        print(f"❌ 匯出失敗: {e}")
        import traceback
        traceback.print_exc()


def get_report_headers_from_db(report_id: str, config: dict):
    """
    從 SBR_REPORT_DISPLAY_FORM 表查詢報表表頭定義
    
    Args:
        report_id: 報表 ID
        config: 配置字典
        
    Returns:
        tuple: (columns, headers) 或 None
    """
    print(f"   正在從資料庫查詢 {report_id} 的表頭定義...")
    
    try:
        # 建立 IP 資料庫連線
        ip_config = DatabaseConfig(
            server=config['DATABASE_SERVER'],
            database=config.get('IP_DATABASE', 'IP_114_PRODUCTION'),
            username=config['DATABASE_USERNAME'],
            password=config['DATABASE_PASSWORD']
        )
        
        with DatabaseConnection(ip_config) as db:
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
                print(f"   ✅ 從資料庫查到 {len(headers)} 個表頭定義")
                
                # 顯示對應關係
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


def export_all_student_reports(limit: int = 1000):
    """
    匯出所有學生類報表
    
    Args:
        limit: 每個報表的資料筆數限制
    """
    print(f"\n{'='*80}")
    print(f"📊 批次匯出所有學生類報表")
    print(f"{'='*80}")
    
    # 載入配置
    config_dict = load_config()
    
    # 載入報表定義
    reports = load_report_definitions(config_dict)
    
    print(f"\n📋 共有 {len(reports)} 個學生類報表待匯出")
    print(f"🔢 每個報表限制: {limit} 筆資料\n")
    
    success_count = 0
    fail_count = 0
    
    for i, report_id in enumerate(reports.keys(), 1):
        print(f"\n{'─'*80}")
        print(f"進度: [{i}/{len(reports)}] 正在處理: {report_id}")
        print(f"{'─'*80}")
        
        try:
            export_student_report(report_id, limit)
            success_count += 1
            print(f"✅ {report_id} 匯出成功")
        except Exception as e:
            fail_count += 1
            print(f"❌ {report_id} 匯出失敗: {e}")
    
    print(f"\n{'='*80}")
    print(f"📊 批次匯出完成")
    print(f"{'='*80}")
    print(f"✅ 成功: {success_count} 個報表")
    print(f"❌ 失敗: {fail_count} 個報表")
    print(f"📁 匯出位置: {get_export_path(config_dict)}")


def main():
    """主程式入口"""
    if len(sys.argv) < 2:
        print("使用方式:")
        print("  python student.py <report_id> [limit]        # 匯出單一報表")
        print("  python student.py all [limit]                # 匯出所有報表")
        print("\n範例:")
        print("  python student.py StatStudent 500            # 匯出學1-1報表，限制500筆")
        print("  python student.py all 100                    # 匯出所有報表，每個限制100筆")
        print("\n可用的報表 ID:")
        for report_id, info in STUDENT_REPORTS.items():
            print(f"  {report_id:45} - {info['name']}")
        return
    
    command = sys.argv[1]
    limit = int(sys.argv[2]) if len(sys.argv) > 2 else 1000
    
    if command == 'all':
        export_all_student_reports(limit)
    else:
        export_student_report(command, limit)


if __name__ == '__main__':
    main()
