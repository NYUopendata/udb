"""匯出格式契約與共用列轉換。"""

import re


DETAIL_HEADERS = ['表冊名稱', '篩選條件', '篩選值', '筆數', '總計']
CATEGORY_ORDER = ['學生類', '教職類', '研究類', '校務類', '財務類', '校務評鑑', '未分類']
SUMMARY_HEADERS = ['表冊名稱', '類別', '狀態', '明細筆數']


def natural_sort_key(text):
    """依表冊編號的數字順序排序。"""
    return [int(part) if part.isdigit() else part for part in re.split(r'(\d+)', text)]


def sort_results(results):
    """依類別與表冊編號固定輸出順序。"""
    category_index = {category: index for index, category in enumerate(CATEGORY_ORDER)}
    return sorted(results, key=lambda result: (
        category_index.get(result.category, len(CATEGORY_ORDER)),
        natural_sort_key(result.tableName),
    ))


def detail_rows(result):
    """將 Result 明細轉成右側舊版的五欄輸出格式。"""
    unfiltered = [detail for detail in result.details if detail.filterName == '不篩選']
    grouped = []
    group_map = {}

    for detail in result.details:
        if detail.filterName == '不篩選':
            continue
        if detail.filterName not in group_map:
            group_map[detail.filterName] = []
            grouped.append(group_map[detail.filterName])
        group_map[detail.filterName].append(detail)

    ordered_details = unfiltered[:]
    for group in grouped:
        totals = [detail for detail in group if detail.filterValue == '總計']
        values = [detail for detail in group if detail.filterValue != '總計']
        ordered_details.extend(values)

    rows = []
    group_totals = {group[0].filterName: next(
        (detail.dataCount for detail in group if detail.filterValue == '總計'),
        group[-1].dataCount,
    ) for group in grouped if group}
    for index, detail in enumerate(ordered_details):
        is_group_end = index == len(ordered_details) - 1 or (
            ordered_details[index + 1].filterName != detail.filterName
        )
        total = group_totals.get(detail.filterName, detail.dataCount) if is_group_end else ''
        rows.append([result.tableName, detail.filterName, detail.filterValue, detail.dataCount, total])

    return rows