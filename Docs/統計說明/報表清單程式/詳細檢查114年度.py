#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
詳細比對 114 年度 JSON 與 C# 定義
"""

import json
import os
import re

BASE_PATH = r"c:\code\udb"

# 114 年度有問題的檔案清單
FILES_114 = [
    "學生類/SirdCollegeGrandPeople.json",
    "學生類/SirdJointDualTransnationalDegree108.json",
    "教職類/SirdActualTeachingMoreThanBasicTeachHours.json",
    "教職類/SirdReduceTeachingHours.json",
    "教職類/SirdRegularTeacherClassHour.json",
    "教職類/SirdUniversityActualTeachingMoreThanBasicTeachHours.json",
    "教職類/SirdUniversityOutsideTeacherAndRate_New.json",
    "教職類/SirdUniversityReduceTeachingHours.json",
    "教職類/SirdUniversityRegularTeacherClassHour.json",
    "教職類/SirdUniversityRetirePrivateSchool.json",
    "教職類/SirdUniversityUnqualifiedAcadDirector.json",
    "教職類/StatForeignTeacher.json",
    "教職類/StatForeignTeacherUniversity.json",
    "教職類/StatRegularTeacher.json",
    "教職類/StatUniversityPartTimeTeacher.json",
    "教職類/StatUniversityRegularTeacher.json",
    "教職類/StatUniversityRegularTeacherPreparedByAge.json",
    "教職類/StatUniversityRegularTeacherPreparedByDegree.json",
    "教職類/StatUniversityRegularTeacherPreparedByTotal.json",
    "教職類/StatUniversityRegularTeacherYearRatio.json",
    "教職類/StatUniversityTeacherStudentRatio.json",
    "財務類/AccountingPrivateBalanceOfPayments.json",
    "財務類/AccountingPrivateCapitalExpenditures.json",
    "財務類/AccountingPrivateCashFlowsStatement.json",
    "財務類/AccountingPrivateCurrentExpenditure.json",
    "財務類/AccountingPrivateFinancialStatusFollowUp.json",
]

def parse_csharp_file(cs_file_path):
    """解析 C# 檔案"""
    try:
        with open(cs_file_path, 'r', encoding='utf-8') as f:
            content = f.read()
    except:
        return None
    
    definitions = []
    # 改進的正則表達式，處理多行和複雜情況
    pattern = r'new\s+OpenDataDefinition\(\)\.BuildRootNode\(\s*(\d+)\s*,\s*DefinitionNodeType\.(Root|Sub)\s*,\s*"([^"]*?)"\s*,\s*(?:"([^"]*?)"|OpenDataShardDefinition\.[^)]+)\s*\)((?:\s*\.AddSubDefinition\([^)]+\))*)'
    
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
                child_title = sub_match.group(2)[:50]
                children.append({'seq': child_seq, 'title': child_title})
        
        definitions.append({
            'seq': seq,
            'nodeType': node_type,
            'title': title,
            'content': content_text[:80] if content_text else "",
            'children': children
        })
    
    return definitions

def find_cs_file(json_file_name):
    """根據 JSON 檔名找到對應的 C# 檔案"""
    cs_file_name = json_file_name.replace('.json', 'DefinitionCollection.cs')
    
    for domain in ['IP_Web.Domain.Student', 'IP_Web.Domain.Teacher', 'IP_Web.Domain.School', 
                   'IP_Web.Domain.Finance', 'IP_Web.Domain.UniversityMaterial']:
        domain_path = os.path.join(BASE_PATH, domain)
        if os.path.exists(domain_path):
            for root, dirs, files in os.walk(domain_path):
                if cs_file_name in files:
                    return os.path.join(root, cs_file_name)
    return None

def compare_detail(cs_defs, json_defs):
    """詳細比對"""
    issues = []
    
    json_dict = {d['seq']: d for d in json_defs if isinstance(d, dict) and 'seq' in d}
    cs_dict = {d['seq']: d for d in cs_defs}
    
    cs_seqs = set(cs_dict.keys())
    json_seqs = set(json_dict.keys())
    
    # 缺少的節點
    missing = cs_seqs - json_seqs
    if missing:
        for seq in sorted(missing)[:3]:
            issues.append(f"  [缺] seq {seq}: {cs_dict[seq]['title'][:40]}")
        if len(missing) > 3:
            issues.append(f"  ... 還有 {len(missing)-3} 個缺少的節點")
    
    # 多餘的節點
    extra = json_seqs - cs_seqs
    if extra:
        for seq in sorted(extra)[:3]:
            issues.append(f"  [多] seq {seq}: {json_dict[seq].get('title', '')[:40]}")
        if len(extra) > 3:
            issues.append(f"  ... 還有 {len(extra)-3} 個多餘的節點")
    
    # 共同節點的差異
    common = cs_seqs & json_seqs
    for seq in sorted(common):
        cs_def = cs_dict[seq]
        json_def = json_dict[seq]
        
        # 標題不符
        if cs_def['title'] != json_def.get('title', ''):
            issues.append(f"  [標題] seq {seq}: C#='{cs_def['title'][:30]}' vs JSON='{json_def.get('title', '')[:30]}'")
        
        # children 數量不符
        cs_children_count = len(cs_def['children'])
        json_children_count = len(json_def.get('children', []))
        if cs_children_count != json_children_count:
            issues.append(f"  [子項] seq {seq} ({cs_def['title'][:30]}): C#有{cs_children_count}個 vs JSON有{json_children_count}個")
        
        # 內容不符（只檢查非共用參數）
        if cs_def['content'] and not cs_def['content'].startswith('OpenDataShardDefinition'):
            json_content = json_def.get('content', '')
            if cs_def['content'] != json_content and len(cs_def['content']) > 0:
                if abs(len(cs_def['content']) - len(json_content)) > 10:
                    issues.append(f"  [內容] seq {seq} ({cs_def['title'][:30]}): 長度差異 C#={len(cs_def['content'])} vs JSON={len(json_content)}")
    
    return issues

def main():
    print("=" * 80)
    print("114 年度 JSON 檔案詳細問題分析")
    print("=" * 80)
    print()
    
    for file_path in FILES_114:
        category, file_name = file_path.split('/')
        
        print(f"\n{file_path}")
        print("-" * 80)
        
        # 找 C# 檔案
        cs_file = find_cs_file(file_name)
        if not cs_file:
            print("  找不到對應的 C# 檔案")
            continue
        
        # 解析 C#
        cs_defs = parse_csharp_file(cs_file)
        if not cs_defs:
            print("  無法解析 C# 檔案")
            continue
        
        # 讀取 JSON
        json_path = os.path.join(BASE_PATH, "slnOpenInfo/Static/udata/json/114", category, file_name)
        if not os.path.exists(json_path):
            print("  JSON 檔案不存在")
            continue
        
        try:
            with open(json_path, 'r', encoding='utf-8') as f:
                json_data = json.load(f)
            json_defs = json_data.get('definitions', [])
        except Exception as e:
            print(f"  讀取 JSON 錯誤: {e}")
            continue
        
        print(f"  C# 定義: {len(cs_defs)} 個, JSON 定義: {len(json_defs)} 個")
        
        # 詳細比對
        issues = compare_detail(cs_defs, json_defs)
        
        if issues:
            print(f"  發現 {len(issues)} 個問題:")
            for issue in issues:
                print(issue)
        else:
            print("  [OK] 無問題")

if __name__ == "__main__":
    main()
