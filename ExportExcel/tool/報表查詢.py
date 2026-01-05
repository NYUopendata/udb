"""
報表資料查詢與生成工具
從資料庫查詢實際資料並生成 Excel 報表
"""

import sys
import os

sys.path.insert(0, os.path.dirname(__file__))

from db_service import DatabaseConnection, DatabaseConfig, ReportDataService
from excel_generator import ExcelGenerator, DefinitionLoader
from 報表清單 import ReportRegistry


def load_db_config():
    """載入資料庫配置"""
    config_file = "db_config.txt"
    
    if not os.path.exists(config_file):
        print(f"❌ 找不到配置檔案: {config_file}")
        print("   請先執行 test_db_connection.py 建立配置")
        return None
    
    config_dict = {}
    with open(config_file, 'r') as f:
        for line in f:
            line = line.strip()
            if '=' in line:
                key, value = line.split('=', 1)
                config_dict[key] = value
    
    return DatabaseConfig(
        server=config_dict.get('server', ''),
        database=config_dict.get('database', ''),
        username=config_dict.get('username', ''),
        password=config_dict.get('password', '')
    )


def query_report_data(db_connection, db_view: str, limit: int = 100):
    """
    查詢報表資料
    
    Args:
        db_connection: 資料庫連接
        db_view: 視圖名稱
        limit: 最大筆數
        
    Returns:
        資料列表
    """
    query = f"""
    SELECT TOP {limit} *
    FROM {db_view}
    WHERE ACTIVE = 'Y'
    ORDER BY SORTING_CODE
    """
    
    results = db_connection.execute_query(query)
    return results


def generate_report_from_db(report_id: str, limit: int = 100, output_dir: str = "output"):
    """
    從資料庫查詢資料並生成報表
    
    Args:
        report_id: 報表 ID
        limit: 查詢資料筆數限制
        output_dir: 輸出目錄
    """
    print("=" * 80)
    print(f"  報表生成工具 - {report_id}")
    print("=" * 80)
    print()
    
    # 1. 載入報表清單
    print("📋 步驟 1: 載入報表清單...")
    registry = ReportRegistry()
    mapping = registry.get(report_id)
    
    if not mapping:
        print(f"❌ 找不到報表: {report_id}")
        print("   請先執行: python 報表清單.py list")
        return
    
    print(f"   報表 ID: {mapping.report_id}")
    print(f"   類別: {mapping.category}")
    print(f"   視圖: {mapping.db_view}")
    print(f"   ViewModel: {mapping.view_model}")
    print("✅ 報表清單載入成功\n")
    
    # 2. 載入資料庫配置
    print("📋 步驟 2: 載入資料庫配置...")
    config = load_db_config()
    if not config:
        return
    print("✅ 配置載入成功\n")
    
    # 3. 連接資料庫並取得報表資訊
    print("📋 步驟 3: 從資料庫取得報表資訊...")
    try:
        with DatabaseConnection(config) as db:
            service = ReportDataService(db)
            
            # 取得報表資訊（表頭）
            report_info = service.get_report_info(report_id)
            
            print(f"   報表名稱: {report_info['report_name']}")
            print(f"   表頭數量: {len(report_info['headers'])} 個")
            print(f"   欄位數量: {len(report_info['columns'])} 個")
            
            # 查詢實際資料
            print(f"\n   正在查詢資料 (TOP {limit})...")
            data = query_report_data(db, mapping.db_view, limit)
            
            print(f"   查詢到 {len(data)} 筆資料")
            
            if len(data) > 0:
                # 顯示資料範例（第一筆）
                print(f"\n   📊 資料範例（第一筆）:")
                first_row = data[0]
                for i, col in enumerate(report_info['columns'][:5], 1):
                    value = first_row.get(col, "")
                    print(f"      {report_info['headers'][i-1]}: {value}")
                if len(report_info['columns']) > 5:
                    print(f"      ... 還有 {len(report_info['columns']) - 5} 個欄位")
            
            print("✅ 資料查詢成功\n")
            
    except Exception as e:
        print(f"❌ 資料庫查詢失敗: {e}")
        import traceback
        traceback.print_exc()
        return
    
    # 4. 載入 JSON 統計定義
    print("📋 步驟 4: 從 JSON 載入統計定義...")
    try:
        json_path = DefinitionLoader.get_json_path(
            report_name=report_id,
            category=mapping.category,
            academic_year="113"
        )
        
        if not os.path.exists(json_path):
            print(f"   ⚠️  JSON 檔案不存在: {json_path}")
            print("   將使用預設統計說明")
            definitions = [
                "統計說明",
                "一、資料來源：本資料由系統自動產生。"
            ]
        else:
            definitions = DefinitionLoader.load_from_json(json_path)
            print(f"   JSON 路徑: {json_path}")
            print(f"   統計說明: {len(definitions)} 條")
        
        print("✅ JSON 載入成功\n")
        
    except Exception as e:
        print(f"❌ JSON 載入失敗: {e}")
        definitions = [
            "統計說明",
            "一、資料來源：本資料由系統自動產生。"
        ]
    
    # 5. 生成 Excel 報表
    print("📋 步驟 5: 生成 Excel 報表...")
    
    try:
        # 準備表頭
        headers = [report_info['report_name']] + report_info['headers']
        columns = report_info['columns']
        
        # 生成 Excel
        generator = ExcelGenerator(report_info['report_name'])
        wb = generator.generate_excel(
            data=data,
            headers=headers,
            columns=columns,
            definitions=definitions,
            file_type="xlsx",
            money_unit=""
        )
        
        # 儲存
        os.makedirs(output_dir, exist_ok=True)
        output_path = os.path.join(output_dir, f"{report_id}_report.xlsx")
        generator.save(output_path)
        
        print("✅ Excel 生成成功\n")
        
    except Exception as e:
        print(f"❌ Excel 生成失敗: {e}")
        import traceback
        traceback.print_exc()
        return
    
    # 6. 顯示結果摘要
    print("=" * 80)
    print("  生成結果摘要")
    print("=" * 80)
    print()
    print(f"📋 報表名稱: {report_info['report_name']}")
    print(f"📊 表頭欄位: {len(report_info['headers'])} 個")
    print(f"📦 資料筆數: {len(data)} 筆")
    print(f"📝 統計說明: {len(definitions)} 條")
    print(f"📁 輸出檔案: {os.path.abspath(output_path)}")
    print()


def main():
    """主程式"""
    import sys
    
    if len(sys.argv) < 2:
        print("使用方式:")
        print("  python 報表查詢.py [報表ID] [筆數]")
        print()
        print("範例:")
        print("  python 報表查詢.py StatStudent          # 查詢 StatStudent (預設 100 筆)")
        print("  python 報表查詢.py StatStudent 500      # 查詢 StatStudent (500 筆)")
        print("  python 報表查詢.py StatTeacher          # 查詢 StatTeacher")
        print()
        print("可用報表:")
        registry = ReportRegistry()
        registry.list_all()
        return
    
    report_id = sys.argv[1]
    limit = int(sys.argv[2]) if len(sys.argv) > 2 else 100
    
    generate_report_from_db(report_id, limit)


if __name__ == "__main__":
    main()
