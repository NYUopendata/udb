"""測試 VIEW 對應是否正確"""
from export_all_reports import REPORT_VIEW_MAPPING

print("測試幾個之前缺少的 VIEW 對應:")
print("="*80)

missing_reports = [
    'AccountingFinanceUrl',
    'SirdDirectorAndSupervisorList', 
    'SirdIntellectualPropertyUse',
    'StatLibary',
    'SirdProlongedStudyStudent',
    'StatUniversityRegularTeacherYearRatio'
]

for r in missing_reports:
    view = REPORT_VIEW_MAPPING.get(r, "❌ 缺少")
    status = "✅" if view != "❌ 缺少" else "❌"
    print(f"{status} {r}: {view}")

print("\n" + "="*80)
print(f"總共有 {len(REPORT_VIEW_MAPPING)} 個 VIEW 對應")
