import openpyxl

file_path = r'\\140.125.180.162\OpenInfo\03_每年檢核用\20251211\loyc\v3\1027-慈濟學校財團法人慈濟大學\校17.學校課程數由專兼任教師授課數及其比率-以「校」統計.xlsx'

wb = openpyxl.load_workbook(file_path)
ws = wb.active

max_row = ws.max_row
max_col = ws.max_column

print(f'總列數: {max_row}')
print(f'總欄數: {max_col}')
print()

# 檢查標題和表頭
for i in range(1, min(4, max_row+1)):
    values = [ws.cell(row=i, column=j).value for j in range(1, min(11, max_col+1))]
    print(f'第{i}列: {values}')

print()

# 檢查統計說明區域（應該在數據行之後）
print('統計說明區域:')
for i in range(5, min(20, max_row+1)):
    cell_val = ws.cell(row=i, column=1).value
    if cell_val and '統計說明' in str(cell_val):
        # 找到統計說明開頭，列印後續10行
        for j in range(i, min(i+12, max_row+1)):
            val = ws.cell(row=j, column=1).value
            print(f'第{j}列: {val}')
        break
else:
    # 沒找到統計說明，列印最後幾列
    print('未找到「統計說明」標題，顯示最後幾列:')
    for i in range(max(1, max_row-10), max_row+1):
        val = ws.cell(row=i, column=1).value
        print(f'第{i}列: {val}')

wb.close()
