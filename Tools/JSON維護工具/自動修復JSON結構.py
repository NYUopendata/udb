#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
自動從 C# DefinitionCollection 檔案解析並更新 JSON 檔案的 definitions 結構
"""

import os
import re
import json
from pathlib import Path

# 專案根目錄
PROJECT_ROOT = r"c:\code\udb"

# JSON 檔案目錄
JSON_114_DIR = os.path.join(PROJECT_ROOT, "slnOpenInfo", "Static", "udata", "json", "114")
JSON_113_DIR = os.path.join(PROJECT_ROOT, "slnOpenInfo", "Static", "udata", "json", "113")

def find_cs_file(report_id):
    """根據 reportID 查找對應的 C# DefinitionCollection 檔案"""
    # 使用 glob 搜尋整個專案中所有符合的 C# 檔案
    pattern = f"{report_id}DefinitionCollection.cs"
    
    # 在整個專案中搜尋
    for root, dirs, files in os.walk(PROJECT_ROOT):
        # 跳過一些常見的非程式碼目錄
        dirs[:] = [d for d in dirs if d not in ['bin', 'obj', '.vs', 'packages', 'node_modules']]
        
        if pattern in files:
            return os.path.join(root, pattern)
    
    return None

def parse_cs_definitions(cs_content):
    """
    解析 C# DefinitionCollection 檔案，提取所有的 BuildRootNode 和 new OpenDataDefinition() { Seq = ..., } 定義
    返回結構化的定義字典
    """
    definitions = {}
    
    # 先讀取 OpenDataShardDefinition.cs 以解析引用
    shared_def_path = Path(r'c:\code\udb\IP_Web.Domain\Entities\ReportDefinition\OpenDataShardDefinition.cs')
    if shared_def_path.exists():
        with open(shared_def_path, 'r', encoding='utf-8') as f:
            cs_content += '\n' + f.read()
    
    # 解析 BuildRootNode 主節點
    root_pattern = r'new\s+OpenDataDefinition\s*\(\s*\)\s*\.BuildRootNode\s*\(\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)'
    
    for match in re.finditer(root_pattern, cs_content, re.DOTALL):
        seq = int(match.group(1))
        node_type = match.group(2)
        title = match.group(3)
        content = match.group(4)
        
        definitions[seq] = {
            'seq': seq,
            'nodeType': node_type,
            'title': title,
            'content': content,
            'subDefinitions': []
        }
    
    # 解析 new OpenDataDefinition() { Seq = ..., } 語法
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
        
        definitions[seq] = {
            'seq': seq,
            'nodeType': node_type,
            'title': title,
            'content': content,
            'subDefinitions': []
        }
    
    # 解析 AddSubDefinition 子節點
    # 支援兩種格式：
    # 1. .AddSubDefinition(seq, nodeType, "title", "content")
    # 2. .AddSelectedSubDefinition("parent", seq, nodeType, "title", "content")
    
    sub_pattern = r'\.AddSubDefinition\s*\(\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)'
    selected_sub_pattern = r'\.AddSelectedSubDefinition\s*\(\s*"([^"]+)"\s*,\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)'
    
    # 先收集所有子定義
    all_subs = []
    
    for match in re.finditer(sub_pattern, cs_content, re.DOTALL):
        seq = int(match.group(1))
        node_type = match.group(2)
        title = match.group(3)
        content = match.group(4)
        
        all_subs.append({
            'seq': seq,
            'nodeType': node_type,
            'title': title,
            'content': content,
            'parent': None
        })
    
    for match in re.finditer(selected_sub_pattern, cs_content, re.DOTALL):
        parent = match.group(1)
        seq = int(match.group(2))
        node_type = match.group(3)
        title = match.group(4)
        content = match.group(5)
        
        all_subs.append({
            'seq': seq,
            'nodeType': node_type,
            'title': title,
            'content': content,
            'parent': parent
        })
    
    # 將子定義分配給對應的主定義
    # 假設子定義按順序緊跟在主定義之後
    current_root_seq = None
    for key in sorted(definitions.keys()):
        current_root_seq = key
        break
    
    for sub in all_subs:
        if sub['parent']:
            # AddSelectedSubDefinition 有明確的父節點
            # 找到對應的主定義
            for root_seq, root_def in definitions.items():
                if root_def['title'] == sub['parent'] or str(root_seq) == sub['parent']:
                    definitions[root_seq]['subDefinitions'].append({
                        'seq': sub['seq'],
                        'nodeType': sub['nodeType'],
                        'title': sub['title'],
                        'content': sub['content']
                    })
                    break
        else:
            # AddSubDefinition 假設屬於最近的主節點
            if current_root_seq is not None:
                definitions[current_root_seq]['subDefinitions'].append({
                    'seq': sub['seq'],
                    'nodeType': sub['nodeType'],
                    'title': sub['title'],
                    'content': sub['content']
                })
    
    return definitions

