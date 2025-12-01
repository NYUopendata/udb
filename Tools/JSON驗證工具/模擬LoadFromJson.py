#!/usr/bin/env python3
# -*- coding: utf-8 -*-

import os
import json

def simulate_loadfromjson():
    """模擬 C# 的 LoadFromJson 過程"""
    
    base_path = r"c:\code\udb\slnOpenInfo\Static\udata\json\114\學生類"
    
    test_files = [
        ("學1-1", "StatStudent.json"),
        ("學2-1", "StatUniversityStudent.json"), 
    ]
    
    for report_name, filename in test_files:
        filepath = os.path.join(base_path, filename)
        print(f"\n=== 模擬載入 {report_name} ({filename}) ===")
        
        if os.path.exists(filepath):
            try:
                with open(filepath, 'r', encoding='utf-8') as f:
                    data = json.load(f)
                
                # 模擬 LoadFromJson 的邏輯
                version = data.get('version')
                definitions = data.get('definitions', [])
                
                print(f"找到版本: {version}")
                print(f"定義數量: {len(definitions)}")
                
                # 模擬轉換為 DefinitionCollection
                definition_list = []
                for defn in definitions:
                    seq = defn.get('seq', 0)
                    node_type = defn.get('nodeType', 0)
                    title = defn.get('title', '')
                    content = defn.get('content', '')
                    
                    # 檢查是否有 subDefinitions
                    sub_definitions = defn.get('subDefinitions', [])
                    
                    definition_list.append({
                        'seq': seq,
                        'nodeType': node_type,
                        'title': title,
                        'content': content,
                        'hasSubDefs': len(sub_definitions) > 0,
                        'subCount': len(sub_definitions)
                    })
                
                # 模擬 GetVersion("Current") 的結果
                print(f"成功載入 '{version}' 版本")
                print(f"轉換後定義數量: {len(definition_list)}")
                
                # 檢查非空定義
                non_empty_defs = [d for d in definition_list if d['content'].strip() or d['hasSubDefs']]
                print(f"有內容的定義數量: {len(non_empty_defs)}")
                
                # 模擬渲染過程
                print("渲染預覽:")
                for i, defn in enumerate(definition_list[:5]):
                    status = "✅有內容" if (defn['content'].strip() or defn['hasSubDefs']) else "❌空白"
                    print(f"  {defn['seq']}: {defn['title']} - {status}")
                    if defn['hasSubDefs']:
                        print(f"      包含 {defn['subCount']} 個子定義")
                
            except Exception as e:
                print(f"❌ 載入失敗: {e}")
        else:
            print("❌ 檔案不存在")

if __name__ == "__main__":
    simulate_loadfromjson()