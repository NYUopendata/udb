"""
從 113 年度複製完整內容到 114 年度

問題：114 年度的 JSON 檔案只有結構，但缺少 seq、title、content 的實際內容
解決：從對應的 113 年度檔案複製完整內容，只修改 version 為 "Test"

執行：python 從113複製內容到114.py
"""

import json
from pathlib import Path
from typing import Dict, Any, Optional

# 目錄路徑
JSON_113_DIR = r'c:\code\udb\slnOpenInfo\Static\udata\json\113'
JSON_114_DIR = r'c:\code\udb\slnOpenInfo\Static\udata\json\114'


def find_113_file(report_id: str) -> Optional[Path]:
    """在 113 年度目錄中尋找對應的 JSON 檔案"""
    json_113_root = Path(JSON_113_DIR)
    
    for category_dir in json_113_root.iterdir():
        if category_dir.is_dir():
            json_file = category_dir / f"{report_id}.json"
            if json_file.exists():
                return json_file
    
    return None


def copy_content_from_113(json_114_path: Path) -> Dict[str, Any]:
    """
    從 113 年度複製內容到 114 年度
    
    步驟：
    1. 讀取 114 年度檔案獲取 report_id
    2. 在 113 年度找對應檔案
    3. 複製完整的 definitions
    4. 修改 version 為 "Test"
    5. 保留 114 年度的 report_id 和 report_name
    """
    try:
        # 讀取 114 年度檔案
        with open(json_114_path, 'r', encoding='utf-8-sig') as f:
            data_114 = json.load(f)
        
        report_id = data_114.get('report_id')
        if not report_id:
            return {
                'status': 'error',
                'error': '找不到 report_id'
            }
        
        # 尋找 113 年度對應檔案
        json_113_path = find_113_file(report_id)
        
        if not json_113_path:
            return {
                'status': 'not_found',
                'report_id': report_id
            }
        
        # 讀取 113 年度檔案
        with open(json_113_path, 'r', encoding='utf-8-sig') as f:
            data_113 = json.load(f)
        
        # 建立新的 114 年度資料（保留 114 的 metadata，使用 113 的 definitions）
        new_data_114 = {
            'report_id': data_114.get('report_id'),
            'report_name': data_114.get('report_name'),
            'version': 'Test',  # 114 年度使用 Test
            'definitions': data_113.get('definitions', [])  # 複製 113 的完整 definitions
        }
        
        # 寫回 114 年度檔案
        with open(json_114_path, 'w', encoding='utf-8') as f:
            json.dump(new_data_114, f, ensure_ascii=False, indent=4)
        
        return {
            'status': 'success',
            'report_id': report_id,
            'definitions_count': len(new_data_114['definitions'])
        }
    
    except Exception as e:
        return {
            'status': 'error',
            'error': str(e)
        }


def main():
    """主程式"""
    print("=" * 60)
    print("從 113 年度複製內容到 114 年度")
    print("=" * 60)
    print()
    
    json_114_root = Path(JSON_114_DIR)
    
    if not json_114_root.exists():
        print(f"❌ 114 年度目錄不存在: {JSON_114_DIR}")
        return
    
    # 收集所有 114 年度 JSON 檔案
    json_files_114 = []
    for category_dir in json_114_root.iterdir():
        if category_dir.is_dir():
            json_files_114.extend(category_dir.glob("*.json"))
    
    if not json_files_114:
        print("⚠️  未找到任何 114 年度 JSON 檔案")
        return
    
    print(f"📁 找到 {len(json_files_114)} 個 114 年度 JSON 檔案")
    print()
    
    # 處理每個檔案
    print("📝 開始複製內容...")
    print()
    
    success_count = 0
    not_found_count = 0
    error_count = 0
    
    results = []
    
    for json_file in sorted(json_files_114):
        result = copy_content_from_113(json_file)
        
        if result['status'] == 'success':
            success_count += 1
            report_id = result['report_id']
            defs_count = result['definitions_count']
            print(f"  ✅ {json_file.name}")
            print(f"     從 113 年度複製了 {defs_count} 個 definitions")
            results.append(f"✅ {report_id}: {defs_count} defs")
        
        elif result['status'] == 'not_found':
            not_found_count += 1
            report_id = result.get('report_id', 'unknown')
            print(f"  ⚠️  {json_file.name}")
            print(f"     找不到對應的 113 年度檔案 (report_id: {report_id})")
            results.append(f"⚠️  {report_id}: 找不到 113 年度檔案")
        
        else:  # error
            error_count += 1
            error_msg = result.get('error', 'unknown error')
            print(f"  ❌ {json_file.name}")
            print(f"     錯誤: {error_msg}")
            results.append(f"❌ {json_file.name}: {error_msg}")
    
    # 顯示結果摘要
    print()
    print("=" * 60)
    print("📊 執行結果摘要")
    print("=" * 60)
    print(f"總檔案數: {len(json_files_114)}")
    print(f"✅ 複製成功: {success_count}")
    print(f"⚠️  找不到對應: {not_found_count}")
    print(f"❌ 處理失敗: {error_count}")
    print()
    
    if success_count > 0:
        print("✨ 內容複製完成！")
        print()
        print("建議後續步驟：")
        print("1. 使用 git diff 檢查變更內容")
        print("2. 確認 definitions 的 seq、title、content 都有正確值")
        print("3. 確認 version 為 'Test'")
        print("4. 提交變更到 Git")
        print()
    
    if not_found_count > 0:
        print()
        print("⚠️  以下報表在 113 年度找不到對應檔案：")
        for result in results:
            if result.startswith('⚠️'):
                print(f"   {result}")


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\n\n⚠️  使用者中斷程式")
    except Exception as e:
        print(f"\n\n❌ 程式執行錯誤: {e}")
        import traceback
        traceback.print_exc()
