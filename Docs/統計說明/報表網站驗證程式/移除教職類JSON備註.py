import json
import os

# 需要移除備註的檔案清單 (根據差異報表)
files_to_fix = [
    "SirdActualTeachingMoreThanBasicTeachHours.json",
    "SirdReduceTeachingHours.json",
    "SirdUniversityAdjunctTeacherAppointedReasons.json",
    "SirdUniversityActualTeachingMoreThanBasicTeachHours.json",
    "SirdUniversityReduceTeachingHours.json",
    "SirdUniversityPartTimeTeacherEmploymentSituation.json",
    "SirdUniversityPartTimeTeacherNotRehireReasons.json",
    "SirdUniversityOutsideTeacherAndRate_New.json",
    "SirdUniversityRetirePrivateSchool.json",
    "SirdUniversityUnqualifiedAcadDirector.json",
]

base_path = r"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類"

for filename in files_to_fix:
    filepath = os.path.join(base_path, filename)
    
    if not os.path.exists(filepath):
        print(f"❌ 檔案不存在: {filename}")
        continue
    
    try:
        with open(filepath, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 尋找並移除備註
        original_count = len(data['definitions'])
        data['definitions'] = [d for d in data['definitions'] 
                               if not (d.get('title') == '備註：' and 
                                      '本表自113學年度學校納入' in d.get('content', ''))]
        
        removed = original_count - len(data['definitions'])
        
        if removed > 0:
            # 重新排序 seq
            for i, definition in enumerate(data['definitions']):
                definition['seq'] = i
            
            with open(filepath, 'w', encoding='utf-8') as f:
                json.dump(data, f, ensure_ascii=False, indent=4)
            
            print(f"✅ {filename}: 移除 {removed} 個備註定義")
        else:
            print(f"⚠️  {filename}: 未找到備註")
    
    except Exception as e:
        print(f"❌ {filename}: 錯誤 - {str(e)}")

print("\n處理完成！")
