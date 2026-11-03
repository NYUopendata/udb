#!/usr/bin/env python3
"""Read-only 教5 source inventory; prints aggregate JSON without modifying XLSX."""

import hashlib
import json
from collections import Counter
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path

from openpyxl import load_workbook


ROOT = Path('/home/cys/external/plan-work/匯入資料')
SOURCES = {
    '112': (
        ('11210/資訊公開/統計處/教職類/教5.日間學制生師比-以「校」統計.xlsx', '工作表1'),
        ('11210/資訊公開/統計處/(1階)統計處_112學年公開指標資料_(教師類).xlsx', '教5'),
    ),
    '113': (
        ('11310/資訊公開/教育部/統計處/教職類/教5.日間學制生師比-以「校」統計.xlsx', '工作表2'),
        ('11310/資訊公開/教育部/統計處/TO平台_113學年公開指標資料_(教師類).xlsx', '教5'),
    ),
    '114': (
        ('11410/資訊公開/教育部/統計處/教職類/教5.日間學制生師比-以「校」統計.xlsx', '工作表1'),
        ('11410/資訊公開/教育部/統計處/TO平台PART1_114學年公開指標資料_(教師類).xlsx', '教5'),
    ),
}
SUMMARY_HEADERS = ('學年度', '設立別', '學校類別', '學校代碼', '學校名稱', '日間學生數', '日間專任教師(含助教)', '日間生師比')
COMPILATION_HEADERS = ('學年度', '設立別', '學校類別', '學校名稱', '日間學生數', '日間專任教師(含助教)', '日間生師比', '學校代號')
FIELDS = ('year', 'build', 'type', 'code', 'name', 'students', 'teachers', 'ratio')


def decimal(value):
    return Decimal(str(value))


def read_source(relative_path, sheet_name, compilation, year):
    path = ROOT / relative_path
    source_sha = hashlib.sha256(path.read_bytes()).hexdigest()
    book = load_workbook(path, read_only=True, data_only=True)
    sheet = book[sheet_name]
    rows = sheet.values
    header_row = 3 if compilation else 1
    for _ in range(header_row - 1):
        next(rows)
    expected = COMPILATION_HEADERS if compilation else SUMMARY_HEADERS
    actual = tuple(next(rows)[:8])
    assert actual == expected, (relative_path, actual)
    values = {}
    skipped_blank_rows = 0
    for row_number, row in enumerate(rows, header_row + 1):
        if not any(cell is not None for cell in row):
            skipped_blank_rows += 1
            continue
        assert all(cell is None for cell in row[8:]), (relative_path, row_number, 'nonempty extra columns')
        cells = row[:8]
        assert all(cell is not None for cell in cells), (relative_path, row_number, 'partial row')
        if compilation:
            y, build, kind, name, students, teachers, ratio, code = cells
        else:
            y, build, kind, code, name, students, teachers, ratio = cells
        assert str(y) == year, (relative_path, row_number, y)
        key = str(code).strip()
        assert key not in values, (relative_path, row_number, key, 'duplicate code')
        values[key] = dict(zip(FIELDS, (str(y), str(build), str(kind), key, str(name), int(students), int(teachers), decimal(ratio))))
    return values, {'relativePath': relative_path, 'sheet': sheet_name, 'sha256': source_sha,
                    'worksheetRows': sheet.max_row, 'worksheetColumns': sheet.max_column,
                    'headerRow': header_row, 'validRows': len(values), 'blankRowsAfterHeader': skipped_blank_rows}


def check_ratio(rows):
    result = {'rows': len(rows), 'zeroTeachers': 0, 'rounded2Matches': 0,
              'rounded2Mismatches': 0, 'rawExactMatches': 0, 'rawExactMismatches': 0,
              'mismatchSchoolCodes': []}
    for code, row in rows.items():
        if row['teachers'] == 0:
            result['zeroTeachers'] += 1
            continue
        quotient = Decimal(row['students']) / Decimal(row['teachers'])
        rounded = quotient.quantize(Decimal('0.01'), rounding=ROUND_HALF_UP)
        source_rounded = row['ratio'].quantize(Decimal('0.01'), rounding=ROUND_HALF_UP)
        if rounded == source_rounded:
            result['rounded2Matches'] += 1
        else:
            result['rounded2Mismatches'] += 1
            result['mismatchSchoolCodes'].append(code)
        if quotient == row['ratio']:
            result['rawExactMatches'] += 1
        else:
            result['rawExactMismatches'] += 1
    return result


def inspect(year):
    summary, summary_meta = read_source(*SOURCES[year][0], False, year)
    compilation, compilation_meta = read_source(*SOURCES[year][1], True, year)
    s_codes, c_codes = set(summary), set(compilation)
    diffs = Counter()
    examples = {}
    for code in sorted(s_codes & c_codes):
        for field in FIELDS:
            if summary[code][field] != compilation[code][field]:
                diffs[field] += 1
                examples.setdefault(field, []).append(code)
    return {'year': year, 'summary': summary_meta, 'compilation': compilation_meta,
            'onlySummarySchoolCodes': sorted(s_codes - c_codes),
            'onlyCompilationSchoolCodes': sorted(c_codes - s_codes),
            'fieldDifferenceCounts': {field: diffs[field] for field in FIELDS},
            'fieldDifferenceExampleSchoolCodes': {k: v[:10] for k, v in examples.items()},
            'summaryRatioCheck': check_ratio(summary),
            'compilationRatioCheck': check_ratio(compilation)}


if __name__ == '__main__':
    print(json.dumps({'schema': 'teacher5.readonly-source-parity.v1',
                      'years': [inspect(year) for year in SOURCES]}, ensure_ascii=False, indent=2))
