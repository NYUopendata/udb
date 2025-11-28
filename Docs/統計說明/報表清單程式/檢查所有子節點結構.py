#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
全面檢查子節點結構工具
比對 C# 定義和 JSON 內容，找出所有缺失的子節點
"""

import json
import os
import re

# C# 檔案和對應的 JSON 檔案映射
BASE_PATH = r"c:\code\udb"
JSON_PATHS = [
    "slnOpenInfo/Static/udata/json/113",
    "slnOpenInfo/Static/udata/json/114"
]

def parse_csharp_definitions(cs_file_path):
    """解析 C# 檔案，提取所有帶 AddSubDefinition 的節點"""
    with open(cs_file_path, 'r', encoding='utf-8') as f:
        content = f.read()
    
    # 找出所有 BuildRootNode 後接 AddSubDefinition 的結構
    pattern = r'BuildRootNode\((\d+)\s*,\s*DefinitionNodeType\.Root\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\)\s*((?:\.AddSubDefinition[^;]*)+)'
    
    results = []
    for match in re.finditer(pattern, content, re.DOTALL):
        seq = int(match.group(1))
        title = match.group(2)
        content_text = match.group(3)
        sub_definitions = match.group(4)
        
        # 解析所有的 AddSubDefinition
        sub_pattern = r'AddSubDefinition\((\d+)\s*,\s*DefinitionNodeType\.Sub\s*,\s*"([^"]*?)"\)'
        children = []
        for sub_match in re.finditer(sub_pattern, sub_definitions):
            child_seq = int(sub_match.group(1))
            child_title = sub_match.group(2)
            children.append({
                'seq': child_seq,
                'title': child_title[:50]  # 只保留前50字元用於顯示
            })
        
        if children:  # 只記錄有子節點的
            results.append({
                'seq': seq,
                'title': title,
                'children_count': len(children),
                'children': children
            })
    
    return results

def check_json_structure(json_file_path, expected_nodes):
    """檢查 JSON 是否包含預期的子節點結構"""
    if not os.path.exists(json_file_path):
        return None, "檔案不存在"
    
    try:
        with open(json_file_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
    except Exception as e:
        return None, f"讀取錯誤: {str(e)}"
    
    definitions = data.get('definitions', [])
    issues = []
    
    for expected in expected_nodes:
        seq = expected['seq']
        expected_children = expected['children_count']
        
        # 在 JSON 中找到對應的節點
        found = False
        for definition in definitions:
            if definition.get('seq') == seq:
                found = True
                children = definition.get('children', [])
                
                if not children:
                    issues.append({
                        'seq': seq,
                        'title': expected['title'],
                        'issue': '缺少 children',
                        'expected': expected_children,
                        'actual': 0
                    })
                elif len(children) != expected_children:
                    issues.append({
                        'seq': seq,
                        'title': expected['title'],
                        'issue': 'children 數量不符',
                        'expected': expected_children,
                        'actual': len(children)
                    })
                break
        
        if not found:
            issues.append({
                'seq': seq,
                'title': expected['title'],
                'issue': '節點不存在',
                'expected': expected_children,
                'actual': None
            })
    
    return issues, None

def main():
    print("=" * 70)
    print("全面檢查子節點結構")
    print("=" * 70)
    print()
    
    # 找出所有 DefinitionCollection.cs 檔案
    cs_files = []
    for root, dirs, files in os.walk(os.path.join(BASE_PATH, "IP_Web.Domain.Student")):
        for file in files:
            if file.endswith("DefinitionCollection.cs"):
                cs_files.append(os.path.join(root, file))
    
    for root, dirs, files in os.walk(os.path.join(BASE_PATH, "IP_Web.Domain.Teacher")):
        for file in files:
            if file.endswith("DefinitionCollection.cs"):
                cs_files.append(os.path.join(root, file))
    
    for root, dirs, files in os.walk(os.path.join(BASE_PATH, "IP_Web.Domain.Finance")):
        for file in files:
            if file.endswith("DefinitionCollection.cs"):
                cs_files.append(os.path.join(root, file))
    
    for root, dirs, files in os.walk(os.path.join(BASE_PATH, "IP_Web.Domain.School")):
        for file in files:
            if file.endswith("DefinitionCollection.cs"):
                cs_files.append(os.path.join(root, file))
    
    total_files = 0
    total_issues = 0
    
    for cs_file in sorted(cs_files):
        # 從 C# 檔案名稱推斷 JSON 檔案名稱
        file_name = os.path.basename(cs_file).replace("DefinitionCollection.cs", ".json")
        
        # 解析 C# 定義
        expected_nodes = parse_csharp_definitions(cs_file)
        
        if not expected_nodes:
            continue
        
        print(f"\n📄 {file_name}")
        print(f"   C# 中有 {len(expected_nodes)} 個節點帶子項目")
        
        # 檢查 113 和 114 年度的 JSON
        for json_base in JSON_PATHS:
            # 猜測可能的分類目錄
            categories = ["學生類", "教職類", "財務類", "校務類"]
            
            for category in categories:
                json_path = os.path.join(BASE_PATH, json_base, category, file_name)
                
                if os.path.exists(json_path):
                    total_files += 1
                    issues, error = check_json_structure(json_path, expected_nodes)
                    
                    if error:
                        print(f"   ❌ {json_base}/{category}: {error}")
                        total_issues += 1
                    elif issues:
                        print(f"   ⚠️  {json_base}/{category}: 發現 {len(issues)} 個問題")
                        for issue in issues:
                            print(f"      • seq {issue['seq']} ({issue['title'][:30]}): {issue['issue']}")
                            if issue['expected'] is not None:
                                print(f"        預期: {issue['expected']}, 實際: {issue['actual']}")
                        total_issues += len(issues)
                    else:
                        print(f"   ✅ {json_base}/{category}: 結構正確")
    
    print("\n" + "=" * 70)
    print("檢查結果摘要")
    print("=" * 70)
    print(f"總檢查檔案數: {total_files}")
    print(f"發現問題數: {total_issues}")

if __name__ == "__main__":
    main()
