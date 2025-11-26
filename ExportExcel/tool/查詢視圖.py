"""
查詢資料庫中的視圖清單
"""

import sys
import os

sys.path.insert(0, os.path.dirname(__file__))

from db_service import DatabaseConnection, DatabaseConfig


def load_db_config():
    """載入資料庫配置"""
    config_file = "db_config.txt"
    
    if not os.path.exists(config_file):
        print(f"❌ 找不到配置檔案: {config_file}")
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


def list_views(search_pattern: str = ""):
    """列出資料庫中的視圖和資料表"""
    config = load_db_config()
    if not config:
        return
    
    try:
        with DatabaseConnection(config) as db:
            # 查詢視圖
            query_views = """
            SELECT 
                'VIEW' as TYPE,
                TABLE_SCHEMA,
                TABLE_NAME
            FROM INFORMATION_SCHEMA.VIEWS
            WHERE TABLE_NAME LIKE ?
            """
            
            # 查詢資料表
            query_tables = """
            SELECT 
                'TABLE' as TYPE,
                TABLE_SCHEMA,
                TABLE_NAME
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_TYPE = 'BASE TABLE'
            AND TABLE_NAME LIKE ?
            """
            
            pattern = f"%{search_pattern}%" if search_pattern else "%"
            
            # 查詢視圖
            db.cursor.execute(query_views, pattern)
            views = []
            columns = [column[0] for column in db.cursor.description]
            
            for row in db.cursor.fetchall():
                row_dict = {}
                for i, column in enumerate(columns):
                    row_dict[column] = row[i]
                views.append(row_dict)
            
            # 查詢資料表
            db.cursor.execute(query_tables, pattern)
            tables = []
            
            for row in db.cursor.fetchall():
                row_dict = {}
                for i, column in enumerate(columns):
                    row_dict[column] = row[i]
                tables.append(row_dict)
            
            print(f"\n找到 {len(views)} 個視圖, {len(tables)} 個資料表")
            print("=" * 80)
            
            if views:
                print("\n📊 視圖:")
                for result in views:
                    schema = result['TABLE_SCHEMA']
                    name = result['TABLE_NAME']
                    print(f"   {schema}.{name}")
            
            if tables:
                print("\n📋 資料表:")
                for result in tables[:20]:  # 只顯示前 20 個
                    schema = result['TABLE_SCHEMA']
                    name = result['TABLE_NAME']
                    print(f"   {schema}.{name}")
                
                if len(tables) > 20:
                    print(f"   ... 還有 {len(tables) - 20} 個資料表")
            
            return views + tables
            
    except Exception as e:
        print(f"❌ 查詢失敗: {e}")
        import traceback
        traceback.print_exc()


def main():
    import sys
    
    if len(sys.argv) > 1:
        search_pattern = sys.argv[1]
        print(f"搜尋包含 '{search_pattern}' 的視圖...")
    else:
        search_pattern = "STAT"
        print(f"搜尋包含 'STAT' 的視圖...")
    
    list_views(search_pattern)


if __name__ == "__main__":
    main()
