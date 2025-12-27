import json
import os
import re
import sys
from pathlib import Path

# 設定輸出編碼
sys.stdout.reconfigure(encoding='utf-8')

# 基礎路徑
base_path = Path(r"c:\code\udb")
json_114_path = base_path / "slnOpenInfo" / "Static" / "udata" / "json" / "114"

# 搜尋所有 IP_Web.Domain.* 資料夾
cs_search_paths = [
    base_path / "IP_Web.Domain.Teacher",
    base_path / "IP_Web.Domain.Student",
    base_path / "IP_Web.Domain.Finance",
    base_path / "IP_Web.Domain",
]

def find_cs_file(report_id):
    """尋找對應的 C# 檔案"""
    pattern = f"{report_id}DefinitionCollection.cs"
    
    for search_path in cs_search_paths:
        if not search_path.exists():
            continue
        for root, dirs, files in os.walk(search_path):
            for file in files:
                if file == pattern:
                    return Path(root) / file
    return None

def extract_all_seq_from_cs(cs_content):
    """提取 C# 中所有的 seq 定義，包括 BuildRootNode 和 AddSubDefinition"""
    all_seqs = {}
    
    # 1. 匹配 new OpenDataDefinition() { Seq = n, ...
    pattern1 = r'new\s+OpenDataDefinition\s*\(\s*\)\s*\{\s*Seq\s*=\s*(\d+)\s*,\s*NodeType\s*=\s*(\w+)\.(\w+)\s*,\s*Title\s*=\s*"([^"]*?)"'
    for match in re.finditer(pattern1, cs_content, re.DOTALL):
        seq = int(match.group(1))
        node_type = match.group(3)  # Root or Sub
        title = match.group(4)
        
        # 檢查後面是否有 Content
        rest = cs_content[match.end():match.end()+200]
        has_content = 'Content=' in rest or 'Content =' in rest
        
        all_seqs[seq] = {
            'seq': seq,
            'nodeType': 0 if node_type == 'Root' else 1,
            'title': title,
            'has_content': has_content,
            'is_parent': False
        }
    
    # 2. 匹配 BuildRootNode(seq, type, "title", "content")
    pattern2 = r'BuildRootNode\s*\(\s*(\d+)\s*,\s*\w+\.(\w+)\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)'
    for match in re.finditer(pattern2, cs_content):
        seq = int(match.group(1))
        node_type = match.group(2)  # Root or Sub
        title = match.group(3)
        content = match.group(4)
        
        # 檢查後面是否有 .AddSubDefinition
        rest = cs_content[match.end():match.end()+50]
        has_children = '.AddSubDefinition' in rest or '.AddSelectedSubDefinition' in rest
        
        all_seqs[seq] = {
            'seq': seq,
            'nodeType': 0 if node_type == 'Root' else 1,
            'title': title,
            'has_content': bool(content) and not has_children,
            'is_parent': has_children
        }
    
    # 3. 匹配 AddSubDefinition(seq, type, "title") 和 AddSelectedSubDefinition
    pattern3 = r'Add(?:Selected)?SubDefinition\s*\((?:"[^"]*?"\s*,\s*)?(\d+)\s*,\s*\w+\.(\w+)\s*,\s*"([^"]*?)"'
    for match in re.finditer(pattern3, cs_content):
        seq = int(match.group(1))
        node_type = match.group(2)
        title = match.group(3)
        
        # 檢查是否這個 SubDefinition 後面還有 AddSelectedSubDefinition (表示它也是 parent)
        rest = cs_content[match.end():match.end()+100]
        has_children = '.AddSelectedSubDefinition' in rest and f'"{title}"' in cs_content[match.start()-200:match.start()]
        
        all_seqs[seq] = {
            'seq': seq,
            'nodeType': 0 if node_type == 'Root' else 1,
            'title': title,
            'has_content': False,
            'is_parent': has_children
        }
    
    return all_seqs

def get_all_json_seqs(definitions, parent_seq=None):
    """遞迴取得 JSON 中所有的 seq"""
    if not isinstance(definitions, list):
        return {}
    
    seqs = {}
    for d in definitions:
        if not isinstance(d, dict):
            continue
        
        seq = d.get('seq')
        if seq is None:
            continue
            
        seqs[seq] = {
            'seq': seq,
            'nodeType': d.get('nodeType', 0),
            'title': d.get('title', ''),
            'has_content': bool(d.get('content', '').strip()),
            'has_children': 'children' in d,
            'parent_seq': parent_seq
        }
        
        if 'children' in d:
            child_seqs = get_all_json_seqs(d['children'], seq)
            seqs.update(child_seqs)
    
    return seqs

