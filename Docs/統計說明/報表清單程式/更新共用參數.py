"""
更新 JSON 檔案中的共用參數值

功能：根據 OpenDataShardDefinition 的共用參數定義，更新所有 JSON 檔案中對應的 content 值
用途：確保所有 JSON 檔案使用統一的共用參數文字

執行：python 更新共用參數.py [113|114|all]
"""

import json
from pathlib import Path
from typing import Dict, List, Any, Optional
import sys

# JSON 檔案根目錄
JSON_ROOT_DIR = r'c:\code\udb\slnOpenInfo\Static\udata\json'

# 共用參數定義（對應 OpenDataShardDefinition.cs）
SHARED_DEFINITIONS = {
    # 時間相關
    'AcademicYearDescription': '係指【學年度】為篩選條件。',
    'YearDescription': '係指【年度】為篩選條件。',
    'SemesterDescription': '係指各學年度上、下學期，上學期為1；下學期為2。',
    
    # 學校分類
    'BuildTypeDescription': '係指【公立、私立】大專校院等分類。',
    'BuildTypeByPrivateDescription': '係指【私立】大專校院等分類。',
    'BuildTypeByPublicDescription': '係指【國立】大專校院等分類。',
    'UniversityTypeDescription': '係指【一般大學、技專校院、宗教研修學院】等。',
    'UniversityFinancialTypeDescription': '係指【一般大學、技專校院】等。',
    'UniversityNameDescription': '係指【學校校名】。',
    
    # 單位組織
    'UnitNameDescription': '係指【學校院、系、所、學位學程、行政單位部門、處、室、各中心】之名稱。',
    'DepartmentNameDescription': '係指【學校系、所、學位學程】之名稱。',
    'CollegeDescription': '係指學校經教育部核定之【學院名稱】。',
    
    # 學制班別
    'EduSystemDescription': '係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。',
    'EduSystemDayDescription': '係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)。',
    
    # 教師相關
    'PrepareBy': '1.\t「編制內」專任教師：係指學校「員額」編制內教師，且有辦理退休撫卹者。國立及私立大學專任教師員額應依教育部核定教職員「員額編制」規定辦理；而直轄市立、縣(市)立者，則依地方政府規定辦理，並由所屬地方政府轉陳考試院核備之「員額編制」規定。',
    
    # 財務相關
    'RemarksCurrency': '本表之各項金額數據以新臺幣「元」為統計單位。',
    
    # 參考資料
    'NactionListPdf': 'https://udb.moe.edu.tw/udata/Download/NationList/%E9%99%84%E9%8C%84%E5%9C%8B%E5%88%A5%E5%9C%B0%E5%8D%80%E4%BB%A3%E7%A2%BC',
    'EvaluationListPdf': 'https://udb.moe.edu.tw/udata/Download/NationList/%E9%99%84%E9%8C%84%E5%9C%8B%E5%88%A5%E5%9C%B0%E5%8D%80%E4%BB%A3%E7%A2%BC',
}

# Title 到共用參數的對應（用於自動識別）
TITLE_TO_PARAM = {
    '學年度：': 'AcademicYearDescription',
    '年度：': 'YearDescription',
    '學期：': 'SemesterDescription',
    '設立別：': 'BuildTypeDescription',
    '學校類別：': 'UniversityTypeDescription',
    '學校名稱：': 'UniversityNameDescription',
    '單位名稱：': 'UnitNameDescription',
    '系(所)名稱：': 'DepartmentNameDescription',
    '學院名稱：': 'CollegeDescription',
    '學制班別：': 'EduSystemDescription',
}


def update_definition_content(definition: Dict[str, Any], updates: Dict[str, int]) -> Dict[str, Any]:
    """
    遞歸更新 definition 的 content
    
    規則：
    - 根據 title 自動匹配對應的共用參數
    - 如果 content 為空或不同，則更新
    - 遞歸處理 children
    """
    title = definition.get('title', '')
    
    # 檢查是否需要更新 content
    if title in TITLE_TO_PARAM:
        param_name = TITLE_TO_PARAM[title]
        expected_content = SHARED_DEFINITIONS[param_name]
        current_content = definition.get('content', '')
        
        if current_content != expected_content:
            definition['content'] = expected_content
            updates[param_name] = updates.get(param_name, 0) + 1
    
    # 遞歸處理 children
    if 'children' in definition and isinstance(definition['children'], list):
        for child in definition['children']:
            update_definition_content(child, updates)
    
    return definition


