import json
import os
from pathlib import Path

# 113 年度 JSON 檔案路徑
base_path = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113")

# 定義需要替換的文字模式
wrong_patterns = [
    "學年度起訖時間以8月1日開始至翌年7月31日止。",
    "係指統計至當學年度之資料。"
]

# 正確模式：使用 AcademicYearDescription
correct_pattern = "係指【學年度】為篩選條件。"

def fix_json_file(file_path):
    """修正單個 JSON 檔案中 seq 1 的 content"""
    try:
        # 讀取檔案
        with open(file_path, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 檢查是否有 definitions
        if 'definitions' not in data:
            return False, "沒有 definitions"
        
        modified = False
        
        # 尋找 seq 1 並檢查 content
        for definition in data['definitions']:
            if definition.get('seq') == 1:
                current_content = definition.get('content', '')
                
                # 檢查是否包含錯誤模式
                if any(wrong in current_content for wrong in wrong_patterns):
                    definition['content'] = correct_pattern
                    modified = True
                    break
        
        if not modified:
            return False, "沒有找到需要修正的 seq 1"
        
        # 寫回檔案
        with open(file_path, 'w', encoding='utf-8') as f:
            json.dump(data, f, ensure_ascii=False, indent=4)
        
        return True, "成功修正"
    
    except Exception as e:
        return False, f"錯誤: {str(e)}"

def main():
    """主程式"""
    print("開始批量修正 113 年度 JSON 檔案中 seq 1 的 content...")
    print(f"掃描路徑: {base_path}")
    print("-" * 80)
    
    # 統計
    total_files = 0
    success_files = 0
    skipped_files = 0
    error_files = 0
    
    success_list = []
    
    # 遞迴搜尋所有 JSON 檔案
    for json_file in base_path.rglob("*.json"):
        total_files += 1
        success, message = fix_json_file(json_file)
        
        if success:
            success_files += 1
            success_list.append(json_file.name)
            print(f"✓ {json_file.name} - {message}")
        elif "沒有找到" in message or "沒有 definitions" in message:
            skipped_files += 1
        else:
            error_files += 1
            print(f"✗ {json_file.name} - {message}")
    
    # 輸出統計結果
    print("-" * 80)
    print(f"\n處理完成！")
    print(f"總檔案數: {total_files}")
    print(f"成功修正: {success_files}")
    print(f"跳過 (無需修正): {skipped_files}")
    print(f"錯誤: {error_files}")
    
    if success_list:
        print(f"\n成功修正的檔案列表:")
        for filename in success_list:
            print(f"  - {filename}")

if __name__ == "__main__":
    main()
