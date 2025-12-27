import os
import json
import re
from pathlib import Path
from collections import defaultdict

# 定義路徑
json_base_paths = {
    "114": Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\114"),
    "113": Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113")
}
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

def parse_cs_definitions(cs_content):
    """從 C# 內容中解析所有 BuildRootNode 和 new OpenDataDefinition() { Seq = ..., } 定義"""
    definitions = []
    
    # 解析 BuildRootNode
    # 匹配: new OpenDataDefinition().BuildRootNode(seq, nodeType, "title", "content")
    root_pattern = r'new\s+OpenDataDefinition\s*\(\s*\)\s*\.BuildRootNode\s*\(\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)'
    
    for match in re.finditer(root_pattern, cs_content, re.DOTALL):
        seq = int(match.group(1))
        node_type = match.group(2)
        title = match.group(3)
        content = match.group(4)
        
        definitions.append({
            'seq': seq,
            'nodeType': node_type,
            'title': title,
            'content': content,
            'subDefinitions': []
        })
    
    # 解析 new OpenDataDefinition() { Seq = ..., } 語法
    # 匹配類似: new OpenDataDefinition() { Seq = 0, NodeType = DefinitionNodeType.Root, Title = "統計說明", Content="..." }
    object_init_pattern = r'new\s+OpenDataDefinition\s*\(\s*\)\s*\{([^}]+)\}'
    
    for match in re.finditer(object_init_pattern, cs_content):
        props = match.group(1)
        
        # 提取 Seq
        seq_match = re.search(r'Seq\s*=\s*(\d+)', props)
        if not seq_match:
            continue
        seq = int(seq_match.group(1))
        
        # 提取 NodeType
        node_type_match = re.search(r'NodeType\s*=\s*DefinitionNodeType\.(\w+)', props)
        node_type = node_type_match.group(1) if node_type_match else 'Root'
        
        # 提取 Title
        title_match = re.search(r'Title\s*=\s*"([^"]*?)"', props)
        title = title_match.group(1) if title_match else ''
        
        # 提取 Content (可能是字符串或引用)
        content_match = re.search(r'Content\s*=\s*"([^"]*?)"', props)
        if content_match:
            content = content_match.group(1)
        else:
            # 檢查是否引用了 OpenDataShardDefinition
            content_ref_match = re.search(r'Content\s*=\s*OpenDataShardDefinition\.(\w+)', props)
            if content_ref_match:
                # 查找引用的內容
                ref_name = content_ref_match.group(1)
                ref_pattern = rf'public\s+static\s+string\s+{ref_name}\s*=>\s*"([^"]*?)"'
                ref_match = re.search(ref_pattern, cs_content)
                content = ref_match.group(1) if ref_match else ''
            else:
                content = ''
        
        definitions.append({
            'seq': seq,
            'nodeType': node_type,
            'title': title,
            'content': content,
            'subDefinitions': []
        })
    
    # 解析 AddSubDefinition 和 AddSelectedSubDefinition
    # 這些通常跟在 BuildRootNode 後面
    lines = cs_content.split('\n')
    current_parent_seq = None
    
    for i, line in enumerate(lines):
        # 檢查是否是 BuildRootNode
        if '.BuildRootNode(' in line:
            match = re.search(r'BuildRootNode\s*\(\s*(\d+)', line)
            if match:
                current_parent_seq = int(match.group(1))
        
        # 檢查是否是 AddSubDefinition
        if current_parent_seq is not None and ('.AddSubDefinition(' in line or '.AddSelectedSubDefinition(' in line):
            # 提取子定義信息
            # .AddSubDefinition(seq, nodeType, "title", "content")
            # .AddSelectedSubDefinition("parent", seq, nodeType, "title", "content")
            
            # 收集完整的方法調用（可能跨多行）
            full_call = line
            paren_count = line.count('(') - line.count(')')
            j = i + 1
            while paren_count > 0 and j < len(lines):
                full_call += '\n' + lines[j]
                paren_count += lines[j].count('(') - lines[j].count(')')
                j += 1
            
            # 解析 AddSubDefinition
            sub_match = re.search(r'AddSubDefinition\s*\(\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*,?\s*"?([^"]*?)"?\s*\)', full_call, re.DOTALL)
            if sub_match:
                seq = int(sub_match.group(1))
                node_type = sub_match.group(2)
                title = sub_match.group(3)
                content = sub_match.group(4) if sub_match.group(4) else ""
                
                # 找到對應的父定義
                for def_item in definitions:
                    if def_item['seq'] == current_parent_seq:
                        def_item['subDefinitions'].append({
                            'seq': seq,
                            'nodeType': node_type,
                            'title': title,
                            'content': content
                        })
                        break
            
            # 解析 AddSelectedSubDefinition
            selected_match = re.search(r'AddSelectedSubDefinition\s*\(\s*"[^"]*?"\s*,\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*,?\s*"?([^"]*?)"?\s*\)', full_call, re.DOTALL)
            if selected_match:
                seq = int(selected_match.group(1))
                node_type = selected_match.group(2)
                title = selected_match.group(3)
                content = selected_match.group(4) if selected_match.group(4) else ""
                
                for def_item in definitions:
                    if def_item['seq'] == current_parent_seq:
                        def_item['subDefinitions'].append({
                            'seq': seq,
                            'nodeType': node_type,
                            'title': title,
                            'content': content
                        })
                        break
        
        # 如果遇到新的語句或分號，重置 current_parent_seq
        if ';' in line or 'new OpenDataDefinition' in line:
            if '.AddSubDefinition(' not in line and '.AddSelectedSubDefinition(' not in line:
                current_parent_seq = None
    
    return sorted(definitions, key=lambda x: x['seq'])

