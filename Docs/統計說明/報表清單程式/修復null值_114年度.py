"""
114 年度 JSON 檔案 NULL 值修復工具

問題：114 年度的 JSON 檔案中，definitions 陣列內的物件可能包含 null 值
      - seq: null → 應該是 0
      - content: null → 應該是 ""

功能：遞歸處理所有 JSON 檔案，將 null 值替換為正確的預設值
執行：python 修復null值_114年度.py

詳細說明請參考：Docs/統計說明JSON管理完整指南.md
"""

import json
from pathlib import Path
from typing import Any, Dict, List

# JSON 檔案根目錄
JSON_ROOT_DIR = r'c:\code\udb\slnOpenInfo\Static\udata\json\114'


def fix_null_values(obj: Any) -> Any:
    """
    遞歸修復物件中的 null 值
    
    規則：
    - seq: null → 0
    - content: null → ""
    - 遞歸處理所有子物件和陣列
    """
    if isinstance(obj, dict):
        fixed_obj = {}
        for key, value in obj.items():
            if key == 'seq' and value is None:
                fixed_obj[key] = 0
            elif key == 'content' and value is None:
                fixed_obj[key] = ""
            elif isinstance(value, (dict, list)):
                fixed_obj[key] = fix_null_values(value)
            else:
                fixed_obj[key] = value
        return fixed_obj
    elif isinstance(obj, list):
        return [fix_null_values(item) for item in obj]
    else:
        return obj


def count_null_values(obj: Any, path: str = "") -> List[str]:
    """
    遞歸計算物件中的 null 值數量
    返回包含 null 值的路徑列表
    """
    null_paths = []
    
    if isinstance(obj, dict):
        for key, value in obj.items():
            current_path = f"{path}.{key}" if path else key
            if value is None and key in ['seq', 'content']:
                null_paths.append(current_path)
            elif isinstance(value, (dict, list)):
                null_paths.extend(count_null_values(value, current_path))
    elif isinstance(obj, list):
        for idx, item in enumerate(obj):
            current_path = f"{path}[{idx}]"
            if isinstance(item, (dict, list)):
                null_paths.extend(count_null_values(item, current_path))
    
    return null_paths


def process_json_file(json_path: Path) -> Dict[str, Any]:
    """
    處理單個 JSON 檔案
    返回處理結果統計
    """
    try:
        # 讀取 JSON (支援 UTF-8 with BOM)
        with open(json_path, 'r', encoding='utf-8-sig') as f:
            data = json.load(f)
        
        # 計算修復前的 null 值數量
        null_paths_before = count_null_values(data)
        
        if not null_paths_before:
            return {
                'status': 'skip',
                'null_count_before': 0,
                'null_count_after': 0
            }
        
        # 修復 null 值
        fixed_data = fix_null_values(data)
        
        # 計算修復後的 null 值數量 (應該是 0)
        null_paths_after = count_null_values(fixed_data)
        
        # 寫回檔案 (不使用 BOM)
        with open(json_path, 'w', encoding='utf-8') as f:
            json.dump(fixed_data, f, ensure_ascii=False, indent=4)
        
        return {
            'status': 'success',
            'null_count_before': len(null_paths_before),
            'null_count_after': len(null_paths_after),
            'null_paths_before': null_paths_before
        }
    
    except Exception as e:
        return {
            'status': 'error',
            'error': str(e)
        }


def main():
    """主程式"""
    print("=" * 60)
    print("114 年度 JSON 檔案 NULL 值修復程式")
    print("=" * 60)
    print()
    
    json_root = Path(JSON_ROOT_DIR)
    
    if not json_root.exists():
        print(f"❌ 目錄不存在: {JSON_ROOT_DIR}")
        return
    
    # 收集所有 JSON 檔案
    json_files = []
    for category_dir in json_root.iterdir():
        if category_dir.is_dir():
            json_files.extend(category_dir.glob("*.json"))
    
    if not json_files:
        print("⚠️  未找到任何 JSON 檔案")
        return
    
    print(f"📁 找到 {len(json_files)} 個 JSON 檔案")
    print()
    
    # 處理每個檔案
    print("🔧 開始修復 null 值...")
    print()
    
    success_count = 0
    skip_count = 0
    error_count = 0
    total_nulls_fixed = 0
    
    for json_file in sorted(json_files):
        result = process_json_file(json_file)
        
        if result['status'] == 'success':
            success_count += 1
            nulls_fixed = result['null_count_before']
            total_nulls_fixed += nulls_fixed
            
            if nulls_fixed > 0:
                print(f"  ✅ {json_file.name}")
                print(f"     修復了 {nulls_fixed} 個 null 值")
                if result['null_count_after'] > 0:
                    print(f"     ⚠️  警告：仍有 {result['null_count_after']} 個 null 值未修復")
        
        elif result['status'] == 'skip':
            skip_count += 1
            print(f"  ℹ️  {json_file.name} - 沒有 null 值，跳過")
        
        else:  # error
            error_count += 1
            print(f"  ❌ {json_file.name} - 錯誤: {result['error']}")
    
    # 顯示結果摘要
    print()
    print("=" * 60)
    print("📊 執行結果摘要")
    print("=" * 60)
    print(f"總檔案數: {len(json_files)}")
    print(f"✅ 修復成功: {success_count}")
    print(f"ℹ️  無需修復 (跳過): {skip_count}")
    print(f"❌ 處理失敗: {error_count}")
    print(f"🔧 總共修復了 {total_nulls_fixed} 個 null 值")
    print()
    
    if success_count > 0 and error_count == 0:
        print("✨ 所有檔案已成功修復！")
        print()
        print("建議：")
        print("1. 使用 git diff 檢查變更內容")
        print("2. 確認 seq: null → 0, content: null → ''")
        print("3. 提交變更到 Git")
    elif error_count > 0:
        print("⚠️  部分檔案處理失敗，請檢查錯誤訊息")


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\n\n⚠️  使用者中斷程式")
    except Exception as e:
        print(f"\n\n❌ 程式執行錯誤: {e}")
        import traceback
        traceback.print_exc()
