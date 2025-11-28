import json
import os
import re
import sys
from pathlib import Path
from collections import defaultdict

sys.stdout.reconfigure(encoding='utf-8')

base_path = Path(r"c:\code\udb")
json_113_path = base_path / "slnOpenInfo" / "Static" / "udata" / "json" / "113"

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

def extract_all_seq_from_cs(cs_content):
    all_seqs = {}
    
    # BuildRootNode pattern
    pattern2 = r'BuildRootNode\s*\(\s*(\d+)\s*,\s*\w+\.(\w+)\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)'
    for match in re.finditer(pattern2, cs_content):
        seq = int(match.group(1))
        node_type = match.group(2)
        title = match.group(3)
        content = match.group(4)
        rest = cs_content[match.end():match.end()+50]
        has_children = '.AddSubDefinition' in rest or '.AddSelectedSubDefinition' in rest
        
        all_seqs[seq] = {
            'seq': seq,
            'nodeType': 0 if node_type == 'Root' else 1,
            'title': title,
            'has_content': bool(content) and not has_children,
            'is_parent': has_children
        }
    
    return all_seqs

def check_json_definitions_structure(json_path):
    """檢查 JSON definitions 結構"""
    try:
        with open(json_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        definitions = data.get('definitions')
        report_id = data.get('report_id')
        
        issues = []
        
        # 檢查 definitions 是否為 dict (錯誤結構)
        if isinstance(definitions, dict):
            issues.append("CRITICAL_STRUCTURE")
            return report_id, json_path.name, issues
        
        # 檢查是否有 CS 檔案
        cs_file = find_cs_file(report_id)
        if not cs_file or not cs_file.exists():
            return report_id, json_path.name, []
        
        with open(cs_file, 'r', encoding='utf-8') as f:
            cs_content = f.read()
        
        cs_seqs = extract_all_seq_from_cs(cs_content)
        
        # 計算 JSON 中的 seq
        json_seqs = set()
        def collect_seqs(defs):
            for d in defs:
                if isinstance(d, dict) and 'seq' in d:
                    json_seqs.add(d['seq'])
                    if 'children' in d:
                        collect_seqs(d['children'])
        
        if isinstance(definitions, list):
            collect_seqs(definitions)
        
        # 檢查缺失的 seq
        missing_seqs = set(cs_seqs.keys()) - json_seqs
        if missing_seqs:
            issues.append(f"MISSING_{len(missing_seqs)}_SEQS")
        
        # 檢查多餘的 seq
        extra_seqs = json_seqs - set(cs_seqs.keys())
        if extra_seqs:
            issues.append(f"EXTRA_{len(extra_seqs)}_SEQS")
        
        return report_id, json_path.name, issues
        
    except Exception as e:
        return json_path.name, json_path.name, [f"ERROR: {str(e)}"]

def main():
    print("="*80)
    print("113年度JSON結構問題總結")
    print("="*80)
    
    critical_files = []
    missing_seq_files = []
    extra_seq_files = []
    ok_files = []
    
    all_files = list(json_113_path.rglob("*.json"))
    
    for json_file in sorted(all_files):
        report_id, filename, issues = check_json_definitions_structure(json_file)
        
        if not issues:
            ok_files.append(filename)
        elif "CRITICAL_STRUCTURE" in issues:
            critical_files.append(filename)
        elif any("MISSING" in i for i in issues):
            missing_seq_files.append((filename, issues))
        elif any("EXTRA" in i for i in issues):
            extra_seq_files.append((filename, issues))
    
    print(f"\n總共檢查: {len(all_files)} 個檔案\n")
    
    if critical_files:
        print(f"❌ CRITICAL - definitions結構錯誤 (是object而非array): {len(critical_files)} 個")
        for f in critical_files:
            print(f"   - {f}")
    
    if missing_seq_files:
        print(f"\n❌ 缺少seq: {len(missing_seq_files)} 個")
        for f, issues in missing_seq_files:
            print(f"   - {f}: {issues}")
    
    if extra_seq_files:
        print(f"\n⚠️ 多餘seq: {len(extra_seq_files)} 個")
        for f, issues in extra_seq_files:
            print(f"   - {f}: {issues}")
    
    print(f"\n✅ 正確: {len(ok_files)} 個")
    
    print("\n" + "="*80)
    print("重點問題:")
    print("="*80)
    if critical_files:
        print(f"1. {len(critical_files)} 個檔案的 definitions 是 object {{}} 而不是 array []")
        print("   必須修復JSON結構")
        print("\n需要修復的檔案列表:")
        for f in critical_files:
            print(f"   {f}")
    if missing_seq_files:
        print(f"\n2. {len(missing_seq_files)} 個檔案缺少C#定義的seq")
        print("   需要補充缺失的定義")

if __name__ == "__main__":
    main()
