from xlsxwriter.worksheet import Worksheet
from entities.ValidateResult import ValidateResult
import xlsxwriter
from xlsxwriter import workbook
from entities.Result import Result
import os
from datetime import datetime
# _path ='\\\\140.125.180.162\\OpenInfo\\整合平台暨一覽表\\★整合平台行政相關資料\\資訊公開\\資訊公開網站檢核清單數量\\系統驗證' 
_path='.'
def exportCrawerResult(resultList:list[Result], fileName:str = '.\\crawler_result_excel\\{date}_{category}_資訊公開各表冊數據異動檢測結果.xlsx'):
    path=_path
    date = datetime.now().strftime('%Y%m%d')
    borderStyle = 1
    for category in ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑']:
        workbook = xlsxwriter.Workbook(fileName.format(date=date, category=category))
        titleFormat = workbook.add_format({'align':'center', 'valign':'vcenter', 'bold':borderStyle, 'left':borderStyle, 'right':borderStyle, 'top':borderStyle, 'bottom':borderStyle})
        tableNameFormat = workbook.add_format({'text_wrap':True, 'left':borderStyle, 'right':borderStyle})
        tableNameFormatTop = workbook.add_format({'text_wrap':True, 'left':borderStyle, 'right':borderStyle, 'top':borderStyle})
        tableNameFormatBottom = workbook.add_format({'text_wrap':True, 'left':borderStyle, 'right':borderStyle, 'bottom':borderStyle})
        filterFormat = workbook.add_format({'align':'left', 'valign':'vcenter', 'left':borderStyle, 'right':borderStyle})
        filterFormatTop = workbook.add_format({'align':'left', 'valign':'vcenter', 'left':borderStyle, 'right':borderStyle, 'top':borderStyle})
        filterFormatBottom = workbook.add_format({'align':'left', 'valign':'vcenter', 'left':borderStyle, 'right':borderStyle, 'bottom':borderStyle})
        filterFormatTopAndBottom = workbook.add_format({'align':'left', 'valign':'vcenter', 'left':borderStyle, 'right':borderStyle, 'top':borderStyle, 'bottom':borderStyle})
        countFormat = workbook.add_format({'align':'right', 'valign':'vcenter', 'num_format':'#,##0', 'left':borderStyle, 'right':borderStyle})
        countFormatBottom = workbook.add_format({'align':'right', 'valign':'vcenter', 'num_format':'#,##0', 'left':borderStyle, 'right':borderStyle, 'bottom':borderStyle})
        countFormatTopAndBottom = workbook.add_format({'align':'right', 'valign':'vcenter', 'num_format':'#,##0', 'left':borderStyle, 'right':borderStyle, 'top':borderStyle, 'bottom':borderStyle})
        row:int = 0
        for result in list(filter(lambda r:r.category == category, resultList)):           
            worksheet = workbook.get_worksheet_by_name(result.shortCategory)
            if worksheet == None:
                worksheet = workbook.add_worksheet(result.shortCategory)
                row = 0
            worksheet.set_column('A:A', 46.5)
            worksheet.set_column('B:B', 10)
            worksheet.set_column('C:C', 14)
            worksheet.set_column('D:E', 9)
            worksheet.write(row, 0, '表冊名稱', titleFormat)
            worksheet.write(row, 1, '篩選條件', titleFormat)
            worksheet.write(row, 2, '篩選值', titleFormat)
            worksheet.write(row, 3, '筆數', titleFormat)
            worksheet.write(row, 4, '總和', titleFormat)
            row += 1
            preFilterName:str = ''
            filterSum:int = 0

            for detail in result.details:
                isFirstRow:bool = result.details.index(detail) == 0
                isLastRow:bool = result.details.index(detail) == len(result.details) - 1
                isSameFilterName:bool = preFilterName != detail.filterName
                haveSum:bool = filterSum > 0
                if isFirstRow:
                    worksheet.write(row, 0, result.tableName, tableNameFormatTop)
                elif isLastRow:
                    worksheet.write(row, 0, '', tableNameFormatBottom)
                else:
                    worksheet.write(row, 0, '', tableNameFormat)
                if isSameFilterName:
                    if haveSum:
                        worksheet.write(row-1, 4, filterSum, countFormatBottom)
                    filterSum = 0
                    preFilterName = detail.filterName
                    worksheet.write(row, 1, detail.filterName, filterFormatTop)
                else:
                    worksheet.write(row, 1, '', filterFormatBottom if isLastRow else filterFormat)
                    worksheet.write(row-1, 4, '', countFormat)
                worksheet.write(row, 2, detail.filterValue, filterFormatTopAndBottom)
                filterSum+= detail.dataCount
                worksheet.write(row, 3, detail.dataCount, countFormatTopAndBottom)
                row += 1
            worksheet.write(row-1, 4, filterSum, countFormatBottom)
            row += 2
        __workbookClose(fileName, workbook)

