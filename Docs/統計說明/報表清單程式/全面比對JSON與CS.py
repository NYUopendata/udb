#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
全面比對 JSON 與 C# 定義工具
檢查所有 JSON 檔案的結構、內容、children 是否與 C# 程式碼完全一致
"""

import json
import os
import re
from collections import defaultdict

BASE_PATH = r"c:\code\udb"

def parse_csharp_file(cs_file_path):
    """解析 C# 檔案，提取所有定義節點"""
    try:
        with open(cs_file_path, 'r', encoding='utf-8') as f:
            content = f.read()
    except:
        return None
    
    # 提取所有 BuildRootNode 定義
    definitions = []
    
    # 匹配 BuildRootNode 的正則表達式（包括後面可能接 AddSubDefinition）
    pattern = r'new\s+OpenDataDefinition\(\)\.BuildRootNode\(\s*(\d+)\s*,\s*DefinitionNodeType\.(Root|Sub)\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)((?:\s*\.AddSubDefinition\([^)]+\))*)'
    
    for match in re.finditer(pattern, content, re.DOTALL):
        seq = int(match.group(1))
        node_type = 0 if match.group(2) == "Root" else 1
        title = match.group(3)
        content_text = match.group(4)
        sub_defs = match.group(5)
        
        # 解析子定義
        children = []
        if sub_defs:
            sub_pattern = r'\.AddSubDefinition\(\s*(\d+)\s*,\s*DefinitionNodeType\.Sub\s*,\s*"([^"]*?)"\s*\)'
            for sub_match in re.finditer(sub_pattern, sub_defs):
                child_seq = int(sub_match.group(1))
                child_title = sub_match.group(2)
                children.append({
                    'seq': child_seq,
                    'title': child_title
                })
        
        definitions.append({
            'seq': seq,
            'nodeType': node_type,
            'title': title,
            'content': content_text,
            'children': children
        })
    
    return definitions

def compare_definitions(cs_defs, json_defs, file_name):
    """比對 C# 和 JSON 定義，找出差異"""
    issues = []
    
    # 建立 JSON 定義的 seq 索引
    json_dict = {d['seq']: d for d in json_defs}
    cs_dict = {d['seq']: d for d in cs_defs}
    
    # 檢查每個 C# 定義
    for cs_def in cs_defs:
        seq = cs_def['seq']
        
        if seq not in json_dict:
            issues.append({
                'type': '缺少節點',
                'seq': seq,
                'title': cs_def['title'][:30],
                'detail': f"C# 中有 seq {seq}，JSON 中不存在"
            })
            continue
        
        json_def = json_dict[seq]
        
        # 檢查標題
        if cs_def['title'] != json_def.get('title', ''):
            issues.append({
                'type': '標題不符',
                'seq': seq,
                'title': cs_def['title'][:30],
                'detail': f"C#: '{cs_def['title'][:40]}' vs JSON: '{json_def.get('title', '')[:40]}'"
            })
        
        # 檢查內容（如果 C# 不是 OpenDataShardDefinition 參數）
        if cs_def['content'] and not cs_def['content'].startswith('OpenDataShardDefinition'):
            json_content = json_def.get('content', '')
            if cs_def['content'] != json_content:
                issues.append({
                    'type': '內容不符',
                    'seq': seq,
                    'title': cs_def['title'][:30],
                    'detail': f"C# 長度: {len(cs_def['content'])}, JSON 長度: {len(json_content)}"
                })
        
        # 檢查 children
        cs_children = cs_def['children']
        json_children = json_def.get('children', [])
        
        if len(cs_children) != len(json_children):
            issues.append({
                'type': 'children 數量不符',
                'seq': seq,
                'title': cs_def['title'][:30],
                'detail': f"C# 有 {len(cs_children)} 個，JSON 有 {len(json_children)} 個"
            })
        else:
            # 檢查每個 child
            for i, cs_child in enumerate(cs_children):
                if i < len(json_children):
                    json_child = json_children[i]
                    if cs_child['seq'] != json_child.get('seq'):
                        issues.append({
                            'type': 'child seq 不符',
                            'seq': seq,
                            'title': cs_def['title'][:30],
                            'detail': f"Child {i}: C# seq={cs_child['seq']}, JSON seq={json_child.get('seq')}"
                        })
                    if cs_child['title'] != json_child.get('title', ''):
                        issues.append({
                            'type': 'child 標題不符',
                            'seq': seq,
                            'title': cs_def['title'][:30],
                            'detail': f"Child {cs_child['seq']}: 標題不同"
                        })
    
    # 檢查 JSON 中多出的節點
    for seq in json_dict:
        if seq not in cs_dict:
            issues.append({
                'type': 'JSON 多餘節點',
                'seq': seq,
                'title': json_dict[seq].get('title', '')[:30],
                'detail': f"JSON 中有 seq {seq}，C# 中不存在"
            })
    
    return issues

