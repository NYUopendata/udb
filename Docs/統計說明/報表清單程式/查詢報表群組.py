"""
報表群組查詢工具

功能：查詢指定報表 ID 列表在資料庫中的詳細資訊
用途：了解報表所屬群組、驗證報表是否存在於資料庫
執行：python 查詢報表群組.py

使用場景：
- 確認報表 ID 對應的報表名稱
- 查看報表所屬的群組 KEY
- 統計各群組的報表數量
- 排查找不到報表的問題

詳細說明請參考：Docs/統計說明JSON管理完整指南.md
"""

import pyodbc

conn_str = (
    "DRIVER={ODBC Driver 17 for SQL Server};"
    "SERVER=140.125.243.100;"
    "DATABASE=IP_114_PRODUCTION;"
    "UID=loyc;"
    "PWD=qwer%TGB;"
)

report_ids = [
    'AccountingPrivateBalanceOfPayments', 'AccountingPrivateCapitalExpenditures',
    'AccountingPrivateCashFlowsStatement', 'AccountingPrivateCurrentExpenditure',
    'AccountingPrivateFinancialStatusFollowUp', 'SirdActualTeachingMoreThanBasicTeachHours',
    'SirdCollegeGrandPeople', 'SirdDerivatives', 'SirdGraudatedMasterAndDoctorateThesis',
    'SirdIndustryCooperativeResearchProject', 'SirdIndustryCooperativeResearchProjectRatio',
    'SirdIntellectualPropertyUse', 'SirdJointDualTransnationalDegree108',
    'SirdPatentAndAuthorizedCountRatio', 'SirdReduceTeachingHours',
    'SirdRegularTeacherClassHour', 'SirdRegularTeacherSurveyProjectFunds',
    'SirdSpinOutAndCooperativeEmployees', 'SirdUniversityActualTeachingMoreThanBasicTeachHours',
    'SirdUniversityGraudatedMasterAndDoctorateThesis', 'SirdUniversityOutsideTeacherAndRate_New',
    'SirdUniversityReduceTeachingHours', 'SirdUniversityRegularTeacherClassHour',
    'SirdUniversityRetirePrivateSchool', 'SirdUniversityUnqualifiedAcadDirector',
    'StatForeignTeacher', 'StatForeignTeacherUniversity', 'StatPartTimeTeacher',
    'StatRegularTeacher', 'StatUniversityPartTimeTeacher', 'StatUniversityRegularTeacher',
    'StatUniversityRegularTeacherPreparedByAge', 'StatUniversityRegularTeacherPreparedByDegree',
    'StatUniversityRegularTeacherPreparedByTotal', 'StatUniversityRegularTeacherYearRatio',
    'StatUniversityTeacherStudentRatio'
]

conn = pyodbc.connect(conn_str)
cursor = conn.cursor()

print("查詢 114 年度 36 個報表的資訊:")
print("=" * 80)

groups = {}
for report_id in report_ids:
    query = """
        SELECT REPORT_ID, REPORT_NAME, REPORT_GROUP_KEY
        FROM [dbo].[SBR_REPORT_DISPLAY]
        WHERE REPORT_ID = ?
    """
    cursor.execute(query, (report_id,))
    row = cursor.fetchone()
    
    if row:
        group_key = row.REPORT_GROUP_KEY
        if group_key not in groups:
            groups[group_key] = []
        groups[group_key].append({
            'id': row.REPORT_ID,
            'name': row.REPORT_NAME
        })
        print(f"✅ {report_id[:50]:<50} | {row.REPORT_NAME[:30]:<30} | {group_key}")
    else:
        print(f"❌ {report_id[:50]:<50} | 找不到")

print("\n" + "=" * 80)
print(f"報表群組統計:")
print("=" * 80)
for group_key, reports in sorted(groups.items()):
    print(f"\n群組 {group_key}: {len(reports)} 筆報表")
    for report in reports[:3]:
        print(f"  - {report['id']}: {report['name']}")
    if len(reports) > 3:
        print(f"  ... 還有 {len(reports) - 3} 筆")

conn.close()