def update_json_file(json_path: Path) -> Dict[str, Any]:
    """更新單個 JSON 檔案"""
    try:
        # 讀取 JSON
        with open(json_path, 'r', encoding='utf-8-sig') as f:
            data = json.load(f)
        
        # 統計更新數量
        updates = {}
        
        # 更新所有 definitions
        if 'definitions' in data and isinstance(data['definitions'], list):
            for definition in data['definitions']:
                update_definition_content(definition, updates)
        
        # 如果有更新，寫回檔案
        if updates:
            with open(json_path, 'w', encoding='utf-8') as f:
                json.dump(data, f, ensure_ascii=False, indent=4)
            
            return {
                'status': 'updated',
                'updates': updates,
                'total_updates': sum(updates.values())
            }
        else:
            return {
                'status': 'no_change'
            }
    
    except Exception as e:
        return {
            'status': 'error',
            'error': str(e)
        }


def main():
    """主程式"""
    print("=" * 60)
    print("更新 JSON 檔案中的共用參數值")
    print("=" * 60)
    print()
    
    # 解析命令列參數
    year = 'all'
    if len(sys.argv) > 1:
        year = sys.argv[1].lower()
        if year not in ['113', '114', 'all']:
            print(f"❌ 無效的年度參數: {year}")
            print("用法: python 更新共用參數.py [113|114|all]")
            return
    
    # 確定要處理的目錄
    json_root = Path(JSON_ROOT_DIR)
    if not json_root.exists():
        print(f"❌ 目錄不存在: {JSON_ROOT_DIR}")
        return
    
    if year == 'all':
        target_dirs = [json_root / '113', json_root / '114']
    else:
        target_dirs = [json_root / year]
    
    # 顯示共用參數清單
    print("📋 共用參數清單：")
    for i, (param, content) in enumerate(SHARED_DEFINITIONS.items(), 1):
        preview = content[:50] + '...' if len(content) > 50 else content
        print(f"  {i}. {param}: {preview}")
    print()
    
    # 收集所有 JSON 檔案
    all_json_files = []
    for target_dir in target_dirs:
        if target_dir.exists():
            for category_dir in target_dir.iterdir():
                if category_dir.is_dir():
                    all_json_files.extend(category_dir.glob("*.json"))
    
    if not all_json_files:
        print("⚠️  未找到任何 JSON 檔案")
        return
    
    print(f"📁 找到 {len(all_json_files)} 個 JSON 檔案")
    print()
    
    # 處理每個檔案
    print("📝 開始更新...")
    print()
    
    updated_count = 0
    no_change_count = 0
    error_count = 0
    
    # 統計每個參數的更新次數
    param_updates = {param: 0 for param in SHARED_DEFINITIONS.keys()}
    
    for json_file in sorted(all_json_files):
        result = update_json_file(json_file)
        
        if result['status'] == 'updated':
            updated_count += 1
            total = result['total_updates']
            updates = result['updates']
            
            print(f"  ✅ {json_file.parent.name}/{json_file.name}")
            print(f"     更新了 {total} 個參數值")
            
            # 累計統計
            for param, count in updates.items():
                param_updates[param] += count
        
        elif result['status'] == 'no_change':
            no_change_count += 1
        
        else:  # error
            error_count += 1
            print(f"  ❌ {json_file.name} - 錯誤: {result['error']}")
    
    # 顯示結果摘要
    print()
    print("=" * 60)
    print("📊 執行結果摘要")
    print("=" * 60)
    print(f"總檔案數: {len(all_json_files)}")
    print(f"✅ 已更新: {updated_count}")
    print(f"ℹ️  無需更新: {no_change_count}")
    print(f"❌ 處理失敗: {error_count}")
    print()
    
    # 顯示各參數更新統計
    if updated_count > 0:
        print("📊 各參數更新統計：")
        for param, count in param_updates.items():
            if count > 0:
                print(f"  • {param}: {count} 次")
        print()
        print("✨ 所有共用參數已更新完成！")
        print()
        print("建議後續步驟：")
        print("1. 使用 git diff 檢查變更內容")
        print("2. 確認參數值正確無誤")
        print("3. 提交變更到 Git")


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\n\n⚠️  使用者中斷程式")
    except Exception as e:
        print(f"\n\n❌ 程式執行錯誤: {e}")
        import traceback
        traceback.print_exc()