def exportValidateResult(result:ValidateResult, fileName:str = '.\\validation_result\\{date}_資訊公開各表冊數據異動比對結果.xlsx'.format(date=datetime.now().strftime('%Y%m%d'))):
    workbook = xlsxwriter.Workbook(fileName)
    borderStyle = 1
    worksheet = workbook.add_worksheet('檢測結果')
    passColor = workbook.add_format({'bold':1, 'font_color':'#00A600'})
    errorColor = workbook.add_format({'bold':1, 'font_color':'#FF0000'})
    titleFormat = workbook.add_format({'align':'center', 'valign':'vcenter', 'bold':borderStyle, 'left':borderStyle, 'right':borderStyle, 'top':borderStyle, 'bottom':borderStyle})
    tableNameFormat = workbook.add_format({'text_wrap':True, 'left':borderStyle, 'right':borderStyle})
    tableNameFormatTop = workbook.add_format({'text_wrap':True, 'left':borderStyle, 'right':borderStyle, 'top':borderStyle})
    tableNameFormatBottom = workbook.add_format({'text_wrap':True, 'left':borderStyle, 'right':borderStyle, 'bottom':borderStyle})
    tableNameFormatTopAndBottom = workbook.add_format({'text_wrap':True, 'left':borderStyle, 'right':borderStyle, 'top':borderStyle, 'bottom':borderStyle})
    filterFormat = workbook.add_format({'align':'left', 'valign':'vcenter', 'left':borderStyle, 'right':borderStyle})
    filterFormatTop = workbook.add_format({'align':'left', 'valign':'vcenter', 'left':borderStyle, 'right':borderStyle, 'top':borderStyle})
    filterFormatTopAndBottom = workbook.add_format({'align':'left', 'valign':'vcenter', 'left':borderStyle, 'right':borderStyle, 'top':borderStyle, 'bottom':borderStyle})
    countFormat = workbook.add_format({'align':'right', 'valign':'vcenter', 'num_format':'#,##0', 'left':borderStyle, 'right':borderStyle, 'top':borderStyle, 'bottom':borderStyle})
    worksheet.set_column('A:A', 46.5)
    worksheet.set_column('B:B', 10)
    worksheet.set_column('C:C', 14)
    worksheet.set_column('D:E', 8.5)
    worksheet.write(0, 0, '檢核結果')
    row:int = 0
    if result.validateResult:
        worksheet.write(row, 1, '無差異', passColor)
        row+=1
    else:
        worksheet.write(row, 1, '共 {count} 張表冊有差異'.format(count=result.errorTableCount), errorColor)
        row+=1
        worksheet.merge_range(row, 0, row+1, 0, '表冊名稱', titleFormat)
        worksheet.merge_range(row, 1, row+1, 1, '篩選條件', titleFormat)
        worksheet.merge_range(row, 2, row+1, 2, '篩選值', titleFormat)
        worksheet.merge_range(row, 3, row, 4, '資料筆數', titleFormat)
        row+=1
        worksheet.write(row, 3, '紀錄一', titleFormat)
        worksheet.write(row, 4, '紀錄二', titleFormat)
        row+=1
        preTableName:str = ''
        preFilterName:str = ''
        for error in result.errorList:
            haveNext = result.errorList.index(error) < len(result.errorList) - 1
            nextIsSameTable = haveNext and result.errorList[result.errorList.index(error) + 1].tableName == error.tableName
            sameTableName:bool = preTableName == error.tableName
            preTableName = error.tableName
            if not sameTableName:
                if nextIsSameTable:
                    worksheet.write(row, 0, error.tableName, tableNameFormatTop)
                else:
                    worksheet.write(row, 0, error.tableName, tableNameFormatTopAndBottom)
            else:
                if nextIsSameTable:
                    worksheet.write(row, 0, '', tableNameFormat)
                else:
                    worksheet.write(row, 0, '', tableNameFormatBottom)
            if error.newDetail == None and error.preDetail == None:
                worksheet.merge_range(row, 1, row, 4, error.msg, filterFormatTopAndBottom)
            else:
                filterData = error.newDetail if error.newDetail != None else error.preDetail
                sameFilterName:bool = preFilterName == filterData.filterName
                preFilterName = filterData.filterName
                if not sameFilterName or not sameTableName:
                    worksheet.write(row, 1, filterData.filterName, filterFormatTop if haveNext else filterFormatTopAndBottom)
                else:
                    worksheet.write(row, 1, '', filterFormat)
                worksheet.write(row, 2, filterData.filterValue, filterFormatTopAndBottom)
                worksheet.write(row, 3, error.newDetail.dataCount if error.newDetail != None else '無資料', countFormat if error.newDetail != None else countFormat)
                worksheet.write(row, 4, error.preDetail.dataCount if error.preDetail != None else '無資料', countFormat if error.preDetail != None else countFormat)
            row += 1
        
    worksheet.write(row+1, 0, '紀錄一檔案位置及名稱：{path}'.format(path=result.validateFilePath1))
    worksheet.write(row+2, 0, '紀錄二檔案位置及名稱：{path}'.format(path=result.validateFilePath2))
    __workbookClose(fileName, workbook)

def __workbookClose(fileName:str, workbook:workbook.Workbook) -> None:
    try:
        workbook.close()
    except xlsxwriter.exceptions.FileCreateError:
        os.mkdir(fileName[0:fileName.rindex('\\')])
        workbook.close()
        pass