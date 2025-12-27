#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
檢查 C# 類別是否正確載入 JSON
直接測試路徑查找邏輯
"""

import os
from pathlib import Path

def check_json_path_logic():
    """模擬C#的路徑查找邏輯"""
    
    # 模擬 C# 的路徑查找
    academic_year = "114"  # 從 Web.config
    
    # 假設 AppDomain.CurrentDomain.BaseDirectory 是網站根目錄
    base_directories = [
        r"c:\code\udb\slnOpenInfo",  # 開發環境
        r"c:\inetpub\wwwroot\OpenInfo",  # 部署環境
        r"c:\Depoly\OpenInfo",  # 部署環境2
    ]
    
    problem_files = [
        "StatDepartmentRegistrationRate.json",
        "StatSuspendStudent_New.json", 
        "StatUniversitySuspendStudent_New.json"
    ]
    
    for base_dir in base_directories:
        print(f"檢查基礎目錄: {base_dir}")
        
        for filename in problem_files:
            # C# 程式中的三個可能路徑
            possible_paths = [
                os.path.join(base_dir, "Static", "udata", "json", academic_year, "學生類", filename),
                os.path.join(base_dir, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academic_year, "學生類", filename),
                os.path.join(base_dir, "..", "..", "Static", "udata", "json", academic_year, "學生類", filename)
            ]
            
            print(f"  檢查 {filename}:")
            found = False
            
            for i, path in enumerate(possible_paths):
                abs_path = os.path.abspath(path)
                exists = os.path.exists(abs_path)
                print(f"    路徑{i+1}: {'✓' if exists else '✗'} {abs_path}")
                if exists:
                    found = True
                    print(f"           檔案大小: {os.path.getsize(abs_path)} bytes")
            
            if not found:
                print(f"    ❌ 所有路徑都找不到檔案")
            print()
        print()

if __name__ == "__main__":
    check_json_path_logic()