import json
import os
import re
from pathlib import Path

# 基礎路徑
base_path = Path(r"c:\code\udb")
json_114_path = base_path / "slnOpenInfo" / "Static" / "udata" / "json" / "114"
cs_domain_path = base_path / "IP_Web.Domain"

def find_cs_file(report_id):
    """尋找對應的 C# 檔案"""
    pattern = f"{report_id}DefinitionCollection.cs"
    for root, dirs, files in os.walk(cs_domain_path):
        for file in files:
            if file == pattern:
                return Path(root) / file
    return None

def extract_buildrootnode_info(cs_content):
    """提取 C# 中所有 BuildRootNode 和 new OpenDataDefinition 的 seq 和 title"""
    definitions = []
    
    # 匹配 BuildRootNode(seq, type, "title", "content") 格式
    # 第4個參數有內容表示直接有 content，空字串表示需要 children
    pattern1 = r'BuildRootNode\s*\(\s*(\d+)\s*,\s*\w+\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)'
    for match in re.finditer(pattern1, cs_content):
        seq = int(match.group(1))
        title = match.group(2)
        content = match.group(3)
        definitions.append({
            'seq': seq,
            'title': title,
            'has_content': bool(content),  # 第4個參數有內容
            'content': content,
            'type': 'BuildRootNode'
        })
    
    # 匹配 new OpenDataDefinition() { Seq = n, ... Title = "xxx", Content="yyy" }
    pattern2 = r'new\s+OpenDataDefinition\s*\(\s*\)\s*\{\s*Seq\s*=\s*(\d+)\s*,.*?Title\s*=\s*"([^"]*?)"(?:.*?Content\s*=\s*"([^"]*?)")?'
    for match in re.finditer(pattern2, cs_content, re.DOTALL):
        seq = int(match.group(1))
        title = match.group(2)
        content = match.group(3) if match.group(3) else ""
        
        # 檢查是否使用 OpenDataShardDefinition
        if 'OpenDataShardDefinition.' in cs_content[match.start():match.end()]:
            content = "OpenDataShardDefinition"
        
        definitions.append({
            'seq': seq,
            'title': title,
            'has_content': bool(content),
            'content': content,
            'type': 'OpenDataDefinition'
        })
    
    return sorted(definitions, key=lambda x: x['seq'])

def check_json_file(json_path):
    """檢查單個 JSON 檔案"""
    with open(json_path, 'r', encoding='utf-8') as f:
        data = json.load(f)
    
    report_id = data.get('report_id')
    cs_file = find_cs_file(report_id)
    
    if not cs_file or not cs_file.exists():
        return None
    
    with open(cs_file, 'r', encoding='utf-8') as f:
        cs_content = f.read()
    
    cs_defs = extract_buildrootnode_info(cs_content)
    json_defs = {d['seq']: d for d in data.get('definitions', [])}
    
    issues = []
    
    for cs_def in cs_defs:
        seq = cs_def['seq']
        title = cs_def['title']
        
        if seq not in json_defs:
            issues.append(f"❌ Missing seq {seq}: {title}")
        else:
            json_def = json_defs[seq]
            
            # 檢查 title 是否匹配
            if json_def['title'] != title:
                issues.append(f"⚠️  seq {seq} title 不符: CS='{title}' vs JSON='{json_def['title']}'")
            
            # 重點檢查：如果 C# 中第4個參數有內容，JSON 應該也有 content
            if cs_def['has_content'] and cs_def['type'] == 'BuildRootNode':
                if not json_def.get('content'):
                    issues.append(f"❌ seq {seq} '{title}': C# 有 content 但 JSON 的 content 為空")
                elif 'children' in json_def:
                    issues.append(f"⚠️  seq {seq} '{title}': C# 直接有 content 但 JSON 卻有 children (應該是 flat 結構)")
            
            # 如果 C# 第4個參數是空字串 ""，應該要有 children
            if not cs_def['has_content'] and cs_def['type'] == 'BuildRootNode':
                if 'children' not in json_def:
                    issues.append(f"⚠️  seq {seq} '{title}': C# content 為空 (需 children) 但 JSON 沒有 children")
    
    return {
        'report_id': report_id,
        'json_file': json_path.name,
        'cs_file': cs_file.name,
        'issues': issues
    }

def main():
    print("=" * 80)
    print("全面檢查 114 年度 JSON 檔案 - 重點：備註結構")
    print("=" * 80)
    
    all_issues = []
    
    for category in ['學生類', '教職類', '研究類', '財務類']:
        category_path = json_114_path / category
        if not category_path.exists():
            continue
        
        print(f"\n{'=' * 80}")
        print(f"【{category}】")
        print('=' * 80)
        
        for json_file in sorted(category_path.glob("*.json")):
            result = check_json_file(json_file)
            if result and result['issues']:
                all_issues.append(result)
                print(f"\n📄 {result['json_file']}")
                print(f"   C#: {result['cs_file']}")
                for issue in result['issues']:
                    print(f"   {issue}")
    
    print("\n" + "=" * 80)
    print(f"檢查完成！共發現 {len(all_issues)} 個檔案有問題")
    print("=" * 80)
    
    if all_issues:
        print("\n問題摘要：")
        for result in all_issues:
            print(f"  - {result['json_file']}: {len(result['issues'])} 個問題")

if __name__ == "__main__":
    main()
