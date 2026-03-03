"""
Excel 報表生成模組
"""

import xlsxwriter
import re
from datetime import datetime
from entities import Result, ValidateResult
import core.FileReader as FR
import os

# 讀取輸出路徑設定
script_dir = os.path.dirname(os.path.abspath(__file__))
setting_path = os.path.join(script_dir, '.env')
setting = FR.GetSetting(setting_path) or {}
OUTPUT_EXCEL_PATH = setting.get('OUTPUT_EXCEL_PATH', '.\\crawler_result_excel')
OUTPUT_VALIDATION_PATH = setting.get('OUTPUT_VALIDATION_PATH', '.\\validation_result')


def natural_sort_key(text):
    """自然排序鍵函數，讓數字部分以數值方式排序
    
    範例：
        學1-1 → (學, 1, -, 1)
        學2-1 → (學, 2, -, 1)
        學10 → (學, 10)
    
    這樣可以避免字串排序的問題（'10' < '2'）
    """
    def atoi(text):
        return int(text) if text.isdigit() else text
    
    return [atoi(c) for c in re.split(r'(\d+)', text)]


def exportCrawerResult(resultList, fileName: str = None, table_status: dict = None):
    """匯出爬取結果為 Excel（單一檔案，各類別分頁籤）"""
    date = datetime.now().strftime('%Y%m%d')
    
    if not fileName:
        fileName = os.path.join(OUTPUT_EXCEL_PATH, f'{date}_資訊公開各表冊數據異動檢測結果.xlsx')
    
    os.makedirs(os.path.dirname(fileName), exist_ok=True)
    workbook = xlsxwriter.Workbook(fileName)
    
    titleFormat = workbook.add_format({'align': 'center', 'valign': 'vcenter', 'bold': True, 'border': 1, 'bg_color': '#D9E1F2'})
    cellFormat = workbook.add_format({'border': 1})
    successFormat = workbook.add_format({'border': 1, 'bg_color': '#C6EFCE', 'font_color': '#006100'})
    failedFormat = workbook.add_format({'border': 1, 'bg_color': '#FFC7CE', 'font_color': '#9C0006'})
    
    # ===== 第一個頁籤：匯出清單 =====
    if table_status:
        summary_sheet = workbook.add_worksheet('匯出清單')
        summary_sheet.set_column('A:A', 50)
        summary_sheet.set_column('B:B', 15)
        summary_sheet.set_column('C:C', 10)
        summary_sheet.set_column('D:D', 15)
        
        # 表頭
        summary_sheet.write(0, 0, '表冊名稱', titleFormat)
        summary_sheet.write(0, 1, '類別', titleFormat)
        summary_sheet.write(0, 2, '狀態', titleFormat)
        summary_sheet.write(0, 3, '明細筆數', titleFormat)
        
        # 按表冊名稱排序（使用自然排序）
        sorted_tables = sorted(table_status.items(), key=lambda x: natural_sort_key(x[0]))
        
        row = 1
        success_count = 0
        failed_count = 0
        
        for table_name, info in sorted_tables:
            status = info['status']
            details_count = info.get('details_count', 0)
            category = info.get('category', '未知')
            
            # 根據狀態選擇格式
            if status == 'success':
                status_format = successFormat
                status_text = '成功'
                success_count += 1
            else:
                status_format = failedFormat
                status_text = '失敗'
                failed_count += 1
            
            summary_sheet.write(row, 0, table_name, cellFormat)
            summary_sheet.write(row, 1, category, cellFormat)
            summary_sheet.write(row, 2, status_text, status_format)
            summary_sheet.write(row, 3, details_count, cellFormat)
            row += 1
        
        # 寫入統計
        row += 1
        summary_sheet.write(row, 0, '統計', titleFormat)
        summary_sheet.write(row, 1, f'成功: {success_count}', successFormat)
        summary_sheet.write(row, 2, f'失敗: {failed_count}', failedFormat)
        summary_sheet.write(row, 3, f'總計: {len(sorted_tables)}', titleFormat)
    
    # ===== 各類別頁籤 =====
    # 按類別分組並建立頁籤
    for category in ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑', '未分類']:
        category_results = [r for r in resultList if r.category == category]
        if not category_results:
            continue
        
        # 按表冊名稱排序（使用自然排序）
        category_results.sort(key=lambda x: natural_sort_key(x.tableName))
        
        # 建立工作表（限制31字元）
        worksheet = workbook.add_worksheet(category[:31])
        
        # 設定欄寬
        worksheet.set_column('A:A', 46.5)
        worksheet.set_column('B:B', 10)
        worksheet.set_column('C:C', 14)
        worksheet.set_column('D:D', 9)
        
        # 寫入表頭（只寫一次）
        row = 0
        worksheet.write(row, 0, '表冊名稱', titleFormat)
        worksheet.write(row, 1, '篩選條件', titleFormat)
        worksheet.write(row, 2, '篩選值', titleFormat)
        worksheet.write(row, 3, '筆數', titleFormat)
        row += 1
        
        # 寫入資料
        for result in category_results:
            for detail in result.details:
                worksheet.write(row, 0, result.tableName, cellFormat)
                worksheet.write(row, 1, detail.filterName, cellFormat)
                worksheet.write(row, 2, detail.filterValue, cellFormat)
                worksheet.write(row, 3, detail.dataCount, cellFormat)
                row += 1
    
    workbook.close()
    print(f'[Excel] 已生成: {fileName}')


