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
env_path = os.path.join(os.path.dirname(__file__), '..', 'config.env')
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

# REPORT_ID 到 VIEW_NAME 的對應表（從原程式複製）
REPORT_VIEW_MAPPING = {
    # 財務類
    'AccountingBalanceSheet': 'OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW',
    'AccountingCashFlowsStatement': 'OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW',
    'AccountingPrivateBalanceSheet': 'OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW',
    'AccountingPrivateCashFlowsStatement': 'OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW',
    'AccountingPrivateTuitionsFeesIncome': 'OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW',
    'AccountingTuitionsFeesIncome': 'OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW',
    
    # 評鑑類
    'InstitutionalEvaluationCycle1': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE1_REPORT_VIEW',
    'InstitutionalEvaluationCycle2': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE2_REPORT_VIEW',
    'InstitutionalEvaluationCycle3': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_REG_CYCLE3_REPORT_VIEW',
    'InstitutionalEvaluationCycleTech1': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE1_REPORT_VIEW',
    'InstitutionalEvaluationCycleTech2': 'OPENDATA_MOE_INSTITUTIONAL_EVALUATION_TVEDB_CYCLE2_REPORT_VIEW',
    
    # 教師類
    'MoePrivateUniversityInsideRegularTeacherPayAndRate': 'OPENDATA_T_MOE_PRIVATE_UNIVERSITY_INSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW',
    'MoeUniversityOutsideRegularTeacherPayAndRate': 'OPENDATA_T_MOE_UNIVERSITY_OUTSIDE_REGULAR_TEACHER_PAY_AND_RATE_REPORT_VIEW',
    'SirdActualTeachingMoreThanBasicTeachHours': 'OPENDATA_T_SIRD_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW',
    'SirdEmplotmentCounselor': 'OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW',
    'SirdPrivateUniversityBackPay': 'OPENDATA_T_SIRD_PRIVATE_UNIVERSITY_RESEARCH_BACK_PAY_REPORT_VIEW',
    'SirdReduceTeachingHours': 'OPENDATA_T_SIRD_REDUCE_TEACHING_HOURS_REPORT_VIEW',
    'SirdRegularTeacherClassHour': 'OPENDATA_SIRD_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW',
    'SirdUniversityActualTeachingMoreThanBasicTeachHours': 'OPENDATA_T_SIRD_UNIVERSITY_ACTUAL_TEACHING_MORE_THAN_BASIC_TEACH_HOURS_REPORT_VIEW',
    'SirdUniversityBasicTeachHours': 'OPENDATA_T_SIRD_UNIVERSITY_BASIC_TEACH_HOURS_REPORT_VIEW',
    'SirdUniversityOutsideTeacherAndRate_New': 'OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_WITH_TEACHER_TYPE_VIEW',
    'SirdUniversityPartTimeTeacherEmploymentSituation': 'OPENDATA_T_SIRD_UNIVERSITY_PARTTIME_TEACHER_EMPLOYMENT_SITUATION_REPORT_VIEW',
    'SirdUniversityPartTimeTeacherNotRehireReasons': 'OPENDATA_T_SIRD_UNIVERSITY_PART_TIME_TEACHER_NOT_REHIRE_REASONS_REPORT_VIEW',
    'SirdUniversityPaymentOfAcademic': 'OPENDATA_T_SIRD_UNIVERSITY_PAYMENT_OF_ACADEMIC_RESEARCH_REPORT_VIEW',
    'SirdUniversityReduceTeachingHours': 'OPENDATA_T_SIRD_UNIVERSITY_REDUCE_TEACHING_HOURS_REPORT_VIEW',
    'SirdUniversityRegularTeacherClassHour': 'OPENDATA_SIRD_UNIVERSITY_TEACHER_STATISTICS_CLASS_HOUR_REPORT_VIEW',
    'SirdUniversityRetirePrivateSchool': 'OPENDATA_T_SIRD_UNIVERSITY_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW',
    'SirdUniversityUnqualifiedAcadDirector': 'OPENDATA_T_SIRD_UNIVERSITY_UNQUALIFIED_ACAD_DIRECTOR_REPORT_VIEW',
    'StatForeignTeacher': 'OPENDATA_STAT_T_FOREIGN_TEACHER_STATISTICS_REPORT_VIEW',
    'StatForeignTeacherUniversity': 'OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW',
    'StatPartTimeTeacher': 'OPENDATA_STAT_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW',
    'StatRegularTeacher': 'OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW',
    'StatUniversityPartTimeTeacher': 'OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW',
    'StatUniversityPartTimeTeacherHourlyFee': 'OPENDATA_T_STAT_UNIVERSITY_PART_TIME_TEACHER_HOURLY_FEE_REPORT_VIEW',
    'StatUniversityRegularTeacher': 'OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_STATISTICS_REPORT_VIEW',
    'StatUniversityRegularTeacherPreparedByAge': 'OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_PREPARE_BY_AGE_REPORT_VIEW',
    'StatUniversityRegularTeacherPreparedByDegree': 'OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_PREPARE_BY_DEGREE_REPORT_VIEW',
    'StatUniversityRegularTeacherPreparedByTotal': 'OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_PREPARE_BY_TOTAL_REPORT_VIEW',
    
    # 校務類
    'SirdAssistancesForStudentResource': 'OPENDATA_U_SIRD_SELF_RAISED_FUNDS_TO_PROVIDE_STUDENT_GRANTS_REPORT_VIEW',
    'SirdMemberOfTheBoardRelativesByBlood': 'OPENDATA_U_SIRD_MEMBER_OF_THE_BOARD_RELATIVES_BY_BLOOD_REPORT_VIEW',
    'SirdRegularAdjunctTeacherRatio': 'OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW',
    'StatAccommodationStatus': 'OPENDATA_U_STAT_ACCOMMODATION_STATUS_REPORT_VIEW',
    'StatStudentDormitory': 'OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW',
    
    # 學生類
    'SirdCollegeGrandPeople': 'OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW',
    'SirdCollegeDepartmentStopRecruitment': 'OPENDATA_S_SIRD_COLLEGE_DEPARTMENT_STOP_RECRUITMENT_REPORT_VIEW',
    'SirdContinuingEducationAndExchangeStudent': 'OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_REPORT_VIEW',
    'SirdContinuingEducationAndExchangeStudent108': 'OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_108_STATISTICS_REPORT_VIEW',
    'SirdGraudatedMasterAndDoctorateThesis': 'OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW',
    'SirdInternshipRightsProtection': 'OPENDATA_S_SIRD_INTERNSHIP_RIGHTS_PROTECTION_REPORT_VIEW',
    'SirdInternshipSituation': 'OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW',
    'SirdSpinOutAndCooperativeEmployees': 'OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW',
    'SirdStudySituationDoubleMajor': 'OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW',
    'SirdStudySituationInterscholastic': 'OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW',
    'SirdStudySituationMinor': 'OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW',
    'SirdUniversityAdjunctAssistant': 'OPENDATA_S_SIRD_UNIVERSITY_ADJUNCTASSISTANT_REPORT_VIEW',
    'SirdUniversityAdjunctAssistantPaymentAmount': 'OPENDATA_S_SIRD_UNIVERSITY_ADJUNCTASSISTANT_PAYMENT_AMOUNT_REPORT_VIEW',
    'SirdUniversityGraudatedMasterAndDoctorateThesis': 'OPENDATA_S_SIRD_UNIVERSITY_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW',
    'SirdUniversityPartTimeStipendSituation': 'OPENDATA_S_SIRD_UNIVERSITY_PARTTIME_STIPEND_SITUATION_REPORT_VIEW',
    'StatDepartmentRegistrationRate': 'OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW',
    'StatDropOutStudent_New': 'OPENDATA_STAT_DROP_OUT_STUDENT_AFTER_111_STATISTICS_REPORT_VIEW',
    'StatForeignGraduateStudent108': 'OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW',
    'StatForeignStudent': 'OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW',
    'StatForeignStudentGroupByIdentity': 'OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW',
    'StatGraduateStudent': 'OPENDATA_S_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW',
    'StatNewStudent': 'OPENDATA_STAT_S_NEW_STUDENT_STATISTICS_REPORT_VIEW',
    'StatOutlandStudent': 'OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW',
    'StatStudent': 'OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW',
    'StatStudentChina': 'OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW',
    'StatStudentOverseasHK': 'OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW',
    'StatSuspendStudent_New': 'OPENDATA_STAT_SUSPEND_STUDENT_AFTER111_STATISTICS_REPORT_VIEW',
    'StatSystemRegistrationRate': 'OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW',
    'StatUniversityDropOutStudent_New': 'OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW',
    'StatUniversityForeignGraduateStudent108': 'OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW',
    'StatUniversityGraduateStudent': 'OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW',
    'StatUniversityRegistrationRate': 'OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW',
    'StatUniversityStudent': 'OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW',
    'StatUniversitySuspendStudent_New': 'OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_AFTER111_STATISTICS_REPORT_VIEW',
    'StudbUniversityStudentSchoolAttendanceRate': 'OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW',
    
    # 研究類
    'SirdDerivatives': 'OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW',
    'SirdIndustryCooperativeResearchProject': 'OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW',
    'SirdIndustryCooperativeResearchProjectRatio': 'OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW',
}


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


