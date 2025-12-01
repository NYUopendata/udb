"""
資料庫連接模組
用於連接 SQL Server 並查詢報表相關資料
"""

import pyodbc
from typing import List, Dict, Any, Optional
from dataclasses import dataclass


@dataclass
class DatabaseConfig:
    """資料庫連接配置"""
    server: str = "140.125.243.100"
    database: str = "IP_114_PRODUCTION"
    username: str = "loyc"
    password: str = "qwer^YHN"
    driver: str = "{ODBC Driver 17 for SQL Server}"


class DatabaseConnection:
    """資料庫連接管理"""
    
    def __init__(self, config: Optional[DatabaseConfig] = None):
        """
        初始化資料庫連接
        
        Args:
            config: 資料庫配置（可選，使用預設配置）
        """
        self.config = config or DatabaseConfig()
        self.connection = None
        self.cursor = None
    
    def connect(self):
        """建立資料庫連接"""
        try:
            connection_string = (
                f"DRIVER={self.config.driver};"
                f"SERVER={self.config.server};"
                f"DATABASE={self.config.database};"
                f"UID={self.config.username};"
                f"PWD={self.config.password}"
            )
            
            self.connection = pyodbc.connect(connection_string)
            self.cursor = self.connection.cursor()
            print(f"✅ 成功連接到資料庫: {self.config.database}")
            return True
            
        except pyodbc.Error as e:
            print(f"❌ 資料庫連接失敗: {e}")
            return False
    
    def close(self):
        """關閉資料庫連接"""
        if self.cursor:
            self.cursor.close()
        if self.connection:
            self.connection.close()
            print("✅ 資料庫連接已關閉")
    
    def execute_query(self, query: str, params: Optional[tuple] = None) -> List[Dict[str, Any]]:
        """
        執行查詢並返回結果
        
        Args:
            query: SQL 查詢語句
            params: 查詢參數（可選）
            
        Returns:
            查詢結果列表（字典格式）
        """
        if not self.cursor:
            raise Exception("尚未建立資料庫連接")
        
        try:
            if params:
                self.cursor.execute(query, params)
            else:
                self.cursor.execute(query)
            
            # 取得欄位名稱
            columns = [column[0] for column in self.cursor.description]
            
            # 轉換為字典列表
            results = []
            for row in self.cursor.fetchall():
                results.append(dict(zip(columns, row)))
            
            return results
            
        except pyodbc.Error as e:
            print(f"❌ 查詢執行失敗: {e}")
            raise
    
    def __enter__(self):
        """支援 with 語句"""
        self.connect()
        return self
    
    def __exit__(self, exc_type, exc_val, exc_tb):
        """支援 with 語句"""
        self.close()


class ReportDataService:
    """報表資料服務"""
    
    def __init__(self, db_connection: DatabaseConnection):
        """
        初始化報表資料服務
        
        Args:
            db_connection: 資料庫連接物件
        """
        self.db = db_connection
    
    def get_sheet_headers(self, report_id: str, status: str = "NOW") -> List[str]:
        """
        取得報表表頭欄位
        
        Args:
            report_id: 報表 ID (例如: StatStudent)
            status: 狀態 (NOW/NEXT)
            
        Returns:
            表頭欄位列表（依 SHEET_SEQ 排序）
        """
        query = """
        SELECT SHEET_HEADER, SHEET_SEQ
        FROM [dbo].[SBR_REPORT_DISPLAY_FORM]
        WHERE REPORT_ID = ?
          AND STATUS = ?
          AND ACTIVE = 'Y'
        ORDER BY SHEET_SEQ
        """
        
        results = self.db.execute_query(query, (report_id, status))
        
        # 只返回 SHEET_HEADER 欄位
        headers = [row['SHEET_HEADER'] for row in results]
        
        return headers
    
    def get_sheet_columns(self, report_id: str, status: str = "NOW") -> List[str]:
        """
        取得報表欄位名稱
        
        Args:
            report_id: 報表 ID
            status: 狀態 (NOW/NEXT)
            
        Returns:
            欄位名稱列表（依 SHEET_SEQ 排序）
        """
        query = """
        SELECT SHEET_COLUMN, SHEET_SEQ
        FROM [dbo].[SBR_REPORT_DISPLAY_FORM]
        WHERE REPORT_ID = ?
          AND STATUS = ?
          AND ACTIVE = 'Y'
        ORDER BY SHEET_SEQ
        """
        
        results = self.db.execute_query(query, (report_id, status))
        
        # 只返回 SHEET_COLUMN 欄位
        columns = [row['SHEET_COLUMN'] for row in results]
        
        return columns
    
    def get_report_name(self, report_id: str) -> str:
        """
        取得報表名稱
        
        Args:
            report_id: 報表 ID
            
        Returns:
            報表名稱
        """
        query = """
        SELECT TOP 1 REPORT_NAME
        FROM [dbo].[SBR_REPORT_DISPLAY]
        WHERE REPORT_ID = ?
        """
        
        results = self.db.execute_query(query, (report_id,))
        
        if results:
            return results[0]['REPORT_NAME']
        else:
            return report_id
    
    def get_report_info(self, report_id: str, status: str = "NOW") -> Dict[str, Any]:
        """
        取得報表完整資訊
        
        Args:
            report_id: 報表 ID
            status: 狀態 (NOW/NEXT)
            
        Returns:
            報表資訊字典，包含：
            - report_name: 報表名稱
            - headers: 表頭列表
            - columns: 欄位列表
        """
        return {
            'report_id': report_id,
            'report_name': self.get_report_name(report_id),
            'headers': self.get_sheet_headers(report_id, status),
            'columns': self.get_sheet_columns(report_id, status)
        }


def test_connection():
    """測試資料庫連接"""
    print("=" * 60)
    print("  資料庫連接測試")
    print("=" * 60)
    print()
    
    try:
        with DatabaseConnection() as db:
            print("\n測試查詢 StatStudent 報表資訊...\n")
            
            service = ReportDataService(db)
            
            # 取得報表名稱
            report_name = service.get_report_name("StatStudent")
            print(f"📋 報表名稱: {report_name}")
            
            # 取得表頭
            headers = service.get_sheet_headers("StatStudent")
            print(f"\n📊 表頭欄位 (共 {len(headers)} 個):")
            for i, header in enumerate(headers, 1):
                print(f"  {i:2d}. {header}")
            
            # 取得欄位
            columns = service.get_sheet_columns("StatStudent")
            print(f"\n🔤 欄位名稱 (共 {len(columns)} 個):")
            for i, column in enumerate(columns, 1):
                print(f"  {i:2d}. {column}")
            
            print("\n✅ 測試完成！")
            
    except Exception as e:
        print(f"\n❌ 測試失敗: {e}")
        import traceback
        traceback.print_exc()


if __name__ == "__main__":
    test_connection()
