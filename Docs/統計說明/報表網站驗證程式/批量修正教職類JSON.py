"""
根據HTML差異報告批量修正教職類JSON檔案
"""

import json
import os
from pathlib import Path

def load_json(filepath):
    with open(filepath, 'r', encoding='utf-8') as f:
        return json.load(f)

def save_json(filepath, data):
    with open(filepath, 'w', encoding='utf-8') as f:
        json.dump(data, f, ensure_ascii=False, indent=4)

def find_definition_by_title(definitions, title_keyword):
    """找到包含特定標題關鍵字的定義"""
    for i, d in enumerate(definitions):
        if title_keyword in d.get('title', ''):
            return i, d
    return None, None

def main():
    base_dir = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類")
    
    fixes = [
        # 1. StatUniversityRegularTeacherYearRatio - 修改學校名稱說明 + 修改備註格式
        {
            'file': 'StatUniversityRegularTeacherYearRatio.json',
            'changes': [
                {
                    'find_title': '學校名稱',
                    'new_content': '係指【學校校名】，本表以最新學年學校名稱為主呈現。'
                },
                {
                    'find_title': '備註',
                    'new_content': '大專校院學校升格改制等異動資訊，請逕至教育部統計處網站(https://depart.moe.edu.tw/ED4500/Default.aspx)→學校基本資料→各級學校名錄→歷年各級學校名錄及異動一覽表參考。'
                }
            ]
        },
        # 2. StatUniversityPartTimeTeacher - 移除備註
        {
            'file': 'StatUniversityPartTimeTeacher.json',
            'changes': [
                {
                    'remove_definition': '備註'
                }
            ]
        },
        # 3. StatUniversityPartTimeTeacherHourlyFee - 修改設立別
        {
            'file': 'StatUniversityPartTimeTeacherHourlyFee.json',
            'changes': [
                {
                    'find_title': '設立別',
                    'new_content': '係指【私立】大專校院等分類。'
                }
            ]
        },
        # 4. StatForeignTeacher - 移除備註
        {
            'file': 'StatForeignTeacher.json',
            'changes': [
                {
                    'remove_definition': '備註'
                }
            ]
        },
        # 5. StatForeignTeacherUniversity - 移除單位名稱 + 移除備註
        {
            'file': 'StatForeignTeacherUniversity.json',
            'changes': [
                {
                    'remove_definition': '單位名稱'
                },
                {
                    'remove_definition': '備註'
                }
            ]
        },
    ]
    
    for fix in fixes:
        filepath = base_dir / fix['file']
        print(f"\n處理: {fix['file']}")
        
        try:
            data = load_json(filepath)
            definitions = data['definitions']
            
            for change in fix['changes']:
                if 'remove_definition' in change:
                    # 移除定義
                    keyword = change['remove_definition']
                    idx, _ = find_definition_by_title(definitions, keyword)
                    if idx is not None:
                        removed = definitions.pop(idx)
                        print(f"  - 移除: {removed['title']}")
                elif 'find_title' in change:
                    # 修改內容
                    keyword = change['find_title']
                    idx, d = find_definition_by_title(definitions, keyword)
                    if idx is not None:
                        old_content = d['content']
                        d['content'] = change['new_content']
                        print(f"  - 修改 {d['title']}")
                        print(f"    舊: {old_content[:50]}...")
                        print(f"    新: {change['new_content'][:50]}...")
            
            save_json(filepath, data)
            print(f"  ✓ 已儲存")
            
        except Exception as e:
            print(f"  ✗ 錯誤: {e}")
    
    print("\n完成!")

if __name__ == "__main__":
    main()