def extract_json_definitions(definitions):
    """從 JSON definitions 中提取結構"""
    result = []
    
    def process_definition(def_item):
        item = {
            'seq': def_item.get('seq'),
            'nodeType': def_item.get('nodeType', 0),
            'title': def_item.get('title', ''),
            'content': def_item.get('content', ''),
            'subDefinitions': []
        }
        
        # 處理 children (舊格式) 或 subDefinitions
        children = def_item.get('children', []) or def_item.get('subDefinitions', [])
        for child in children:
            if isinstance(child, dict):
                item['subDefinitions'].append(process_definition(child))
        
        return item
    
    for def_item in definitions:
        if isinstance(def_item, dict):
            result.append(process_definition(def_item))
    
    return sorted(result, key=lambda x: x['seq'])

def compare_definitions(cs_defs, json_defs, json_path):
    """比較 C# 和 JSON 的定義結構"""
    issues = []
    
    # 建立 C# 定義的字典
    cs_dict = {d['seq']: d for d in cs_defs}
    json_dict = {d['seq']: d for d in json_defs}
    
    # 檢查缺少的定義
    cs_seqs = set(cs_dict.keys())
    json_seqs = set(json_dict.keys())
    
    missing_seqs = cs_seqs - json_seqs
    if missing_seqs:
        issues.append({
            'type': 'MISSING_SEQ',
            'seqs': sorted(missing_seqs),
            'message': f'缺少 seq: {sorted(missing_seqs)}'
        })
    
    extra_seqs = json_seqs - cs_seqs
    if extra_seqs:
        issues.append({
            'type': 'EXTRA_SEQ',
            'seqs': sorted(extra_seqs),
            'message': f'多餘的 seq: {sorted(extra_seqs)}'
        })
    
    # 比較共同的定義
    for seq in cs_seqs & json_seqs:
        cs_def = cs_dict[seq]
        json_def = json_dict[seq]
        
        # 比較 title
        if cs_def['title'] != json_def['title']:
            issues.append({
                'type': 'TITLE_MISMATCH',
                'seq': seq,
                'cs_value': cs_def['title'],
                'json_value': json_def['title'],
                'message': f'seq {seq} title 不一致'
            })
        
        # 比較 content (忽略空白差異)
        cs_content = cs_def['content'].strip()
        json_content = json_def['content'].strip()
        if cs_content != json_content:
            # 檢查是否只是空白字符差異
            if cs_content.replace(' ', '').replace('\n', '').replace('\r', '').replace('\t', '') != \
               json_content.replace(' ', '').replace('\n', '').replace('\r', '').replace('\t', ''):
                issues.append({
                    'type': 'CONTENT_MISMATCH',
                    'seq': seq,
                    'cs_value': cs_content[:100],
                    'json_value': json_content[:100],
                    'message': f'seq {seq} content 不一致'
                })
        
        # 比較子定義
        cs_subs = {s['seq']: s for s in cs_def['subDefinitions']}
        json_subs = {s['seq']: s for s in json_def['subDefinitions']}
        
        missing_sub_seqs = set(cs_subs.keys()) - set(json_subs.keys())
        if missing_sub_seqs:
            issues.append({
                'type': 'MISSING_SUB_SEQ',
                'parent_seq': seq,
                'seqs': sorted(missing_sub_seqs),
                'message': f'seq {seq} 缺少子定義: {sorted(missing_sub_seqs)}'
            })
        
        for sub_seq in set(cs_subs.keys()) & set(json_subs.keys()):
            cs_sub = cs_subs[sub_seq]
            json_sub = json_subs[sub_seq]
            
            if cs_sub['title'] != json_sub['title']:
                issues.append({
                    'type': 'SUB_TITLE_MISMATCH',
                    'parent_seq': seq,
                    'sub_seq': sub_seq,
                    'cs_value': cs_sub['title'],
                    'json_value': json_sub['title'],
                    'message': f'seq {seq} 的子定義 {sub_seq} title 不一致'
                })
    
    return issues

