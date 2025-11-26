"""
檢查所有 JSON 檔案的備註結構

功能：檢查備註欄位是否有正確的 children 結構
執行：python 檢查備註結構.py
"""

import json
from pathlib import Path
from typing import Dict, List, Any

# JSON 檔案根目錄
JSON_ROOT_DIR = r'c:\code\udb\slnOpenInfo\Static\udata\json'

# 應該有子項目的備註檔案清單（從 C# 搜尋結果）
REMARK_WITH_CHILDREN = [
    'InstitutionalEvaluationCycle3.json',
    'InstitutionalEvaluationCycleTech2.json',
    'AccountingBalanceSheet.json',
    'AccountingCashFlowsStatement.json',
    'AccountingFinanceUrl.json',
    'AccountingPrivateBalanceSheet.json',
    'AccountingPrivateCashFlowsStatement.json',
    'AccountingPrivateFinanceRatioAndMonitoringIndicator.json',
    'AccountingPrivateFinanceRatio.json',
    'AccountingPrivateFinanceUrl.json',
    'AccountingPrivateFinancialStatusFollowUp.json',
    'AccountingPrivateTuitionsFeesIncome.json',
    'AccountingPublicFinanceRatio.json',
    'AccountingPublicFinancialStatusFollowUp.json',
    'AccountingTuitionsFeesIncome.json',
    'SirdSchoolFeesChargesStandards.json',
    'SirdCollegeGrandPeople.json',
    'SirdUniversityAdjunctAssistantPaymentAmount.json',
    'StatDepartmentRegistrationRate.json',
    'StatDropOutStudent.json',
    'StatDropOutStudent_New.json',
    'StatSuspendStudent.json',
    'StatSuspendStudent_New.json',
    'StatSystemRegistrationRate.json',
    'StatUniversityDropOutStudent.json',
    'StatUniversityDropOutStudent_New.json',
    'StatUniversityRegistrationRate.json',
    'StatUniversitySuspendStudent.json',
    'StatUniversitySuspendStudent_New.json',
    'StudbUniversityStudentSchoolAttendanceRate.json',
    'StatUniversityRegularTeacherYearRatio.json',
]


def check_remark_structure(json_path: Path) -> Dict[str, Any]:
    """檢查 JSON 檔案的備註結構"""
    try:
        with open(json_path, 'r', encoding='utf-8-sig') as f:
            data = json.load(f)
        
        # 尋找備註欄位
        remark_def = None
        for definition in data.get('definitions', []):
            title = definition.get('title', '')
            if '備註' in title:
                remark_def = definition
                break
        
        if not remark_def:
            return {'status': 'no_remark'}
        
        # 檢查是否有 children
        children = remark_def.get('children', [])
        content = remark_def.get('content', '')
        
        if len(children) > 0:
            return {
                'status': 'has_children',
                'children_count': len(children),
                'seq': remark_def.get('seq')
            }
        elif content:
            return {
                'status': 'flat_structure',
                'content_length': len(content),
                'seq': remark_def.get('seq')
            }
        else:
            return {
                'status': 'empty',
                'seq': remark_def.get('seq')
            }
    
    except Exception as e:
        return {
            'status': 'error',
            'error': str(e)
        }


def main():
    """主程式"""
    print("=" * 70)
    print("檢查 JSON 檔案的備註結構")
    print("=" * 70)
    print()
    
    json_root = Path(JSON_ROOT_DIR)
    
    # 收集所有需要檢查的檔案
    all_files = {}
    for year in ['113', '114']:
        year_dir = json_root / year
        if year_dir.exists():
            for category_dir in year_dir.iterdir():
                if category_dir.is_dir():
                    for json_file in category_dir.glob("*.json"):
                        if json_file.name in REMARK_WITH_CHILDREN:
                            key = f"{year}/{category_dir.name}/{json_file.name}"
                            all_files[key] = json_file
    
    print(f"📋 應檢查檔案數：{len(REMARK_WITH_CHILDREN)}")
    print(f"📁 找到檔案數：{len(all_files)}")
    print()
    
    # 分類統計
    correct_files = []
    flat_files = []
    empty_files = []
    no_remark_files = []
    error_files = []
    
    # 檢查每個檔案
    print("🔍 檢查結果：")
    print()
    
    for file_key, file_path in sorted(all_files.items()):
        result = check_remark_structure(file_path)
        status = result['status']
        
        if status == 'has_children':
            correct_files.append((file_key, result))
            print(f"  ✅ {file_key}")
            print(f"     Children: {result['children_count']} 個, Seq: {result['seq']}")
        
        elif status == 'flat_structure':
            flat_files.append((file_key, result))
            print(f"  ⚠️  {file_key}")
            print(f"     扁平結構，Content 長度: {result['content_length']}, Seq: {result['seq']}")
        
        elif status == 'empty':
            empty_files.append((file_key, result))
            print(f"  ⚠️  {file_key}")
            print(f"     備註為空，Seq: {result['seq']}")
        
        elif status == 'no_remark':
            no_remark_files.append((file_key, result))
            print(f"  ❌ {file_key}")
            print(f"     找不到備註欄位")
        
        else:  # error
            error_files.append((file_key, result))
            print(f"  ❌ {file_key}")
            print(f"     錯誤: {result.get('error')}")
    
    # 顯示摘要
    print()
    print("=" * 70)
    print("📊 檢查結果摘要")
    print("=" * 70)
    print(f"總檔案數: {len(all_files)}")
    print(f"✅ 結構正確 (有 children): {len(correct_files)}")
    print(f"⚠️  扁平結構 (需修復): {len(flat_files)}")
    print(f"⚠️  備註為空: {len(empty_files)}")
    print(f"❌ 找不到備註: {len(no_remark_files)}")
    print(f"❌ 處理錯誤: {len(error_files)}")
    print()
    
    if flat_files:
        print("🔧 需要修復的扁平結構檔案：")
        for file_key, _ in flat_files:
            print(f"   • {file_key}")
        print()
    
    if no_remark_files:
        print("❌ 找不到備註欄位的檔案：")
        for file_key, _ in no_remark_files:
            print(f"   • {file_key}")
        print()


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\n\n⚠️  使用者中斷程式")
    except Exception as e:
        print(f"\n\n❌ 程式執行錯誤: {e}")
        import traceback
        traceback.print_exc()