def update_json_definitions(json_path, cs_definitions):
    """
    更新 JSON 檔案的 definitions 結構，保持其他欄位不變
    """
    try:
        with open(json_path, 'r', encoding='utf-8') as f:
            json_data = json.load(f)
        
        # 構建新的 definitions 陣列
        new_definitions = []
        
        for seq in sorted(cs_definitions.keys()):
            cs_def = cs_definitions[seq]
            
            definition = {
                'seq': cs_def['seq'],
                'nodeType': cs_def['nodeType'],
                'title': cs_def['title'],
                'content': cs_def['content']
            }
            
            # 如果有 subDefinitions，加入
            if cs_def['subDefinitions']:
                definition['subDefinitions'] = cs_def['subDefinitions']
            
            new_definitions.append(definition)
        
        # 更新 definitions
        json_data['definitions'] = new_definitions
        
        # 寫回檔案
        with open(json_path, 'w', encoding='utf-8') as f:
            json.dump(json_data, f, ensure_ascii=False, indent=2)
        
        return True, None
    
    except Exception as e:
        return False, str(e)

def process_all_json_files():
    """處理所有 JSON 檔案"""
    
    success_count = 0
    fail_count = 0
    skip_count = 0
    
    for year_dir in [JSON_113_DIR, JSON_114_DIR]:
        year = "113" if "113" in year_dir else "114"
        
        if not os.path.exists(year_dir):
            print(f"⚠️ 目錄不存在: {year_dir}")
            continue
        
        print(f"\n{'='*80}")
        print(f"處理 {year} 年度 JSON 檔案")
        print(f"{'='*80}\n")
        
        # 遍歷子目錄（教職類、財務類等）
        for category_dir in os.listdir(year_dir):
            category_path = os.path.join(year_dir, category_dir)
            
            if not os.path.isdir(category_path):
                continue
            
            print(f"\n--- {category_dir} ---")
            
            for json_file in os.listdir(category_path):
                if not json_file.endswith('.json'):
                    continue
                
                json_path = os.path.join(category_path, json_file)
                report_id = json_file.replace('.json', '')
            
                json_path = os.path.join(category_path, json_file)
                report_id = json_file.replace('.json', '')
                
                # 查找對應的 C# 檔案
                cs_file = find_cs_file(report_id)
                
                if not cs_file:
                    print(f"⚠️ 跳過 {json_file} (找不到對應的 C# 檔案)")
                    skip_count += 1
                    continue
                
                # 讀取 C# 檔案
                try:
                    with open(cs_file, 'r', encoding='utf-8') as f:
                        cs_content = f.read()
                except Exception as e:
                    print(f"❌ 無法讀取 C# 檔案 {cs_file}: {e}")
                    fail_count += 1
                    continue
                
                # 解析 C# 定義
                cs_definitions = parse_cs_definitions(cs_content)
                
                if not cs_definitions:
                    print(f"⚠️ 跳過 {json_file} (C# 檔案中沒有找到定義)")
                    skip_count += 1
                    continue
                
                # 更新 JSON 檔案
                success, error = update_json_definitions(json_path, cs_definitions)
                
                if success:
                    print(f"[OK] 已更新 {json_file} ({len(cs_definitions)} 個定義)")
                    success_count += 1
                else:
                    print(f"[ERROR] 更新失敗 {json_file}: {error}")
                    fail_count += 1
    
    print(f"\n{'='*80}")
    print(f"處理完成")
    print(f"{'='*80}")
    print(f"[OK] 成功: {success_count}")
    print(f"[ERROR] 失敗: {fail_count}")
    print(f"⚠️ 跳過: {skip_count}")
    print(f"總計: {success_count + fail_count + skip_count}")

if __name__ == "__main__":
    print("開始自動修復 JSON 結構...")
    process_all_json_files()
    print("\n完成！")
