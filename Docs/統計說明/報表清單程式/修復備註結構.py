#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
修復備註結構工具
將扁平的備註內容轉換為正確的 children 結構
"""

import json
import os

# 定義需要修復的檔案及其結構
FIX_CONFIGS = [
    {
        "file": "slnOpenInfo/Static/udata/json/113/教職類/StatUniversityRegularTeacherYearRatio.json",
        "remark_seq": 10,
        "new_structure": {
            "seq": 10,
            "nodeType": 0,
            "title": "備註 ",  # 注意：C# 中是 "備註 " (有空格)
            "content": "",
            "children": [
                {
                    "seq": 11,
                    "nodeType": 1,
                    "title": "1.大專校院學校升格改制等異動資訊，請逕至教育部統計處網站(https://depart.moe.edu.tw/ED4500/Default.aspx)→學校基本資料→各級學校名錄→歷年各級學校名錄及異動一覽表參考。",
                    "content": ""
                },
                {
                    "seq": 12,
                    "nodeType": 1,
                    "title": "2.本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。",
                    "content": ""
                }
            ]
        }
    },
    {
        "file": "slnOpenInfo/Static/udata/json/114/教職類/StatUniversityRegularTeacherYearRatio.json",
        "remark_seq": 10,
        "new_structure": {
            "seq": 10,
            "nodeType": 0,
            "title": "備註 ",
            "content": "",
            "children": [
                {
                    "seq": 11,
                    "nodeType": 1,
                    "title": "1.大專校院學校升格改制等異動資訊，請逕至教育部統計處網站(https://depart.moe.edu.tw/ED4500/Default.aspx)→學校基本資料→各級學校名錄→歷年各級學校名錄及異動一覽表參考。",
                    "content": ""
                },
                {
                    "seq": 12,
                    "nodeType": 1,
                    "title": "2.本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。",
                    "content": ""
                }
            ]
        }
    },
    {
        "file": "slnOpenInfo/Static/udata/json/113/校務類/StudbUniversityStudentSchoolAttendanceRate.json",
        "remark_seq": 17,
        "new_structure": {
            "seq": 17,
            "nodeType": 0,
            "title": "備註：",
            "content": "",
            "children": [
                {
                    "seq": 18,
                    "nodeType": 1,
                    "title": "1.	本表107學年度僅統計學校日間學制學士班以下在學學生就學穩定率；自108學年度起增加蒐集進修學制學士班以下就學穩定率。",
                    "content": ""
                },
                {
                    "seq": 19,
                    "nodeType": 1,
                    "title": "2.	大專校院學校升格改制等異動資訊，請逕至教育部統計處網站(https://depart.moe.edu.tw/ED4500/Default.aspx)→學校基本資料→各級學校名錄→歷年各級學校名錄及異動一覽表參考。",
                    "content": ""
                }
            ]
        }
    },
    {
        "file": "slnOpenInfo/Static/udata/json/114/校務類/StudbUniversityStudentSchoolAttendanceRate.json",
        "remark_seq": 17,
        "new_structure": {
            "seq": 17,
            "nodeType": 0,
            "title": "備註：",
            "content": "",
            "children": [
                {
                    "seq": 18,
                    "nodeType": 1,
                    "title": "1.	本表107學年度僅統計學校日間學制學士班以下在學學生就學穩定率；自108學年度起增加蒐集進修學制學士班以下就學穩定率。",
                    "content": ""
                },
                {
                    "seq": 19,
                    "nodeType": 1,
                    "title": "2.	大專校院學校升格改制等異動資訊，請逕至教育部統計處網站(https://depart.moe.edu.tw/ED4500/Default.aspx)→學校基本資料→各級學校名錄→歷年各級學校名錄及異動一覽表參考。",
                    "content": ""
                }
            ]
        }
    }
]

def fix_remark_structure(base_path):
    """修復備註結構"""
    fixed_count = 0
    error_count = 0
    
    print("=" * 70)
    print("修復 JSON 檔案的備註結構")
    print("=" * 70)
    print()
    
    for config in FIX_CONFIGS:
        file_path = os.path.join(base_path, config["file"])
        
        if not os.path.exists(file_path):
            print(f"❌ 找不到檔案: {config['file']}")
            error_count += 1
            continue
        
        try:
            # 讀取 JSON
            with open(file_path, 'r', encoding='utf-8') as f:
                data = json.load(f)
            
            # 找到並替換備註結構
            definitions = data.get("definitions", [])
            replaced = False
            
            for i, definition in enumerate(definitions):
                if definition.get("seq") == config["remark_seq"]:
                    old_content = definition.get("content", "")
                    old_title = definition.get("title", "")
                    
                    # 替換為新結構
                    definitions[i] = config["new_structure"]
                    replaced = True
                    
                    print(f"✅ {config['file']}")
                    print(f"   舊標題: {old_title}")
                    print(f"   舊內容長度: {len(old_content)} 字元")
                    print(f"   新子項目數: {len(config['new_structure']['children'])}")
                    print()
                    
                    fixed_count += 1
                    break
            
            if not replaced:
                print(f"⚠️  找不到 seq={config['remark_seq']} 的備註: {config['file']}")
                error_count += 1
                continue
            
            # 寫回檔案
            with open(file_path, 'w', encoding='utf-8') as f:
                json.dump(data, f, ensure_ascii=False, indent=4)
        
        except Exception as e:
            print(f"❌ 處理檔案時發生錯誤: {config['file']}")
            print(f"   錯誤訊息: {str(e)}")
            error_count += 1
    
    print("=" * 70)
    print("修復結果摘要")
    print("=" * 70)
    print(f"總配置數: {len(FIX_CONFIGS)}")
    print(f"✅ 成功修復: {fixed_count}")
    print(f"❌ 發生錯誤: {error_count}")

if __name__ == "__main__":
    base_path = r"c:\code\udb"
    fix_remark_structure(base_path)
