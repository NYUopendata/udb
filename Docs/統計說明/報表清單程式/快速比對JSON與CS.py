#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
簡化版 JSON 與 C# 比對工具 - 只輸出有問題的檔案清單
"""

import json
import os
import re
from collections import defaultdict

BASE_PATH = r"c:\code\udb"

def parse_csharp_file(cs_file_path):
    """解析 C# 檔案"""
    try:
        with open(cs_file_path, 'r', encoding='utf-8') as f:
            content = f.read()
    except:
        return None
    
    definitions = []
    pattern = r'new\s+OpenDataDefinition\(\)\.BuildRootNode\(\s*(\d+)\s*,\s*DefinitionNodeType\.(Root|Sub)\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)((?:\s*\.AddSubDefinition\([^)]+\))*)'
    
    for match in re.finditer(pattern, content, re.DOTALL):
        seq = int(match.group(1))
        node_type = 0 if match.group(2) == "Root" else 1
        title = match.group(3)
        content_text = match.group(4)
        sub_defs = match.group(5)
        
        children = []
        if sub_defs:
            sub_pattern = r'\.AddSubDefinition\(\s*(\d+)\s*,\s*DefinitionNodeType\.Sub\s*,\s*"([^"]*?)"\s*\)'
            for sub_match in re.finditer(sub_pattern, sub_defs):
                child_seq = int(sub_match.group(1))
                child_title = sub_match.group(2)
                children.append({'seq': child_seq, 'title': child_title})
        
        definitions.append({
            'seq': seq,
            'nodeType': node_type,
            'title': title,
            'content': content_text,
            'children': children
        })
    
    return definitions

def has_issues(cs_defs, json_defs):
    """快速檢查是否有問題"""
    # 確保 json_defs 是列表
    if not isinstance(json_defs, list):
        return True
    
    json_dict = {d['seq']: d for d in json_defs if isinstance(d, dict)}
    cs_dict = {d['seq']: d for d in cs_defs}
    
    # 檢查 seq 是否匹配
    cs_seqs = set(cs_dict.keys())
    json_seqs = set(json_dict.keys())
    
    if cs_seqs != json_seqs:
        return True
    
    # 檢查 children 數量
    for cs_def in cs_defs:
        seq = cs_def['seq']
        if seq in json_dict:
            json_def = json_dict[seq]
            if len(cs_def['children']) != len(json_def.get('children', [])):
                return True
            # 檢查標題
            if cs_def['title'] != json_def.get('title', ''):
                return True
            # 檢查內容（如果不是共用參數）
            if cs_def['content'] and not cs_def['content'].startswith('OpenDataShardDefinition'):
                if cs_def['content'] != json_def.get('content', ''):
                    return True
    
    return False

def main():
    print("=" * 80)
    print("JSON vs C# 快速比對")
    print("=" * 80)
    print()
    
    cs_files = []
    for domain in ['IP_Web.Domain.Student', 'IP_Web.Domain.Teacher', 'IP_Web.Domain.School', 
                   'IP_Web.Domain.Finance', 'IP_Web.Domain.UniversityMaterial']:
        domain_path = os.path.join(BASE_PATH, domain)
        if os.path.exists(domain_path):
            for root, dirs, files in os.walk(domain_path):
                for file in files:
                    if file.endswith("DefinitionCollection.cs"):
                        cs_files.append(os.path.join(root, file))
    
    print(f"找到 {len(cs_files)} 個 C# 定義檔案")
    print()
    
    files_with_issues_113 = []
    files_with_issues_114 = []
    total_checked = 0
    
    for cs_file in sorted(cs_files):
        file_name = os.path.basename(cs_file).replace("DefinitionCollection.cs", ".json")
        cs_defs = parse_csharp_file(cs_file)
        
        if not cs_defs:
            continue
        
        for year in ['113', '114']:
            json_base = f"slnOpenInfo/Static/udata/json/{year}"
            
            for category in ['學生類', '教職類', '校務類', '財務類', '研究類']:
                json_path = os.path.join(BASE_PATH, json_base, category, file_name)
                
                if os.path.exists(json_path):
                    total_checked += 1
                    
                    try:
                        with open(json_path, 'r', encoding='utf-8') as f:
                            json_data = json.load(f)
                        json_defs = json_data.get('definitions', [])
                    except:
                        continue
                    
                    if has_issues(cs_defs, json_defs):
                        file_info = f"{category}/{file_name}"
                        if year == '113':
                            files_with_issues_113.append(file_info)
                        else:
                            files_with_issues_114.append(file_info)
    
    print(f"總檢查檔案數: {total_checked}")
    print()
    print(f"113 年度有問題的檔案數: {len(files_with_issues_113)}")
    print(f"114 年度有問題的檔案數: {len(files_with_issues_114)}")
    print()
    
    if files_with_issues_113:
        print("=" * 80)
        print("113 年度有問題的檔案:")
        print("=" * 80)
        for f in sorted(set(files_with_issues_113)):
            print(f"  {f}")
    
    if files_with_issues_114:
        print()
        print("=" * 80)
        print("114 年度有問題的檔案:")
        print("=" * 80)
        for f in sorted(set(files_with_issues_114)):
            print(f"  {f}")

if __name__ == "__main__":
    main()
