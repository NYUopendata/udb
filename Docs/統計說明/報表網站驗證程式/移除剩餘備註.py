import json
import os

# 需要移除備註的檔案清單（根據差異報表）
files_to_remove_remark = [
    "StatRegularTeacher.json",
    "StatPartTimeTeacher.json",
    "SirdRegularTeacherClassHour.json",
]

# 需要檢查StatUniversityRegularTeacherYearRatio的備註格式
# 這個檔案的備註應該是subDefinitions中的項目，不是獨立的definition

base_path = r"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類"

print("開始修復教職類JSON檔案...")
print("=" * 80)

# 1. 移除不該有的備註
for filename in files_to_remove_remark:
    filepath = os.path.join(base_path, filename)
    
    if not os.path.exists(filepath):
        print(f"❌ 檔案不存在: {filename}")
        continue
    
    try:
        with open(filepath, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 移除備註
        original_count = len(data['definitions'])
        data['definitions'] = [d for d in data['definitions'] 
                               if not (('備註' in d.get('title', '')) and 
                                      '本表自113學年度' in d.get('content', ''))]
        
        removed = original_count - len(data['definitions'])
        
        if removed > 0:
            # 重新排序 seq
            for i, definition in enumerate(data['definitions']):
                definition['seq'] = i
            
            with open(filepath, 'w', encoding='utf-8') as f:
                json.dump(data, f, ensure_ascii=False, indent=4)
            
            print(f"✅ {filename}: 移除 {removed} 個備註")
        else:
            print(f"⚠️  {filename}: 未找到備註")
    
    except Exception as e:
        print(f"❌ {filename}: 錯誤 - {str(e)}")

# 2. 檢查並修復StatUniversityRegularTeacherYearRatio
print("\n檢查 StatUniversityRegularTeacherYearRatio...")
yearratio_file = os.path.join(base_path, "StatUniversityRegularTeacherYearRatio.json")

try:
    with open(yearratio_file, 'r', encoding='utf-8') as f:
        data = json.load(f)
    
    # 找到備註definition（應該在最後面，資料來源之前）
    modified = False
    for i, defn in enumerate(data['definitions']):
        if '備註' in defn.get('title', ''):
            # 檢查是否有subDefinitions，且第二項包含"本表自113學年度"
            if 'subDefinitions' in defn and len(defn['subDefinitions']) > 1:
                subdefs = defn['subDefinitions']
                if any('本表自113學年度' in sd.get('content', '') for sd in subdefs):
                    # 移除包含"本表自113學年度"的subDefinition
                    defn['subDefinitions'] = [sd for sd in subdefs 
                                             if '本表自113學年度' not in sd.get('content', '')]
                    modified = True
                    print(f"✅ StatUniversityRegularTeacherYearRatio: 移除備註中的研究學院說明")
                    
                    # 重新排序 subDefinitions 的 seq
                    for j, subdef in enumerate(defn['subDefinitions']):
                        subdef['seq'] = j
    
    if modified:
        with open(yearratio_file, 'w', encoding='utf-8') as f:
            json.dump(data, f, ensure_ascii=False, indent=4)
    else:
        print(f"⚠️  StatUniversityRegularTeacherYearRatio: 結構已正確或未找到需修改的內容")
        
except Exception as e:
    print(f"❌ StatUniversityRegularTeacherYearRatio: 錯誤 - {str(e)}")

print("\n" + "=" * 80)
print("修復完成！")