def get_report_category(report_id):
    """根據報表 ID 判斷報表類別"""
    if report_id.startswith('Accounting'):
        return '財務類'
    elif report_id.startswith('InstitutionalEvaluation'):
        return '校務評鑑'
    elif report_id.startswith('Moe') or report_id.startswith('Stat') and ('Teacher' in report_id or 'PartTime' in report_id) or report_id.startswith('Sird') and any(x in report_id for x in ['Teaching', 'Teacher', 'Counselor', 'BackPay', 'PaymentOf', 'Retire', 'Unqualified', 'BasicTeach', 'ActualTeaching']):
        return '教職類'
    elif report_id.startswith('Sird') and any(x in report_id for x in ['Derivatives', 'Industry', 'SpinOut']):
        return '研究類'
    elif report_id.startswith('Sird') and any(x in report_id for x in ['Assistances', 'Member', 'Regular', 'Accommodation', 'Dormitory']):
        return '校務類'
    elif report_id.startswith('Stat') and 'Accommodation' in report_id or report_id.startswith('Stat') and 'Dormitory' in report_id:
        return '校務類'
    elif report_id.startswith('Stat') and ('Student' in report_id or 'Registration' in report_id) or report_id.startswith('Sird') and any(x in report_id for x in ['College', 'Continuing', 'Graudated', 'Internship', 'Student', 'Adjunct', 'PartTime', 'StudySituation']) or report_id.startswith('Studb'):
        return '學生類'
    else:
        return '校務評鑑'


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
    
    data_active_status = os.getenv('DATA_ACTIVE_STATUS', 'N')
    
    # 優先使用 UNIVERSITY_KEY 查詢（處理改名學校）
    if university_key:
        query = f"""
        SELECT * FROM {view_name} 
        WHERE ACTIVE = '{data_active_status}' 
          AND UNIVERSITY_KEY = ?
        """
        params = (university_key,)
    else:
        query = f"""
        SELECT * FROM {view_name} 
        WHERE ACTIVE = '{data_active_status}' 
          AND UNIVERSITY_ID = ?
        """
        params = (university_id,)
    
    try:
        data = heip_conn.execute_query(query, params)
        
        if not data or len(data) == 0:
            print(f"{thread_prefix}⚠️  無資料: {report_id} (學校: {university_id})")
            heip_conn.close()
            return True  # 無資料視為正常，不算失敗
        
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
    
    print(f"🏠 學校: {university_name} ({university_id})")
    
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
    university_output_dir = os.path.join(base_output_dir, "第一階段檢核", folder_name)
    os.makedirs(university_output_dir, exist_ok=True)
    
    print(f"📁 輸出目錄: {university_output_dir}\n")
    
    # 取得報表清單
    reports = get_first_stage_report_list()
    print(f"📊 報表數量: {len(reports)}\n")
    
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
    
    # 使用 5 個執行緒平行處理
    max_workers = 5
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
        
        print(f"\n🔄 [{i}/{total_universities}] 處理學校: {university_name} ({university_id})")
        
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