def check_json_file(json_path):
    """深度檢查單個 JSON 檔案"""
    try:
        with open(json_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
    except Exception as e:
        return {
            'report_id': 'ERROR',
            'json_file': json_path.name,
            'cs_file': 'ERROR',
            'cs_seq_count': 0,
            'json_seq_count': 0,
            'issues': [f"無法讀取 JSON: {e}"]
        }
    
    report_id = data.get('report_id')
    cs_file = find_cs_file(report_id)
    
    if not cs_file or not cs_file.exists():
        return {
            'report_id': report_id,
            'json_file': json_path.name,
            'cs_file': f'NOT FOUND (搜尋: {report_id}DefinitionCollection.cs)',
            'cs_seq_count': 0,
            'json_seq_count': 0,
            'issues': [f"找不到對應的 C# 檔案"]
        }
    
    with open(cs_file, 'r', encoding='utf-8') as f:
        cs_content = f.read()
    
    cs_seqs = extract_all_seq_from_cs(cs_content)
    json_seqs = get_all_json_seqs(data.get('definitions', []))
    
    issues = []
    
    # 檢查 C# 中的每個 seq
    for seq, cs_def in sorted(cs_seqs.items()):
        title = cs_def['title']
        
        if seq not in json_seqs:
            issues.append(f"❌ 缺少 seq {seq}: '{title}' (nodeType={cs_def['nodeType']})")
        else:
            json_def = json_seqs[seq]
            
            # 檢查 nodeType
            if json_def['nodeType'] != cs_def['nodeType']:
                issues.append(f"⚠️  seq {seq} nodeType 不符: CS={cs_def['nodeType']} vs JSON={json_def['nodeType']}")
            
            # 檢查 title
            if json_def['title'] != title:
                issues.append(f"⚠️  seq {seq} title 不符: CS='{title}' vs JSON='{json_def['title']}'")
            
            # 重要：檢查結構
            if cs_def['is_parent']:
                if not json_def['has_children']:
                    issues.append(f"❌ seq {seq} '{title}': C# 有 children 但 JSON 沒有 children")
            
            if cs_def['has_content']:
                if not json_def['has_content']:
                    issues.append(f"❌ seq {seq} '{title}': C# 有 content 但 JSON 的 content 為空")
                if json_def['has_children']:
                    issues.append(f"⚠️  seq {seq} '{title}': C# 直接有 content 但 JSON 有 children (結構錯誤)")
    
    # 檢查 JSON 中多餘的 seq
    for seq in json_seqs:
        if seq not in cs_seqs:
            issues.append(f"⚠️  多餘的 seq {seq}: '{json_seqs[seq]['title']}'")
    
    # 檢查 JSON 結構問題
    if isinstance(data.get('definitions'), dict):
        issues.append(f"❌❌❌ CRITICAL: definitions 是 object {'{...}'} 而不是 array []")
    
    return {
        'report_id': report_id,
        'json_file': json_path.name,
        'cs_file': cs_file.name if cs_file else 'NOT FOUND',
        'cs_seq_count': len(cs_seqs),
        'json_seq_count': len(json_seqs),
        'issues': issues
    }

def main():
    print("=" * 100)
    print("深度全面檢查 114 年度 JSON 檔案 - 包含所有 seq、children、content 結構")
    print("=" * 100)
    
    all_results = []
    
    for category in ['學生類', '教職類', '研究類', '財務類']:
        category_path = json_114_path / category
        if not category_path.exists():
            print(f"⚠️  路徑不存在: {category_path}")
            continue
        
        print(f"\n處理 {category}...")
        for json_file in sorted(category_path.glob("*.json")):
            result = check_json_file(json_file)
            if result:
                all_results.append(result)
    
    # 分類顯示
    files_with_issues = [r for r in all_results if r['issues']]
    files_ok = [r for r in all_results if not r['issues']]
    
    if files_with_issues:
        print(f"\n❌ 發現 {len(files_with_issues)} 個檔案有問題：")
        print("=" * 100)
        
        for result in files_with_issues:
            print(f"\n📄 {result['json_file']}")
            print(f"   C#: {result['cs_file']} (CS有 {result['cs_seq_count']} 個seq, JSON有 {result['json_seq_count']} 個seq)")
            for issue in result['issues']:
                print(f"   {issue}")
    
    print(f"\n" + "=" * 100)
    print(f"✅ {len(files_ok)} 個檔案正確")
    print(f"❌ {len(files_with_issues)} 個檔案有問題")
    print("=" * 100)
    
    if files_with_issues:
        print("\n問題檔案摘要：")
        for result in files_with_issues:
            print(f"  • {result['json_file']}: {len(result['issues'])} 個問題")

if __name__ == "__main__":
    main()
