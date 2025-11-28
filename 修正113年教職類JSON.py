#!/usr/bin/env python
# -*- coding: utf-8 -*-
"""
修正113年教職類JSON檔案
根據比對報告修正JSON定義，使其與原始網站一致
"""

import json
import os
import shutil
from datetime import datetime

# JSON檔案目錄
JSON_DIR = r"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類"

# 備份目錄
BACKUP_DIR = r"c:\code\udb\slnOpenInfo\Static\udata\json\113\教職類_backup_" + datetime.now().strftime("%Y%m%d_%H%M%S")

def backup_files():
    """備份所有JSON檔案"""
    if not os.path.exists(BACKUP_DIR):
        os.makedirs(BACKUP_DIR)
    
    for filename in os.listdir(JSON_DIR):
        if filename.endswith('.json'):
            src = os.path.join(JSON_DIR, filename)
            dst = os.path.join(BACKUP_DIR, filename)
            shutil.copy2(src, dst)
    
    print(f"✓ 已備份所有檔案至: {BACKUP_DIR}")

def load_json(filepath):
    """載入JSON檔案"""
    with open(filepath, 'r', encoding='utf-8') as f:
        return json.load(f)

def save_json(filepath, data):
    """儲存JSON檔案"""
    with open(filepath, 'w', encoding='utf-8') as f:
        json.dump(data, f, ensure_ascii=False, indent=4)

def add_remark_note(definitions, remark_text, before_title="資料來源"):
    """在指定項目前增加備註"""
    # 找到資料來源的索引
    source_index = None
    for i, item in enumerate(definitions):
        if before_title in item.get('title', ''):
            source_index = i
            break
    
    if source_index is None:
        print(f"  警告: 找不到 '{before_title}'")
        return False
    
    # 檢查是否已有備註
    has_remark = False
    for item in definitions:
        if '備註' in item.get('title', ''):
            has_remark = True
            break
    
    if has_remark:
        print(f"  已有備註，跳過")
        return False
    
    # 計算新的seq
    new_seq = definitions[source_index]['seq'] - 1
    
    # 建立備註項目
    remark_item = {
        "seq": new_seq,
        "nodeType": 0,
        "title": "備註 ：",
        "content": remark_text
    }
    
    # 插入備註
    definitions.insert(source_index, remark_item)
    
    return True

def add_remark_with_subdefinitions(definitions, remark_items, before_title="資料來源"):
    """在指定項目前增加備註（含子項目）"""
    # 找到資料來源的索引
    source_index = None
    for i, item in enumerate(definitions):
        if before_title in item.get('title', ''):
            source_index = i
            break
    
    if source_index is None:
        print(f"  警告: 找不到 '{before_title}'")
        return False
    
    # 檢查是否已有備註
    has_remark = False
    for item in definitions:
        if '備註' in item.get('title', ''):
            has_remark = True
            break
    
    if has_remark:
        print(f"  已有備註，跳過")
        return False
    
    # 計算新的seq
    new_seq = definitions[source_index]['seq'] - 1
    
    # 建立子項目
    subdefinitions = []
    for idx, text in enumerate(remark_items, 1):
        subdefinitions.append({
            "seq": idx - 1,
            "nodeType": 1,
            "title": "",
            "content": text
        })
    
    # 建立備註項目
    remark_item = {
        "seq": new_seq,
        "nodeType": 0,
        "title": "備註 ",
        "content": "",
        "subDefinitions": subdefinitions
    }
    
    # 插入備註
    definitions.insert(source_index, remark_item)
    
    return True

def fix_moe_private_university_inside_regular_teacher():
    """修正 MoePrivateUniversityInsideRegularTeacherPayAndRate.json"""
    filepath = os.path.join(JSON_DIR, "MoePrivateUniversityInsideRegularTeacherPayAndRate.json")
    print(f"\n處理: {os.path.basename(filepath)}")
    
    data = load_json(filepath)
    definitions = data['definitions']
    
    modified = False
    
    # 1. 修改設立別：公立、私立 -> 私立
    for item in definitions:
        if item.get('title') == '設立別：':
            if '公立、私立' in item.get('content', ''):
                item['content'] = '係指【私立】大專校院等分類。'
                print(f"  ✓ 修改設立別")
                modified = True
    
    # 2. 刪除 seq 9 的兩個 subDefinitions
    for item in definitions:
        if item.get('seq') == 6 and '編制內專任教師支給數額情形' in item.get('title', ''):
            for subitem in item.get('subDefinitions', []):
                if subitem.get('seq') == 9:
                    subdefs = subitem.get('subDefinitions', [])
                    if len(subdefs) == 2:
                        subitem['subDefinitions'] = []
                        print(f"  ✓ 刪除 seq 9 的 subDefinitions")
                        modified = True
    
    if modified:
        save_json(filepath, data)
        print(f"  ✓ 已儲存")
    else:
        print(f"  - 無需修改")

