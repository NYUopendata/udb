#!/usr/bin/env python3
"""
快速測試腳本
用於快速測試 Excel Generator 功能
"""

import sys
import os

# 添加當前目錄到路徑
sys.path.insert(0, os.path.dirname(__file__))

from excel_generator import ExcelGenerator, DefinitionLoader


def test_with_sample_data():
    """使用範例資料測試"""
    print("=== Excel Generator 快速測試 ===\n")
    
    # 1. 準備範例資料
    print("1. 準備測試資料...")
    headers = [
        "測試報表 - 學生統計",
        "學年度",
        "學期", 
        "設立別",
        "學校名稱",
        "學生人數"
    ]
    
    columns = ["YEAR", "SEMESTER", "BUILD_TYPE", "UNIVERSITY_NAME", "STUDENT_COUNT"]
    
    sample_data = [
        {
            "YEAR": "113",
            "SEMESTER": "1",
            "BUILD_TYPE": "公立",
            "UNIVERSITY_NAME": "國立臺灣大學",
            "STUDENT_COUNT": 32145
        },
        {
            "YEAR": "113",
            "SEMESTER": "1",
            "BUILD_TYPE": "公立",
            "UNIVERSITY_NAME": "國立清華大學",
            "STUDENT_COUNT": 15678
        },
        {
            "YEAR": "113",
            "SEMESTER": "1",
            "BUILD_TYPE": "私立",
            "UNIVERSITY_NAME": "私立東海大學",
            "STUDENT_COUNT": 18234
        },
        {
            "YEAR": "113",
            "SEMESTER": "2",
            "BUILD_TYPE": "公立",
            "UNIVERSITY_NAME": "國立臺灣大學",
            "STUDENT_COUNT": 31890
        },
    ]
    
    # 2. 準備統計說明（範例）
    print("2. 準備統計說明...")
    definitions = [
        " ",
        "統計說明",
        "一、學年度：係指【學年度】為篩選條件。",
        "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。",
        "三、設立別：係指【公立、私立】大專校院等分類。",
        "四、學校名稱：係指【學校校名】。",
        "五、學生人數：係指在學學生總數。",
        "資料來源：教育部大專校院校務資料庫。"
    ]
    
    # 3. 生成 Excel
    print("3. 生成 Excel 報表...")
    generator = ExcelGenerator("測試報表")
    wb = generator.generate_excel(
        data=sample_data,
        headers=headers,
        columns=columns,
        definitions=definitions,
        file_type="xlsx",
        money_unit=""
    )
    
    # 4. 儲存檔案
    print("4. 儲存檔案...")
    output_dir = "output"
    os.makedirs(output_dir, exist_ok=True)
    output_path = os.path.join(output_dir, "quick_test.xlsx")
    generator.save(output_path)
    
    print(f"\n✅ 測試完成！")
    print(f"   檔案位置: {os.path.abspath(output_path)}")
    print(f"   資料筆數: {len(sample_data)}")
    print(f"   統計說明: {len(definitions)} 條")
    

def test_with_json():
    """使用 JSON 檔案測試"""
    print("=== 使用 JSON 統計定義測試 ===\n")
    
    # 嘗試載入 JSON
    json_path = DefinitionLoader.get_json_path(
        report_name="StatStudent",
        category="學生類",
        academic_year="113"
    )
    
    if not os.path.exists(json_path):
        print(f"⚠️  找不到 JSON 檔案: {json_path}")
        print("   將使用範例資料測試\n")
        test_with_sample_data()
        return
    
    try:
        print(f"1. 載入 JSON: {json_path}")
        definitions = DefinitionLoader.load_from_json(json_path)
        print(f"   成功載入 {len(definitions)} 條統計定義\n")
        
        # 使用 JSON 定義測試
        print("2. 使用 JSON 定義生成報表...")
        headers = [
            "學1-1.正式學籍在學學生人數-以「系(所)」統計",
            "學年度",
            "學期",
            "人數"
        ]
        columns = ["YEAR", "SEMESTER", "COUNT"]
        data = [
            {"YEAR": "113", "SEMESTER": "1", "COUNT": 12345},
            {"YEAR": "113", "SEMESTER": "2", "COUNT": 23456}
        ]
        
        generator = ExcelGenerator("學生統計報表")
        wb = generator.generate_excel(
            data=data,
            headers=headers,
            columns=columns,
            definitions=definitions
        )
        
        output_path = "output/json_test.xlsx"
        generator.save(output_path)
        
        print(f"\n✅ 測試完成！")
        print(f"   檔案位置: {os.path.abspath(output_path)}")
        print(f"   使用 JSON 定義: {len(definitions)} 條")
        
    except Exception as e:
        print(f"❌ 錯誤: {e}")
        import traceback
        traceback.print_exc()


def main():
    """主程式"""
    print("\n" + "="*50)
    print("  Excel Generator 快速測試工具")
    print("="*50 + "\n")
    
    if len(sys.argv) > 1 and sys.argv[1] == "--json":
        test_with_json()
    else:
        test_with_sample_data()
    
    print("\n提示: 使用 'python quick_test.py --json' 測試 JSON 載入功能")
    print()


if __name__ == "__main__":
    main()
