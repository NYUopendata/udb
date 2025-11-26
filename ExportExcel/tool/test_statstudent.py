#!/usr/bin/env python3
"""
測試 StatStudent.json 統計說明生成
只生成統計說明區域，不包含資料列
"""

import sys
import os

sys.path.insert(0, os.path.dirname(__file__))

from excel_generator import ExcelGenerator, DefinitionLoader


def test_stat_student_definitions():
    """測試 StatStudent 統計說明"""
    print("=" * 60)
    print("  StatStudent 統計說明生成測試")
    print("=" * 60)
    print()
    
    # 1. 載入 JSON
    json_path = DefinitionLoader.get_json_path(
        report_name="StatStudent",
        category="學生類",
        academic_year="113"
    )
    
    print(f"📄 JSON 路徑: {json_path}")
    
    if not os.path.exists(json_path):
        print(f"❌ 找不到檔案: {json_path}")
        return
    
    print("✅ 檔案存在\n")
    
    # 2. 載入定義
    print("📖 載入統計定義...")
    try:
        definitions = DefinitionLoader.load_from_json(json_path)
        print(f"✅ 成功載入 {len(definitions)} 條統計定義\n")
    except Exception as e:
        print(f"❌ 載入失敗: {e}")
        return
    
    # 3. 顯示統計說明內容
    print("=" * 60)
    print("  統計說明內容預覽")
    print("=" * 60)
    print()
    
    for i, definition in enumerate(definitions, 1):
        # 限制顯示長度
        display_text = definition if len(definition) <= 100 else definition[:100] + "..."
        print(f"{i:2d}. {display_text}")
    
    print()
    print("=" * 60)
    
    # 4. 生成只包含統計說明的 Excel
    print("\n📊 生成 Excel 報表（僅統計說明）...\n")
    
    # 使用簡單的表頭和空資料
    headers = [
        "學1-1.正式學籍在學學生人數-以「系(所)」統計",
        "學年度",
        "學期",
        "設立別",
        "學校類別",
        "學校名稱"
    ]
    
    columns = ["YEAR", "SEMESTER", "BUILD_TYPE", "UNIVERSITY_TYPE", "UNIVERSITY_NAME"]
    
    # 空資料 - 只顯示統計說明
    data = []
    
    # 生成 Excel
    generator = ExcelGenerator("學1-1.正式學籍在學學生人數")
    try:
        wb = generator.generate_excel(
            data=data,
            headers=headers,
            columns=columns,
            definitions=definitions,
            file_type="xlsx",
            money_unit=""
        )
        
        # 儲存
        output_path = "output/StatStudent_definitions_only.xlsx"
        generator.save(output_path)
        
        print("=" * 60)
        print("  生成結果")
        print("=" * 60)
        print(f"✅ Excel 檔案已生成")
        print(f"📁 檔案位置: {os.path.abspath(output_path)}")
        print(f"📝 統計說明: {len(definitions)} 條")
        print()
        print("💡 請開啟 Excel 檔案檢查統計說明區域是否正確")
        print()
        
    except Exception as e:
        print(f"❌ 生成失敗: {e}")
        import traceback
        traceback.print_exc()
    
    # 5. 顯示原始 JSON 內容（前 3 個節點）
    print("\n" + "=" * 60)
    print("  原始 JSON 內容（前 3 個節點）")
    print("=" * 60)
    print()
    
    try:
        import json
        with open(json_path, 'r', encoding='utf-8') as f:
            json_data = json.load(f)
        
        if "definitions" in json_data:
            nodes = json_data["definitions"][:3]
        elif isinstance(json_data, list):
            nodes = json_data[:3]
        else:
            nodes = []
        
        for i, node in enumerate(nodes, 1):
            print(f"節點 {i}:")
            print(f"  nodeSeq: {node.get('nodeSeq')}")
            print(f"  nodeType: {node.get('nodeType')}")
            print(f"  nodeTitle: {node.get('nodeTitle')}")
            print(f"  nodeContent: {node.get('nodeContent', '(空)')}")
            print()
    except Exception as e:
        print(f"無法顯示 JSON 內容: {e}")


def main():
    """主程式"""
    test_stat_student_definitions()


if __name__ == "__main__":
    main()