def add_113_research_institute_remark(json_filename):
    """為檔案增加113學年度研究學院備註"""
    filepath = os.path.join(JSON_DIR, json_filename)
    if not os.path.exists(filepath):
        print(f"\n警告: 檔案不存在 - {json_filename}")
        return
    
    print(f"\n處理: {json_filename}")
    
    data = load_json(filepath)
    definitions = data['definitions']
    
    remark_text = "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"
    
    if add_remark_note(definitions, remark_text):
        save_json(filepath, data)
        print(f"  ✓ 已新增備註並儲存")
    else:
        print(f"  - 無需修改")

def fix_stat_university_regular_teacher_year_ratio():
    """修正 StatUniversityRegularTeacherYearRatio.json"""
    filepath = os.path.join(JSON_DIR, "StatUniversityRegularTeacherYearRatio.json")
    print(f"\n處理: {os.path.basename(filepath)}")
    
    data = load_json(filepath)
    definitions = data['definitions']
    
    modified = False
    
    # 1. 修改學校名稱
    for item in definitions:
        if item.get('title') == '學校名稱：':
            if '本表以最新學年學校名稱為主呈現' in item.get('content', ''):
                item['content'] = '係指【學校校名】。'
                print(f"  ✓ 修改學校名稱")
                modified = True
    
    # 2. 修改備註：單一項目改為含編號的子項目
    for i, item in enumerate(definitions):
        if '備註' in item.get('title', ''):
            # 檢查目前結構
            subdefs = item.get('subDefinitions', [])
            if len(subdefs) == 1 and subdefs[0].get('content', '').startswith('1.'):
                # 需要新增第二個子項目
                new_subdef = {
                    "seq": 1,
                    "nodeType": 1,
                    "title": "",
                    "content": "2.本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"
                }
                subdefs.append(new_subdef)
                print(f"  ✓ 新增備註第2項")
                modified = True
            elif len(subdefs) == 0:
                # 沒有子項目，需要重建結構
                old_content = item.get('content', '')
                if old_content and not old_content.startswith('1.'):
                    item['subDefinitions'] = [
                        {
                            "seq": 0,
                            "nodeType": 1,
                            "title": "",
                            "content": f"1.{old_content}" if not old_content.startswith('大專') else f"1.{old_content}"
                        },
                        {
                            "seq": 1,
                            "nodeType": 1,
                            "title": "",
                            "content": "2.本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"
                        }
                    ]
                    item['content'] = ''
                    print(f"  ✓ 重建備註結構")
                    modified = True
    
    if modified:
        save_json(filepath, data)
        print(f"  ✓ 已儲存")
    else:
        print(f"  - 無需修改")

def main():
    """主程式"""
    print("=" * 60)
    print("修正113年教職類JSON檔案")
    print("=" * 60)
    
    # 備份檔案
    backup_files()
    
    # 1. 修正 MoePrivateUniversityInsideRegularTeacherPayAndRate
    fix_moe_private_university_inside_regular_teacher()
    
    # 2. 修正 StatUniversityRegularTeacherYearRatio
    fix_stat_university_regular_teacher_year_ratio()
    
    # 3. 需要新增113學年度研究學院備註的檔案
    files_need_remark = [
        "StatRegularTeacher.json",
        "StatPartTime.json",
        "StatForeignTeacher.json",
        "StatForeignTeacherUniversity.json",
        "StatUniversityPartTimeTeacher.json",
        "StatUniversityPartTimeTeacherHourlyFee.json",
        "StatUniversityTeacherStudentRatio.json",
        "SirdReduceTeachingHours.json",
        "SirdUniversityReduceTeachingHours.json",
        "SirdActualTeachingMoreThanBasicTeachHours.json",
        "SirdUniversityActualTeachingMoreThanBasicTeachHours.json",
        "SirdUniversityBasicTeachHours.json",
        "SirdUniversityAdjunctTeacherAppointedReasons.json",
        "SirdUniversityPartTimeTeacherEmploymentSituation.json",
        "SirdUniversityPartTimeTeacherNotRehireReasons.json",
        "SirdUniversityFullTeacherLvUpAndRate.json",
        "SirdUniversityOutsideTeacherAndRate.json",
        "SirdUniversityOutsideTeacherAndRate_New.json",
        "SirdPrivateUniversityBackPay.json",
        "SirdUniversityPaymentOfAcademic.json",
        "SirdUniversityRetirePrivateSchool.json",
        "SirdEmplotmentCounselor.json",
        "SirdUniversityUnqualifiedAcadDirector.json",
        "MoeUniversityOutsideRegularTeacherPayAndRate.json",
    ]
    
    for filename in files_need_remark:
        add_113_research_institute_remark(filename)
    
    print("\n" + "=" * 60)
    print("✓ 完成所有修正")
    print("=" * 60)

if __name__ == "__main__":
    main()
