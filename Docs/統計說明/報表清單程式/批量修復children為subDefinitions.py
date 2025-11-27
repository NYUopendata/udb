import json
from pathlib import Path

# 批量將所有 JSON 檔案中的 children 替換為 subDefinitions
def fix_children_to_subdefinitions(json_path):
    """將 JSON 檔案中的 children 鍵替換為 subDefinitions"""
    try:
        with open(json_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        # 檢查是否有 children 鍵
        if '"children"' not in content:
            return False
        
        # 替換 children 為 subDefinitions
        modified_content = content.replace('"children"', '"subDefinitions"')
        
        # 寫回檔案
        with open(json_path, 'w', encoding='utf-8') as f:
            f.write(modified_content)
        
        return True
    except Exception as e:
        print(f"處理 {json_path} 時發生錯誤: {e}")
        return False

# 主程式
base_paths = [
    Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\114"),
]

total_fixed = 0
for base_path in base_paths:
    if not base_path.exists():
        print(f"路徑不存在: {base_path}")
        continue
    
    print(f"\n處理目錄: {base_path}")
    
    # 遍歷所有分類目錄
    for category_dir in base_path.iterdir():
        if category_dir.is_dir():
            print(f"  處理分類: {category_dir.name}")
            
            # 處理該分類下的所有 JSON 檔案
            for json_file in category_dir.glob("*.json"):
                if fix_children_to_subdefinitions(json_file):
                    print(f"    ✓ 修復: {json_file.name}")
                    total_fixed += 1

print(f"\n總共修復了 {total_fixed} 個檔案")
