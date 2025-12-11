"""
測試三個匯出程式的分類機制是否正常
"""
import sys
import os

# 加入路徑以便匯入各個匯出程式
sys.path.append(os.path.join(os.path.dirname(__file__), '..', '第一階段'))
sys.path.append(os.path.join(os.path.dirname(__file__), '..', '全部匯出'))

from dotenv import load_dotenv

# 載入環境變數
env_path = os.path.join(os.path.dirname(__file__), '..', 'config', 'config.env')
load_dotenv(env_path)

print("="*100)
print("測試三個匯出程式的分類機制")
print("="*100)

# 測試報表範例
test_reports = [
    'SirdRegularAdjunctTeacherRatio',  # 校17 - 應為「校務類」
    'StatStudent',                      # 學生類
    'StatRegularTeacher',              # 教職類
    'AccountingPrivateBudgetBalance',  # 財務類
    'SirdSpinOutCompany',              # 研究類
    'InstitutionalEvaluationA1',       # 評鑑類/校務評鑑
]

print("\n測試報表清單:")
for i, report_id in enumerate(test_reports, 1):
    print(f"{i}. {report_id}")

# 測試 1: export_first_stage_by_university.py
print("\n" + "="*100)
print("1. 測試 export_first_stage_by_university.py")
print("="*100)
try:
    import export_first_stage_by_university as exp1
    print("✅ 成功載入模組")
    
    for report_id in test_reports:
        category = exp1.get_report_category(report_id)
        print(f"  {report_id:45s} → {category}")
        
except Exception as e:
    print(f"❌ 測試失敗: {e}")
    import traceback
    traceback.print_exc()

# 測試 2: export_first_stage.py
print("\n" + "="*100)
print("2. 測試 export_first_stage.py")
print("="*100)
try:
    import export_first_stage as exp2
    print("✅ 成功載入模組")
    
    for report_id in test_reports:
        category = exp2.get_report_category(report_id)
        print(f"  {report_id:45s} → {category}")
        
except Exception as e:
    print(f"❌ 測試失敗: {e}")
    import traceback
    traceback.print_exc()

# 測試 3: export_all_reports.py
print("\n" + "="*100)
print("3. 測試 export_all_reports.py")
print("="*100)
try:
    import export_all_reports as exp3
    print("✅ 成功載入模組")
    
    for report_id in test_reports:
        category = exp3.get_report_category(report_id)
        print(f"  {report_id:45s} → {category}")
        
except Exception as e:
    print(f"❌ 測試失敗: {e}")
    import traceback
    traceback.print_exc()

# 比對三個程式的結果是否一致
print("\n" + "="*100)
print("一致性檢查")
print("="*100)

all_consistent = True
for report_id in test_reports:
    try:
        cat1 = exp1.get_report_category(report_id)
        cat2 = exp2.get_report_category(report_id)
        cat3 = exp3.get_report_category(report_id)
        
        if cat1 == cat2 == cat3:
            print(f"✅ {report_id:45s} → 一致 ({cat1})")
        else:
            print(f"❌ {report_id:45s} → 不一致!")
            print(f"   export_first_stage_by_university: {cat1}")
            print(f"   export_first_stage:               {cat2}")
            print(f"   export_all_reports:               {cat3}")
            all_consistent = False
    except Exception as e:
        print(f"❌ {report_id:45s} → 檢查失敗: {e}")
        all_consistent = False

print("\n" + "="*100)
if all_consistent:
    print("✅ 所有測試通過！三個程式的分類機制完全一致")
else:
    print("❌ 發現不一致的情況，請檢查")
print("="*100)
