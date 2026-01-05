"""
資料庫連接測試 - 手動輸入連接資訊
"""

import sys
import os

sys.path.insert(0, os.path.dirname(__file__))

from db_service import DatabaseConnection, DatabaseConfig, ReportDataService


def test_with_custom_config():
    """使用自訂配置測試"""
    print("=" * 60)
    print("  資料庫連接測試 - 手動輸入")
    print("=" * 60)
    print()
    
    # 讓使用者輸入連接資訊
    print("請輸入資料庫連接資訊:")
    server = input("Server (預設: 140.125.243.100): ") or "140.125.243.100"
    database = input("Database (預設: IP_114_PRODUCTION): ") or "IP_114_PRODUCTION"
    username = input("Username: ")
    password = input("Password: ")
    
    print()
    
    # 建立配置
    config = DatabaseConfig(
        server=server,
        database=database,
        username=username,
        password=password
    )
    
    try:
        with DatabaseConnection(config) as db:
            print("\n測試查詢 StatStudent 報表資訊...\n")
            
            service = ReportDataService(db)
            
            # 取得完整報表資訊
            info = service.get_report_info("StatStudent")
            
            print(f"📋 報表 ID: {info['report_id']}")
            print(f"📋 報表名稱: {info['report_name']}")
            
            print(f"\n📊 表頭欄位 (共 {len(info['headers'])} 個):")
            for i, header in enumerate(info['headers'], 1):
                print(f"  {i:2d}. {header}")
            
            print(f"\n🔤 欄位名稱 (共 {len(info['columns'])} 個):")
            for i, column in enumerate(info['columns'], 1):
                print(f"  {i:2d}. {column}")
            
            print("\n✅ 測試完成！")
            
            # 儲存配置供後續使用
            save = input("\n是否儲存此連接配置? (y/n): ")
            if save.lower() == 'y':
                config_file = "db_config.txt"
                with open(config_file, 'w') as f:
                    f.write(f"server={server}\n")
                    f.write(f"database={database}\n")
                    f.write(f"username={username}\n")
                    f.write(f"password={password}\n")
                print(f"✅ 配置已儲存到 {config_file}")
                print("⚠️  注意: 請勿將此檔案提交到版本控制系統")
            
    except Exception as e:
        print(f"\n❌ 測試失敗: {e}")
        import traceback
        traceback.print_exc()


if __name__ == "__main__":
    test_with_custom_config()
