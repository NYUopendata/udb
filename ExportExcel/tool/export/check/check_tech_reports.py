#!/usr/bin/env python3
"""
檢查技專相關的報表定義
"""

import sys
import os
sys.path.insert(0, os.path.dirname(__file__))

from evaluation import load_config, load_ip_db_config
from db_service import DatabaseConnection

def main():
    app_config = load_config()
    ip_config = load_ip_db_config(app_config)

    with DatabaseConnection(ip_config) as db:
        # 查詢所有技專相關的 REPORT_ID
        query1 = """
        SELECT DISTINCT REPORT_ID 
        FROM [dbo].[SBR_REPORT_DISPLAY_FORM] 
        WHERE REPORT_ID LIKE '%Tech%' OR REPORT_ID LIKE '%TVEDB%'
        ORDER BY REPORT_ID
        """
        
        results = db.execute_query(query1)
        
        print('=== 技專相關的 REPORT_ID ===')
        if results:
            for row in results:
                print(f'  {row["REPORT_ID"]}')
        else:
            print('  沒有找到技專相關的 REPORT_ID')
        
        print('\n=== 查詢我們要的 REPORT_ID ===')
        # 檢查我們要找的 REPORT_ID
        target_ids = [
            'InstitutionalEvaluationTechCycle1',
            'InstitutionalEvaluationTechCycle2',
            'InstitutionalEvaluationCycleTech1', 
            'InstitutionalEvaluationCycleTech2'
        ]
        
        for report_id in target_ids:
            query2 = """
            SELECT COUNT(*) as cnt 
            FROM [dbo].[SBR_REPORT_DISPLAY_FORM] 
            WHERE REPORT_ID = ?
            """
            count_result = db.execute_query(query2, (report_id,))
            count = count_result[0]['cnt'] if count_result else 0
            print(f'  {report_id}: {count} 筆')

if __name__ == "__main__":
    main()