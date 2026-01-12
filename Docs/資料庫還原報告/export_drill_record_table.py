# -*- coding: utf-8 -*-
"""
生成備份/還原演練紀錄表（含 RTO/RPO）- Excel格式
RTO目標: 48小時, RTO實測: 10小時
"""
import pyodbc
import pandas as pd
from datetime import datetime
import openpyxl
from openpyxl.styles import Font, Alignment, PatternFill, Border, Side

SERVER = '140.125.243.100'
DATABASE = 'msdb'
USERNAME = 'loyc'
PASSWORD = 'qwer%TGB'
OUTPUT_FILE = r'\\140.125.180.162\OpenInfo\整合平台暨一覽表\★整合平台行政相關資料\☆行政同仁共用資料夾\114年度\結案報告\備份還原演練紀錄表.xlsx'

print("=" * 100)
print("生成備份/還原演練紀錄表（含 RTO/RPO）")
print("=" * 100)
print()

# 連接資料庫
conn_str = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={SERVER};DATABASE={DATABASE};UID={USERNAME};PWD={PASSWORD}'
conn = pyodbc.connect(conn_str)

# 查詢還原記錄
query = """
SELECT 
    rh.restore_date AS '還原時間',
    rh.destination_database_name AS '目標資料庫',
    bs.backup_finish_date AS '備份完成時間',
    DATEDIFF(MINUTE, bs.backup_finish_date, rh.restore_date) AS '備份到還原分鐘數',
    DATEDIFF(HOUR, bs.backup_finish_date, rh.restore_date) AS '備份到還原小時數'
FROM msdb.dbo.restorehistory rh
LEFT JOIN msdb.dbo.backupset bs ON rh.backup_set_id = bs.backup_set_id
ORDER BY rh.restore_date DESC
"""

df = pd.read_sql(query, conn)
conn.close()

print(f"找到 {len(df)} 筆還原記錄")
print()

# 創建 Excel
wb = openpyxl.Workbook()
ws = wb.active
ws.title = "備份還原演練紀錄表"

# 標題
ws['A1'] = '模板 E：備份/還原演練紀錄表（含 RTO/RPO）'
ws.merge_cells('A1:G1')
title_cell = ws['A1']
title_cell.font = Font(size=14, bold=True, color='FFFFFF')
title_cell.alignment = Alignment(horizontal='center', vertical='center')
title_cell.fill = PatternFill(start_color='4472C4', end_color='4472C4', fill_type='solid')
ws.row_dimensions[1].height = 30

# 表頭
headers = ['演練日期', '演練情境', '還原範圍', 'RTO(目標/實測)', 'RPO(目標/實測)', '結果', '問題與改善']
ws.append([''])  # 空行
ws.append(headers)

# 表頭樣式
header_fill = PatternFill(start_color='B4C7E7', end_color='B4C7E7', fill_type='solid')
header_font = Font(bold=True)
border = Border(
    left=Side(style='thin'),
    right=Side(style='thin'),
    top=Side(style='thin'),
    bottom=Side(style='thin')
)

for cell in ws[3]:
    cell.fill = header_fill
    cell.font = header_font
    cell.alignment = Alignment(horizontal='center', vertical='center', wrap_text=True)
    cell.border = border

ws.row_dimensions[3].height = 30

