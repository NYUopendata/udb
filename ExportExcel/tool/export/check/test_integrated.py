"""
整合測試 - 從資料庫取得表頭 + JSON 統計說明生成 Excel
"""

import sys
import os

sys.path.insert(0, os.path.dirname(__file__))

from db_service import DatabaseConnection, DatabaseConfig, ReportDataService
from excel_generator import ExcelGenerator, DefinitionLoader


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


def test_integrated_report(report_id: str = "StatStudent"):
    """
    整合測試：從資料庫取得表頭 + JSON 定義生成報表
    
    Args:
        report_id: 報表 ID
    """
    print("=" * 70)
    print(f"  整合測試 - {report_id} 報表生成")
    print("=" * 70)
    print()
    
    # 1. 載入資料庫配置
    print("📋 步驟 1: 載入資料庫配置...")
    config = load_db_config()
    if not config:
        return
    print("✅ 配置載入成功\n")
    
    # 2. 連接資料庫並取得表頭
    print("📋 步驟 2: 從資料庫取得報表資訊...")
    try:
        with DatabaseConnection(config) as db:
            service = ReportDataService(db)
            
            # 取得報表資訊
            report_info = service.get_report_info(report_id)
            
            print(f"   報表 ID: {report_info['report_id']}")
            print(f"   報表名稱: {report_info['report_name']}")
            print(f"   表頭數量: {len(report_info['headers'])} 個")
            print(f"   欄位數量: {len(report_info['columns'])} 個")
            
            # 顯示表頭
            print(f"\n   📊 表頭欄位:")
            for i, header in enumerate(report_info['headers'][:5], 1):
                print(f"      {i}. {header}")
            if len(report_info['headers']) > 5:
                print(f"      ... 還有 {len(report_info['headers']) - 5} 個")
            
            print("✅ 資料庫查詢成功\n")
            
    except Exception as e:
        print(f"❌ 資料庫查詢失敗: {e}")
        return
    
    # 3. 載入 JSON 統計定義
    print("📋 步驟 3: 從 JSON 載入統計定義...")
    
    # 根據 report_id 判斷類別
    category_map = {
        'StatStudent': '學生類',
        'StatGraduateStudent': '學生類',
        'StatUniversityStudent': '學生類',
        'StatLibary': '校務類',
        'StatTeacher': '教職類',
        # 可以繼續添加其他報表的對應關係
    }
    
    category = category_map.get(report_id, '學生類')
    
    try:
        json_path = DefinitionLoader.get_json_path(
            report_name=report_id,
            category=category,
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
        return
    
    # 4. 生成 Excel 報表
    print("📋 步驟 4: 生成 Excel 報表...")
    
    try:
        # 準備表頭（第一個元素是報表名稱，後續是中文欄位名稱）
        headers = [report_info['report_name']] + report_info['headers']
        
        # columns 是資料庫欄位名稱，用於對應 data 的 key
        columns = report_info['columns']
        
        # 建立範例資料（使用 columns 作為 key）
        sample_data = []
        if len(columns) > 0:
            # 第一筆範例資料
            sample_row = {}
            for i, col in enumerate(columns):
                # 根據欄位位置給予不同的範例值
                if i == 0:
                    sample_row[col] = "106"  # 學年度
                elif i == 1:
                    sample_row[col] = "公立"  # 設立別
                elif i == 2:
                    sample_row[col] = "一般大學"  # 學校類別
                elif i == 3:
                    sample_row[col] = "0001"  # 學校統計處代碼
                elif i == 4:
                    sample_row[col] = "國立政治大學"  # 學校名稱
                elif i == 5:
                    sample_row[col] = "01111001"  # 系所代碼
                elif i == 6:
                    sample_row[col] = "教育學系"  # 系所名稱
                elif i == 7:
                    sample_row[col] = "學士班(日間部)"  # 學制班別
                elif i == 8:
                    sample_row[col] = "239"  # 在學學生人數
                elif i == 9:
                    sample_row[col] = "69"  # 在學男生人數
                elif i == 10:
                    sample_row[col] = "170"  # 在學女生人數
                else:
                    sample_row[col] = f"範例{i+1}"
            sample_data.append(sample_row)
        
        print(f"   準備了 {len(sample_data)} 筆範例資料")
        
        # 生成 Excel
        generator = ExcelGenerator(report_info['report_name'])
        wb = generator.generate_excel(
            data=sample_data,
            headers=headers,
            columns=columns,
            definitions=definitions,
            file_type="xlsx",
            money_unit=""
        )
        
        # 儲存
        output_path = f"output/{report_id}_integrated_test.xlsx"
        generator.save(output_path)
        
        print("✅ Excel 生成成功\n")
        
    except Exception as e:
        print(f"❌ Excel 生成失敗: {e}")
        import traceback
        traceback.print_exc()
        return
    
    # 5. 顯示結果摘要
    print("=" * 70)
    print("  生成結果摘要")
    print("=" * 70)
    print()
    print(f"📋 報表名稱: {report_info['report_name']}")
    print(f"📊 表頭欄位: {len(report_info['headers'])} 個")
    print(f"📝 統計說明: {len(definitions)} 條")
    print(f"📦 範例資料: {len(sample_data)} 筆")
    print(f"📁 輸出檔案: {os.path.abspath(output_path)}")
    print()
    print("💡 請開啟 Excel 檔案檢查:")
    print("   1. 報表標題是否正確")
    print("   2. 表頭欄位是否完整且順序正確")
    print("   3. 範例資料是否正確顯示")
    print("   4. 統計說明區域是否完整顯示")
    print()


def main():
    """主程式"""
    import sys
    
    # 可以從命令行參數指定報表 ID
    report_id = sys.argv[1] if len(sys.argv) > 1 else "StatStudent"
    
    test_integrated_report(report_id)


if __name__ == "__main__":
    main()