def exportValidateResult(result: ValidateResult, fileName: str = None):
    """匯出驗證結果為 Excel（詳細比對報表）"""
    import os
    
    if not fileName:
        date = datetime.now().strftime('%Y%m%d')
        fileName = os.path.join(OUTPUT_VALIDATION_PATH, f'{date}_資訊公開各表冊數據異動比對結果.xlsx')
    
    # 確保目錄存在
    directory = os.path.dirname(fileName)
    if directory and not os.path.exists(directory):
        os.makedirs(directory, exist_ok=True)
    
    workbook = xlsxwriter.Workbook(fileName)
    
    # ===== 工作表 1：摘要 =====
    summary_sheet = workbook.add_worksheet('摘要')
    
    # 格式設定
    header_format = workbook.add_format({'bold': True, 'bg_color': '#4472C4', 'font_color': 'white', 'border': 1, 'align': 'center'})
    pass_format = workbook.add_format({'bold': True, 'font_color': '#00A600', 'font_size': 14})
    error_format = workbook.add_format({'bold': True, 'font_color': '#FF0000', 'font_size': 14})
    normal_format = workbook.add_format({'border': 1})
    
    # 摘要資訊
    summary_sheet.write(0, 0, '檢核結果：', header_format)
    if result.validateResult:
        summary_sheet.write(0, 1, '通過（無差異）', pass_format)
    else:
        summary_sheet.write(0, 1, f'發現差異（{len(result.errorDetails)} 筆）', error_format)
    
    summary_sheet.write(2, 0, '檔案 1：', normal_format)
    summary_sheet.write(2, 1, os.path.basename(result.validateFilePath1), normal_format)
    
    summary_sheet.write(3, 0, '檔案 2：', normal_format)
    summary_sheet.write(3, 1, os.path.basename(result.validateFilePath2), normal_format)
    
    summary_sheet.write(5, 0, '差異表冊數：', normal_format)
    summary_sheet.write(5, 1, result.errorTableCount, normal_format)
    
    summary_sheet.write(6, 0, '差異項目數：', normal_format)
    summary_sheet.write(6, 1, len(result.errorDetails), normal_format)
    
    summary_sheet.set_column('A:A', 20)
    summary_sheet.set_column('B:B', 60)
    
    # ===== 工作表 2：詳細差異清單 =====
    if not result.validateResult and result.errorDetails:
        detail_sheet = workbook.add_worksheet('詳細差異')
        
        # 欄位設定
        detail_sheet.set_column('A:A', 46)  # 表冊名稱
        detail_sheet.set_column('B:B', 12)  # 篩選條件
        detail_sheet.set_column('C:C', 20)  # 篩選值
        detail_sheet.set_column('D:D', 12)  # 原筆數
        detail_sheet.set_column('E:E', 12)  # 新筆數
        detail_sheet.set_column('F:F', 10)  # 差異
        detail_sheet.set_column('G:G', 30)  # 說明
        
        # 寫入標題
        headers = ['表冊名稱', '篩選條件', '篩選值', '原筆數', '新筆數', '差異', '說明']
        for col, header in enumerate(headers):
            detail_sheet.write(0, col, header, header_format)
        
        # 格式
        add_format = workbook.add_format({'bg_color': '#C6EFCE', 'border': 1})     # 綠色（新增）
        del_format = workbook.add_format({'bg_color': '#FFC7CE', 'border': 1})     # 紅色（刪除）
        change_format = workbook.add_format({'bg_color': '#FFEB9C', 'border': 1})  # 黃色（變更）
        
        # 寫入資料
        row = 1
        for error in result.errorDetails:
            # 判斷類型
            if error.preDetail is None:
                # 新增
                cell_format = add_format
                old_count = '-'
                new_count = error.newDetail.dataCount
                diff = f'+{new_count}'
                desc = '新增項目'
            elif error.newDetail is None:
                # 刪除
                cell_format = del_format
                old_count = error.preDetail.dataCount
                new_count = '-'
                diff = f'-{old_count}'
                desc = '刪除項目'
            else:
                # 變更
                cell_format = change_format
                old_count = error.preDetail.dataCount
                new_count = error.newDetail.dataCount
                diff_num = new_count - old_count
                diff = f'+{diff_num}' if diff_num > 0 else str(diff_num)
                desc = '數量變更'
            
            # 寫入資料
            detail_sheet.write(row, 0, error.tableName, cell_format)
            detail_sheet.write(row, 1, error.newDetail.filterName if error.newDetail else error.preDetail.filterName, cell_format)
            detail_sheet.write(row, 2, error.newDetail.filterValue if error.newDetail else error.preDetail.filterValue, cell_format)
            
            if isinstance(old_count, int):
                detail_sheet.write_number(row, 3, old_count, cell_format)
            else:
                detail_sheet.write(row, 3, old_count, cell_format)
            
            if isinstance(new_count, int):
                detail_sheet.write_number(row, 4, new_count, cell_format)
            else:
                detail_sheet.write(row, 4, new_count, cell_format)
            
            detail_sheet.write(row, 5, diff, cell_format)
            detail_sheet.write(row, 6, desc, cell_format)
            
            row += 1
    
    workbook.close()
    print(f'[Excel] 驗證結果已生成: {fileName}')

