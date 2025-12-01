#!/usr/bin/env python3
# -*- coding: utf-8 -*-

import os
import json

def check_specific_json():
    """檢查特定的 JSON 檔案"""
    
    base_path = r"c:\code\udb\slnOpenInfo\Static\udata\json\114\學生類"
    
    # 檢查學1-1 (StatStudent.json)
    files_to_check = [
        ("學1-1", "StatStudent.json"),
        ("學2-1", "StatUniversityStudent.json"), 
        ("學3-2", "StatGraduateStudent.json"),
        ("學4-1", "StatForeignStudent.json"),
        ("學5-1", "StatOutlandStudent.json"),
        ("學6-1", "StatDropOutStudent.json"),
        ("學8-1", "StatSuspendStudent_New.json"),
        ("學11-1", "StatStudentChina.json")
    ]
    
    for report_name, filename in files_to_check:
        filepath = os.path.join(base_path, filename)
        print(f"\n=== 檢查 {report_name} ({filename}) ===")
        
        if os.path.exists(filepath):
            try:
                # 檢查檔案大小
                size = os.path.getsize(filepath)
                print(f"檔案大小: {size} bytes")
                
                # 檢查 JSON 格式
                with open(filepath, 'r', encoding='utf-8') as f:
                    data = json.load(f)
                
                print(f"版本: {data.get('version', 'N/A')}")
                print(f"報表名稱: {data.get('report_name', 'N/A')}")
                
                # 檢查 definitions 數量
                definitions = data.get('definitions', [])
                print(f"定義數量: {len(definitions)}")
                
                # 檢查第一個定義是否為空
                if definitions:
                    first_def = definitions[0]
                    print(f"第一個定義標題: '{first_def.get('title', '')}'")
                    print(f"第一個定義內容: '{first_def.get('content', '')}'")
                    print(f"是否有內容: {bool(first_def.get('content', '').strip())}")
                
                # 檢查 subDefinitions
                has_subdefs = any('subDefinitions' in d for d in definitions)
                print(f"包含子定義: {has_subdefs}")
                
                print("✅ JSON 格式正確")
                
            except json.JSONDecodeError as e:
                print(f"❌ JSON 格式錯誤: {e}")
            except Exception as e:
                print(f"❌ 讀取錯誤: {e}")
        else:
            print("❌ 檔案不存在")

if __name__ == "__main__":
    check_specific_json()