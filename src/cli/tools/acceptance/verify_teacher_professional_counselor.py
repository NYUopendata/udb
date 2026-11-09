"""教8-1獨立原件驗證：直接讀 XLS/XLSX，不使用 CLI 預覽或正規化檔作預期值。

驗證入口 verify(connection, source_path, data_source, year, output) 僅執行 SELECT。
連線由執行環境提供；不將連線字串寫入證據。
"""
from collections import Counter
from decimal import Decimal, InvalidOperation
from pathlib import Path
import hashlib
import json


def text(value):
    if value is None:
        return ''
    if isinstance(value, float) and value.is_integer():
        return str(int(value))
    return str(value).strip()


def source_rows(path, source):
    if source == 'HEDB':
        import xlrd
        sheet = xlrd.open_workbook(str(path)).sheet_by_name('職3-1')
        rows = [sheet.row_values(i) for i in range(sheet.nrows)]
        if rows[1][:3] != ['學年度', '學校代碼(統計處)', '學校名稱'] or rows[2][3:] != ['專任', '兼任服務時數(576小時)可折抵人數']:
            raise ValueError('高教職3-1原件欄位與核定定義不同')
        start = 3
    elif source == 'TVEDB':
        import openpyxl
        workbook = openpyxl.load_workbook(path, data_only=True, read_only=True)
        try:
            rows = list(workbook['教8-1'].values)
        finally:
            workbook.close()
        if list(rows[0]) != ['學年度', '學校代碼(統計處)', '學校名稱', '專任人數', '兼任人數']:
            raise ValueError('技專教8-1原件欄位與核定定義不同')
        start = 1
    else:
        raise ValueError('Unknown source')
    return [(i + 1, [text(v) for v in row]) for i, row in enumerate(rows) if i >= start and any(text(v) for v in row)]


def expected_rows(path, source, year):
    result, warnings, errors = [], [], []
    for number, row in source_rows(path, source):
        if len(row) != 5 or row[0] != str(year):
            raise ValueError(f'Unexpected year or width at original row {number}')
        values = []
        invalid = False
        for index in (3, 4):
            try:
                n = Decimal(row[index])
            except InvalidOperation:
                n = Decimal(0)
                warnings.append({'row': number, 'school': row[1], 'column': index + 1, 'original': row[index], 'value': 0})
            if not n.is_finite() or n < 0 or n != n.to_integral_value() or n > 2147483647:
                errors.append({'row': number, 'column': index + 1, 'original': row[index]})
                invalid = True
            values.append(int(n) if n.is_finite() else 0)
        if not invalid:
            result.append({'YEAR': year, 'UNIVERSITY_ID': row[1], 'FULL_TIME_COUNT': values[0], 'PART_TIME_EQUIVALENT_COUNT': values[1], 'sourceRow': number})
    counts = Counter(r['UNIVERSITY_ID'] for r in result)
    if any(n > 1 for n in counts.values()):
        raise ValueError('Duplicate source school')
    return result, warnings, errors


def compare(expected, actual):
    fields = ['YEAR', 'UNIVERSITY_ID', 'FULL_TIME_COUNT', 'PART_TIME_EQUIVALENT_COUNT']
    left = Counter(tuple(row[f] for f in fields) for row in expected)
    right = Counter(tuple(row[f] for f in fields) for row in actual)
    return {'matched': left == right, 'expectedRows': sum(left.values()), 'actualRows': sum(right.values()),
            'missingOrDifferent': list((left - right).elements()), 'extraOrDifferent': list((right - left).elements())}


def verify(connection, source_path, data_source, year, output):
    output = Path(output)
    output.mkdir(parents=True, exist_ok=False)
    expected, warnings, rejected = expected_rows(source_path, data_source, year)
    queries = {
        'table': '''SELECT RM.YEAR,U.UNIVERSITY_ID,C.FULL_TIME_COUNT,C.PART_TIME_EQUIVALENT_COUNT,
                   C.DATA_SOURCE,C.HAVE_DATA,C.ACTIVE,C.PROFESSIONAL_COUNSELOR_KEY,C.RPT_MST_KEY,C.UNIVERSITY_KEY,
                   C.PROFESSIONAL_COUNSELOR_SERIAL_KEY,C.TRX_USER_KEY,C.TRX_USER_SERIAL_KEY,RM.SEMESTER
                   FROM dbo.SIRD_PROFESSIONAL_COUNSELOR C
                   JOIN SYS_RPT_MST RM ON C.RPT_MST_KEY=RM.RPT_MST_KEY
                   JOIN SYS_B_UNIVERSITY U ON C.UNIVERSITY_KEY=U.UNIVERSITY_KEY
                   WHERE C.DATA_SOURCE=%s AND RM.YEAR=%s''',
        'view': '''SELECT * FROM dbo.OPENDATA_SIRD_PROFESSIONAL_COUNSELOR_REPORT_VIEW
                   WHERE DATA_SOURCE=%s AND YEAR=%s''',
    }
    tables = {}
    checks = {}
    for name, query in queries.items():
        with connection.cursor(as_dict=True) as cur:
            cur.execute(query, (data_source, year))
            tables[name] = cur.fetchall()
        checks[name] = compare(expected, tables[name])
        (output / (name + '.sql')).write_text(query, encoding='utf-8')
        (output / (name + '.json')).write_text(json.dumps(tables[name], ensure_ascii=False, indent=2, default=str), encoding='utf-8')
    checks['auditFields'] = all(r['SEMESTER'] == 0 and r['ACTIVE'] == 'N' and r['HAVE_DATA'] == 'Y'
        and r['PROFESSIONAL_COUNSELOR_SERIAL_KEY'] == 1 and r['TRX_USER_KEY'] == 'Robot' and r['TRX_USER_SERIAL_KEY'] == 1 for r in tables['table'])
    checks['classifications'] = all(r['BUILD_TYPE_NAME'] and r['UNIVERSITY_TYPE_NAME'] for r in tables['view'])
    summary = {'schema': 'ipweb.teacher.professional-counselor-verification.v1', 'source': data_source,
        'sourcePath': str(source_path), 'sourceSha256': hashlib.sha256(Path(source_path).read_bytes()).hexdigest(),
        'year': year, 'checks': checks, 'zeroDefaults': warnings, 'rejectedSourceRows': rejected,
        'expectedTotals': {f: sum(r[f] for r in expected) for f in ['FULL_TIME_COUNT', 'PART_TIME_EQUIVALENT_COUNT']},
        'matched': checks['table']['matched'] and checks['view']['matched'] and checks['auditFields'] and checks['classifications'] and not rejected}
    (output / 'summary.json').write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding='utf-8')
    (output / 'source-expectations.json').write_text(json.dumps(expected, ensure_ascii=False, indent=2), encoding='utf-8')
    return summary
