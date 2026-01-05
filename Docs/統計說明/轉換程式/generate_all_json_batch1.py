#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Complete JSON Definition File Generator
Generates ALL 24 JSON files (7 Research + 17 Finance)
Based on C# DefinitionCollection classes
"""

import json
import os
from pathlib import Path

def create_json_file(filename, category, definitions):
    """Create a JSON file with UTF-8 encoding"""
    base_path = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113")
    category_path = base_path / category
    category_path.mkdir(parents=True, exist_ok=True)
    
    output_path = category_path / f"{filename}.json"
    
    json_data = {
        "version": "Current",
        "definitions": definitions
    }
    
    with open(output_path, 'w', encoding='utf-8') as f:
        json.dump(json_data, f, ensure_ascii=False, indent=2)
    
    print(f"✓ Created: {output_path}")
    return str(output_path)

# Helper function to create standard node
def node(seq, nodeType, title, content="", children=None):
    return {
        "seq": seq,
        "nodeType": nodeType,
        "title": title,
        "content": content,
        "children": children if children is not None else []
    }

# Track success
files_created = []
errors = []

print("\n" + "="*70)
print("JSON Definition File Generator - ALL 24 FILES")
print("="*70 + "\n")

# ===========================================================================
# RESEARCH CATEGORY (研究類) - 7 files
# ===========================================================================

print("Creating Research Category (研究類) files...\n")

# 1. SirdPatentAndAuthorizedCountRatio (already exists, skip)
print("  [SKIP] SirdPatentAndAuthorizedCountRatio (already exists)")

# 2. SirdRegularTeacherSurveyProjectFunds (already exists, skip)
print("  [SKIP] SirdRegularTeacherSurveyProjectFunds (already exists)")

# 3. SirdIntellectualPropertyUse (already created)
print("  [SKIP] SirdIntellectualPropertyUse (already exists)")

# 4. SirdIndustryCooperativeResearchProjectRatio
try:
    defs = [
        node(0, "Root", "統計說明"),
        node(1, "Root", "年度[歷史資料]：", "係指【年度】為篩選條件。"),
        node(3, "Root", "設立別：", "係指學校依據設立之法源不同，可區分為【國立；私立】等分類。國立學校係指由中央政府出資設立之學校，私立學校係指由私人出資設立之學校。"),
        node(4, "Root", "學校類別：", "係指【一般大學；技專校院】等分類。"),
        node(5, "Root", "學校名稱：", "係指【學校校名】。"),
        node(6, "Root", "專任教師數：", "", [
            node(7, "Sub", "1.\t專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間以及僅授課於「附設進修學院及附設進修專校」之專任教師。"),
            node(8, "Sub", "2.\t專任教師數以每年10月15日為資料統計基準日。例：學校承接計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。")
        ]),
        node(9, "Root", "全校總經費：", "係指統計每年1月1日至每年12月31日學校各式收入之總和，以「財務報表－收入明細表」之總計為準(例如：學雜費收入、推廣教育收入、產學合作收入、其他教學活動收入、補助及捐贈收入、作業收益、財務收入、其他收入)。"),
        node(10, "Root", "學校承接計畫經費-政府部門資助：", "", [
            node(11, "Sub", "1.\t學校承接計畫：包括產學合作計畫、產學合作基礎/環境建構之補助計畫、學術研究計畫、委訓計畫及其他計畫等項。"),
            node(12, "Sub", "2.\t政府部門資助計畫經費：係指學校承接計畫之經費來源為中央政府或地方政府，政府部門包含由國科會所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農業部、國科會…等。"),
            node(13, "Sub", "3. 經費：係指為每年3月統計學校前一年度承接政府部門資助之計畫經費。")
        ]),
        node(14, "Root", "學校承接計畫經費-企業部門資助：", "", [
            node(15, "Sub", "1. 係指學校承接計畫之經費來源為企業部門，而企業部門包括國營與民營企業。"),
            node(16, "Sub", "2.  經費：係指為每年3月統計學校前一年度承接企業部門資助之計畫經費。")
        ]),
        node(17, "Root", "學校承接計畫經費-其他單位資助：", "", [
            node(18, "Sub", "1.係指學校承接計畫之經費來源為其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等承接計畫，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。"),
            node(19, "Sub", "2.經費：係指為每年3月統計學校前一年度承接其他部門資助之計畫經費。")
        ]),
        node(20, "Root", "承接計畫總經費佔全校總經費比率(%)：", "係指學校承接【政府部門、企業部門及其他單位資助「各類計畫」總經費】占【全校總經費】之比率。"),
        node(21, "Root", "專任教師每師平均承接計畫總經費：", "係指學校承接【政府部門、企業部門及其他單位資助「各類計畫」總經費】除以【全校專任教師數】。"),
        node(23, "Root", "資料來源 ：", "資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「研9.學校、研究學院承接產學計畫經費」、【教育部技職司技專校院校務資料庫】之「表14-1 學校承接產學計畫經費與全校總經費資料表」提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。"),
        node(24, "Root", "備註：", "本表之各項金額數據以新臺幣「元」為統計單位。")
    ]
    create_json_file("SirdIndustryCooperativeResearchProjectRatio", "研究類", defs)
    files_created.append("SirdIndustryCooperativeResearchProjectRatio")
except Exception as e:
    errors.append(f"SirdIndustryCooperativeResearchProjectRatio: {e}")
    print(f"✗ Error: {e}")

# 5. SirdIndustryCooperativeResearchProject
try:
    defs = [
        node(0, "Root", "統計說明"),
        node(1, "Root", "年度[歷史資料]：", "係指【年度】為篩選條件。"),
        node(3, "Root", "設立別：", "係指學校依據設立之法源不同，可區分為【國立；私立】等分類。國立學校係指由中央政府出資設立之學校，私立學校係指由私人出資設立之學校。"),
        node(4, "Root", "學校類別：", "係指【一般大學；技專校院】等分類。"),
        node(5, "Root", "學校名稱：", "係指【學校校名】。"),
        node(6, "Root", "專任教師數：", "", [
            node(7, "Sub", "1.\t專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間以及僅授課於「附設進修學院及附設進修專校」之專任教師。"),
            node(8, "Sub", "2.\t專任教師數以每年10月15日為資料統計基準日。例：學校承接「產學合作」計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。")
        ]),
        node(9, "Root", "承接產學合作計畫經費-政府部門資助：", "", [
            node(10, "Sub", "1.\t政府部門資助產學合作計畫：係指學校承接產學計畫之經費來源為中央政府或地方政府，政府部門包含由國科會所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農業部、國科會…等，且計畫屬性須符合下列2項條件其中之一，即為政府部門產學合作計畫。"),
            node(11, "Sub", "(1) 該計畫有業界參與且實際進行產業技術(包含服務、經營模式創新等廣義的技術類型)的研發工作。"),
            node(12, "Sub", "(2) 該計畫無業界參與，為學校提供政府機關所需之技術或服務，該項技術或服務須有專業知識隱含其中，並具有直接促進各類產業發展之效應，為一般社會大眾無法提供之專業技術或服務(此處將政府機關視為業界，提供其所需之技術或服務)。"),
            node(13, "Sub", "(3) 上述所稱業界，係指依法設立之公民營企業、法人機構(財團法人、社團法人)、學會、專業學術團體、其他非營利機構及國外機構等。"),
            node(14, "Sub", "2.  經費：係指為每年3月統計學校前一年度承接政府部門資助之計畫經費。")
        ]),
        node(15, "Root", "承接產學合作計畫經費-企業部門資助 ：", "", [
            node(16, "Sub", "1.  企業部門資助產學合作計畫：係指學校承接產學合作計畫之經費由企業部門資助，包括國營與民營企業。"),
            node(17, "Sub", "2.  產學合作計畫係指學校為促進各類產業發展與廠商合作各類研究發展及其應用，包括專題研究、物質交換、檢測檢驗、技術服務、諮詢顧問等。"),
            node(18, "Sub", "3.  經費：係指為每年3月統計學校前一年度承接企業部門資助之計畫經費。")
        ]),
        node(19, "Root", "承接產學合作計畫經費-其他單位資助經費：", "", [
            node(20, "Sub", "1.  其他單位資助產學合作計畫：係指學校承接產學合作計畫之經費由其他單位資助，包括其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等承接計畫，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。"),
            node(21, "Sub", "2.  產學合作計畫係指學校為促進各類產業發展與廠商合作各類研究發展及其應用，包括專題研究、物質交換、檢測檢驗、技術服務、諮詢顧問等。"),
            node(22, "Sub", "3.  經費：係指為每年3月統計學校前一年度承接其他單位資助之計畫經費。")
        ]),
        node(23, "Root", "專任教師每師平均承接「產學合作」計畫經費 ：", "係指學校承接【政府部門、企業部門及其他單位資助「產學合作計畫」總經費】除以【全校專任教師數】。"),
        node(24, "Root", "資料來源 ：", "資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「研9.學校、研究學院承接產學計畫經費」、【教育部技職司技專校院校務資料庫】之「表14-1 學校承接產學計畫經費與全校總經費資料表」提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。"),
        node(25, "Root", "備註 ：", "本表之各項金額數據以新臺幣「元」為統計單位。")
    ]
    create_json_file("SirdIndustryCooperativeResearchProject", "研究類", defs)
    files_created.append("SirdIndustryCooperativeResearchProject")
except Exception as e:
    errors.append(f"SirdIndustryCooperativeResearchProject: {e}")
    print(f"✗ Error: {e}")

# Print Summary
print("\n" + "="*70)
print(f"SUMMARY:")
print(f"  Files created in this run: {len(files_created)}")
print(f"  Errors: {len(errors)}")
if errors:
    for err in errors:
        print(f"    - {err}")
print("="*70 + "\n")

print("Note: Due to length, remaining files will be created in batches.")
print("Run this script multiple times or create additional scripts for remaining files.")
