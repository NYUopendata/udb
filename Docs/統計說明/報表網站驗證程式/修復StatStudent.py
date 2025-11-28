"""
修復 StatStudent JSON 文件
根據 C# 定義補充完整的 subDefinitions 結構
"""

import json
import os
from pathlib import Path

def fix_statudent_json(file_path):
    """修復 StatStudent.json 檔案"""
    print(f"\n處理檔案: {file_path}")
    
    # 讀取 JSON
    with open(file_path, 'r', encoding='utf-8') as f:
        data = json.load(f)
    
    # 建立完整的定義結構（根據 C# LoadDefaultDefinitions）
    correct_definitions = [
        {
            "seq": 0,
            "nodeType": 0,
            "title": "113統計說明" if "113" in file_path else "114統計說明",
            "content": ""
        },
        {
            "seq": 1,
            "nodeType": 1,
            "title": "學年度：",
            "content": "係指【學年度】為篩選條件。"
        },
        {
            "seq": 2,
            "nodeType": 0,
            "title": "設立別：",
            "content": "係指【公立、私立】大專校院等分類。"
        },
        {
            "seq": 3,
            "nodeType": 0,
            "title": "學校類別：",
            "content": "係指【一般大學、技專校院、宗教研修學院】等。"
        },
        {
            "seq": 4,
            "nodeType": 0,
            "title": "學校名稱：",
            "content": "係指【學校校名】。"
        },
        {
            "seq": 5,
            "nodeType": 0,
            "title": "系所名稱：",
            "content": "係指【學校系、所、學位學程】之名稱。"
        },
        {
            "seq": 6,
            "nodeType": 0,
            "title": "學制班別：",
            "content": "",
            "subDefinitions": [
                {
                    "seq": 7,
                    "nodeType": 1,
                    "title": "",
                    "content": "1.\t係指【二專(日間)、二專(進修)、五專(含七)、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                },
                {
                    "seq": 8,
                    "nodeType": 1,
                    "title": "",
                    "content": "2.\t本表「五專(含七)」包括五專及七年一貫制，其中「七年一貫」係指：",
                    "subDefinitions": [
                        {
                            "seq": 9,
                            "nodeType": 1,
                            "title": "",
                            "content": "(1)\t藝術大學藝術類科「七年一貫」學制之前3年(後四年歸屬為「大學四年制」)。"
                        },
                        {
                            "seq": 10,
                            "nodeType": 1,
                            "title": "",
                            "content": "(2)\t技專校院「七年一貫」學制之前5年(後二年歸屬為「二技」)。"
                        }
                    ]
                }
            ]
        },
        {
            "seq": 11,
            "nodeType": 0,
            "title": "在學學生數：",
            "content": "",
            "subDefinitions": [
                {
                    "seq": 12,
                    "nodeType": 1,
                    "title": "",
                    "content": "1.\t係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
                },
                {
                    "seq": 13,
                    "nodeType": 1,
                    "title": "",
                    "content": "2.\t本表106學年度在學學生數不包括「附設進修專校及附設進修學院」人數，自107學年度起將增列「附設進修專校及附設進修學院」等二類學制班別之在學學生人數(不包括國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院)。若須查詢請下載 https://stats.moe.gov.tw/files/ebook/higher/106/106_highera-temp.ods 參考。"
                },
                {
                    "seq": 14,
                    "nodeType": 1,
                    "title": "",
                    "content": "3.\t108/11/8「專科學校夜間部設立辦法」修正為「專科學校進修部設立變更停辦辦法」，依規定本部核定所設之專科進修學校及夜間部轉型為進修部，故自109學年度起無「附設進專」學制資料。"
                },
                {
                    "seq": 15,
                    "nodeType": 1,
                    "title": "",
                    "content": "4.\t本表自113學年度起國際專修部之學位先修生計列學生數。"
                }
            ]
        },
        {
            "seq": 16,
            "nodeType": 0,
            "title": "資料來源：",
            "content": "資料由【教育部高教司大學校院校務資料庫】之「學1.正式學籍在學學生人數」、【教育部技職司技專校院校務資料庫】之「表4-2 各年級實際在學學生人數」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
        }
    ]
    
    # 替換定義
    data['definitions'] = correct_definitions
    
    # 備份原檔案
    backup_path = file_path + '.backup'
    if not os.path.exists(backup_path):
        with open(backup_path, 'w', encoding='utf-8') as f:
            json.dump(json.load(open(file_path, 'r', encoding='utf-8')), f, ensure_ascii=False, indent=4)
        print(f"  ✅ 已備份至: {backup_path}")
    
    # 寫入修正後的 JSON
    with open(file_path, 'w', encoding='utf-8') as f:
        json.dump(data, f, ensure_ascii=False, indent=4)
    
    print(f"  ✅ 已修復，新增 seq 7-10 (學制班別子項) 和 seq 12-15 (在學學生數子項)")
    return True

def main():
    """主程式"""
    print("=" * 80)
    print("修復 StatStudent.json 檔案")
    print("=" * 80)
    
    base_path = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json")
    
    files_to_fix = [
        base_path / "113" / "學生類" / "StatStudent.json",
        base_path / "114" / "學生類" / "StatStudent.json"
    ]
    
    success_count = 0
    for file_path in files_to_fix:
        if file_path.exists():
            if fix_statudent_json(str(file_path)):
                success_count += 1
        else:
            print(f"\n⚠️  檔案不存在: {file_path}")
    
    print("\n" + "=" * 80)
    print(f"完成！成功修復 {success_count} 個檔案")
    print("=" * 80)

if __name__ == "__main__":
    main()
