import json
import os
from pathlib import Path

# 113 年度 JSON 檔案路徑
base_path = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113")

def replace_children_with_subdefinitions(obj):
    """遞迴地將所有 'children' 替換為 'subDefinitions'"""
    if isinstance(obj, dict):
        # 如果字典中有 'children' 鍵，替換為 'subDefinitions'
        if 'children' in obj:
            obj['subDefinitions'] = obj.pop('children')
        
        # 遞迴處理字典中的所有值
        for key, value in obj.items():
            obj[key] = replace_children_with_subdefinitions(value)
    
    elif isinstance(obj, list):
        # 遞迴處理列表中的所有元素
        return [replace_children_with_subdefinitions(item) for item in obj]
    
    return obj

def process_json_file(file_path):
    """處理單個 JSON 檔案"""
    try:
        # 讀取 JSON 檔案
        with open(file_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 檢查是否有 'children' 欄位
        json_str = json.dumps(data, ensure_ascii=False)
        if 'children' not in json_str:
            return False, "沒有 children 欄位"
        
        # 替換 children 為 subDefinitions
        data = replace_children_with_subdefinitions(data)
        
        # 寫回檔案
        with open(file_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, ensure_ascii=False, indent=4)
        
        return True, "成功"
    
    except Exception as e:
        return False, f"錯誤: {str(e)}"

def main():
    """主程式"""
    print("開始批量替換 113 年度 JSON 檔案中的 'children' 為 'subDefinitions'...")
    print(f"掃描路徑: {base_path}")
    print("-" * 80)
    
    # 統計
    total_files = 0
    success_files = 0
    skipped_files = 0
    error_files = 0
    
    # 遞迴搜尋所有 JSON 檔案
    for json_file in base_path.rglob("*.json"):
        total_files += 1
        success, message = process_json_file(json_file)
        
        if success:
            success_files += 1
            print(f"✓ {json_file.name} - {message}")
        elif "沒有 children" in message:
            skipped_files += 1
        else:
            error_files += 1
            print(f"✗ {json_file.name} - {message}")
    
    # 輸出統計結果
    print("-" * 80)
    print(f"\n處理完成！")
    print(f"總檔案數: {total_files}")
    print(f"成功替換: {success_files}")
    print(f"跳過 (無 children): {skipped_files}")
    print(f"錯誤: {error_files}")

if __name__ == "__main__":
    main()