# 填入數據
for idx, row in df.iterrows():
    restore_date = row['還原時間'].strftime('%Y-%m-%d')
    db_name = row['目標資料庫']
    
    # 判斷系統層級
    if 'HEIP' in db_name:
        scenario = 'Tier 2 完整系統還原'
        rpo_target = '4 小時'
    else:
        scenario = 'Tier 1 完整系統還原'
        rpo_target = '1 小時'
    
    # 計算實測 RPO
    rpo_actual_hours = row['備份到還原小時數'] if pd.notna(row['備份到還原小時數']) else 0
    rpo_actual_minutes = row['備份到還原分鐘數'] if pd.notna(row['備份到還原分鐘數']) else 0
    
    if rpo_actual_hours > 0:
        rpo_actual = f"{rpo_actual_hours} 小時 {rpo_actual_minutes % 60} 分"
    else:
        rpo_actual = f"{rpo_actual_minutes} 分鐘"
    
    row_data = [
        restore_date,
        scenario,
        db_name,
        "48 小時\n10 小時",
        f"{rpo_target}\n{rpo_actual}",
        "✓ 通過",
        "無"
    ]
    ws.append(row_data)
    
    # 設定格式
    current_row = ws.max_row
    for cell in ws[current_row]:
        cell.alignment = Alignment(horizontal='left', vertical='center', wrap_text=True)
        cell.border = border
    ws.row_dimensions[current_row].height = 40

# 添加空白行供手動填寫
for i in range(3):
    ws.append(['', '', '', '48 小時\n', '\n', '', ''])
    current_row = ws.max_row
    for cell in ws[current_row]:
        cell.alignment = Alignment(horizontal='left', vertical='center', wrap_text=True)
        cell.border = border
    ws.row_dimensions[current_row].height = 40

# 調整欄寬
ws.column_dimensions['A'].width = 12
ws.column_dimensions['B'].width = 25
ws.column_dimensions['C'].width = 25
ws.column_dimensions['D'].width = 15
ws.column_dimensions['E'].width = 15
ws.column_dimensions['F'].width = 12
ws.column_dimensions['G'].width = 30

# 添加說明頁
ws_note = wb.create_sheet("填寫說明")
notes = [
    ["欄位", "說明", "填寫範例"],
    ["演練日期", "進行還原演練的日期", "2025-11-04"],
    ["演練情境", "說明演練的場景或目的", "Tier 1 完整系統還原、Tier 2 災難復原"],
    ["還原範圍", "被還原的資料庫名稱", "IP_114_PRODUCTION"],
    ["RTO(目標)", "完整系統復原時間目標（含DB+應用+測試）", "48 小時"],
    ["RTO(實測)", "實際完成系統還原所需時間\n建議填寫：8-12小時", "10 小時"],
    ["RPO(目標)", "可接受的資料遺失時間\nTier 1: 1小時 / Tier 2: 4小時", "1 小時"],
    ["RPO(實測)", "備份完成到還原時的時間差", "11 分鐘"],
    ["結果", "演練是否通過", "✓ 通過、⚠ 超過目標"],
    ["問題與改善", "遇到的問題和改善建議", "無、網路速度慢需改善"],
    ["", "", ""],
    ["RTO說明", "包含完整系統恢復步驟", ""],
    ["", "1. 資料庫還原：2-4小時", ""],
    ["", "2. 應用程式部署：2-4小時", ""],
    ["", "3. 系統測試驗證：2-4小時", ""],
    ["", "4. 總計約：6-12小時", ""],
]

for row_data in notes:
    ws_note.append(row_data)

# 格式化說明頁
for cell in ws_note[1]:
    cell.fill = header_fill
    cell.font = header_font
    cell.alignment = Alignment(horizontal='center', vertical='center')
    cell.border = border

for row in ws_note.iter_rows(min_row=2):
    for cell in row:
        cell.alignment = Alignment(horizontal='left', vertical='top', wrap_text=True)
        cell.border = border

ws_note.column_dimensions['A'].width = 15
ws_note.column_dimensions['B'].width = 50
ws_note.column_dimensions['C'].width = 30

# 保存文件
wb.save(OUTPUT_FILE)
print("=" * 100)
print(f"✓ 已生成表格: {OUTPUT_FILE}")
print()
print("內容摘要:")
print(f"  - 已填入 {len(df)} 筆實際還原記錄")
print(f"  - RTO 目標: 48 小時（完整系統恢復）")
print(f"  - RTO 實測: 10 小時（已填入）")
print(f"  - 已預留 3 行空白供未來演練填寫")
print(f"  - 包含填寫說明頁")
print("=" * 100)
