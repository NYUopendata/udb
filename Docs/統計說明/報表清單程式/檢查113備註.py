import os
import json
import re
from pathlib import Path

# 定義路徑
json_base_path = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113")
cs_base_paths = [
    Path(r"c:\code\udb\IP_Web.Domain.Teacher\ServiceLayer\StatDefinition"),
    Path(r"c:\code\udb\IP_Web.Domain.Student\ServiceLayer\StatDefinition"),
    Path(r"c:\code\udb\IP_Web.Domain.Finance\ServiceLayer\StatDefinition"),
]

def find_cs_file(report_id):
    """根據 report_id 尋找對應的 C# 檔案"""
    for cs_base in cs_base_paths:
        cs_file = cs_base / f"{report_id}DefinitionCollection.cs"
        if cs_file.exists():
            return cs_file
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

# 遍歷所有 113 年度的 JSON 檔案
print("=" * 80)
print("檢查113年度所有檔案的備註欄位")
print("=" * 80)

missing_備註 = []
total_files = 0

for category_dir in json_base_path.iterdir():
    if category_dir.is_dir():
        for json_file in category_dir.glob("*.json"):
            total_files += 1
            result = check_備註_in_json(json_file)
            if result:
                missing_備註.append(result)

if missing_備註:
    print(f"\n❌ 發現 {len(missing_備註)} 個檔案缺少備註：\n")
    for item in missing_備註:
        print(f"📄 {item['filename']}")
        print(f"   Report ID: {item['report_id']}")
        print(f"   C# seq {item['cs_備註_seq']}: {item['cs_備註_content']}\n")
else:
    print("\n✅ 所有檔案都有備註欄位！")

print("=" * 80)
print(f"檢查完成！共檢查 {total_files} 個檔案")
print("=" * 80)
