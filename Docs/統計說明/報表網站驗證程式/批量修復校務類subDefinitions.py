"""
批量修復校務類 JSON 檔案的 subDefinitions 結構
將內容從 title 欄位移到 content 欄位
"""

import json
import os
from pathlib import Path

def fix_subdefinitions(obj):
    """遞迴修復 subDefinitions 結構"""
    if isinstance(obj, dict):
        # 處理當前層級
        if 'subDefinitions' in obj and obj['subDefinitions']:
            for sub in obj['subDefinitions']:
                if sub.get('nodeType') == 1 and sub.get('title') and not sub.get('content'):
                    # 將 title 的內容移到 content
                    sub['content'] = sub['title']
                    sub['title'] = ''
                # 遞迴處理子項目
                fix_subdefinitions(sub)
        
        # 遞迴處理其他欄位
        for value in obj.values():
            if isinstance(value, (dict, list)):
                fix_subdefinitions(value)
    
    elif isinstance(obj, list):
        for item in obj:
            fix_subdefinitions(item)

def main():
    # 需要修復的報表清單（有差異且有 subDefinitions 的）
    reports = [
        'SirdCoursesAndRatio.json',
        'SirdSchoolEstablishForeighnLanguageTeaching.json',
        'SirdSchoolFeesChargesStandards.json',
        'StatAccommodationStatus.json',
        'StatSchoolBuildingsAndArea.json',
        'StatStudentDormitory.json',
        'StatLibary.json',
        'StatLibaryBookInforMationFunding.json',
    ]
    
    base_path = Path(r'c:\code\udb\slnOpenInfo\Static\udata\json\113\校務類')
    
    for report_name in reports:
        file_path = base_path / report_name
        
        if not file_path.exists():
            print(f"❌ 找不到檔案：{report_name}")
            continue
        
        print(f"\n處理：{report_name}")
        
        # 讀取 JSON
        with open(file_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 修復結構
        fix_subdefinitions(data)
        
        # 寫回檔案
        with open(file_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, ensure_ascii=False, indent=4)
        
        print(f"✅ 完成：{report_name}")
    
    print("\n" + "=" * 80)
    print("批量修復完成！")
    print("=" * 80)

if __name__ == "__main__":
    main()
