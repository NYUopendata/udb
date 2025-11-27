#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""
批次修復 114 年度 JSON 檔案的結構問題
根據 C# 定義重新生成正確的 JSON 結構
"""

import json
import re
import os
from pathlib import Path

# 讀取 OpenDataShardDefinition 內容
def load_shard_definitions():
    shard_file = Path(r"c:\code\udb\IP_Web.Domain\Entities\ReportDefinition\OpenDataShardDefinition.cs")
    if not shard_file.exists():
        return {}
    
    content = shard_file.read_text(encoding='utf-8')
    shards = {}
    
    # 解析 public static string PropertyName => "value";
    pattern = r'public\s+static\s+string\s+(\w+)\s+=>\s+"([^"]+)";'
    for match in re.finditer(pattern, content):
        shards[match.group(1)] = match.group(2)
    
    return shards

# 解析 C# 檔案中的 definitions
def parse_cs_file(cs_file_path):
    """解析 C# DefinitionCollection 檔案，提取所有定義"""
    if not os.path.exists(cs_file_path):
        return None
    
    with open(cs_file_path, 'r', encoding='utf-8') as f:
        content = f.read()
    
    shards = load_shard_definitions()
    definitions = []
    
    # Pattern 1: BuildRootNode 語法
    pattern1 = r'new\s+OpenDataDefinition\(\)\.BuildRootNode\(\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*,\s*(?:"([^"]*?)"|OpenDataShardDefinition\.(\w+))\s*\)'
    
    for match in re.finditer(pattern1, content):
        seq = int(match.group(1))
        node_type = match.group(2)  # Root or Sub
        title = match.group(3)
        content_str = match.group(4) if match.group(4) is not None else shards.get(match.group(5), "")
        
        definitions.append({
            'seq': seq,
            'nodeType': 0 if node_type == 'Root' else 1,
            'title': title,
            'content': content_str,
            'children': []
        })
    
    # Pattern 2: Object initializer 語法
    pattern2 = r'new\s+OpenDataDefinition\(\)\s*\{\s*Seq\s*=\s*(\d+)\s*,\s*NodeType\s*=\s*DefinitionNodeType\.(\w+)\s*,\s*Title\s*=\s*"([^"]*?)"\s*(?:,\s*Content\s*=\s*(?:"([^"]*?)"|OpenDataShardDefinition\.(\w+)))?\s*\}'
    
    for match in re.finditer(pattern2, content):
        seq = int(match.group(1))
        node_type = match.group(2)
        title = match.group(3)
        content_str = ""
        if match.group(4) is not None:
            content_str = match.group(4)
        elif match.group(5) is not None:
            content_str = shards.get(match.group(5), "")
        
        definitions.append({
            'seq': seq,
            'nodeType': 0 if node_type == 'Root' else 1,
            'title': title,
            'content': content_str,
            'children': []
        })
    
    # AddSubDefinition 語法 (子定義)
    pattern3 = r'\.AddSubDefinition\(\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*\)'
    
    # 按 seq 排序
    definitions.sort(key=lambda x: x['seq'])
    
    # 處理子定義關係
    # 找出哪些定義應該是其他定義的 children
    # 規則：連續的 Sub 類型定義應該歸到最近的前一個 Root 的 children 裡
    
    result = []
    current_parent = None
    
    for defn in definitions:
        if defn['nodeType'] == 0:  # Root
            # 如果有待處理的 parent，先加入結果
            if current_parent is not None:
                result.append(current_parent)
            current_parent = defn
        else:  # Sub
            if current_parent is not None:
                current_parent['children'].append(defn)
            else:
                # 沒有 parent，這個 Sub 自己變成獨立項
                result.append(defn)
    
    # 加入最後一個 parent
    if current_parent is not None:
        result.append(current_parent)
    
    # 再次解析 AddSubDefinition，將它們加到對應的 parent
    lines = content.split('\n')
    current_seq = None
    for line in lines:
        # 檢查是否是 BuildRootNode 或 new OpenDataDefinition
        build_match = re.search(r'BuildRootNode\(\s*(\d+)\s*,', line)
        init_match = re.search(r'Seq\s*=\s*(\d+)\s*,', line)
        if build_match:
            current_seq = int(build_match.group(1))
        elif init_match:
            current_seq = int(init_match.group(1))
        
        # 檢查 AddSubDefinition
        sub_match = re.search(r'\.AddSubDefinition\(\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*\)', line)
        if sub_match and current_seq is not None:
            sub_seq = int(sub_match.group(1))
            sub_type = sub_match.group(2)
            sub_content = sub_match.group(3)
            
            # 找到 parent 並添加 child
            for defn in result:
                if defn['seq'] == current_seq:
                    defn['children'].append({
                        'seq': sub_seq,
                        'nodeType': 1,
                        'title': "",
                        'content': sub_content,
                        'children': []
                    })
                    break
    
    return result

# 更新 JSON 檔案
def update_json_file(json_file, cs_file):
    """根據 C# 定義更新 JSON 檔案"""
    # 解析 C# 定義
    definitions = parse_cs_file(cs_file)
    if definitions is None:
        print(f"  ⚠ 找不到 C# 檔案: {cs_file}")
        return False
    
    # 讀取 JSON
    with open(json_file, 'r', encoding='utf-8') as f:
        json_data = json.load(f)
    
    # 更新 definitions
    json_data['definitions'] = definitions
    
    # 寫回 JSON
    with open(json_file, 'w', encoding='utf-8') as f:
        json.dump(json_data, f, ensure_ascii=False, indent=4)
    
    return True

# 主要處理流程
def main():
    # 114 年度問題檔案清單（根據驗證結果）
    problem_files = [
        ("學生類/SirdCollegeGrandPeople.json", "IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdCollegeGrandPeopleDefinitionCollection.cs"),
        ("學生類/SirdGraudatedMasterAndDoctorateThesis.json", "IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdGraudatedMasterAndDoctorateThesisDefinitionCollection.cs"),
        ("學生類/SirdJointDualTransnationalDegree108.json", "IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdJointDualTransnationalDegree108DefinitionCollection.cs"),
        ("學生類/SirdUniversityGraudatedMasterAndDoctorateThesis.json", "IP_Web.Domain.Student/ServiceLayer/StatDefinition/SirdUniversityGraudatedMasterAndDoctorateThesisDefinitionCollection.cs"),
    ]
    
    base_json_path = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\114")
    base_cs_path = Path(r"c:\code\udb")
    
    print("=" * 80)
    print("批次修復 114 年度 JSON 檔案")
    print("=" * 80)
    print()
    
    success_count = 0
    fail_count = 0
    
    for json_rel, cs_rel in problem_files:
        json_file = base_json_path / json_rel
        cs_file = base_cs_path / cs_rel
        
        print(f"處理: {json_rel}")
        
        if not json_file.exists():
            print(f"  ✗ JSON 檔案不存在")
            fail_count += 1
            continue
        
        if update_json_file(str(json_file), str(cs_file)):
            print(f"  ✓ 成功更新")
            success_count += 1
        else:
            print(f"  ✗ 更新失敗")
            fail_count += 1
        print()
    
    print("=" * 80)
    print(f"完成！成功: {success_count}, 失敗: {fail_count}")
    print("=" * 80)

if __name__ == "__main__":
    main()
