#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
驗證 JSON 定義檔案與 C# 程式碼的一致性
Verify JSON definition files consistency with C# code

功能：
1. 讀取 JSON 檔案的定義內容
2. 讀取對應的 C# DefinitionCollection 類別的 LoadDefaultDefinitions() 方法
3. 比對兩者的定義是否一致（seq、nodeType、title、content、children）
4. 產生詳細的比對報告

使用方式：
python verify_json_consistency.py
"""

import json
import os
import re
from pathlib import Path
from typing import List, Dict, Tuple, Optional

# 配置
BASE_PATH = Path(r"c:\code\udb")
JSON_BASE_PATH = BASE_PATH / "slnOpenInfo" / "Static" / "udata" / "json" / "113"
CS_DOMAIN_PATH = BASE_PATH / "IP_Web.Domain"

# 類別映射
CATEGORY_MAPPING = {
    "學生類": {
        "json_path": JSON_BASE_PATH / "學生類",
        "cs_paths": [
            BASE_PATH / "IP_Web.Domain.Student" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "Student" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "Entities" / "ReportDefinition" / "Student"
        ]
    },
    "教職類": {
        "json_path": JSON_BASE_PATH / "教職類",
        "cs_paths": [
            BASE_PATH / "IP_Web.Domain.Teacher" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "Teacher" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "Entities" / "ReportDefinition" / "Teacher"
        ]
    },
    "校務類": {
        "json_path": JSON_BASE_PATH / "校務類",
        "cs_paths": [
            BASE_PATH / "IP_Web.Domain.School" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "School" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "Entities" / "ReportDefinition" / "School"
        ]
    },
    "財務類": {
        "json_path": JSON_BASE_PATH / "財務類",
        "cs_paths": [
            BASE_PATH / "IP_Web.Domain.Finance" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "Finance" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "Entities" / "ReportDefinition" / "Finance"
        ]
    },
    "研究類": {
        "json_path": JSON_BASE_PATH / "研究類",
        "cs_paths": [
            BASE_PATH / "IP_Web.Domain.Research" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "Research" / "ServiceLayer" / "StatDefinition",
            CS_DOMAIN_PATH / "Entities" / "ReportDefinition" / "Research"
        ]
    }
}

class DefinitionNode:
    """定義節點"""
    def __init__(self, seq: int, node_type: int, title: str, content: str = "", children: List['DefinitionNode'] = None):
        self.seq = seq
        self.node_type = node_type
        self.title = title
        self.content = content
        self.children = children or []
    
    def __repr__(self):
        return f"Node(seq={self.seq}, type={self.node_type}, title='{self.title[:30]}...')"
    
    def to_dict(self):
        """轉換為字典格式"""
        result = {
            "seq": self.seq,
            "nodeType": self.node_type,
            "title": self.title,
            "content": self.content
        }
        if self.children:
            result["children"] = [child.to_dict() for child in self.children]
        return result

class ComparisonResult:
    """比對結果"""
    def __init__(self, file_name: str):
        self.file_name = file_name
        self.json_exists = False
        self.cs_exists = False
        self.json_path = None
        self.cs_path = None
        self.json_nodes = []
        self.cs_nodes = []
        self.differences = []
        self.is_consistent = False
        self.error_message = None
    
    def add_difference(self, diff_type: str, message: str, json_node=None, cs_node=None):
        """新增差異記錄"""
        self.differences.append({
            "type": diff_type,
            "message": message,
            "json_node": json_node,
            "cs_node": cs_node
        })

def read_json_definitions(json_path: Path) -> Tuple[List[DefinitionNode], Optional[str]]:
    """讀取 JSON 定義檔案"""
    try:
        with open(json_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 支援多種格式
        if isinstance(data, dict):
            if "definitions" in data:
                definitions_data = data["definitions"]
                # 處理 PowerShell 產生的特殊格式 {"value": [...]}
                if isinstance(definitions_data, dict) and "value" in definitions_data:
                    definitions = definitions_data["value"]
                elif isinstance(definitions_data, list):
                    definitions = definitions_data
                else:
                    return [], f"無法識別的 definitions 格式"
            else:
                return [], f"找不到 definitions 欄位"
        elif isinstance(data, list):
            definitions = data
        else:
            return [], f"無法識別的 JSON 格式"
        
        def parse_node(node_dict):
            children = []
            if "children" in node_dict and node_dict["children"]:
                # 處理 PowerShell 格式的 children
                children_data = node_dict["children"]
                if isinstance(children_data, dict) and "value" in children_data:
                    children_data = children_data["value"]
                
                if isinstance(children_data, list):
                    children = [parse_node(child) for child in children_data]
            
            return DefinitionNode(
                seq=node_dict.get("seq", 0),
                node_type=node_dict.get("nodeType", 0),
                title=node_dict.get("title", ""),
                content=node_dict.get("content", ""),
                children=children
            )
        
        nodes = [parse_node(d) for d in definitions]
        return nodes, None
    
    except FileNotFoundError:
        return [], "檔案不存在"
    except json.JSONDecodeError as e:
        return [], f"JSON 格式錯誤: {str(e)}"
    except Exception as e:
        return [], f"讀取錯誤: {str(e)}"

def extract_cs_definitions(cs_path: Path) -> Tuple[List[DefinitionNode], Optional[str]]:
    """從 C# 檔案中提取 LoadDefaultDefinitions() 方法的定義"""
    try:
        with open(cs_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        # 找到 LoadDefaultDefinitions() 方法
        pattern = r'private\s+void\s+LoadDefaultDefinitions\(\s*\)\s*\{(.*?)\n\s*AddVersion\('
        match = re.search(pattern, content, re.DOTALL)
        
        if not match:
            return [], "找不到 LoadDefaultDefinitions() 方法"
        
        method_body = match.group(1)
        
        # 提取所有 BuildRootNode 定義
        root_pattern = r'new\s+OpenDataDefinition\(\)\.BuildRootNode\(\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*,\s*"([^"]*?)"\s*\)'
        
        nodes = []
        current_node = None
        
        # 分行處理
        lines = method_body.split('\n')
        for line in lines:
            # BuildRootNode
            root_match = re.search(root_pattern, line)
            if root_match:
                seq = int(root_match.group(1))
                node_type = 0 if root_match.group(2) == "Root" else 1
                title = root_match.group(3)
                content = root_match.group(4)
                
                current_node = DefinitionNode(seq, node_type, title, content)
                nodes.append(current_node)
            
            # AddSubDefinition
            if '.AddSubDefinition(' in line and current_node:
                sub_pattern = r'\.AddSubDefinition\(\s*(\d+)\s*,\s*DefinitionNodeType\.(\w+)\s*,\s*"([^"]*?)"\s*(?:,\s*"([^"]*?)")?\s*\)'
                sub_match = re.search(sub_pattern, line)
                if sub_match:
                    seq = int(sub_match.group(1))
                    node_type = 0 if sub_match.group(2) == "Root" else 1
                    title = sub_match.group(3)
                    content = sub_match.group(4) or ""
                    
                    child_node = DefinitionNode(seq, node_type, title, content)
                    current_node.children.append(child_node)
        
        return nodes, None
    
    except FileNotFoundError:
        return [], "檔案不存在"
    except Exception as e:
        return [], f"解析錯誤: {str(e)}"

def compare_nodes(json_nodes: List[DefinitionNode], cs_nodes: List[DefinitionNode]) -> List[Dict]:
    """比對兩組節點"""
    differences = []
    
    # 比對數量
    if len(json_nodes) != len(cs_nodes):
        differences.append({
            "type": "COUNT_MISMATCH",
            "message": f"節點數量不一致: JSON={len(json_nodes)}, C#={len(cs_nodes)}",
            "json_count": len(json_nodes),
            "cs_count": len(cs_nodes)
        })
    
    # 逐個比對
    max_len = max(len(json_nodes), len(cs_nodes))
    for i in range(max_len):
        json_node = json_nodes[i] if i < len(json_nodes) else None
        cs_node = cs_nodes[i] if i < len(cs_nodes) else None
        
        if json_node is None:
            differences.append({
                "type": "MISSING_JSON_NODE",
                "message": f"C# 有額外的節點 (index={i})",
                "cs_node": cs_node.to_dict()
            })
            continue
        
        if cs_node is None:
            differences.append({
                "type": "MISSING_CS_NODE",
                "message": f"JSON 有額外的節點 (index={i})",
                "json_node": json_node.to_dict()
            })
            continue
        
        # 比對 seq
        if json_node.seq != cs_node.seq:
            differences.append({
                "type": "SEQ_MISMATCH",
                "message": f"序號不一致 (index={i}): JSON={json_node.seq}, C#={cs_node.seq}",
                "json_node": json_node.to_dict(),
                "cs_node": cs_node.to_dict()
            })
        
        # 比對 nodeType
        if json_node.node_type != cs_node.node_type:
            differences.append({
                "type": "TYPE_MISMATCH",
                "message": f"類型不一致 (seq={json_node.seq}): JSON={json_node.node_type}, C#={cs_node.node_type}",
                "json_node": json_node.to_dict(),
                "cs_node": cs_node.to_dict()
            })
        
        # 比對 title
        if json_node.title != cs_node.title:
            differences.append({
                "type": "TITLE_MISMATCH",
                "message": f"標題不一致 (seq={json_node.seq}):\n  JSON: '{json_node.title}'\n  C#:   '{cs_node.title}'",
                "json_node": json_node.to_dict(),
                "cs_node": cs_node.to_dict()
            })
        
        # 比對 content
        if json_node.content != cs_node.content:
            differences.append({
                "type": "CONTENT_MISMATCH",
                "message": f"內容不一致 (seq={json_node.seq}):\n  JSON: '{json_node.content[:50]}...'\n  C#:   '{cs_node.content[:50]}...'",
                "json_node": json_node.to_dict(),
                "cs_node": cs_node.to_dict()
            })
        
        # 比對子節點
        if len(json_node.children) != len(cs_node.children):
            differences.append({
                "type": "CHILDREN_COUNT_MISMATCH",
                "message": f"子節點數量不一致 (seq={json_node.seq}): JSON={len(json_node.children)}, C#={len(cs_node.children)}",
                "json_node": json_node.to_dict(),
                "cs_node": cs_node.to_dict()
            })
        else:
            # 遞迴比對子節點
            child_diffs = compare_nodes(json_node.children, cs_node.children)
            for diff in child_diffs:
                diff["parent_seq"] = json_node.seq
                differences.append(diff)
    
    return differences

def find_cs_file(class_name: str, category: str) -> Optional[Path]:
    """尋找對應的 C# 檔案"""
    if category not in CATEGORY_MAPPING:
        return None
    
    cs_paths = CATEGORY_MAPPING[category]["cs_paths"]
    
    for cs_path in cs_paths:
        if not cs_path.exists():
            continue
        
        # 尋找檔案
        file_name = f"{class_name}DefinitionCollection.cs"
        target_file = cs_path / file_name
        
        if target_file.exists():
            return target_file
    
    return None

def verify_single_file(json_file: Path, category: str) -> ComparisonResult:
    """驗證單一檔案"""
    class_name = json_file.stem
    result = ComparisonResult(class_name)
    
    # 檢查 JSON 檔案
    result.json_exists = json_file.exists()
    result.json_path = str(json_file)
    
    if result.json_exists:
        result.json_nodes, error = read_json_definitions(json_file)
        if error:
            result.error_message = f"JSON 讀取錯誤: {error}"
            return result
    
    # 尋找對應的 C# 檔案
    cs_file = find_cs_file(class_name, category)
    result.cs_exists = cs_file is not None
    result.cs_path = str(cs_file) if cs_file else None
    
    if not result.cs_exists:
        result.error_message = "找不到對應的 C# 檔案"
        return result
    
    # 讀取 C# 定義
    result.cs_nodes, error = extract_cs_definitions(cs_file)
    if error:
        result.error_message = f"C# 解析錯誤: {error}"
        return result
    
    # 比對
    result.differences = compare_nodes(result.json_nodes, result.cs_nodes)
    result.is_consistent = len(result.differences) == 0
    
    return result

def verify_category(category: str) -> List[ComparisonResult]:
    """驗證整個類別的所有檔案"""
    if category not in CATEGORY_MAPPING:
        print(f"❌ 未知的類別: {category}")
        return []
    
    json_path = CATEGORY_MAPPING[category]["json_path"]
    
    if not json_path.exists():
        print(f"❌ JSON 目錄不存在: {json_path}")
        return []
    
    results = []
    json_files = sorted(json_path.glob("*.json"))
    
    print(f"\n{'='*70}")
    print(f"驗證類別: {category}")
    print(f"JSON 目錄: {json_path}")
    print(f"檔案數量: {len(json_files)}")
    print(f"{'='*70}\n")
    
    for json_file in json_files:
        print(f"處理: {json_file.name}...", end=" ")
        result = verify_single_file(json_file, category)
        results.append(result)
        
        if result.error_message:
            print(f"❌ {result.error_message}")
        elif result.is_consistent:
            print("✅ 一致")
        else:
            print(f"⚠️  發現 {len(result.differences)} 個差異")
    
    return results

def print_summary(all_results: Dict[str, List[ComparisonResult]]):
    """印出摘要報告"""
    print("\n" + "="*70)
    print("驗證摘要報告")
    print("="*70 + "\n")
    
    total_files = 0
    consistent_files = 0
    error_files = 0
    diff_files = 0
    
    for category, results in all_results.items():
        print(f"\n【{category}】")
        print(f"  總檔案數: {len(results)}")
        
        cat_consistent = sum(1 for r in results if r.is_consistent)
        cat_error = sum(1 for r in results if r.error_message)
        cat_diff = sum(1 for r in results if not r.is_consistent and not r.error_message)
        
        print(f"  ✅ 一致: {cat_consistent}")
        print(f"  ⚠️  有差異: {cat_diff}")
        print(f"  ❌ 錯誤: {cat_error}")
        
        total_files += len(results)
        consistent_files += cat_consistent
        error_files += cat_error
        diff_files += cat_diff
    
    print(f"\n{'='*70}")
    print(f"總計:")
    print(f"  總檔案數: {total_files}")
    print(f"  ✅ 一致: {consistent_files} ({consistent_files*100//total_files if total_files > 0 else 0}%)")
    print(f"  ⚠️  有差異: {diff_files} ({diff_files*100//total_files if total_files > 0 else 0}%)")
    print(f"  ❌ 錯誤: {error_files} ({error_files*100//total_files if total_files > 0 else 0}%)")
    print("="*70 + "\n")

def print_detailed_differences(all_results: Dict[str, List[ComparisonResult]]):
    """印出詳細差異報告"""
    has_differences = False
    
    for category, results in all_results.items():
        diff_results = [r for r in results if not r.is_consistent and not r.error_message]
        
        if not diff_results:
            continue
        
        has_differences = True
        print(f"\n{'='*70}")
        print(f"【{category}】詳細差異")
        print(f"{'='*70}\n")
        
        for result in diff_results:
            print(f"\n檔案: {result.file_name}")
            print(f"  JSON: {result.json_path}")
            print(f"  C#:   {result.cs_path}")
            print(f"  差異數: {len(result.differences)}\n")
            
            for i, diff in enumerate(result.differences, 1):
                print(f"  差異 {i}: [{diff['type']}]")
                print(f"    {diff['message']}")
                print()
    
    if not has_differences:
        print("\n✅ 所有檔案都一致，沒有差異！\n")

def main():
    """主程式"""
    print("\n" + "="*70)
    print("JSON 定義檔案一致性驗證工具")
    print("="*70 + "\n")
    
    # 選擇要驗證的類別
    print("請選擇要驗證的類別:")
    print("  1. 學生類")
    print("  2. 教職類")
    print("  3. 校務類")
    print("  4. 財務類")
    print("  5. 研究類")
    print("  6. 全部")
    
    choice = input("\n請輸入選項 (1-6): ").strip()
    
    categories_map = {
        "1": ["學生類"],
        "2": ["教職類"],
        "3": ["校務類"],
        "4": ["財務類"],
        "5": ["研究類"],
        "6": ["學生類", "教職類", "校務類", "財務類", "研究類"]
    }
    
    if choice not in categories_map:
        print("❌ 無效的選項")
        return
    
    categories = categories_map[choice]
    all_results = {}
    
    # 驗證選擇的類別
    for category in categories:
        results = verify_category(category)
        all_results[category] = results
    
    # 印出報告
    print_summary(all_results)
    
    # 詢問是否顯示詳細差異
    show_details = input("\n是否顯示詳細差異? (y/n): ").strip().lower()
    if show_details == 'y':
        print_detailed_differences(all_results)
    
    # 匯出報告
    export = input("\n是否匯出報告到檔案? (y/n): ").strip().lower()
    if export == 'y':
        export_report(all_results)

def export_report(all_results: Dict[str, List[ComparisonResult]]):
    """匯出報告到檔案"""
    output_path = BASE_PATH / "Docs" / "統計說明" / "轉換程式" / "verification_report.json"
    
    report_data = {}
    for category, results in all_results.items():
        report_data[category] = []
        for result in results:
            report_data[category].append({
                "file_name": result.file_name,
                "json_exists": result.json_exists,
                "cs_exists": result.cs_exists,
                "is_consistent": result.is_consistent,
                "error_message": result.error_message,
                "differences_count": len(result.differences),
                "differences": result.differences
            })
    
    with open(output_path, 'w', encoding='utf-8') as f:
        json.dump(report_data, f, ensure_ascii=False, indent=2)
    
    print(f"\n✅ 報告已匯出: {output_path}")

if __name__ == "__main__":
    main()
