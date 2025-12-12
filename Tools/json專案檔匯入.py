import os
import xml.etree.ElementTree as ET
from pathlib import Path

# 設定路徑
project_file = r"c:\code\udb\slnOpenInfo\OpenInfo.csproj"
json_base_dir = r"c:\code\udb\slnOpenInfo\Static\udata\json"

def get_all_json_files():
    """取得所有 JSON 檔案的相對路徑"""
    json_files = []
    for root, dirs, files in os.walk(json_base_dir):
        for file in files:
            if file.endswith('.json'):
                full_path = os.path.join(root, file)
                # 轉換為相對於專案檔的路徑
                rel_path = os.path.relpath(full_path, os.path.dirname(project_file))
                json_files.append(rel_path)
    return sorted(json_files)

def get_json_files_in_project(tree):
    """從專案檔中取得已存在的 JSON 檔案路徑"""
    root = tree.getroot()
    namespace = {'ns': 'http://schemas.microsoft.com/developer/msbuild/2003'}
    
    existing_json = set()
    for content in root.findall('.//ns:Content', namespace):
        include = content.get('Include')
        if include and 'Static\\udata\\json' in include and include.endswith('.json'):
            existing_json.add(include)
    
    return existing_json

def find_insert_position(root, namespace):
    """找到插入 JSON Content 項目的位置（在現有 JSON 項目之後）"""
    # 找到最後一個包含 Static\udata\json 的 Content 元素
    last_json_content = None
    for item_group in root.findall('.//ns:ItemGroup', namespace):
        for content in item_group.findall('ns:Content', namespace):
            include = content.get('Include')
            if include and 'Static\\udata\\json' in include:
                last_json_content = (item_group, content)
    
    return last_json_content

def add_json_to_project(tree, json_files_to_add):
    """將缺少的 JSON 檔案加入專案檔"""
    if not json_files_to_add:
        print("所有 JSON 檔案都已在專案檔中")
        return False
    
    root = tree.getroot()
    namespace = {'ns': 'http://schemas.microsoft.com/developer/msbuild/2003'}
    
    # 找到插入位置
    insert_info = find_insert_position(root, namespace)
    
    if insert_info:
        item_group, last_element = insert_info
        
        # 在最後一個 JSON Content 元素之後插入新的元素
        index = list(item_group).index(last_element) + 1
        
        for json_file in sorted(json_files_to_add):
            # 創建新的 Content 元素
            new_content = ET.Element('Content')
            new_content.set('Include', json_file)
            
            # 插入到 ItemGroup 中
            item_group.insert(index, new_content)
            index += 1
            
            print(f"已新增: {json_file}")
    else:
        # 如果找不到現有的 JSON 項目，創建新的 ItemGroup
        new_item_group = ET.SubElement(root, 'ItemGroup')
        for json_file in sorted(json_files_to_add):
            new_content = ET.SubElement(new_item_group, 'Content')
            new_content.set('Include', json_file)
            print(f"已新增: {json_file}")
    
    return True

def format_xml_indent(elem, level=0):
    """格式化 XML 縮排"""
    indent = "\n" + "  " * level
    if len(elem):
        if not elem.text or not elem.text.strip():
            elem.text = indent + "  "
        if not elem.tail or not elem.tail.strip():
            elem.tail = indent
        for child in elem:
            format_xml_indent(child, level + 1)
        if not child.tail or not child.tail.strip():
            child.tail = indent
    else:
        if level and (not elem.tail or not elem.tail.strip()):
            elem.tail = indent

def main():
    print("=== JSON 專案檔匯入工具 ===\n")
    
    # 檢查檔案是否存在
    if not os.path.exists(project_file):
        print(f"錯誤: 找不到專案檔 {project_file}")
        return
    
    if not os.path.exists(json_base_dir):
        print(f"錯誤: 找不到 JSON 目錄 {json_base_dir}")
        return
    
    # 取得所有 JSON 檔案
    print("正在掃描 JSON 檔案...")
    all_json_files = get_all_json_files()
    print(f"找到 {len(all_json_files)} 個 JSON 檔案\n")
    
    # 讀取專案檔
    print("正在讀取專案檔...")
    ET.register_namespace('', 'http://schemas.microsoft.com/developer/msbuild/2003')
    tree = ET.parse(project_file)
    
    # 取得專案檔中已存在的 JSON 檔案
    existing_json = get_json_files_in_project(tree)
    print(f"專案檔中已有 {len(existing_json)} 個 JSON 檔案\n")
    
    # 找出缺少的 JSON 檔案
    missing_json = set(all_json_files) - existing_json
    
    if missing_json:
        print(f"發現 {len(missing_json)} 個缺少的 JSON 檔案:\n")
        for json_file in sorted(missing_json):
            print(f"  - {json_file}")
        
        print("\n正在將缺少的檔案加入專案檔...")
        
        # 加入缺少的檔案
        if add_json_to_project(tree, missing_json):
            # 格式化 XML
            format_xml_indent(tree.getroot())
            
            # 備份原專案檔
            backup_file = project_file + ".backup"
            import shutil
            shutil.copy2(project_file, backup_file)
            print(f"\n已建立備份: {backup_file}")
            
            # 儲存修改後的專案檔
            tree.write(project_file, encoding='utf-8', xml_declaration=True)
            print(f"已更新專案檔: {project_file}")
            print(f"\n完成！共新增 {len(missing_json)} 個 JSON 檔案")
    else:
        print("所有 JSON 檔案都已在專案檔中，無需更新")
    
    # 檢查是否有專案檔中存在但實際不存在的 JSON 檔案
    print("\n正在檢查是否有無效的 JSON 參考...")
    all_json_files_set = set(all_json_files)
    invalid_json = existing_json - all_json_files_set
    
    if invalid_json:
        print(f"\n警告: 發現 {len(invalid_json)} 個專案檔中參考但不存在的 JSON 檔案:")
        for json_file in sorted(invalid_json):
            print(f"  - {json_file}")
    else:
        print("沒有無效的 JSON 參考")

if __name__ == "__main__":
    main()