def main():
    print("=" * 80)
    print("全面比對 JSON 與 C# 定義")
    print("=" * 80)
    print()
    
    # 找出所有 C# DefinitionCollection 檔案
    cs_files = []
    for domain in ['IP_Web.Domain.Student', 'IP_Web.Domain.Teacher', 'IP_Web.Domain.School', 
                   'IP_Web.Domain.Finance', 'IP_Web.Domain.UniversityMaterial']:
        domain_path = os.path.join(BASE_PATH, domain)
        if os.path.exists(domain_path):
            for root, dirs, files in os.walk(domain_path):
                for file in files:
                    if file.endswith("DefinitionCollection.cs"):
                        cs_files.append(os.path.join(root, file))
    
    print(f"找到 {len(cs_files)} 個 C# 定義檔案\n")
    
    # 統計結果
    total_checked = 0
    total_issues = 0
    files_with_issues = []
    
    for cs_file in sorted(cs_files):
        file_name = os.path.basename(cs_file).replace("DefinitionCollection.cs", ".json")
        
        # 解析 C# 定義
        cs_defs = parse_csharp_file(cs_file)
        if not cs_defs:
            continue
        
        # 檢查 113 和 114 年度的 JSON
        for year in ['113', '114']:
            json_base = f"slnOpenInfo/Static/udata/json/{year}"
            
            # 搜尋所有分類目錄
            found = False
            for category in ['學生類', '教職類', '校務類', '財務類', '研究類']:
                json_path = os.path.join(BASE_PATH, json_base, category, file_name)
                
                if os.path.exists(json_path):
                    found = True
                    total_checked += 1
                    
                    # 讀取 JSON
                    try:
                        with open(json_path, 'r', encoding='utf-8') as f:
                            json_data = json.load(f)
                        json_defs = json_data.get('definitions', [])
                    except Exception as e:
                        print(f"[X] {year}/{category}/{file_name}: 讀取錯誤 - {str(e)}")
                        total_issues += 1
                        continue
                    
                    # 比對定義
                    issues = compare_definitions(cs_defs, json_defs, file_name)
                    
                    if issues:
                        print(f"\n[!] {year}/{category}/{file_name}")
                        print(f"   C# 定義數: {len(cs_defs)}, JSON 定義數: {len(json_defs)}")
                        print(f"   發現 {len(issues)} 個問題：")
                        
                        # 按問題類型分組顯示
                        issue_types = defaultdict(list)
                        for issue in issues:
                            issue_types[issue['type']].append(issue)
                        
                        for issue_type, issue_list in sorted(issue_types.items()):
                            print(f"   • {issue_type} ({len(issue_list)} 個)")
                            for issue in issue_list[:3]:  # 每種類型只顯示前 3 個
                                print(f"     - seq {issue['seq']} ({issue['title']}): {issue['detail']}")
                            if len(issue_list) > 3:
                                print(f"     ... 還有 {len(issue_list) - 3} 個")
                        
                        total_issues += len(issues)
                        files_with_issues.append(f"{year}/{category}/{file_name}")
    
    print("\n" + "=" * 80)
    print("檢查結果摘要")
    print("=" * 80)
    print(f"總檢查檔案數: {total_checked}")
    print(f"發現問題總數: {total_issues}")
    print(f"有問題的檔案數: {len(files_with_issues)}")
    
    if files_with_issues:
        print("\n有問題的檔案清單：")
        for f in files_with_issues[:20]:
            print(f"  • {f}")
        if len(files_with_issues) > 20:
            print(f"  ... 還有 {len(files_with_issues) - 20} 個檔案")

if __name__ == "__main__":
    main()