def check_file(json_path, year):
    """檢查單個 JSON 檔案"""
    try:
        with open(json_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        report_id = data.get('report_id')
        if not report_id:
            return None
        
        # 找到對應的 C# 檔案
        cs_file = find_cs_file(report_id)
        if not cs_file:
            return {
                'file': json_path.name,
                'report_id': report_id,
                'issues': [{'type': 'NO_CS_FILE', 'message': '找不到對應的 C# 檔案'}]
            }
        
        # 讀取 C# 內容
        with open(cs_file, 'r', encoding='utf-8') as f:
            cs_content = f.read()
        
        # 讀取 OpenDataShardDefinition.cs 以解析引用
        shared_def_path = Path(r'c:\code\udb\IP_Web.Domain\Entities\ReportDefinition\OpenDataShardDefinition.cs')
        if shared_def_path.exists():
            with open(shared_def_path, 'r', encoding='utf-8') as f:
                cs_content += '\n' + f.read()  # 合併內容
        
        # 解析定義
        cs_defs = parse_cs_definitions(cs_content)
        json_defs = extract_json_definitions(data.get('definitions', []))
        
        # 比較定義
        issues = compare_definitions(cs_defs, json_defs, json_path)
        
        if issues:
            return {
                'file': json_path.name,
                'report_id': report_id,
                'year': year,
                'issues': issues
            }
        
        return None
        
    except Exception as e:
        return {
            'file': json_path.name,
            'issues': [{'type': 'ERROR', 'message': str(e)}]
        }

# 主程序
print("=" * 80)
print("驗證 JSON 與 C# 定義的完整結構一致性")
print("=" * 80)

all_issues = []

for year, base_path in json_base_paths.items():
    print(f"\n檢查 {year} 年度檔案...")
    year_issues = []
    total_files = 0
    
    for category_dir in base_path.iterdir():
        if category_dir.is_dir():
            for json_file in category_dir.glob("*.json"):
                total_files += 1
                result = check_file(json_file, year)
                if result:
                    year_issues.append(result)
    
    print(f"  檢查了 {total_files} 個檔案，發現 {len(year_issues)} 個檔案有問題")
    all_issues.extend(year_issues)

# 輸出結果
print("\n" + "=" * 80)
print("檢查結果")
print("=" * 80)

if not all_issues:
    print("\n[OK] 所有檔案結構完全一致！")
else:
    print(f"\n[ERROR] 發現 {len(all_issues)} 個檔案有問題：\n")
    
    for item in all_issues:
        print(f"\n[FILE] {item.get('year', '')} 年度 - {item['file']}")
        print(f"   Report ID: {item.get('report_id', 'N/A')}")
        
        for issue in item['issues']:
            print(f"   [ISSUE] {issue['message']}")
            if issue['type'] in ['TITLE_MISMATCH', 'CONTENT_MISMATCH', 'SUB_TITLE_MISMATCH']:
                print(f"      C#:   {issue.get('cs_value', '')}")
                print(f"      JSON: {issue.get('json_value', '')}")

print("\n" + "=" * 80)
print(f"總計：檢查完成")
print("=" * 80)
