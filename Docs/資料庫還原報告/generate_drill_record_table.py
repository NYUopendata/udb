# -*- coding: utf-8 -*-
"""
生成備份/還原演練紀錄表（含 RTO/RPO）
根據實際的還原記錄生成表格內容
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
    rh.user_name AS '執行人員',
    rh.restore_type AS '還原類型',
    bs.backup_start_date AS '備份開始時間',
    bs.backup_finish_date AS '備份完成時間',
    CAST(bs.backup_size/1024/1024 AS DECIMAL(10,2)) AS '備份大小MB',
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

# 準備表格數據
table_data = []

for idx, row in df.iterrows():
    restore_date = row['還原時間'].strftime('%Y-%m-%d')
    db_name = row['目標資料庫']
    
    # 判斷是 HEIP 還是 IP
    if 'HEIP' in db_name:
        rto_target = "8 小時"
        rpo_target = "4 小時"
        db_type = "HEIP (Tier 2)"
    else:
        rto_target = "4 小時"
        rpo_target = "1 小時"
        db_type = "IP (Tier 1)"
    
    # 實測 RPO（備份到還原的時間）
    rpo_actual_hours = row['備份到還原小時數'] if pd.notna(row['備份到還原小時數']) else 0
    rpo_actual_minutes = row['備份到還原分鐘數'] if pd.notna(row['備份到還原分鐘數']) else 0
    
    if rpo_actual_hours > 0:
        rpo_actual = f"{rpo_actual_hours} 小時"
    else:
        rpo_actual = f"{rpo_actual_minutes} 分鐘"
    
    # 判斷結果
    rpo_target_hours = 4 if 'HEIP' in db_name else 1
    if rpo_actual_hours <= rpo_target_hours:
        result = "✓ 通過"
        issues = "無"
    else:
        result = "⚠ 超過目標"
        issues = f"RPO 超過目標 ({rpo_actual_hours - rpo_target_hours} 小時)"
    
    table_data.append({
        '演練日期': restore_date,
        '演練情境': f'{db_type} 資料庫還原測試',
        '還原範圍': db_name,
        'RTO目標': rto_target,
        'RTO實測': '未記錄',  # 需要手動填寫還原耗時
        'RPO目標': rpo_target,
        'RPO實測': rpo_actual,
        '結果': result,
        '問題與改善': issues
    })

# 創建 Excel
wb = openpyxl.Workbook()
ws = wb.active
ws.title = "備份還原演練紀錄表"

# 標題
ws['A1'] = '模板 E：備份/還原演練紀錄表（含 RTO/RPO）'
ws.merge_cells('A1:I1')
title_cell = ws['A1']
title_cell.font = Font(size=14, bold=True)
title_cell.alignment = Alignment(horizontal='center', vertical='center')
title_cell.fill = PatternFill(start_color='4472C4', end_color='4472C4', fill_type='solid')
title_cell.font = Font(size=14, bold=True, color='FFFFFF')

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

# 填入數據
for record in table_data:
    row_data = [
        record['演練日期'],
        record['演練情境'],
        record['還原範圍'],
        f"{record['RTO目標']}\n{record['RTO實測']}",
        f"{record['RPO目標']}\n{record['RPO實測']}",
        record['結果'],
        record['問題與改善']
    ]
    ws.append(row_data)
    
    # 設定格式
    current_row = ws.max_row
    for cell in ws[current_row]:
        cell.alignment = Alignment(horizontal='left', vertical='top', wrap_text=True)
        cell.border = border

# 添加空白行供手動填寫
for i in range(3):
    ws.append(['', '', '', '\n', '\n', '', ''])
    current_row = ws.max_row
    for cell in ws[current_row]:
        cell.alignment = Alignment(horizontal='left', vertical='top', wrap_text=True)
        cell.border = border

# 調整欄寬
ws.column_dimensions['A'].width = 12
ws.column_dimensions['B'].width = 25
ws.column_dimensions['C'].width = 25
ws.column_dimensions['D'].width = 15
ws.column_dimensions['E'].width = 15
ws.column_dimensions['F'].width = 12
ws.column_dimensions['G'].width = 30

# 調整行高
ws.row_dimensions[1].height = 30
ws.row_dimensions[3].height = 30
for row_num in range(4, ws.max_row + 1):
    ws.row_dimensions[row_num].height = 40

# 添加說明頁
ws_note = wb.create_sheet("填寫說明")
notes = [
    ["欄位", "說明", "填寫範例"],
    ["演練日期", "進行還原演練的日期", "2025-12-30"],
    ["演練情境", "說明演練的場景或目的", "Tier 1 資料庫定期演練、災難復原測試"],
    ["還原範圍", "被還原的資料庫名稱", "IP_114_PRODUCTION"],
    ["RTO(目標)", "系統預定的復原時間目標\nTier 1: 4小時\nTier 2: 8小時", "4 小時"],
    ["RTO(實測)", "實際完成還原所需時間", "2.5 小時、45 分鐘"],
    ["RPO(目標)", "系統預定的復原點目標\nTier 1: 1小時\nTier 2: 4小時", "1 小時"],
    ["RPO(實測)", "備份完成到還原時的時間差", "30 分鐘、2 小時"],
    ["結果", "演練是否通過", "✓ 通過、⚠ 超過目標、✗ 失敗"],
    ["問題與改善", "遇到的問題和改善建議", "無、網路速度慢建議升級"]
]

for row in notes:
    ws_note.append(row)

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
ws_note.column_dimensions['B'].width = 40
ws_note.column_dimensions['C'].width = 30

# 保存文件
wb.save(OUTPUT_FILE)
print("=" * 100)
print(f"✓ 已生成表格: {OUTPUT_FILE}")
print()
print("內容摘要:")
print(f"  - 已填入 {len(table_data)} 筆實際還原記錄")
print(f"  - 已預留 3 行空白供未來演練填寫")
print(f"  - 包含填寫說明頁")
print()
print("重要提醒:")
print("  1. RTO(實測) 欄位需要手動填寫實際還原耗時")
print("  2. 建議每季至少進行一次還原演練")
print("  3. Tier 1 系統（IP）: RTO=4小時, RPO=1小時")
print("  4. Tier 2 系統（HEIP）: RTO=8小時, RPO=4小時")
print("=" * 100)

# 打印預覽
print("\n表格內容預覽:")
print("=" * 100)
for i, record in enumerate(table_data, 1):
    print(f"\n【記錄 {i}】")
    for key, value in record.items():
        print(f"  {key}: {value}")
