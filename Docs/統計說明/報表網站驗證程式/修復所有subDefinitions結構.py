import json
import os

base_path = r"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類"

def fix_subdefinitions(definitions):
    """遞歸修復subDefinitions，將title的內容移到content"""
    for defn in definitions:
        if 'subDefinitions' in defn and defn['subDefinitions']:
            # 檢查subDefinitions
            for subdef in defn['subDefinitions']:
                # 如果title有內容但content為空，則交換
                if subdef.get('title') and not subdef.get('content'):
                    subdef['content'] = subdef['title']
                    subdef['title'] = ''
                
                # 遞歸處理更深層的subDefinitions
                if 'subDefinitions' in subdef and subdef['subDefinitions']:
                    fix_subdefinitions([subdef])

print("開始修復所有教職類JSON檔案的subDefinitions結構...")
print("=" * 80)

files = [f for f in os.listdir(base_path) if f.endswith('.json')]
fixed_count = 0

for filename in files:
    filepath = os.path.join(base_path, filename)
    
    try:
        with open(filepath, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 檢查是否有definitions
        if 'definitions' not in data:
            continue
        
        # 記錄修改前的狀態
        original_json = json.dumps(data, ensure_ascii=False)
        
        # 修復subDefinitions
        fix_subdefinitions(data['definitions'])
        
        # 檢查是否有變化
        new_json = json.dumps(data, ensure_ascii=False)
        
        if original_json != new_json:
            with open(filepath, 'w', encoding='utf-8') as f:
                json.dump(data, f, ensure_ascii=False, indent=4)
            
            print(f"✅ {filename}: 已修復subDefinitions結構")
            fixed_count += 1
        
    except Exception as e:
        print(f"❌ {filename}: 錯誤 - {str(e)}")

print("\n" + "=" * 80)
print(f"修復完成！共修復 {fixed_count} 個檔案")
