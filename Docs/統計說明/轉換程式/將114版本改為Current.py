#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
將 114 學年度所有 JSON 檔案的 version 從 "Test" 改為 "Current"

執行說明：
1. 掃描所有 114 學年度 JSON 檔案
2. 將 version 從 "Test" 改為 "Current"
3. 保持其他內容不變

執行：python 將114版本改為Current.py
"""

import json
import os
import sys
from pathlib import Path
from typing import Dict, List, Tuple

# 設定輸出編碼
sys.stdout.reconfigure(encoding='utf-8')

# 114 年度 JSON 目錄
JSON_114_DIR = Path(r'c:\code\udb\slnOpenInfo\Static\udata\json\114')

def update_version_to_current(json_file_path: Path) -> Tuple[bool, str]:
    """
    將 JSON 檔案的 version 改為 "Current"
    
    Returns:
        (success, message)
    """
    try:
        # 讀取檔案
        with open(json_file_path, 'r', encoding='utf-8-sig') as f:
            data = json.load(f)
        
        # 檢查是否需要更新
        current_version = data.get('version', '')
        if current_version == 'Current':
            return True, f"已是 Current 版本，無需更新"
        
        # 更新版本
        data['version'] = 'Current'
        
        # 寫回檔案
        with open(json_file_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, ensure_ascii=False, indent=4)
        
        return True, f"成功更新：{current_version} → Current"
        
    except json.JSONDecodeError as e:
        return False, f"JSON 格式錯誤：{e}"
    except Exception as e:
        return False, f"處理失敗：{e}"

def scan_and_update_category(category_path: Path) -> Dict:
    """
    掃描並更新某個類別目錄下的所有 JSON 檔案
    
    Returns:
        統計結果字典
    """
    if not category_path.exists() or not category_path.is_dir():
        return {
            'category': category_path.name,
            'processed': 0,
            'success': 0,
            'already_current': 0,
            'failed': 0,
            'files': []
        }
    
    results = {
        'category': category_path.name,
        'processed': 0,
        'success': 0,
        'already_current': 0,
        'failed': 0,
        'files': []
    }
    
    # 收集所有 JSON 檔案
    json_files = list(category_path.glob('*.json'))
    
    print(f"\n📁 {category_path.name}")
    print(f"   找到 {len(json_files)} 個 JSON 檔案")
    
    if not json_files:
        print("   ⚠️  無 JSON 檔案")
        return results
    
    # 處理每個檔案
    for json_file in sorted(json_files):
        results['processed'] += 1
        
        success, message = update_version_to_current(json_file)
        
        file_result = {
            'name': json_file.name,
            'success': success,
            'message': message
        }
        results['files'].append(file_result)
        
        if success:
            if "無需更新" in message:
                results['already_current'] += 1
                print(f"   ✓ {json_file.name:<50} ({message})")
            else:
                results['success'] += 1
                print(f"   ✅ {json_file.name:<50} ({message})")
        else:
            results['failed'] += 1
            print(f"   ❌ {json_file.name:<50} ({message})")
    
    return results

def main():
    """主程式"""
    print("=" * 80)
    print("將 114 學年度 JSON 檔案版本改為 Current")
    print("=" * 80)
    
    if not JSON_114_DIR.exists():
        print(f"❌ 目錄不存在：{JSON_114_DIR}")
        return
    
    print(f"📂 掃描目錄：{JSON_114_DIR}")
    
    # 收集所有類別目錄
    category_dirs = [d for d in JSON_114_DIR.iterdir() if d.is_dir()]
    
    if not category_dirs:
        print("⚠️  未找到任何類別目錄")
        return
    
    print(f"📋 找到 {len(category_dirs)} 個類別目錄")
    
    # 處理每個類別
    all_results = []
    total_processed = 0
    total_success = 0
    total_already_current = 0
    total_failed = 0
    
    for category_dir in sorted(category_dirs):
        result = scan_and_update_category(category_dir)
        all_results.append(result)
        
        total_processed += result['processed']
        total_success += result['success']
        total_already_current += result['already_current']
        total_failed += result['failed']
    
    # 顯示總結
    print("\n" + "=" * 80)
    print("更新完成！")
    print("=" * 80)
    
    print(f"\n📊 處理統計：")
    print(f"   📄 總檔案數：{total_processed}")
    print(f"   ✅ 成功更新：{total_success}")
    print(f"   ✓  已是 Current：{total_already_current}")
    print(f"   ❌ 更新失敗：{total_failed}")
    
    if total_success + total_already_current == total_processed and total_failed == 0:
        print(f"\n🎉 所有檔案處理成功！")
    elif total_failed > 0:
        print(f"\n⚠️  有 {total_failed} 個檔案處理失敗，請檢查錯誤訊息")
    
    # 詳細統計
    print(f"\n📋 各類別統計：")
    for result in all_results:
        print(f"   📁 {result['category']:<15} "
              f"✅{result['success']:<3} ✓{result['already_current']:<3} "
              f"❌{result['failed']:<3} 📄{result['processed']}")
    
    # 如果有失敗的檔案，顯示詳情
    failed_files = []
    for result in all_results:
        for file_result in result['files']:
            if not file_result['success']:
                failed_files.append(f"{result['category']}/{file_result['name']}: {file_result['message']}")
    
    if failed_files:
        print(f"\n❌ 失敗檔案詳情：")
        for failed_file in failed_files:
            print(f"   {failed_file}")
    
    print("\n" + "=" * 80)

if __name__ == "__main__":
    main()