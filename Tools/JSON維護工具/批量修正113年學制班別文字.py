import json
import os
from pathlib import Path

# 113 年度 JSON 檔案路徑
base_path = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113")

# 定義需要替換的文字模式
# 錯誤模式：包含「附設進院、附設進專」但應該去掉
wrong_pattern = "係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)"

# 正確模式：去掉「、附設進院、附設進專」
correct_pattern = "係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)"

def fix_json_file(file_path):
    """修正單個 JSON 檔案中的學制班別文字"""
    try:
        # 讀取檔案
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        # 檢查是否包含錯誤模式
        if wrong_pattern not in content:
            return False, "沒有找到需要修正的內容"
        
        # 替換錯誤模式為正確模式
        new_content = content.replace(wrong_pattern, correct_pattern)
        
        # 驗證 JSON 格式
        json.loads(new_content)
        
        # 寫回檔案
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(new_content)
        
        return True, "成功修正"
    
    except Exception as e:
        return False, f"錯誤: {str(e)}"

def main():
    """主程式"""
    print("開始批量修正 113 年度 JSON 檔案中的學制班別文字...")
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
        elif "沒有找到" in message:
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
