#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
修正 JSON 檔案中的 nodeType 格式問題
Fix nodeType format issues in JSON files

功能：
1. 將 nodeType 從字串 "0", "1" 轉換為整數 0, 1
2. 同時處理根節點和所有巢狀子節點
3. 保留原始檔案的格式和縮排
4. 自動備份修改前的檔案

使用方式：
python fix_nodetype_format.py
"""

import json
import os
import shutil
from pathlib import Path
from typing import Dict, List
from datetime import datetime

# 配置
BASE_PATH = Path(r"c:\code\udb")
JSON_BASE_PATH = BASE_PATH / "slnOpenInfo" / "Static" / "udata" / "json" / "113"
BACKUP_PATH = BASE_PATH / "Docs" / "統計說明" / "轉換程式" / "backup_before_fix"

CATEGORIES = {
    "學生類": JSON_BASE_PATH / "學生類",
    "教職類": JSON_BASE_PATH / "教職類",
    "校務類": JSON_BASE_PATH / "校務類",
    "財務類": JSON_BASE_PATH / "財務類",
    "研究類": JSON_BASE_PATH / "研究類"
}

def fix_node(node: dict) -> tuple[bool, int]:
    """
    修正單一節點的 nodeType
    返回: (是否有修改, 修改的節點數)
    """
    modified = False
    count = 0
    
    # 修正當前節點的 nodeType
    if "nodeType" in node:
        if isinstance(node["nodeType"], str):
            # 處理字串格式的 nodeType
            value = node["nodeType"]
            
            # 處理 "Root" / "Sub" 格式
            if value == "Root":
                node["nodeType"] = 0
                modified = True
                count += 1
            elif value == "Sub":
                node["nodeType"] = 1
                modified = True
                count += 1
            else:
                # 處理 "0" / "1" 格式
                try:
                    node["nodeType"] = int(value)
                    modified = True
                    count += 1
                except ValueError:
                    pass  # 無法轉換的保持原樣
    
    # 處理子節點
    if "children" in node:
        children = node["children"]
        
        # PowerShell 格式: {"value": [...]}
        if isinstance(children, dict) and "value" in children:
            children = children["value"]
            node["children"] = {"value": children}  # 保持 PowerShell 格式
        
        if isinstance(children, list):
            for child in children:
                if isinstance(child, dict):
                    child_modified, child_count = fix_node(child)
                    if child_modified:
                        modified = True
                        count += child_count
    
    return modified, count

def fix_json_file(file_path: Path) -> tuple[bool, int, str]:
    """
    修正單一 JSON 檔案
    返回: (是否成功, 修改的節點數, 錯誤訊息)
    """
    try:
        # 讀取原始檔案
        with open(file_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 提取 definitions
        definitions = None
        is_powershell_format = False
        
        if isinstance(data, list):
            definitions = data
        elif isinstance(data, dict):
            if "definitions" in data:
                defs = data["definitions"]
                
                # PowerShell 格式
                if isinstance(defs, dict) and "value" in defs:
                    definitions = defs["value"]
                    is_powershell_format = True
                elif isinstance(defs, list):
                    definitions = defs
        
        if definitions is None:
            return False, 0, "無法提取 definitions"
        
        # 修正所有節點
        total_count = 0
        for node in definitions:
            if isinstance(node, dict):
                _, count = fix_node(node)
                total_count += count
        
        if total_count == 0:
            return True, 0, None  # 沒有需要修正的
        
        # 寫回檔案（保持原始格式）
        if is_powershell_format:
            data["definitions"]["value"] = definitions
        elif isinstance(data, dict) and "definitions" in data:
            data["definitions"] = definitions
        else:
            data = definitions
        
        with open(file_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, ensure_ascii=False, indent=2)
        
        return True, total_count, None
    
    except Exception as e:
        return False, 0, str(e)

def backup_file(file_path: Path, backup_dir: Path) -> bool:
    """備份檔案"""
    try:
        # 建立備份目錄
        backup_dir.mkdir(parents=True, exist_ok=True)
        
        # 計算相對路徑
        rel_path = file_path.relative_to(JSON_BASE_PATH)
        backup_file_path = backup_dir / rel_path
        
        # 建立子目錄
        backup_file_path.parent.mkdir(parents=True, exist_ok=True)
        
        # 複製檔案
        shutil.copy2(file_path, backup_file_path)
        return True
    except Exception as e:
        print(f"  ⚠️  備份失敗: {e}")
        return False

def fix_category(category: str, create_backup: bool = True) -> Dict:
    """修正整個類別的所有檔案"""
    if category not in CATEGORIES:
        print(f"❌ 未知的類別: {category}")
        return {}
    
    json_path = CATEGORIES[category]
    
    if not json_path.exists():
        print(f"❌ JSON 目錄不存在: {json_path}")
        return {}
    
    json_files = sorted(json_path.glob("*.json"))
    
    print(f"\n{'='*70}")
    print(f"修正類別: {category}")
    print(f"JSON 目錄: {json_path}")
    print(f"檔案數量: {len(json_files)}")
    print(f"{'='*70}\n")
    
    stats = {
        "total": len(json_files),
        "fixed": 0,
        "no_change": 0,
        "error": 0,
        "total_nodes_fixed": 0
    }
    
    for json_file in json_files:
        print(f"處理: {json_file.name}...", end=" ")
        
        # 備份
        if create_backup:
            backup_file(json_file, BACKUP_PATH)
        
        # 修正
        success, count, error = fix_json_file(json_file)
        
        if not success:
            print(f"❌ 錯誤: {error}")
            stats["error"] += 1
        elif count == 0:
            print(f"⚪ 無需修正")
            stats["no_change"] += 1
        else:
            print(f"✅ 修正 {count} 個節點")
            stats["fixed"] += 1
            stats["total_nodes_fixed"] += count
    
    return stats

def print_summary(all_stats: Dict[str, Dict]):
    """印出摘要報告"""
    print("\n" + "="*70)
    print("修正摘要報告")
    print("="*70 + "\n")
    
    total_files = 0
    total_fixed = 0
    total_no_change = 0
    total_error = 0
    total_nodes = 0
    
    for category, stats in all_stats.items():
        print(f"\n【{category}】")
        print(f"  總檔案數: {stats['total']}")
        print(f"  ✅ 已修正: {stats['fixed']} (修正 {stats['total_nodes_fixed']} 個節點)")
        print(f"  ⚪ 無需修正: {stats['no_change']}")
        print(f"  ❌ 錯誤: {stats['error']}")
        
        total_files += stats['total']
        total_fixed += stats['fixed']
        total_no_change += stats['no_change']
        total_error += stats['error']
        total_nodes += stats['total_nodes_fixed']
    
    print(f"\n{'='*70}")
    print(f"總計:")
    print(f"  總檔案數: {total_files}")
    print(f"  ✅ 已修正: {total_fixed} ({total_fixed*100//total_files if total_files > 0 else 0}%)")
    print(f"  ⚪ 無需修正: {total_no_change} ({total_no_change*100//total_files if total_files > 0 else 0}%)")
    print(f"  ❌ 錯誤: {total_error}")
    print(f"  📊 總共修正節點數: {total_nodes}")
    print("="*70 + "\n")

def main():
    """主程式"""
    print("\n" + "="*70)
    print("JSON nodeType 格式修正工具")
    print("="*70 + "\n")
    
    print("此工具將修正 JSON 檔案中的 nodeType 格式問題")
    print("將字串 \"0\", \"1\" 轉換為整數 0, 1\n")
    
    # 選擇要修正的類別
    print("請選擇要修正的類別:")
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
    
    # 確認是否建立備份
    create_backup = input("\n是否建立備份? (y/n，預設 y): ").strip().lower()
    create_backup = create_backup != 'n'
    
    if create_backup:
        print(f"\n✅ 備份將儲存至: {BACKUP_PATH}")
    else:
        print(f"\n⚠️  不建立備份")
    
    # 最後確認
    confirm = input("\n確定要執行修正? (y/n): ").strip().lower()
    if confirm != 'y':
        print("❌ 已取消")
        return
    
    # 修正選擇的類別
    all_stats = {}
    for category in categories:
        stats = fix_category(category, create_backup)
        all_stats[category] = stats
    
    # 印出報告
    print_summary(all_stats)
    
    # 建議驗證
    print("\n💡 建議執行驗證工具確認修正結果:")
    print("   python validate_json_format.py\n")

if __name__ == "__main__":
    main()
