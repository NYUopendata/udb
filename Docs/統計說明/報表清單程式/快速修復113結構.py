import json
import sys
from pathlib import Path

sys.stdout.reconfigure(encoding='utf-8')

# 需要修復的113年度檔案列表
files_to_fix = [
    "SirdUniversityNotReEmploymentReason.json",
    "SirdUniversityOutsideTeacherAndRate.json",
    "SirdUniversityOutsideTeacherAndRate_New.json",
    "SirdUniversityPartTimeTeacherNotRehireReasons.json",
    "SirdUniversityPaymentOfAcademic.json",
    "SirdUniversityResearchBonusesAndTeacherSalaries.json",
    "SirdUniversityRetirePrivateSchool.json",
    "SirdUniversityUnqualifiedAcadDirector.json",
]

base_path = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113")

fixed_count = 0
error_count = 0

for filename in files_to_fix:
    # 搜尋檔案
    found_files = list(base_path.rglob(filename))
    
    if not found_files:
        print(f"❌ 找不到: {filename}")
        error_count += 1
        continue
    
    json_path = found_files[0]
    
    try:
        with open(json_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 檢查是否是錯誤結構
        if isinstance(data.get('definitions'), dict):
            # 提取 value 陣列
            definitions = data['definitions'].get('value', [])
            
            # 修復結構
            data['definitions'] = definitions
            
            # 寫回檔案
            with open(json_path, 'w', encoding='utf-8') as f:
                json.dump(data, f, ensure_ascii=False, indent=4)
            
            print(f"✅ 修復: {filename}")
            fixed_count += 1
        else:
            print(f"⚠️  已正確: {filename}")
    
    except Exception as e:
        print(f"❌ 錯誤: {filename} - {e}")
        error_count += 1

print(f"\n{'='*60}")
print(f"完成！修復 {fixed_count} 個，錯誤 {error_count} 個")
print(f"{'='*60}")
