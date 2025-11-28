import os
import json
import shutil
from datetime import datetime

# 定義需要修復的檔案及其備註資訊
fixes = [
    {
        "file": "SirdRegularTeacherClassHour.json",
        "category": "教職類",
        "insert_seq": 12,
        "remark_content": "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。",
        "renumber_from": 13  # 原本的 seq 13 要變成 14
    },
    {
        "file": "SirdUniversityActualTeachingMoreThanBasicTeachHours.json",
        "category": "教職類",
        "insert_seq": 8,
        "remark_content": "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。",
        "renumber_from": 9
    },
    {
        "file": "SirdUniversityReduceTeachingHours.json",
        "category": "教職類",
        "insert_seq": 8,
        "remark_content": "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。",
        "renumber_from": 9
    },
    {
        "file": "StatForeignTeacher.json",
        "category": "教職類",
        "insert_seq": 12,
        "remark_content": "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。",
        "renumber_from": 13
    },
    {
        "file": "AccountingPrivateBalanceOfPayments.json",
        "category": "財務類",
        "insert_seq": 6,
        "remark_content": "112學年度資料不含112學年度起已停辦學校：高美醫護管理專科學校、亞太學校財團法人亞太創意技術學院、南榮科技大學、臺灣觀光學院、稻江科技暨管理學院、蘭陽技術學院、春技術學院、中州科技大學、台灣首府大學等9校。",
        "renumber_from": 7,
        "special_case": "has_duplicate_seq_6"  # 這個檔案原本有兩個 seq 6
    },
    {
        "file": "AccountingPrivateCapitalExpenditures.json",
        "category": "財務類",
        "insert_seq": 6,
        "remark_content": "112學年度資料不含112學年度起已停辦學校：高美醫護管理專科學校、亞太學校財團法人亞太創意技術學院、南榮科技大學、臺灣觀光學院、稻江科技暨管理學院、蘭陽技術學院、春技術學院、中州科技大學、台灣首府大學等9校。",
        "renumber_from": 9,
        "special_case": "has_duplicate_seq_6"
    },
    {
        "file": "AccountingPrivateCashFlowsStatement.json",
        "category": "財務類",
        "insert_seq": 31,
        "remark_content": "",  # C# 中是空字串
        "has_subdefinitions": True,  # 備註下有子定義
        "subdefinitions": [
            {"seq": 33, "title": "1.	本表細數之和與總數或略有出入，係四捨五入關係。"},
            {"seq": 34, "title": "2.	本表之各項金額數據以新臺幣「千元」為統計單位。"},
            {"seq": 35, "title": "3.	112學年度資料不含112學年度起已停辦學校：和春技術學院、中州科技大學、台灣首府大學等3校。"}
        ],
        "renumber_from": 36
    },
    {
        "file": "AccountingPrivateFinancialStatusFollowUp.json",
        "category": "財務類",
        "insert_seq": 13,
        "remark_content": "",  # C# 中是空字串
        "has_subdefinitions": True,
        "subdefinitions": [
            {"seq": 14, "title": "1.	查核年度：係指本部辦理查核私立學校之中華民國紀元年。"},
            {"seq": 15, "title": "2.	本部持續追蹤改善結果說明：本部預計每半年定期更新後續追蹤改善結果。"},
            {"seq": 16, "title": "3.	本表資料為教育部委託會計師抽查私立各校財務狀況之結果。"}
        ],
        "renumber_from": 17
    }
]

base_path = r"c:\code\udb\slnOpenInfo\Static\udata\json\114"
backup_suffix = f"_backup_{datetime.now().strftime('%Y%m%d_%H%M%S')}"

success_count = 0
error_count = 0

for fix_info in fixes:
    file_path = os.path.join(base_path, fix_info["category"], fix_info["file"])
    
    if not os.path.exists(file_path):
        print(f"❌ 找不到檔案：{fix_info['file']}")
        error_count += 1
        continue
    
    try:
        # 讀取檔案
        with open(file_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 備份
        backup_path = file_path.replace('.json', f'{backup_suffix}.json')
        shutil.copy2(file_path, backup_path)
        
        definitions = data.get('definitions', [])
        
        # 處理特殊情況：有重複的 seq 6
        if fix_info.get("special_case") == "has_duplicate_seq_6":
            # 找到所有 seq 6，只保留第一個（各項說明），刪除第二個重複的備註
            seq_6_indices = [i for i, d in enumerate(definitions) if d.get('seq') == 6]
            if len(seq_6_indices) > 1:
                # 從後往前刪除，避免索引錯位
                for idx in reversed(seq_6_indices[1:]):
                    definitions.pop(idx)
                print(f"  🔧 {fix_info['file']}: 刪除重複的 seq 6")
        
        # 找到插入位置（在 insert_seq-1 後面）
        insert_index = -1
        for i, definition in enumerate(definitions):
            if definition.get('seq') == fix_info['insert_seq'] - 1:
                insert_index = i + 1
                break
        
        if insert_index == -1:
            print(f"❌ {fix_info['file']}: 找不到 seq {fix_info['insert_seq']-1}，無法插入")
            error_count += 1
            continue
        
        # 建立新的備註定義
        new_remark = {
            "seq": fix_info["insert_seq"],
            "title": "備註：",
            "nodeType": "Root",
            "content": fix_info["remark_content"]
        }
        
        # 如果有子定義，添加
        if fix_info.get("has_subdefinitions"):
            new_remark["subDefinitions"] = []
            for sub in fix_info["subdefinitions"]:
                new_remark["subDefinitions"].append({
                    "seq": sub["seq"],
                    "title": sub["title"],
                    "nodeType": "Sub",
                    "content": ""
                })
        
        # 插入備註
        definitions.insert(insert_index, new_remark)
        
        # 重新編號後續的 seq
        renumber_from = fix_info["renumber_from"]
        for i in range(insert_index + 1, len(definitions)):
            if definitions[i].get('seq') >= renumber_from:
                definitions[i]['seq'] += 1
                # 如果有子定義，也要重新編號
                if 'subDefinitions' in definitions[i]:
                    for sub in definitions[i]['subDefinitions']:
                        if sub.get('seq') >= renumber_from:
                            sub['seq'] += 1
        
        # 更新 definitions
        data['definitions'] = definitions
        
        # 寫回檔案
        with open(file_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, ensure_ascii=False, indent=2)
        
        print(f"✅ {fix_info['file']}: 已添加 seq {fix_info['insert_seq']} 備註")
        success_count += 1
        
    except Exception as e:
        print(f"❌ {fix_info['file']}: 修復失敗 - {e}")
        error_count += 1

print(f"\n完成！修復 {success_count} 個，錯誤 {error_count} 個")
print(f"備份檔案後綴：{backup_suffix}")
