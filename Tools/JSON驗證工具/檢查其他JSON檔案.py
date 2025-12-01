#!/usr/bin/env python3
# -*- coding: utf-8 -*-

import os
import json

def check_working_json():
    """檢查可能正常工作的 JSON 檔案"""
    
    # 檢查其他類別的檔案
    paths_to_check = [
        (r"c:\code\udb\slnOpenInfo\Static\udata\json\114\教職類", "StatRegularTeacher.json"),
        (r"c:\code\udb\slnOpenInfo\Static\udata\json\114\教職類", "StatPartTimeTeacher.json"),
        (r"c:\code\udb\slnOpenInfo\Static\udata\json\114\學校類", "StatLibary.json")
    ]
    
    for folder_path, filename in paths_to_check:
        filepath = os.path.join(folder_path, filename)
        print(f"\n=== 檢查 {filename} ===")
        
        if os.path.exists(filepath):
            try:
                with open(filepath, 'r', encoding='utf-8') as f:
                    data = json.load(f)
                
                print(f"版本: {data.get('version', 'N/A')}")
                definitions = data.get('definitions', [])
                print(f"定義數量: {len(definitions)}")
                
                if definitions:
                    # 檢查前幾個定義的內容
                    for i, defn in enumerate(definitions[:3]):
                        print(f"定義{i}: '{defn.get('title', '')}' -> 內容長度: {len(defn.get('content', ''))}")
                        if defn.get('content', '').strip():
                            print(f"  有內容: {defn.get('content', '')[:50]}...")
                        
                print("✅ 檔案正常")
                
            except Exception as e:
                print(f"❌ 錯誤: {e}")
        else:
            print("❌ 檔案不存在")

if __name__ == "__main__":
    check_working_json()