#!/usr/bin/env python3
# -*- coding: utf-8 -*-

import os
import json

def test_actual_deployment():
    """測試實際的部署環境路徑解析"""
    
    # 模擬 C# 的 GetJsonFilePath 邏輯
    academic_year = "114"
    
    # 可能的基礎目錄 (模擬 AppDomain.CurrentDomain.BaseDirectory)
    possible_base_dirs = [
        r"c:\inetpub\wwwroot\OpenInfo",  # IIS 部署
        r"c:\Depoly\OpenInfo",          # 自訂部署
        r"c:\code\udb\slnOpenInfo",     # 開發環境
    ]
    
    test_files = [
        ("學生類", "StatStudent.json"),
        ("教職類", "StatRegularTeacher.json"),
    ]
    
    for category, filename in test_files:
        print(f"\n=== 測試 {filename} ===")
        
        for base_dir in possible_base_dirs:
            print(f"\n基礎目錄: {base_dir}")
            
            # 模擬 GetJsonFilePath 的路徑嘗試
            possible_paths = [
                os.path.join(base_dir, "Static", "udata", "json", academic_year, category, filename),
                os.path.join(base_dir, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academic_year, category, filename),
                os.path.join(base_dir, "..", "..", "Static", "udata", "json", academic_year, category, filename)
            ]
            
            found_path = None
            for i, path in enumerate(possible_paths):
                try:
                    full_path = os.path.abspath(path)
                    print(f"  路徑{i+1}: {full_path}")
                    
                    if os.path.exists(full_path):
                        print(f"    ✅ 檔案存在")
                        found_path = full_path
                        break
                    else:
                        print(f"    ❌ 檔案不存在")
                except Exception as e:
                    print(f"    ❌ 路徑錯誤: {e}")
            
            if found_path:
                # 測試讀取檔案
                try:
                    with open(found_path, 'r', encoding='utf-8') as f:
                        data = json.load(f)
                    print(f"    ✅ JSON 格式正確, 版本: {data.get('version')}")
                    
                    # 檢查是否有有效內容
                    definitions = data.get('definitions', [])
                    valid_defs = [d for d in definitions if d.get('content', '').strip() or d.get('subDefinitions', [])]
                    print(f"    📊 有效定義: {len(valid_defs)}/{len(definitions)}")
                    
                    break
                    
                except Exception as e:
                    print(f"    ❌ JSON 讀取失敗: {e}")
                
            print()

if __name__ == "__main__":
    test_actual_deployment()