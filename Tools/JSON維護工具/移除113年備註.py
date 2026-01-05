#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""
修正113年教職類JSON檔案 - 移除備註
根據原始網站，113年度不應該有113學年度研究學院的備註
"""

import json
import os
import shutil
from datetime import datetime

# JSON檔案目錄
JSON_DIR = r"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類"

def load_json(filepath):
    """載入JSON檔案"""
    with open(filepath, 'r', encoding='utf-8') as f:
        return json.load(f)

def save_json(filepath, data):
    """儲存JSON檔案"""
    with open(filepath, 'w', encoding='utf-8') as f:
        json.dump(data, f, ensure_ascii=False, indent=4)

def remove_113_research_remark(json_filename):
    """移除113學年度研究學院備註"""
    filepath = os.path.join(JSON_DIR, json_filename)
    if not os.path.exists(filepath):
        print(f"警告: 檔案不存在 - {json_filename}")
        return
    
    print(f"處理: {json_filename}")
    
    data = load_json(filepath)
    definitions = data['definitions']
    
    modified = False
    
    # 移除包含"113學年度"或"國家重點領域"的備註項目
    indices_to_remove = []
    for i, item in enumerate(definitions):
        if '備註' in item.get('title', ''):
            content = item.get('content', '')
            subdefs = item.get('subDefinitions', [])
            
            # 檢查content或subdefinitions中是否包含113學年度相關內容
            has_113_content = '113學年度' in content or '國家重點領域' in content
            
            if not has_113_content and subdefs:
                for subdef in subdefs:
                    sub_content = subdef.get('content', '')
                    if '113學年度' in sub_content or '國家重點領域' in sub_content:
                        has_113_content = True
                        break
            
            # 如果這是唯一內容或整個備註都是關於113的，移除整個備註項
            if has_113_content:
                if not content and len(subdefs) == 1:
                    # 備註只有一個子項目且是113相關，移除整個備註
                    indices_to_remove.append(i)
                    modified = True
                    print(f"  ✓ 移除整個備註項目")
                elif content and '113學年度' in content:
                    # 備註內容本身就是113相關，移除
                    indices_to_remove.append(i)
                    modified = True
                    print(f"  ✓ 移除備註項目")
                elif subdefs:
                    # 從子項目中移除113相關的項目
                    new_subdefs = []
                    for subdef in subdefs:
                        sub_content = subdef.get('content', '')
                        if '113學年度' not in sub_content and '國家重點領域' not in sub_content:
                            new_subdefs.append(subdef)
                        else:
                            print(f"  ✓ 移除子項目: {sub_content[:50]}...")
                            modified = True
                    
                    if not new_subdefs and not content:
                        # 所有子項目都被移除且沒有content，移除整個備註
                        indices_to_remove.append(i)
                    else:
                        item['subDefinitions'] = new_subdefs
    
    # 反向刪除以避免索引問題
    for i in reversed(indices_to_remove):
        del definitions[i]
        print(f"  ✓ 已刪除定義項目")
    
    if modified:
        save_json(filepath, data)
        print(f"  ✓ 已儲存")
    else:
        print(f"  - 無需修改")

def fix_stat_university_regular_teacher_year_ratio():
    """特別處理 StatUniversityRegularTeacherYearRatio.json - 移除第2項備註"""
    filepath = os.path.join(JSON_DIR, "StatUniversityRegularTeacherYearRatio.json")
    print(f"\n特別處理: {os.path.basename(filepath)}")
    
    data = load_json(filepath)
    definitions = data['definitions']
    
    modified = False
    
    # 找到備註項目並移除第2項
    for item in definitions:
        if '備註' in item.get('title', ''):
            subdefs = item.get('subDefinitions', [])
            if len(subdefs) > 1:
                # 移除包含113學年度的子項目
                new_subdefs = []
                for subdef in subdefs:
                    content = subdef.get('content', '')
                    if '113學年度' not in content and '國家重點領域' not in content:
                        new_subdefs.append(subdef)
                    else:
                        print(f"  ✓ 移除子項目: {content[:50]}...")
                        modified = True
                
                item['subDefinitions'] = new_subdefs
    
    if modified:
        save_json(filepath, data)
        print(f"  ✓ 已儲存")
    else:
        print(f"  - 無需修改")

def main():
    """主程式"""
    print("=" * 60)
    print("移除113年教職類JSON檔案中的113學年度研究學院備註")
    print("=" * 60)
    
    # 需要移除113學年度研究學院備註的檔案
    files_to_fix = [
        "StatRegularTeacher.json",
        "StatPartTime.json",
        "StatForeignTeacher.json",
        "StatForeignTeacherUniversity.json",
        "StatUniversityPartTimeTeacher.json",
        "StatUniversityTeacherStudentRatio.json",
        "SirdReduceTeachingHours.json",
        "SirdUniversityReduceTeachingHours.json",
        "SirdActualTeachingMoreThanBasicTeachHours.json",
        "SirdUniversityActualTeachingMoreThanBasicTeachHours.json",
        "SirdUniversityBasicTeachHours.json",
        "SirdUniversityAdjunctTeacherAppointedReasons.json",
        "SirdUniversityPartTimeTeacherEmploymentSituation.json",
        "SirdUniversityPartTimeTeacherNotRehireReasons.json",
        "SirdUniversityOutsideTeacherAndRate.json",
        "SirdUniversityOutsideTeacherAndRate_New.json",
        "SirdPrivateUniversityBackPay.json",
        "SirdUniversityPaymentOfAcademic.json",
        "SirdUniversityRetirePrivateSchool.json",
        "SirdEmplotmentCounselor.json",
        "SirdUniversityUnqualifiedAcadDirector.json",
    ]
    
    for filename in files_to_fix:
        remove_113_research_remark(filename)
    
    # 特別處理 StatUniversityRegularTeacherYearRatio
    fix_stat_university_regular_teacher_year_ratio()
    
    print("\n" + "=" * 60)
    print("✓ 完成所有修正")
    print("=" * 60)

if __name__ == "__main__":
    main()
