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
env_path = os.path.join(os.path.dirname(__file__), '..', 'config.env')
load_dotenv(env_path)

# 載入報表 VIEW 對應（從同一資料夾讀取）
view_mapping_path = os.path.join(os.path.dirname(__file__), 'report_view_mapping.env')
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
    view_mapping_path = os.path.join(os.path.dirname(__file__), 'report_view_mapping.env')
    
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

# 舊的字典定義（保留作為備份，但不使用）
_REPORT_VIEW_MAPPING_BACKUP = {
    # 財務類
    'AccountingBalanceSheet': 'OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW',
    'AccountingCashFlowsStatement': 'OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW',
    'AccountingFinanceUrl': 'OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW',
    'AccountingPrivateBalanceOfPayments': 'OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW',
    'AccountingPrivateBalanceSheet': 'OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW',
    'AccountingPrivateCapitalExpenditures': 'OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW',
    'AccountingPrivateCashFlowsStatement': 'OPENDATA_ACCOUNTING_CASH_FLOWS_STATEMENT_REPORT_VIEW',
    'AccountingPrivateCurrentExpenditure': 'OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW',
    'AccountingPrivateFinanceRatioAndMonitoringIndicator': 'OPENDATA_ACCOUNTING_PRIVATE_FINANCE_RATIO_REPORT_VIEW',
    'AccountingPrivateFinanceUrl': 'OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW',
    'AccountingPrivateFinancialStatusFollowUp': 'OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW',
    'AccountingPrivateIncome': 'OPENDATA_ACCOUNTING_PRIVATE_INCOME_STATISTICS_REPORT_VIEW',
    'AccountingPrivateTuitionsFeesIncome': 'OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW',
    'AccountingPublicFinanceRatio': 'OPENDATA_ACCOUNTING_PUBLIC_FINANCE_RATIO_REPORT_VIEW',
    'AccountingPublicFinancialStatusFollowUp': 'OPENDATA_ACCOUNTING_PUBLIC_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW',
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
    'SirdUniversityFullTeacherLvUpAndRate': 'OPENDATA_T_SIRD_UNIVERSITY_FULL_TEACHER_LV_UP_AND_RATE_REPORT_VIEW',
    'SirdUniversityOutsideTeacherAndRate': 'OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW',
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
    'StatUniversityRegularTeacherYearRatio': 'OPENDATA_T_STAT_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW',
    'StatUniversityTeacherStudentRatio': 'OPENDATA_T_STAT_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW',
    
    # 校務類
    'MoeBalanceOfStudents': 'OPENDATA_MOE_U_BALANCE_OF_STUDENTS_REPORT_VIEW',
    'MoeBranchSummary': 'OPENDATA_MOE_U_BRANCH_SUMMARY_REPORT_VIEW',
    'MoeCoursesForStudents': 'OPENDATA_MOE_U_COURSES_FOR_STUDENTS_REPORT_VIEW',
    'MoeDivision': 'OPENDATA_MOE_U_DIVISION_REPORT_VIEW',
    'MoeDivisionCourses': 'OPENDATA_MOE_U_DIVISION_COURSES_REPORT_VIEW',
    'MoeEnrollmentRate': 'OPENDATA_MOE_U_ENROLLMENT_RATE_REPORT_VIEW',
    'MoeInstitutionalInformation': 'OPENDATA_MOE_U_INSTITUTIONAL_INFORMATION_REPORT_VIEW',
    'MoeSummaryStudentGraduateSituation': 'OPENDATA_MOE_U_SUMMARY_STUDENT_GRADUATE_SITUATION_REPORT_VIEW',
    'MoeTuitionsFeesWavier': 'OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW',
    'SirdAccreditation': 'OPENDATA_U_SIRD_ACCREDITATION_REPORT_VIEW',
    'SirdAssistancesForStudent': 'OPENDATA_U_SIRD_ASSISTANCES_FOR_STUDENT_REPORT_VIEW',
    'SirdAssistancesForStudentResource': 'OPENDATA_U_SIRD_SELF_RAISED_FUNDS_TO_PROVIDE_STUDENT_GRANTS_REPORT_VIEW',
    'SirdCoursesAndRatio': 'OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW',
    'SirdDirectorAndSupervisorList': 'OPENDATA_U_SIRD_DIRECTOR_AND_SUPERVISOR_LIST_REPORT_VIEW',
    'SirdGraduateEarn': 'OPENDATA_U_SIRD_GRADUATE_EARN_REPORT_VIEW',
    'SirdIRWebsiteList': 'OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW',
    'SirdMemberOfTheBoardRelativesByBlood': 'OPENDATA_U_SIRD_MEMBER_OF_THE_BOARD_RELATIVES_BY_BLOOD_REPORT_VIEW',
    'SirdRegularAdjunctTeacherRatio': 'OPENDATA_U_SIRD_REGULAR_ADJUNCT_TEACHER_RATIO_REPORT_VIEW',
    'SirdRequiredElectiveSubjectEarn': 'OPENDATA_U_SIRD_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW',
    'SirdSchoolEstablishForeighnLanguageTeaching': 'OPENDATA_U_SIRD_SCHOOL_ESTABLISH_FOREIGHN_LANGUAGE_TEACHING_STASTIC_VIEW',
    'SirdSchoolFeesChargesStandards': 'OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW',
    'SirdSchoolFunding': 'OPENDATA_U_SIRD_SCHOOL_FUNDING_REPORT_VIEW',
    'SirdTuitionTollCollege': 'OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW',
    'SirdTuitionTollCollege_New': 'OPENDATA_SIRD_U_TUITION_TOLL_COLLEGE_REPORT_VIEW',
    'SirdUniversityBasicInformationUrl': 'OPENDATA_U_SIRD_UNIVERSITY_BASIC_INFORMATION_URL_REPORT_VIEW',
    'SirdUniversityGovernment': 'OPENDATA_U_SIRD_UNIVERSITY_GOVERNMENT_REPORT_VIEW',
    'StatAccommodationStatus': 'OPENDATA_U_STAT_ACCOMMODATION_STATUS_REPORT_VIEW',
    'StatAdministrationStaff': 'OPENDATA_STAT_U_ADMINISTRATION_STAFF_REPORT_VIEW',
    'StatAdministrationStaffByDepartment': 'OPENDATA_STAT_U_ADMINISTRATION_STAFF_BY_DEPARTMENT_REPORT_VIEW',
    'StatAidingPlan': 'OPENDATA_STAT_U_AIDING_PLAN_REPORT_VIEW',
    'StatInternationalStudentsCountry': 'OPENDATA_STAT_U_INTERNATIONAL_STUDENTS_COUNTRY_REPORT_VIEW',
    'StatInternationalStudentsCountrySummary': 'OPENDATA_STAT_U_INTERNATIONAL_STUDENTS_COUNTRY_SUMMARY_REPORT_VIEW',
    'StatInternationalStudentsNew': 'OPENDATA_STAT_U_INTERNATIONAL_STUDENTS_NEW_REPORT_VIEW',
    'StatInternationalStudentsNewSummary': 'OPENDATA_STAT_U_INTERNATIONAL_STUDENTS_NEW_SUMMARY_REPORT_VIEW',
    'StatLibary': 'OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW',
    'StatLibaryBookInforMationFunding': 'OPENDATA_STAT_U_LIBARY_BOOK_INFOR_MATION_FUNDING_REPORT_VIEW',
    'StatNewStudents': 'OPENDATA_STAT_U_NEW_STUDENTS_REPORT_VIEW',
    'StatOpenInfoUrlAndInnovation': 'OPENDATA_STAT_U_OPEN_INFO_URL_AND_INNOVATION_REPORT_VIEW',
    'StatSchoolBuildingsAndArea': 'OPENDATA_STAT_U_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW',
    'StatSchoolLandArea': 'OPENDATA_STAT_U_SCHOOL_LAND_AREA_REPORT_VIEW',
    'StatStudentDormitory': 'OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW',
    'StatStudents': 'OPENDATA_STAT_U_STUDENTS_REPORT_VIEW',
    'StatUniversityParticipation': 'OPENDATA_STAT_U_UNIVERSITY_PARTICIPATION_REPORT_VIEW',
    
    # 學生類
    'SirdCollegeGrandPeople': 'OPENDATA_S_SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO_VIEW',
    'SirdContinuingEducationAndExchangeStudent108': 'OPENDATA_S_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_108_STATISTICS_REPORT_VIEW',
    'SirdGraudatedMasterAndDoctorateThesis': 'OPENDATA_S_SIRD_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW',
    'SirdInternshipRightsProtection': 'OPENDATA_S_SIRD_INTERNSHIP_RIGHTS_PROTECTION_REPORT_VIEW',
    'SirdInternshipSituation': 'OPENDATA_S_SIRD_RETIRE_REPORT_PRIVATE_SCHOOL_VIEW',
    'SirdJointDualDegreeCase108': 'OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_CASE_REPORT_VIEW',
    'SirdJointDualDegreeStudent108': 'OPENDATA_S_SIRD_JOINT_DUAL_DEGREE_STUDENT_REPORT_VIEW',
    'SirdJointDualTransnationalDegree108': 'OPENDATA_S_SIRD_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW',
    'SirdProlongedStudyStudent': 'OPENDATA_S_SIRD_PROLONGED_STUDY_STUDENT_REPORT_VIEW',
    'SirdStudySituationDoubleMajor': 'OPENDATA_SIRD_STUDY_SITUATION_DOUBLE_MAJOR_STATISTICS_REPORT_VIEW',
    'SirdStudySituationInterscholastic': 'OPENDATA_SIRD_S_STUDY_SITUATION_INTERSCHOLASTIC_STATISTICS_REPORT_VIEW',
    'SirdStudySituationMinor': 'OPENDATA_SIRD_STUDY_SITUATION_MINOR_STATISTICS_REPORT_VIEW',
    'SirdUniversityAdjunctAssistant': 'OPENDATA_S_SIRD_UNIVERSITY_ADJUNCTASSISTANT_REPORT_VIEW',
    'SirdUniversityAdjunctAssistantPaymentAmount': 'OPENDATA_S_SIRD_UNIVERSITY_ADJUNCTASSISTANT_PAYMENT_AMOUNT_REPORT_VIEW',
    'SirdUniversityGraudatedMasterAndDoctorateThesis': 'OPENDATA_S_SIRD_UNIVERSITY_GRAUDATED_MASTER_AND_DOCTORATE_THESIS_VIEW',
    'SirdUniversityParticipation': 'OPENDATA_S_SIRD_UNIVERSITY_PARTICIPATION_REPORT_VIEW',
    'SirdUniversityPartTimeStipendSituation': 'OPENDATA_S_SIRD_UNIVERSITY_PARTTIME_STIPEND_SITUATION_REPORT_VIEW',
    'StatDepartmentRegistrationRate': 'OPENDATA_STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS_REPORT_VIEW',
    'StatDropOutStudent': 'OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW',
    'StatDropOutStudent_New': 'OPENDATA_STAT_DROP_OUT_STUDENT_AFTER_111_STATISTICS_REPORT_VIEW',
    'StatForeignGraduateStudent108': 'OPENDATA_S_STAT_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW',
    'StatForeignStudent': 'OPENDATA_STAT_S_STUDENT_FOREIGN_STATISTICS_REPORT_VIEW',
    'StatForeignStudentGroupByIdentity': 'OPENDATA_S_STAT_FOREIGN_STUDENT_GROUPBY_IDENTITY_STATISTICS_REPORT_VIEW',
    'StatGraduateStudent': 'OPENDATA_S_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW',
    'StatOutlandStudent': 'OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW',
    'StatStudent': 'OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW',
    'StatStudentChina': 'OPENDATA_STAT_S_STUDENT_CHINA_STATISTICS_REPORT_VIEW',
    'StatStudentOverseasHK': 'OPENDATA_STAT_S_STUDENT_OVERSEAS_HK_STATISTICS_REPORT_VIEW',
    'StatSuspendStudent': 'OPENDATA_STAT_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW',
    'StatSuspendStudent_New': 'OPENDATA_STAT_SUSPEND_STUDENT_AFTER111_STATISTICS_REPORT_VIEW',
    'StatSystemRegistrationRate': 'OPENDATA_STAT_SYSTEM_REGISTRATION_RATE_STATISTICS_REPORT_VIEW',
    'StatUniversityDropOutStudent': 'OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW',
    'StatUniversityDropOutStudent_New': 'OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW_NEW',
    'StatUniversityForeignGraduateStudent108': 'OPENDATA_S_STAT_UNIVERSITY_FOREIGN_GRADUATE_STUDENT_108_STATISTICS_REPORT_VIEW',
    'StatUniversityGraduateStudent': 'OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW',
    'StatUniversityRegistrationRate': 'OPENDATA_STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS_REPORT_VIEW',
    'StatUniversityStudent': 'OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW',
    'StatUniversitySuspendStudent': 'OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW',
    'StatUniversitySuspendStudent_New': 'OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_AFTER111_STATISTICS_REPORT_VIEW',
    'StudbUniversityStudentSchoolAttendanceRate': 'OPENDATA_S_STUDB_UNIVERSITY_STUDENT_SCHOOL_ATTENDANCE_RATE_REPORT_VIEW',
    
    # 研究類
    'SirdDerivatives': 'OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW',
    'SirdIndustryCooperativeResearchProject': 'OPENDATA_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_REPORT_VIEW',
    'SirdIndustryCooperativeResearchProjectRatio': 'OPENDATA_R_SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT_RATIO_REPORT_VIEW',
    'SirdIntellectualPropertyUse': 'OPENDATA_R_SIRD_INTELLECTUAL_PROPERTY_USE_REPORT_VIEW',
    'SirdPatentAndAuthorizedCountRatio': 'OPENDATA_R_SIRD_PATENT_AND_AUTHORIZED_COUNT_RATIO_REPORT_VIEW',
    'SirdRegularTeacherSurveyProjectFunds': 'OPENDATA_R_SIRD_REGULAR_TEACHER_SURVEY_PROJECT_FUNDS_REPORT_VIEW',
    'SirdSpinOutAndCooperativeEmployees': 'OPENDATA_R_SIRD_SPIN_OUT_AND_COOPERATIVE_EMPLOYEES_VIEW',
}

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
    # Y: 只匯出 ACTIVE='Y' 的資料
    # N: 匯出所有資料（包含 ACTIVE='N'）
    data_active_status = os.getenv('DATA_ACTIVE_STATUS', 'Y')
    if data_active_status == 'Y':
        query = f"SELECT * FROM {view_name} WHERE ACTIVE = 'Y'"
    else:
        query = f"SELECT * FROM {view_name}"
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
        
        # 載入統計說明
        definitions = load_definitions(report_id, thread_prefix)
        
        # 使用傳入的完整路徑
        export_path = output_base_path
        
        # 建立匯出目錄 - AllReports
        output_dir = os.path.join(export_path, "AllReports")
        os.makedirs(output_dir, exist_ok=True)
        
        # 建立檔案名稱
        safe_report_name = report_name.replace('/', '_').replace('\\', '_')
        output_file = os.path.join(output_dir, f"{safe_report_name}.xlsx")
        
        # 建立 Excel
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
        
        print(f"{thread_prefix}✅ 檔案已儲存")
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
    
    print("\n" + "="*80)
    print("所有檢核報表匯出工具 (多執行緒版本)")
    print("="*80)
    
    # 取得報表清單
    reports = get_all_report_list()
    print(f"\n找到 {len(reports)} 個報表需要匯出")
    
    # 統計各階段報表數量
    section_counts = {}
    for report in reports:
        section = report['SECTION']
        section_counts[section] = section_counts.get(section, 0) + 1
    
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
    
    print(f"📁 匯出路徑: {export_path}\\AllReports")
    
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
    
    # 使用 5 個執行緒平行處理
    max_workers = 5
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
    print(f"匯出路徑: {export_path}\\AllReports")
    print("="*80)

if __name__ == '__main__':
    export_all_reports()
