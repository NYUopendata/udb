import json
import os
import re
import sys
from pathlib import Path

sys.stdout.reconfigure(encoding='utf-8')

base_path = Path(r"c:\code\udb")
json_114_path = base_path / "slnOpenInfo" / "Static" / "udata" / "json" / "114"

cs_search_paths = [
    base_path / "IP_Web.Domain.Teacher",
    base_path / "IP_Web.Domain.Student",
    base_path / "IP_Web.Domain.Finance",
    base_path / "IP_Web.Domain",
]

def find_cs_file(report_id):
    pattern = f"{report_id}DefinitionCollection.cs"
    for search_path in cs_search_paths:
        if not search_path.exists():
            continue
        for root, dirs, files in os.walk(search_path):
            for file in files:
                if file == pattern:
                    return Path(root) / file
    return None

def extract_備註_from_cs(cs_content):
    """提取 C# 中是否有備註定義"""
    # 尋找備註相關的 BuildRootNode
    pattern = r'BuildRootNode\s*\(\s*(\d+)\s*,\s*\w+\.\w+\s*,\s*"備註[：:]?"\s*,\s*"([^"]*?)"\s*\)'
    matches = re.findall(pattern, cs_content)
    
    if matches:
        return [(int(seq), content) for seq, content in matches]
    return []

def check_備註_in_json(json_path):
    """檢查 JSON 中是否有備註"""
    try:
        with open(json_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        report_id = data.get('report_id')
        definitions = data.get('definitions', [])
        
        if not isinstance(definitions, list):
            return None
        
        # 檢查 JSON 中是否有備註（遞迴檢查包括 children）
        def check_definitions_recursive(defs):
            for d in defs:
                if isinstance(d, dict):
                    if '備註' in d.get('title', ''):
                        return True
                    # 檢查 children
                    children = d.get('children', [])
                    if isinstance(children, list) and check_definitions_recursive(children):
                        return True
            return False
        
        has_備註 = check_definitions_recursive(definitions)
        
        # 檢查 C# 中是否有備註
        cs_file = find_cs_file(report_id)
        if not cs_file or not cs_file.exists():
            return None
        
        with open(cs_file, 'r', encoding='utf-8') as f:
            cs_content = f.read()
        
        cs_備註 = extract_備註_from_cs(cs_content)
        
        if cs_備註 and not has_備註:
            return {
                'filename': json_path.name,
                'report_id': report_id,
                'cs_備註_seq': cs_備註[0][0],
                'cs_備註_content': cs_備註[0][1][:80] + '...' if len(cs_備註[0][1]) > 80 else cs_備註[0][1]
            }
        
        return None
        
    except Exception as e:
        return None

def main():
    print("="*100)
    print("檢查114年度所有檔案的備註欄位")
    print("="*100)
    
    missing_備註_files = []
    
    all_files = list(json_114_path.rglob("*.json"))
    
    for json_file in sorted(all_files):
        result = check_備註_in_json(json_file)
        if result:
            missing_備註_files.append(result)
    
    if missing_備註_files:
        print(f"\n❌ 發現 {len(missing_備註_files)} 個檔案缺少備註：\n")
        for item in missing_備註_files:
            print(f"📄 {item['filename']}")
            print(f"   Report ID: {item['report_id']}")
            print(f"   C# seq {item['cs_備註_seq']}: {item['cs_備註_content']}")
            print()
    else:
        print("\n✅ 所有檔案都有備註欄位！")
    
    print("="*100)
    print(f"檢查完成！共檢查 {len(all_files)} 個檔案")
    print("="*100)

if __name__ == "__main__":
    main()
