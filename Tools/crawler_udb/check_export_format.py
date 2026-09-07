"""檢查 UDB 匯出檔是否符合固定格式契約。"""

import argparse
import csv
import os
import re
import sys

import openpyxl

from core.ExportFormat import CATEGORY_ORDER, DETAIL_HEADERS, SUMMARY_HEADERS, natural_sort_key


def _error(errors, message):
    errors.append(message)


def _check_detail_rows(rows, source, errors):
    table_rows = {}
    previous_table = None
    previous_filter = None
    closed_filters = set()
    for row_number, row in enumerate(rows[1:], start=2):
        if len(row) != len(DETAIL_HEADERS):
            _error(errors, f'{source} 第 {row_number} 列欄位數不是 5')
            continue
        table_name, filter_name, filter_value, count, total = row
        if previous_table is not None and table_name != previous_table:
            if natural_sort_key(table_name) < natural_sort_key(previous_table):
                _error(errors, f'{source} 第 {row_number} 列表冊排序錯誤：{table_name} 排在 {previous_table} 後')
            closed_filters = set()
            previous_filter = None
        if table_name == previous_table and filter_name != previous_filter:
            if filter_name in closed_filters:
                _error(errors, f'{source} 第 {row_number} 列篩選器排序錯誤：{filter_name} 群組重新出現')
            if previous_filter is not None:
                closed_filters.add(previous_filter)
        previous_table = table_name
        previous_filter = filter_name
        if not str(table_name).strip() or not str(filter_name).strip():
            _error(errors, f'{source} 第 {row_number} 列缺少表冊名稱或篩選條件')
        if not isinstance(count, int) or count < 0:
            _error(errors, f'{source} 第 {row_number} 列筆數不是非負整數')
        if total not in ('', None) and (not isinstance(total, int) or total < 0):
            _error(errors, f'{source} 第 {row_number} 列總計不是非負整數')
        if filter_name == '學校名稱' and not re.fullmatch(r'共\d+間', str(filter_value)):
            _error(errors, f'{source} 第 {row_number} 列學校數格式必須為「共N間」')
        table_rows.setdefault(table_name, []).append((row_number, filter_name, filter_value, count, total))

    for table_name, rows_for_table in table_rows.items():
        if rows_for_table[0][1] not in ('不篩選', '無篩選條件'):
            _error(errors, f'{source} {table_name} 第一筆明細必須是「不篩選」')
        groups = {}
        for row in rows_for_table:
            groups.setdefault(row[1], []).append(row)
        for filter_name, group in groups.items():
            if filter_name in ('不篩選', '無篩選條件'):
                continue
            last_row = group[-1]
            if filter_name == '學校名稱' and not re.fullmatch(r'共\d+間', str(last_row[2])):
                _error(errors, f'{source} {table_name} 學校名稱必須是最後一列且格式為「共N間」')
            if last_row[4] in ('', None):
                _error(errors, f'{source} {table_name} / {filter_name} 最後一列必須填寫總計')
            for row in group[:-1]:
                if row[4] not in ('', None):
                    _error(errors, f'{source} 第 {row[0]} 列總計欄必須留白')


def check_csv(path):
    errors = []
    with open(path, 'r', encoding='utf-8-sig', newline='') as file:
        rows = list(csv.reader(file))
    if not rows or rows[0] != DETAIL_HEADERS:
        _error(errors, f'{path} 表頭必須為：{" | ".join(DETAIL_HEADERS)}')
    else:
        normalized = [rows[0]]
        for row in rows[1:]:
            if len(row) == len(DETAIL_HEADERS):
                row = row[:3] + [int(row[3]) if row[3].isdigit() else row[3],
                                  int(row[4]) if row[4].isdigit() else row[4]]
            normalized.append(row)
        _check_detail_rows(normalized, path, errors)
        if not any(len(row) == len(DETAIL_HEADERS) and row[1] == '學校名稱' for row in rows[1:]):
            _error(errors, f'{path} 缺少學校名稱摘要列')
    return errors


def check_excel(path):
    errors = []
    has_school_name = False
    workbook = openpyxl.load_workbook(path, read_only=True, data_only=True)
    if workbook.sheetnames[:1] != ['匯出清單']:
        _error(errors, f'{path} 第一個頁籤必須是「匯出清單」')
    if '匯出清單' in workbook.sheetnames:
        summary = workbook['匯出清單']
        if [cell.value for cell in next(summary.iter_rows())] != SUMMARY_HEADERS:
            _error(errors, f'{path} 匯出清單表頭不符合規範')
    category_sheets = [name for name in workbook.sheetnames if name != '匯出清單']
    expected_order = [name for name in CATEGORY_ORDER if name in category_sheets]
    if category_sheets != expected_order:
        _error(errors, f'{path} 類別頁籤順序不符合規範')
    for sheet_name in category_sheets:
        sheet = workbook[sheet_name]
        rows = [list(row) for row in sheet.iter_rows(values_only=True)]
        if not rows or rows[0] != DETAIL_HEADERS:
            _error(errors, f'{path} / {sheet_name} 表頭不符合規範')
        else:
            _check_detail_rows(rows, f'{path} / {sheet_name}', errors)
            has_school_name = has_school_name or any(
                len(row) == len(DETAIL_HEADERS) and row[1] == '學校名稱'
                for row in rows[1:]
            )
    if category_sheets and not has_school_name:
        _error(errors, f'{path} 缺少學校名稱摘要列')
    return errors


def check_file(path):
    if not os.path.isfile(path):
        return [f'找不到檔案：{path}']
    return check_csv(path) if path.lower().endswith('.csv') else check_excel(path)


def _read_csv_rows(path):
    with open(path, 'r', encoding='utf-8-sig', newline='') as file:
        return [[str(value) for value in row] for row in csv.reader(file)][1:]


def _read_excel_detail_rows(path):
    workbook = openpyxl.load_workbook(path, read_only=True, data_only=True)
    rows = []
    for sheet_name in workbook.sheetnames:
        if sheet_name == '匯出清單':
            continue
        sheet = workbook[sheet_name]
        rows.extend(list(sheet.iter_rows(min_row=2, values_only=True)))
    return [[str(value) if value is not None else '' for value in row] for row in rows]


def check_pair(csv_path, excel_path):
    """確認 CSV 與 Excel 的明細欄位及排序完全一致。"""
    csv_rows = _read_csv_rows(csv_path)
    excel_rows = _read_excel_detail_rows(excel_path)
    if csv_rows != excel_rows:
        return [f'CSV 與 Excel 明細內容或排序不一致：{csv_path} / {excel_path}']
    return []


def main():
    parser = argparse.ArgumentParser(description='檢查 UDB CSV/Excel 匯出格式')
    parser.add_argument('files', nargs='+', help='要檢查的 CSV 或 XLSX 檔案')
    args = parser.parse_args()
    errors = [error for path in args.files for error in check_file(path)]
    csv_files = [path for path in args.files if path.lower().endswith('.csv')]
    excel_files = [path for path in args.files if path.lower().endswith(('.xlsx', '.xlsm'))]
    if len(csv_files) == 1 and len(excel_files) == 1:
        errors.extend(check_pair(csv_files[0], excel_files[0]))
    if errors:
        print('[不合規]')
        print('\n'.join(f'- {error}' for error in errors))
        return 1
    print(f'[合規] 已檢查 {len(args.files)} 個檔案')
    return 0


if __name__ == '__main__':
    sys.exit(main())