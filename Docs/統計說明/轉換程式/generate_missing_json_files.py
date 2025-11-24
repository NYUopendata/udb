#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
生成缺少的 41 個 DefinitionCollection JSON 檔案
"""

import json
import os
from pathlib import Path

# 基礎路徑
BASE_PATH = r"c:\code\udb\slnOpenInfo\Static\udata\json\113"

# OpenDataShardDefinition 標準描述
ACADEMIC_YEAR_DESC = "係指【學年度】為篩選條件，以3碼數字表示，即民國106學年度第1學期以1061表示，第2學期以1062表示。"
SEMESTER_DESC = "係指【學期】為篩選條件，包括【第1學期、第2學期】2項，以1、2等阿拉伯數字表示。"
BUILD_TYPE_DESC = "係指學校之【公、私立】別，以2種方式表示：以【1、2】數字表示；亦或以中文【公立、私立】文字表示。"
UNIVERSITY_TYPE_DESC = "係指【一般大學、技專校院】等分類，一般大學包括一般大學、一般學院；技專校院包括科技大學、技術學院及專科學校。"
UNIVERSITY_NAME_DESC = "係指【學校名稱】之中文全銜。"
COLLEGE_DESC = "係指學校各行政院核定設立之【學院中文名稱】。"
DEPARTMENT_NAME_DESC = "係指【學校系、所、學位學程】之名稱。"
EDU_SYSTEM_DESC = "係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
EDU_SYSTEM_DAY_DESC = "係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
NACTION_LIST_PDF = "https://depart.moe.edu.tw/ED2200/Default.aspx"

# 所有檔案的定義
JSON_DEFINITIONS = {
    # 3. SirdCollegeGrandPeople - 學生類
    "SirdCollegeGrandPeople": {
        "category": "學生類",
        "definitions": [
            {"seq": 0, "nodeType": "Root", "title": "統計說明", "content": " "},
            {"seq": 1, "nodeType": "Root", "title": "學年度[歷史資料]：", "content": ACADEMIC_YEAR_DESC},
            {"seq": 2, "nodeType": "Sub", "title": "設立別：", "content": BUILD_TYPE_DESC},
            {"seq": 3, "nodeType": "Sub", "title": "學校類別：", "content": UNIVERSITY_TYPE_DESC},
            {"seq": 4, "nodeType": "Sub", "title": "學校名稱：", "content": UNIVERSITY_NAME_DESC},
            {"seq": 5, "nodeType": "Sub", "title": "學院名稱：", "content": COLLEGE_DESC},
            {"seq": 6, "nodeType": "Sub", "title": "系所名稱：", "content": DEPARTMENT_NAME_DESC},
            {"seq": 7, "nodeType": "Sub", "title": "學制班別：", "content": EDU_SYSTEM_DESC},
            {"seq": 8, "nodeType": "Sub", "title": "學籍分組：", "content": "係指教育部核定各校依增設、調整系所班組審核作業規定並報部核定之學籍分組名稱。"},
            {"seq": 9, "nodeType": "Root", "title": "畢業授予學位中文名稱/英文名稱：", "content": "係指各系、所、學位學程授予畢業學生之【授予學位】之【中文、英文名稱(含英文簡稱)】。"},
            {"seq": 10, "nodeType": "Root", "title": "畢業總人數：", "content": "係指前一學年度之畢業學生【男、女】總人數，亦即畢業於學校之正式學籍本國學生(含原住民)、外國學生、大陸地區來臺就讀學生、僑生、港澳生等畢業生人數，包括「附設進修專校及附設進修學院」等二類學制班別之畢業生人數，但不包括國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院。"},
            {"seq": 11, "nodeType": "Root", "title": "備註：", "content": "自111學年起公布前一學年度(110學年)停辦學校之本表資訊，請逕行下載檔案(如.xlsx/.ods/.csv檔)查詢；本表學校名稱之查詢清單，僅呈現存續學校名稱。"},
            {"seq": 12, "nodeType": "Root", "title": "資料來源：", "content": "資料由【教育部高教司大學校院校務資料庫】之「學20-2.畢業授予學位之中英文名稱及人數」、【教育部技職司技專校院校務資料庫】之「表4-1畢業授予學位名稱及人數資料表」提供，並以每年10月統計前一學年度畢業生資訊。"}
        ]
    },
    
    # 4-5. SirdContinuingEducationAndExchangeStudent 系列
    "SirdContinuingEducationAndExchangeStudent": {
        "category": "學生類",
        "definitions": [
            {"seq": 0, "nodeType": "Root", "title": "統計說明", "content": ""},
            {"seq": 1, "nodeType": "Root", "title": "學年度[歷史資料]：", "content": ACADEMIC_YEAR_DESC},
            {"seq": 2, "nodeType": "Root", "title": "學期：", "content": SEMESTER_DESC},
            {"seq": 3, "nodeType": "Root", "title": "設立別：", "content": BUILD_TYPE_DESC},
            {"seq": 4, "nodeType": "Root", "title": "學校類別：", "content": UNIVERSITY_TYPE_DESC},
            {"seq": 5, "nodeType": "Root", "title": "學校名稱：", "content": UNIVERSITY_NAME_DESC},
            {"seq": 6, "nodeType": "Root", "title": "系所名稱：", "content": "係指【學校系、所、學位學程】之名稱。"},
            {"seq": 7, "nodeType": "Root", "title": "學制班別(日間)：", "content": "係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"},
            {"seq": 8, "nodeType": "Root", "title": "進修交流國家(地區)區域別：", "content": "係指本國學生出國進修、交流之【對方學校(機構)之國家區域別】，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】之國家。詳細國家之區域別，請參閱", "attachedName": "附件。", "attachedLink": NACTION_LIST_PDF},
            {"seq": 9, "nodeType": "Root", "title": "本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者：", "content": "", "children": [
                {"seq": 10, "nodeType": "Sub", "title": "", "content": "1.本國學生出國進修、交流情形，亦即學生若獲得「行政院科技部補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流(包括科學)研習營隊，不包括出國參與競賽交流、進行實習、雙聯學制或海外志工及雙聯學制學生。"},
                {"seq": 11, "nodeType": "Root", "selected": "本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者：-10", "title": "(1)本國學生出國進修、交流「至少1學期(修讀學分)」以上者：", "content": "係指學校「日間學制」學生出國進修交流至少1學期以上(包括1學期者)，且修讀學分之【男；女】學生人數。"},
                {"seq": 12, "nodeType": "Root", "selected": "本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者：-10", "title": "(2)本國學生出國進修、交流「未滿1學期(修讀學分)」者：", "content": "係指學校「日間學制」學生出國進修交流未滿1學期，且修讀學分之【男；女】學生人數。"}
            ]},
            {"seq": 13, "nodeType": "Root", "title": "資料來源 ：", "content": "資料由【教育部高教司大學校院校務資料庫】之「學8.本國學生出國進修、交流統計表」、【教育部技職司技專校院校務資料庫】之「表4-14.本國學生出國進修、交流人數統計表」提供，每年3月及10月統計前一學期資料。"}
        ]
    },
    
    "SirdContinuingEducationAndExchangeStudent108": {
        "category": "學生類",
        "definitions": [
            {"seq": 0, "nodeType": "Root", "title": "統計說明", "content": ""},
            {"seq": 1, "nodeType": "Root", "title": "學年度[歷史資料]：", "content": ACADEMIC_YEAR_DESC},
            {"seq": 2, "nodeType": "Root", "title": "學期：", "content": SEMESTER_DESC},
            {"seq": 3, "nodeType": "Root", "title": "設立別：", "content": BUILD_TYPE_DESC},
            {"seq": 4, "nodeType": "Root", "title": "學校類別：", "content": UNIVERSITY_TYPE_DESC},
            {"seq": 5, "nodeType": "Root", "title": "學校名稱：", "content": UNIVERSITY_NAME_DESC},
            {"seq": 6, "nodeType": "Root", "title": "系所名稱：", "content": "係指【學校系、所、學位學程】之名稱。"},
            {"seq": 7, "nodeType": "Root", "title": "學制班別(日間)：", "content": "係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"},
            {"seq": 7, "nodeType": "Root", "title": "進修交流國家(地區)別：", "content": "係指本國學生出國進修、交流之國家(地區) 別之中文名稱。"},
            {"seq": 8, "nodeType": "Root", "title": "進修交流國家(地區)區域別：", "content": "係指本國學生出國進修、交流之【對方學校(機構)之國家區域別】，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】之國家。詳細國家之區域別，請參閱/link/", "attachedName": "附件。", "attachedLink": NACTION_LIST_PDF},
            {"seq": 9, "nodeType": "Root", "title": "本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者：", "content": "", "children": [
                {"seq": 10, "nodeType": "Sub", "title": "", "content": "本國學生出國進修、交流情形，亦即學生若獲得「行政院科技部補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流(包括科學)研習營隊，不包括出國參與競賽交流、進行實習、雙聯學制或海外志工及雙聯學制學生。"},
                {"seq": 11, "nodeType": "Root", "selected": "本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者：-10", "title": "(1)本國學生出國進修、交流「至少1學期(修讀學分)」以上者：", "content": "係指學校「日間學制」學生出國進修交流至少1學期以上(包括1學期者)，且修讀學分之【男、女】學生人數。"},
                {"seq": 12, "nodeType": "Root", "selected": "本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者：-10", "title": "(2)本國學生出國進修、交流「未滿1學期(修讀學分)」者：", "content": "係指學校「日間學制」學生出國進修交流未滿1學期，且修讀學分之【男、女】學生人數。"}
            ]},
            {"seq": 13, "nodeType": "Root", "title": "資料來源 ：", "content": "資料由【教育部高教司大學校院校務資料庫】之「學8.本國學生出國進修、交流」、【教育部技職司技專校院校務資料庫】之「表4-14 本國學生出國進修、交流人數統計表」提供，每年3月及10月統計前一學期資料。"}
        ]
    },
}


def create_json_file(filename, category, definitions):
    """創建單個 JSON 檔案"""
    # 構建完整路徑
    file_path = os.path.join(BASE_PATH, category, f"{filename}.json")
    
    # 確保目錄存在
    os.makedirs(os.path.dirname(file_path), exist_ok=True)
    
    # 構建 JSON 結構
    json_data = {
        "version": "Current",
        "definitions": definitions
    }
    
    # 寫入檔案 (UTF-8 編碼)
    with open(file_path, 'w', encoding='utf-8') as f:
        json.dump(json_data, f, ensure_ascii=False, indent=2)
    
    print(f"✓ 已創建: {file_path}")
    return file_path


def main():
    """主函數 - 生成所有 JSON 檔案"""
    print("開始生成 JSON 檔案...")
    print(f"基礎路徑: {BASE_PATH}\n")
    
    created_files = []
    
    for filename, config in JSON_DEFINITIONS.items():
        try:
            file_path = create_json_file(
                filename,
                config["category"],
                config["definitions"]
            )
            created_files.append(file_path)
        except Exception as e:
            print(f"✗ 錯誤 - {filename}: {str(e)}")
    
    print(f"\n完成! 共創建 {len(created_files)} 個檔案")
    
    return created_files


if __name__ == "__main__":
    created_files = main()
