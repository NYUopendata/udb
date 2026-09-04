"""匯出格式契約與共用列轉換。"""

import re


DETAIL_HEADERS = ['表冊名稱', '篩選條件', '篩選值', '筆數', '總計']
CATEGORY_ORDER = ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑', '未分類']
SUMMARY_HEADERS = ['表冊名稱', '類別', '狀態', '明細筆數']


def natural_sort_key(text):
    """依表冊編號的數字順序排序。"""
    return [int(part) if part.isdigit() else part for part in re.split(r'(\d+)', text)]


def detail_rows(result):
    """將 Result 明細轉成舊版五欄輸出格式。"""
    rows = []
    table_total = result.details[0].dataCount if result.details else 0

    for detail in result.details:
        total = table_total
        if detail.filterName == '學校名稱':
            total = detail.dataCount
        elif rows:
            total = ''

        rows.append([
            result.tableName,
            detail.filterName,
            detail.filterValue,
            detail.dataCount,
            total,
        ])

    return rows