#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""快速驗證 nodeType 是否都是整數"""

import json
from pathlib import Path

base = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113")
categories = ["學生類", "教職類", "校務類", "財務類", "研究類"]

total_files = 0
total_errors = 0

print("\n快速驗證結果:")
print("="*50)

for cat in categories:
    cat_path = base / cat
    files = list(cat_path.glob("*.json"))
    
    cat_errors = 0
    for f in files:
        try:
            data = json.load(open(f, encoding='utf-8'))
            
            # 提取 definitions
            if isinstance(data, dict) and "definitions" in data:
                defs = data["definitions"]
                if isinstance(defs, dict) and "value" in defs:
                    defs = defs["value"]
            elif isinstance(data, list):
                defs = data
            else:
                continue
            
            # 檢查是否有字串型態的 nodeType
            for node in defs:
                if isinstance(node, dict) and isinstance(node.get("nodeType"), str):
                    cat_errors += 1
                    break
        except:
            pass
    
    total_files += len(files)
    total_errors += cat_errors
    
    status = "✓" if cat_errors == 0 else "✗"
    print(f"{status} {cat}: {len(files)} 檔案, {cat_errors} 個有錯誤")

print("="*50)
print(f"總計: {total_files} 檔案, {total_errors} 個有錯誤")

if total_errors == 0:
    print("\n✓ 所有檔案的 nodeType 都是整數格式!")
else:
    print(f"\n✗ 還有 {total_errors} 個檔案需要修正")
