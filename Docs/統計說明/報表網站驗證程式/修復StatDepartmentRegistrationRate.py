"""
修復 StatDepartmentRegistrationRate JSON 檔案
根據 C# 定義補充完整的結構
"""

import json
import os
from pathlib import Path

def create_correct_definitions():
    """建立完整的定義結構（根據 C# LoadDefaultDefinitions）"""
    return [
        {"seq": 0, "nodeType": 0, "title": "統計說明", "content": ""},
        {"seq": 1, "nodeType": 0, "title": "學年度：", "content": "係指【學年度】為篩選條件。"},
        {"seq": 3, "nodeType": 0, "title": "設立別：", "content": "係指【公立、私立】大專校院等分類。"},
        {"seq": 4, "nodeType": 0, "title": "學校類別：", "content": "係指【一般大學、技專校院、宗教研修學院】等。"},
        {"seq": 5, "nodeType": 0, "title": "學校名稱：", "content": "係指【學校校名】。"},
        {"seq": 6, "nodeType": 0, "title": "系所名稱：", "content": "係指【學校系、所、學位學程】之名稱。"},
        {"seq": 7, "nodeType": 0, "title": "日間/進修：", "content": "係指【日間部(學制)、進修部(學制)(含在職專班)】"},
        {"seq": 8, "nodeType": 0, "title": "學制班別：", "content": "係指【五專、二專、二年制大學(二技)、學士班(含四技)、碩士班、博士班、附設進院、附設進專】。"},
        {
            "seq": 9, "nodeType": 0, "title": "當學年度總量內核定新生招生名額(A)：", "content": "",
            "subDefinitions": [
                {"seq": 10, "nodeType": 1, "title": "", "content": "1.\t係指經教育部總量內核定當學年度各科系所【新生招生名額】，不包括各類外加名額及各類擴充名額。"},
                {"seq": 11, "nodeType": 1, "title": "", "content": "2.\t本欄資訊自112學年度起一般大學博士班依「大學校院博士班考試入學名額流用試辦計畫」為「核定後流用博士班」名額。"},
                {"seq": 12, "nodeType": 1, "title": "", "content": "3.\t本欄資訊自113學年度起含「國家重點領域產學合作及人才培育創新條例」名額。"}
            ]
        },
        {"seq": 13, "nodeType": 0, "title": "當學年度新生保留入學資格人數(B)：", "content": "係指當學年度應入學就讀新生，可能因服兵役或其他…等特殊情況向學校申請【保留入學資格者】(含研究學院新生保留入學資格人數)；惟學生若屬於前學年度申請保留入學資格者，則不採計。"},
        {
            "seq": 14, "nodeType": 0, "title": "當學年度總量內新生招生核定名額之實際註冊人數(C)：", "content": "",
            "subDefinitions": [
                {"seq": 15, "nodeType": 1, "title": "", "content": "1.\t係指學校每年10月15日填報教育部總量內核定當學年度新生招生名額之【完成實際註冊程序之人數】，包括完成註冊之新生休學人數，但不包括各類外加名額人數、退學學生、當學年度新生保留入學資格者及前學年度新生保留入學資格之復學者。"},
                {"seq": 16, "nodeType": 1, "title": "", "content": "2.\t本表「實際註冊人數(C)」應≦「總量內核定當學年度新生招生名額(A)」，惟實際註冊人數若有經教育部核定「增額錄取」時，該校「實際註冊人數(C)」得>「總量內核定當學年度新生招生名額(A)」。"},
                {"seq": 17, "nodeType": 1, "title": "", "content": "3.\t109學年起實際註冊人數含各類擴充名額人數，109學年以擴充「資通訊領域系所」為主；110學年以擴充「半導體、AI、機械領域系所」為主。"},
                {"seq": 18, "nodeType": 1, "title": "", "content": "4.\t本欄資訊自113學年度起含「國家重點領域產學合作及人才培育創新條例」人數。"}
            ]
        },
        {
            "seq": 19, "nodeType": 0, "title": "當學年度各學系境外(新生)學生實際註冊人數(E) (109學年度新增)：", "content": "",
            "subDefinitions": [
                {"seq": 20, "nodeType": 1, "title": "", "content": "1.\t係指學校每年10月15日完成實際註冊之正式學籍之各學系【外國學生；僑生；港澳生；大陸地區學生】等境外(新生)學生人數。"},
                {"seq": 20, "nodeType": 1, "title": "", "content": "(1)\t外國學生：係指符合「外國學生來臺就學辦法」入學並具正式學籍之外國學生。"},
                {"seq": 21, "nodeType": 1, "title": "", "content": "(2)\t僑生：係指符合「僑生回國就學及輔導辦法」入學並具正式學籍之僑生。"},
                {"seq": 22, "nodeType": 1, "title": "", "content": "(3)\t港澳生：係指依「香港澳門居民來臺就學辦法」入學並具正式學籍之港澳學生。"},
                {"seq": 23, "nodeType": 1, "title": "", "content": "(4)\t大陸地區來臺學生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。"},
                {"seq": 24, "nodeType": 1, "title": "", "content": "2.\t本欄資訊自109學年起新增公布「境外學生之實際註冊人數」，但不包括以「一般升學管道」就學之境外學生(外國學生、僑生、港澳生、大陸地區學生)，因其名額屬「總量內新生招生名額」者。"},
                {"seq": 25, "nodeType": 1, "title": "", "content": "3.\t本欄資訊自112學年起增納「重點產業領域擴大招收僑生港澳學生及外國學生實施計畫」之「國際專修部-華語先修生」。"},
                {"seq": 26, "nodeType": 1, "title": "", "content": "4.\t本欄資訊自113學年度起含經教育部依「國家重點領域產學合作及人才培育創新條例」核定設立「研究學院」人數。"}
            ]
        },
        {
            "seq": 27, "nodeType": 0, "title": "當學年度新生註冊率(%)&D=〔(C+E)/(A-B+E)〕＊100％：", "content": "",
            "subDefinitions": [
                {"seq": 28, "nodeType": 1, "title": "", "content": "1.\t108學年以前新生註冊率係指學校【新生實際註冊人數(不含各類外加名額人數、保留入學資格者及退學者)／核定招生名額(不含各類外加名額人數、保留入學資格人數)】，同一系科所，不論分組或分部資料，均合併計算。"},
                {"seq": 29, "nodeType": 1, "title": "", "content": "2.\t109學年起新生註冊率：係指學校【新生實際註冊人數(含各類擴充，不含各類外加名額人數、保留入學資格者及退學者)+境外生實際註冊人數(E)／核定招生名額(不含各類外加名額人數、保留入學資格人數)+境外生實際註冊人數(E)】；另不論分組或分部資料，均合併計算。"},
                {"seq": 30, "nodeType": 1, "title": "", "content": "3.\t各類擴充名額人數，109學年以擴充「資通訊領域系所」為主；110學年以擴充「半導體、AI、機械領域系所」為主。"},
                {"seq": 31, "nodeType": 1, "title": "", "content": "4.\t若學校因「增額錄取」或「各類擴充」等因素造成學校實際註冊人數高於核定招生名額，其註冊率超過100％者，將以100％呈現。"},
                {"seq": 32, "nodeType": 1, "title": "", "content": "5.\t本欄資訊自113學年度起含「國家重點領域產學合作及人才培育創新條例」人數。"}
            ]
        },
        {"seq": 33, "nodeType": 0, "title": "當學年度系所招生特色說明/招生特色說明資訊網：", "content": "為使學生、家長同時瞭解學校各學制及系科所特色，將一併呈現學校各學制及系科所【招生特色說明及其資訊網】等資訊。"},
        {
            "seq": 34, "nodeType": 0, "title": "備註：", "content": "",
            "subDefinitions": [
                {"seq": 35, "nodeType": 1, "title": "", "content": "1.\t本表104學年度前以【各校日間部各學制之系科所】為公開對象；105學年度起將調整為【各校各學制之系科所】及【各校各學制】為公開對象。"},
                {"seq": 36, "nodeType": 1, "title": "", "content": "2.\t103學年度技專校院部分系科所開放高中生申請入學，系統分別計算2種註冊率，1為不含高中生申請入學，2僅含高中生申請入學；104學年度起將不再呈現僅含高中生申請入學之註冊率；105學年度技專校院增納「附設進修學院」及「附設進修專校」註冊情形。"},
                {"seq": 37, "nodeType": 1, "title": "", "content": "3.\t本表自109學年各學系新生註冊率納入實際註冊之境外新生人數進行統計計算。"},
                {"seq": 38, "nodeType": 1, "title": "", "content": "4.\t108/11/8「專科學校夜間部設立辦法」修正為「專科學校進修部設立變更停辦辦法」，依規定本部核定所設之專科進修學校及夜間部轉型為進修部，故自109學年度起無「附設進專」學制資料。"},
                {"seq": 39, "nodeType": 1, "title": "", "content": "5.\t本表自113學年各學系新生註冊率納入「國家重點領域產學合作及人才培育創新條例」人數進行統計計算。"},
                {"seq": 40, "nodeType": 1, "title": "", "content": "6.\t「福智學校財團法人福智佛教學院」經本部核定立案並於113學年度辦理春季班招生（第2學期/114年2月入學)，故本表無該校113學年度註冊率資訊。"}
            ]
        },
        {"seq": 41, "nodeType": 0, "title": "資料來源 ：", "content": "資料由【教育部高教司大學校院校務資料庫】之「學24.學系、所、學位學程核定招生名額「總量內、研究學院暨境外學生新生註冊率」」、「學24-A.學系、所、學位學程「無」分配總量內名額之境外(新生)學生實際註冊人數」、【教育部技職司技專校院校務資料庫】之「報表2-1-3-1技專校院學系、所、學位學程核定招生名額總量內新生註冊率統計表」、「報表2-1-3-4技專校院學系、所、學位學程無分配名額具境外生新生人數統計表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"}
    ]

def fix_json(file_path):
    """修復 JSON 檔案"""
    print(f"\n處理: {file_path}")
    
    with open(file_path, 'r', encoding='utf-8') as f:
        data = json.load(f)
    
    # 備份
    backup_path = file_path + '.backup'
    if not os.path.exists(backup_path):
        with open(backup_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, ensure_ascii=False, indent=4)
        print(f"  ✅ 已備份")
    
    # 替換定義
    data['definitions'] = create_correct_definitions()
    
    # 寫入
    with open(file_path, 'w', encoding='utf-8') as f:
        json.dump(data, f, ensure_ascii=False, indent=4)
    
    print(f"  ✅ 已修復（補充 seq 24-41）")

def main():
    print("=" * 80)
    print("修復 StatDepartmentRegistrationRate JSON")
    print("=" * 80)
    
    base_path = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json")
    file_path = base_path / "113" / "學生類" / "StatDepartmentRegistrationRate.json"
    
    if file_path.exists():
        fix_json(str(file_path))
    else:
        print(f"\n❌ 檔案不存在: {file_path}")
    
    print("\n" + "=" * 80)
    print("完成！")
    print("=" * 80)

if __name__ == "__main__":
    main()
