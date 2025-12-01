import json
import os
from pathlib import Path

# 設定 JSON 資料夾路徑
json_root = Path(r"c:\code\udb\slnOpenInfo\Static\udata\json\113")

# 尋找所有缺少 version 的 JSON 檔案
missing_version_files = []
for json_file in json_root.rglob("*.json"):
    try:
        with open(json_file, 'r', encoding='utf-8') as f:
            content = f.read()
            if '"version"' not in content:
                missing_version_files.append(json_file)
    except Exception as e:
        print(f"❌ 讀取失敗: {json_file.name} - {e}")

print(f"找到 {len(missing_version_files)} 個需要處理的檔案\n")

# 處理每個檔案
success_count = 0
fail_count = 0

for json_file in missing_version_files:
    try:
        # 讀取原始 JSON 內容
        with open(json_file, 'r', encoding='utf-8') as f:
            data = json.load(f)
        
        # 處理不同格式
        if isinstance(data, list):
            # 陣列格式：直接包裝
            definitions = data
        elif isinstance(data, dict):
            # 物件格式：先包成陣列再包裝
            definitions = [data]
            print(f"ℹ️  {json_file.name} (單一物件格式，已轉為陣列)")
        else:
            print(f"⚠️  跳過: {json_file.name} (未知格式)")
            fail_count += 1
            continue
        
        # 建立包裝結構
        wrapped_data = {
            "version": "Current",
            "definitions": definitions
        }
        
        # 寫回檔案 (UTF-8 without BOM)
        with open(json_file, 'w', encoding='utf-8') as f:
            json.dump(wrapped_data, f, ensure_ascii=False, indent=2)
        
        print(f"✅ {json_file.name}")
        success_count += 1
        
    except json.JSONDecodeError as e:
        print(f"❌ JSON 解析失敗: {json_file.name} - {e}")
        fail_count += 1
    except Exception as e:
        print(f"❌ 處理失敗: {json_file.name} - {e}")
        fail_count += 1

print(f"\n完成！")
print(f"✅ 成功: {success_count} 個檔案")
print(f"❌ 失敗: {fail_count} 個檔案")
