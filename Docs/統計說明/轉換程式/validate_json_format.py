#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
驗證 JSON 定義檔案的格式正確性
Validate JSON definition files format correctness

功能：
1. 檢查 JSON 語法是否正確
2. 驗證必要欄位是否存在 (seq, nodeType, title, content)
3. 檢查 seq 序號是否連續
4. 驗證 nodeType 值是否有效 (0 或 1)
5. 檢查巢狀結構的完整性
6. 報告檔案編碼問題
7. 產生詳細的驗證報告

使用方式：
python validate_json_format.py
"""

import json
import os
from pathlib import Path
from typing import List, Dict, Tuple, Optional

# 配置
BASE_PATH = Path(r"c:\code\udb")
JSON_BASE_PATH = BASE_PATH / "slnOpenInfo" / "Static" / "udata" / "json" / "113"

CATEGORIES = {
    "學生類": JSON_BASE_PATH / "學生類",
    "教職類": JSON_BASE_PATH / "教職類",
    "校務類": JSON_BASE_PATH / "校務類",
    "財務類": JSON_BASE_PATH / "財務類",
    "研究類": JSON_BASE_PATH / "研究類"
}

class ValidationResult:
    """驗證結果"""
    def __init__(self, file_name: str, category: str):
        self.file_name = file_name
        self.category = category
        self.is_valid = True
        self.errors = []
        self.warnings = []
        self.info = {
            "total_nodes": 0,
            "has_version": False,
            "format_type": None,  # "array", "wrapper", "powershell"
            "max_depth": 0,
            "encoding": None
        }
    
    def add_error(self, message: str):
        """新增錯誤"""
        self.errors.append(message)
        self.is_valid = False
    
    def add_warning(self, message: str):
        """新增警告"""
        self.warnings.append(message)

def check_encoding(file_path: Path) -> str:
    """檢查檔案編碼"""
    try:
        with open(file_path, 'rb') as f:
            raw_data = f.read()
        
        # 檢查 BOM
        if raw_data.startswith(b'\xef\xbb\xbf'):
            return "UTF-8 with BOM"
        elif raw_data.startswith(b'\xff\xfe'):
            return "UTF-16 LE"
        elif raw_data.startswith(b'\xfe\xff'):
            return "UTF-16 BE"
        
        # 嘗試 UTF-8 解碼
        try:
            raw_data.decode('utf-8')
            return "UTF-8"
        except:
            return "Unknown"
    except Exception as e:
        return f"Error: {str(e)}"

def parse_json_safely(file_path: Path) -> Tuple[Optional[dict], Optional[str]]:
    """安全地解析 JSON"""
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        return data, None
    except json.JSONDecodeError as e:
        return None, f"JSON 格式錯誤 (行 {e.lineno}, 列 {e.colno}): {e.msg}"
    except UnicodeDecodeError as e:
        return None, f"編碼錯誤: {str(e)}"
    except Exception as e:
        return None, f"讀取錯誤: {str(e)}"

def extract_definitions(data) -> Tuple[Optional[List], str]:
    """提取 definitions 陣列並判斷格式類型"""
    if isinstance(data, list):
        return data, "array"
    
    if isinstance(data, dict):
        if "definitions" in data:
            defs = data["definitions"]
            
            # PowerShell 格式: {"definitions": {"value": [...]}}
            if isinstance(defs, dict) and "value" in defs:
                if isinstance(defs["value"], list):
                    return defs["value"], "powershell"
                else:
                    return None, "invalid_powershell"
            
            # 標準 wrapper 格式: {"definitions": [...]}
            elif isinstance(defs, list):
                return defs, "wrapper"
            
            else:
                return None, "invalid_wrapper"
        else:
            return None, "no_definitions_field"
    
    return None, "unknown_format"

def validate_node(node: dict, path: str, depth: int) -> Tuple[List[str], List[str], int]:
    """
    驗證單一節點
    返回: (errors, warnings, max_depth)
    """
    errors = []
    warnings = []
    max_depth = depth
    
    # 檢查必要欄位
    required_fields = ["seq", "nodeType", "title", "content"]
    for field in required_fields:
        if field not in node:
            errors.append(f"{path}: 缺少必要欄位 '{field}'")
    
    # 驗證 seq
    if "seq" in node:
        if not isinstance(node["seq"], int):
            errors.append(f"{path}: seq 應為整數，實際為 {type(node['seq']).__name__}")
        elif node["seq"] < 0:
            warnings.append(f"{path}: seq 為負數 ({node['seq']})")
    
    # 驗證 nodeType
    if "nodeType" in node:
        if not isinstance(node["nodeType"], int):
            errors.append(f"{path}: nodeType 應為整數，實際為 {type(node['nodeType']).__name__}")
        elif node["nodeType"] not in [0, 1]:
            errors.append(f"{path}: nodeType 應為 0 或 1，實際為 {node['nodeType']}")
    
    # 驗證 title
    if "title" in node:
        if not isinstance(node["title"], str):
            errors.append(f"{path}: title 應為字串，實際為 {type(node['title']).__name__}")
        elif not node["title"].strip():
            warnings.append(f"{path}: title 為空白")
    
    # 驗證 content
    if "content" in node:
        if not isinstance(node["content"], str):
            errors.append(f"{path}: content 應為字串，實際為 {type(node['content']).__name__}")
    
    # 處理 children
    if "children" in node:
        children = node["children"]
        
        # PowerShell 格式
        if isinstance(children, dict) and "value" in children:
            children = children["value"]
        
        if isinstance(children, list):
            if len(children) > 0:
                for i, child in enumerate(children):
                    if isinstance(child, dict):
                        child_path = f"{path}.children[{i}]"
                        child_errors, child_warnings, child_depth = validate_node(child, child_path, depth + 1)
                        errors.extend(child_errors)
                        warnings.extend(child_warnings)
                        max_depth = max(max_depth, child_depth)
                    else:
                        errors.append(f"{path}.children[{i}]: 子節點應為物件")
        elif children is not None:  # 允許 None 或不存在
            errors.append(f"{path}: children 應為陣列")
    
    return errors, warnings, max_depth

def validate_seq_sequence(definitions: List[dict]) -> List[str]:
    """檢查 seq 序號的連續性"""
    warnings = []
    
    if not definitions:
        return warnings
    
    seqs = [node.get("seq", -1) for node in definitions if isinstance(node, dict)]
    
    # 檢查重複
    seen = set()
    duplicates = set()
    for seq in seqs:
        if seq in seen:
            duplicates.add(seq)
        seen.add(seq)
    
    if duplicates:
        warnings.append(f"發現重複的 seq: {sorted(duplicates)}")
    
    # 檢查連續性（不一定要從 0 開始，但應該連續）
    if seqs:
        sorted_seqs = sorted(seqs)
        gaps = []
        for i in range(len(sorted_seqs) - 1):
            if sorted_seqs[i+1] - sorted_seqs[i] > 1:
                gaps.append(f"{sorted_seqs[i]}→{sorted_seqs[i+1]}")
        
        if gaps:
            warnings.append(f"seq 序號有間隔: {', '.join(gaps)}")
    
    return warnings

def validate_file(file_path: Path, category: str) -> ValidationResult:
    """驗證單一檔案"""
    result = ValidationResult(file_path.name, category)
    
    # 檢查編碼
    result.info["encoding"] = check_encoding(file_path)
    if "BOM" in result.info["encoding"]:
        result.add_warning(f"檔案包含 BOM，建議使用 UTF-8 without BOM")
    
    # 解析 JSON
    data, error = parse_json_safely(file_path)
    if error:
        result.add_error(error)
        return result
    
    # 檢查 version
    if isinstance(data, dict) and "version" in data:
        result.info["has_version"] = True
    
    # 提取 definitions
    definitions, format_type = extract_definitions(data)
    result.info["format_type"] = format_type
    
    if definitions is None:
        result.add_error(f"無法提取 definitions: {format_type}")
        return result
    
    if not isinstance(definitions, list):
        result.add_error(f"definitions 應為陣列，實際為 {type(definitions).__name__}")
        return result
    
    # 統計節點數
    def count_nodes(nodes):
        count = len(nodes)
        for node in nodes:
            if isinstance(node, dict) and "children" in node:
                children = node["children"]
                if isinstance(children, dict) and "value" in children:
                    children = children["value"]
                if isinstance(children, list):
                    count += count_nodes(children)
        return count
    
    result.info["total_nodes"] = count_nodes(definitions)
    
    # 驗證每個節點
    max_depth = 0
    for i, node in enumerate(definitions):
        if not isinstance(node, dict):
            result.add_error(f"定義 [{i}] 應為物件")
            continue
        
        node_errors, node_warnings, depth = validate_node(node, f"定義[{i}]", 1)
        result.errors.extend(node_errors)
        result.warnings.extend(node_warnings)
        max_depth = max(max_depth, depth)
    
    result.info["max_depth"] = max_depth
    
    # 檢查 seq 序號
    seq_warnings = validate_seq_sequence(definitions)
    result.warnings.extend(seq_warnings)
    
    # 最終判定
    if not result.errors:
        result.is_valid = True
    
    return result

def validate_category(category: str) -> List[ValidationResult]:
    """驗證整個類別的所有檔案"""
    if category not in CATEGORIES:
        print(f"❌ 未知的類別: {category}")
        return []
    
    json_path = CATEGORIES[category]
    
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
        result = validate_file(json_file, category)
        results.append(result)
        
        if result.is_valid:
            if result.warnings:
                print(f"⚠️  有 {len(result.warnings)} 個警告")
            else:
                print("✅ 完全正確")
        else:
            print(f"❌ 有 {len(result.errors)} 個錯誤")
    
    return results

def print_summary(all_results: Dict[str, List[ValidationResult]]):
    """印出摘要報告"""
    print("\n" + "="*70)
    print("驗證摘要報告")
    print("="*70 + "\n")
    
    total_files = 0
    valid_files = 0
    warning_files = 0
    error_files = 0
    
    format_stats = {"array": 0, "wrapper": 0, "powershell": 0, "other": 0}
    
    for category, results in all_results.items():
        print(f"\n【{category}】")
        print(f"  總檔案數: {len(results)}")
        
        cat_valid = sum(1 for r in results if r.is_valid and not r.warnings)
        cat_warning = sum(1 for r in results if r.is_valid and r.warnings)
        cat_error = sum(1 for r in results if not r.is_valid)
        
        print(f"  ✅ 完全正確: {cat_valid}")
        print(f"  ⚠️  有警告: {cat_warning}")
        print(f"  ❌ 有錯誤: {cat_error}")
        
        # 統計格式
        for r in results:
            fmt = r.info["format_type"]
            if fmt in format_stats:
                format_stats[fmt] += 1
            else:
                format_stats["other"] += 1
        
        total_files += len(results)
        valid_files += cat_valid
        warning_files += cat_warning
        error_files += cat_error
    
    print(f"\n{'='*70}")
    print(f"總計:")
    print(f"  總檔案數: {total_files}")
    print(f"  ✅ 完全正確: {valid_files} ({valid_files*100//total_files if total_files > 0 else 0}%)")
    print(f"  ⚠️  有警告: {warning_files} ({warning_files*100//total_files if total_files > 0 else 0}%)")
    print(f"  ❌ 有錯誤: {error_files} ({error_files*100//total_files if total_files > 0 else 0}%)")
    
    print(f"\n格式統計:")
    print(f"  直接陣列格式: {format_stats['array']}")
    print(f"  標準 wrapper 格式: {format_stats['wrapper']}")
    print(f"  PowerShell 格式: {format_stats['powershell']}")
    print(f"  其他格式: {format_stats['other']}")
    print("="*70 + "\n")

def print_detailed_report(all_results: Dict[str, List[ValidationResult]], show_warnings: bool = True):
    """印出詳細報告"""
    has_issues = False
    
    for category, results in all_results.items():
        issue_results = [r for r in results if not r.is_valid or (show_warnings and r.warnings)]
        
        if not issue_results:
            continue
        
        has_issues = True
        print(f"\n{'='*70}")
        print(f"【{category}】詳細報告")
        print(f"{'='*70}\n")
        
        for result in issue_results:
            status = "❌ 錯誤" if not result.is_valid else "⚠️  警告"
            print(f"\n{status}: {result.file_name}")
            print(f"  格式: {result.info['format_type']}")
            print(f"  節點數: {result.info['total_nodes']}")
            print(f"  最大深度: {result.info['max_depth']}")
            print(f"  編碼: {result.info['encoding']}")
            print(f"  有 version: {'是' if result.info['has_version'] else '否'}")
            
            if result.errors:
                print(f"\n  錯誤 ({len(result.errors)}):")
                for i, error in enumerate(result.errors, 1):
                    print(f"    {i}. {error}")
            
            if show_warnings and result.warnings:
                print(f"\n  警告 ({len(result.warnings)}):")
                for i, warning in enumerate(result.warnings, 1):
                    print(f"    {i}. {warning}")
            print()
    
    if not has_issues:
        print("\n✅ 所有檔案都沒有問題！\n")

def main():
    """主程式"""
    print("\n" + "="*70)
    print("JSON 定義檔案格式驗證工具")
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
        results = validate_category(category)
        all_results[category] = results
    
    # 印出報告
    print_summary(all_results)
    
    # 詢問是否顯示詳細報告
    show_details = input("\n是否顯示詳細報告? (y/n): ").strip().lower()
    if show_details == 'y':
        show_warnings = input("是否包含警告? (y/n): ").strip().lower() == 'y'
        print_detailed_report(all_results, show_warnings)
    
    # 匯出報告
    export = input("\n是否匯出報告到檔案? (y/n): ").strip().lower()
    if export == 'y':
        export_report(all_results)

def export_report(all_results: Dict[str, List[ValidationResult]]):
    """匯出報告到檔案"""
    output_path = BASE_PATH / "Docs" / "統計說明" / "轉換程式" / "validation_report.json"
    
    report_data = {}
    for category, results in all_results.items():
        report_data[category] = []
        for result in results:
            report_data[category].append({
                "file_name": result.file_name,
                "is_valid": result.is_valid,
                "errors": result.errors,
                "warnings": result.warnings,
                "info": result.info
            })
    
    with open(output_path, 'w', encoding='utf-8') as f:
        json.dump(report_data, f, ensure_ascii=False, indent=2)
    
    print(f"\n✅ 報告已匯出: {output_path}")

if __name__ == "__main__":
    main()
