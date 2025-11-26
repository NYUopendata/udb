"""
修復財務報表的設立別欄位

問題：AccountingPrivate* 和 AccountingPublic* 系列報表的設立別使用了錯誤的參數
修正：
- AccountingPrivate* → 係指【私立】大專校院等分類。
- AccountingPublic* → 係指【國立】大專校院等分類。
- 其他報表 → 係指【公立、私立】大專校院等分類。

執行：python 修復財務報表設立別.py [113|114|all]
"""

import json
from pathlib import Path
from typing import Dict, Any, Optional
import sys

# JSON 檔案根目錄
JSON_ROOT_DIR = r'c:\code\udb\slnOpenInfo\Static\udata\json'

# 設立別文字定義
BUILD_TYPE_DESCRIPTIONS = {
    'public': '係指【國立】大專校院等分類。',
    'private': '係指【私立】大專校院等分類。',
    'all': '係指【公立、私立】大專校院等分類。'
}


def get_correct_build_type_description(report_id: str) -> str:
    """根據 report_id 判斷正確的設立別描述"""
    if report_id.startswith('AccountingPrivate'):
        return BUILD_TYPE_DESCRIPTIONS['private']
    elif report_id.startswith('AccountingPublic'):
        return BUILD_TYPE_DESCRIPTIONS['public']
    else:
        return BUILD_TYPE_DESCRIPTIONS['all']


def update_definition_build_type(definition: Dict[str, Any], report_id: str, updates: Dict[str, int]) -> Dict[str, Any]:
    """
    遞歸更新 definition 中設立別的 content
    
    規則：
    - 找到 title="設立別：" 的節點
    - 根據 report_id 設定正確的 content
    - 遞歸處理 children
    """
    title = definition.get('title', '')
    
    if title == '設立別：':
        correct_content = get_correct_build_type_description(report_id)
        current_content = definition.get('content', '')
        
        if current_content != correct_content:
            old_type = 'unknown'
            if '【私立】' in current_content:
                old_type = 'private'
            elif '【國立】' in current_content or '【公立】' in current_content:
                old_type = 'public/all'
            elif '【公立、私立】' in current_content:
                old_type = 'all'
            
            definition['content'] = correct_content
            
            new_type = 'private' if '【私立】' in correct_content else ('public' if '【國立】' in correct_content else 'all')
            updates[f'{old_type} → {new_type}'] = updates.get(f'{old_type} → {new_type}', 0) + 1
    
    # 遞歸處理 children
    if 'children' in definition and isinstance(definition['children'], list):
        for child in definition['children']:
            update_definition_build_type(child, report_id, updates)
    
    return definition


def update_json_file(json_path: Path) -> Dict[str, Any]:
    """更新單個 JSON 檔案"""
    try:
        # 讀取 JSON
        with open(json_path, 'r', encoding='utf-8-sig') as f:
            data = json.load(f)
        
        report_id = data.get('report_id', '')
        if not report_id:
            return {'status': 'skip', 'reason': 'no report_id'}
        
        # 統計更新數量
        updates = {}
        
        # 更新所有 definitions
        if 'definitions' in data and isinstance(data['definitions'], list):
            for definition in data['definitions']:
                update_definition_build_type(definition, report_id, updates)
        
        # 如果有更新，寫回檔案
        if updates:
            with open(json_path, 'w', encoding='utf-8') as f:
                json.dump(data, f, ensure_ascii=False, indent=4)
            
            return {
                'status': 'updated',
                'report_id': report_id,
                'updates': updates
            }
        else:
            return {
                'status': 'no_change',
                'report_id': report_id
            }
    
    except Exception as e:
        return {
            'status': 'error',
            'error': str(e)
        }


def main():
    """主程式"""
    print("=" * 60)
    print("修復財務報表的設立別欄位")
    print("=" * 60)
    print()
    
    # 解析命令列參數
    year = 'all'
    if len(sys.argv) > 1:
        year = sys.argv[1].lower()
        if year not in ['113', '114', 'all']:
            print(f"❌ 無效的年度參數: {year}")
            print("用法: python 修復財務報表設立別.py [113|114|all]")
            return
    
    # 確定要處理的目錄
    json_root = Path(JSON_ROOT_DIR)
    if not json_root.exists():
        print(f"❌ 目錄不存在: {JSON_ROOT_DIR}")
        return
    
    if year == 'all':
        target_dirs = [json_root / '113', json_root / '114']
    else:
        target_dirs = [json_root / year]
    
    print("📋 修復規則：")
    print("  • AccountingPrivate* → 係指【私立】大專校院等分類。")
    print("  • AccountingPublic* → 係指【國立】大專校院等分類。")
    print("  • 其他報表 → 係指【公立、私立】大專校院等分類。")
    print()
    
    # 收集財務類 JSON 檔案
    all_json_files = []
    for target_dir in target_dirs:
        finance_dir = target_dir / '財務類'
        if finance_dir.exists():
            all_json_files.extend(finance_dir.glob("*.json"))
    
    if not all_json_files:
        print("⚠️  未找到任何財務類 JSON 檔案")
        return
    
    print(f"📁 找到 {len(all_json_files)} 個財務類 JSON 檔案")
    print()
    
    # 處理每個檔案
    print("📝 開始修復...")
    print()
    
    updated_count = 0
    no_change_count = 0
    skip_count = 0
    error_count = 0
    
    # 統計各類型修復
    total_updates = {}
    
    for json_file in sorted(all_json_files):
        result = update_json_file(json_file)
        
        if result['status'] == 'updated':
            updated_count += 1
            report_id = result['report_id']
            updates = result['updates']
            
            print(f"  ✅ {json_file.name}")
            print(f"     report_id: {report_id}")
            for change, count in updates.items():
                print(f"     {change}: {count} 次")
                total_updates[change] = total_updates.get(change, 0) + count
        
        elif result['status'] == 'no_change':
            no_change_count += 1
            if json_file.name.startswith('Accounting'):
                report_id = result.get('report_id', '')
                # 只顯示 Private/Public 開頭的沒變更檔案（這些應該都要檢查）
                if report_id.startswith('AccountingPrivate') or report_id.startswith('AccountingPublic'):
                    print(f"  ℹ️  {json_file.name} - 已經是正確值")
        
        elif result['status'] == 'skip':
            skip_count += 1
        
        else:  # error
            error_count += 1
            print(f"  ❌ {json_file.name} - 錯誤: {result['error']}")
    
    # 顯示結果摘要
    print()
    print("=" * 60)
    print("📊 執行結果摘要")
    print("=" * 60)
    print(f"總檔案數: {len(all_json_files)}")
    print(f"✅ 已修復: {updated_count}")
    print(f"ℹ️  無需修復: {no_change_count}")
    print(f"⚠️  跳過: {skip_count}")
    print(f"❌ 處理失敗: {error_count}")
    print()
    
    if total_updates:
        print("📊 修復統計：")
        for change, count in total_updates.items():
            print(f"  • {change}: {count} 次")
        print()
    
    if updated_count > 0:
        print("✨ 設立別欄位已修復完成！")
        print()
        print("建議後續步驟：")
        print("1. 使用 git diff 檢查變更內容")
        print("2. 確認 AccountingPrivate* 使用【私立】")
        print("3. 確認 AccountingPublic* 使用【國立】")
        print("4. 提交變更到 Git")


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        print("\n\n⚠️  使用者中斷程式")
    except Exception as e:
        print(f"\n\n❌ 程式執行錯誤: {e}")
        import traceback
        traceback.print_exc()
