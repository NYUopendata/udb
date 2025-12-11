#!/usr/bin/env python3
"""
測試 Excel 生成器
"""

import sys
import os
sys.path.insert(0, os.path.dirname(__file__))

from excel_generator import ExcelGenerator

def test_excel_generation():
    # 測試資料
    headers = ['測試報表', '欄位1', '欄位2']
    columns = ['COL1', 'COL2'] 
    data = [{'COL1': '值1', 'COL2': '值2'}]
    definitions = ['統計說明1', '統計說明2']

    print(f"測試資料: {len(data)} 筆")
    print(f"資料內容: {data}")
    print(f"欄位: {columns}")
    print(f"表頭: {headers}")
    
    generator = ExcelGenerator('測試')
    wb = generator.generate_excel(data, headers, columns, definitions)
    
    # 檢查工作表內容
    ws = wb.active
    print("\n工作表內容:")
    for row_idx in range(1, 10):
        row_data = []
        for col_idx in range(1, len(columns) + 1):
            cell_value = ws.cell(row_idx, col_idx).value
            row_data.append(cell_value)
        if any(row_data):
            print(f"  第{row_idx}行: {row_data}")
    
    generator.save('test_output.xlsx')
    print('\n測試檔案已生成: test_output.xlsx')

if __name__ == "__main__":
    test_excel_generation()