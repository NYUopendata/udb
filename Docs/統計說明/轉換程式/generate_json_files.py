#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Generate JSON definition files from C# DefinitionCollection definitions
Creates all missing JSON files for Research and Finance categories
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

print("\n" + "="*60)
print("JSON Definition File Generator")
print("="*60 + "\n")

# =============================================================================
# RESEARCH CATEGORY (研究類) - Remaining 5 files
# =============================================================================

print("Creating Research Category (研究類) files...\n")

# 3. SirdIntellectualPropertyUse
try:
    defs = [
        node(0, "Root", "統計說明"),
        node(100, "Root", "年度[歷史資料]：", "係指【年度】為篩選條件。"),
        node(200, "Root", "設立別：", "係指學校依據設立之法源不同，可區分為【國立；私立】等分類。國立學校係指由中央政府出資設立之學校，私立學校係指由私人出資設立之學校。"),
        node(300, "Root", "學校類別：", "係指【一般大學；技專校院】等分類。"),
        node(400, "Root", "學校名稱：", "係指【學校校名】。"),
        node(500, "Root", "智慧財產權衍生運用金額：", "", [
            node(510, "Sub", "1.\t本表僅計算智慧財產之權利是屬於學校者，若屬教師個人者，不列入計算。"),
            node(520, "Sub", "2.\t智慧財產權衍生運用金額：係指學校各種智慧財產權衍生運用收入之總和(包括須繳交科發基金類與不須繳交科發基金類)，包括但不限於簽約金、授權金、權利金、衍生利益金、股權(優先認定市場公開價值，其次為面值)及先期技轉金、技術移轉金（以合約生效日為基準）。"),
            node(521, "Sub", "(1)\t簽約金(Licensing fee)：或稱授權金、技術使用費、研發獎金或獎勵金等，亦即凡屬學校將研發成果移轉/授權讓與予外界使用，而獲取一次性收益(現金、證券)而言。合約生效日期落於統計期間，即可列入統計。"),
            node(522, "Sub", "(2)\t衍生利益金(Royalty)：或稱權利金，係指學校研發成果經有償移轉/授權後，被授權人據以運用於商品化後，按該產品銷售額依合約內容，每月、季或年支付學校之一定比例收益或達成特定條件所獲得的收益。衍生利益金收入的入帳日期落於統計期間，則可列入統計。"),
            node(530, "Sub", "3.\t須繳交科發基金："),
            node(531, "Sub", "(1)\t依據「政府科學技術研究發展成果歸屬及運用辦法」第10條，學校應將此類智慧財產權衍生運用收入(研發成果收入)之一定比例繳交資助計畫之政府機關。"),
            node(532, "Sub", "(2)\t本表蒐集學校繳交【國科會、經濟部、中研院、其他部會】之實際獲得智慧財產權衍生運用總金額(不須扣除繳交政府機關之金額)，不包括繳交科發基金(政府機關)之金額。"),
            node(540, "Sub", "4.\t不須繳交科發基金：此類智慧財產權衍生運用收入(研發成果收入)不受「政府科學技術研究發展成果歸屬及運用辦法」約束，不須繳交科發基金。"),
            node(550, "Sub", "5.\t不包括國科會發明專利之補助經費、發明專利之獎勵金、技術移轉獎勵金、績優技術移轉中心之獎助。"),
            node(560, "Sub", "6.\t非以現金作為智慧財產移轉之回饋者，依會計上可認列金額或習慣為準。例如："),
            node(561, "Sub", "(1)\t股票：先認定市場公開交易價格，其次為面值。"),
            node(562, "Sub", "(2)\t土地：公告價格或專責機構(例如專業房地產仲介公司)認列價格。"),
            node(563, "Sub", "(3)\t產品：學校會計上認列價格或公開售價。")
        ]),
        node(600, "Root", "資料來源 ：", "資料由【教育部高教司大學校院校務資料庫】之「研13.各種智慧財產權衍生運用總金額」、【教育部技職司技專校院校務資料庫】之「表14-5 各種智慧財產權衍生運用總金額表」提供，並以每年3月統計前一年度資料為主。"),
        node(700, "Root", "備註 ：", "本表之各項金額數據以新臺幣「元」為統計單位。")
    ]
    create_json_file("SirdIntellectualPropertyUse", "研究類", defs)
    files_created.append("SirdIntellectualPropertyUse")
except Exception as e:
    errors.append(f"SirdIntellectualPropertyUse: {e}")
    print(f"✗ Error: {e}")

print("\n" + "="*60)
print(f"Files created: {len(files_created)}")
print(f"Errors: {len(errors)}")
if errors:
    for err in errors:
        print(f"  - {err}")
print("="*60 + "\n")

print("Continuing with remaining files in next batch...")
