"""Independent original-workbook oracle for 教10 flat, opt-in JSON and isolated SQL."""

import argparse
import hashlib
import json
import re
from collections import Counter
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path

import openpyxl
import pymssql

from bootstrap_isolated import ALLOWED, DOC, local_options

SOURCES = {
    'tvedb': {
        'file': Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/技職司/1209/(1階)教10(技職悅音)-回填1209.xlsx'),
        'sha': 'e192ae61b5e8145ddca0e83ab98a057459367664fc13ea39012ac715835138e8',
        'sheet': '教10', 'start': 7, 'end': 125, 'source': 'TVEDB',
    },
    'hedb': {
        'file': Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/高教司/1222/1141219-【教10】114.10期-校庫教8(校庫順序)轉資訊平台-教10@@1219.xlsx'),
        'sha': 'bee5a1268928039652434e4afb0fdb307e834497d95cb9fda9c76b3498dc43bf',
        'sheet': '★教10-給校庫 (修正)', 'start': 5, 'end': 152, 'source': 'HEDB',
    },
}
KINDS = {'專案教學人員': 'Project', '專業技術人員': 'Technical',
         '專業技術教師': 'TechnicalTeacher'}
RANKS = ('PROF', 'AP', 'Asst Prof', 'INSTRUCTOR')
FIELDS = ('NON_REGULAR_AVG_SALARY_SERIAL_KEY', 'YEAR', 'DATA_SOURCE',
          'UNIVERSITY_KEY', 'OFFICIAL_POST', 'TEACHER_KIND', 'CONTRACT_RANK',
          'AVG_SALARY', 'AVG_RATIO', 'HAVE_DATA', 'ACTIVE', 'TRX_USER_KEY',
          'TRX_USER_SERIAL_KEY')


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def number(value):
    return Decimal(str(value))


def salary(value, source):
    if value == '無':
        assert source == 'HEDB'
        return '無'
    amount = number(value)
    assert amount >= 0
    if source == 'TVEDB' and amount == 0:
        return '無'
    rounded = amount.quantize(Decimal('1'), rounding=ROUND_HALF_UP)
    return f'{rounded:,.0f}'


def ratio(value, source):
    if value == '無':
        assert source == 'HEDB'
        return '無'
    percent = number(value)
    assert percent >= 0
    if source == 'TVEDB' and percent == 0:
        return '無'
    rounded = percent.quantize(Decimal('0.01'), rounding=ROUND_HALF_UP)
    return format(rounded, 'f').rstrip('0').rstrip('.') if '.' in format(rounded, 'f') else format(rounded, 'f')


def school_keys(database):
    connection = pymssql.connect(**local_options(), database=database)
    cursor = connection.cursor(as_dict=True)
    cursor.execute('SELECT UNIVERSITY_ID,UNIVERSITY_KEY,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY')
    rows = cursor.fetchall()
    connection.close()
    assert len(rows) == 206
    result = {}
    for row in rows:
        if row['ACTIVE'] != 'Y' or row['IS_OLD'] == 'Y':
            continue
        school_id = str(row['UNIVERSITY_ID']).zfill(4)[-4:]
        result.setdefault(school_id, set()).add(row['UNIVERSITY_KEY'])
    return result


def equivalent_source_flat(source_value, flat_value):
    if source_value is None:
        return flat_value in (None, '')
    if isinstance(source_value, (int, float)) and not isinstance(source_value, bool):
        try:
            return abs(number(source_value) - number(flat_value)) <= Decimal('0.000000000001')
        except Exception:
            return False
    return str(source_value) == str(flat_value)


def expected(source_name, reference_database):
    spec = SOURCES[source_name]
    assert sha(spec['file']) == spec['sha']
    manifest = next((DOC / f'evidence/normalized-{source_name}').glob('*.manifest.json'))
    m = json.loads(manifest.read_text())
    assert m['sourceSha256'] == spec['sha'] and m['sourceSheet'] == spec['sheet']
    assert (m['sourceDataStartRow'], m['sourceDataEndRow']) == (spec['start'], spec['end'])
    flat_path = Path(m['outputPath'])
    original_book = openpyxl.load_workbook(spec['file'], read_only=True, data_only=True)
    flat_book = openpyxl.load_workbook(flat_path, read_only=True, data_only=True)
    original_rows = list(original_book[spec['sheet']].iter_rows(
        min_row=spec['start'], max_row=spec['end'], max_col=14, values_only=True))
    flat_rows = list(flat_book[spec['sheet']].iter_rows(min_row=2, max_col=14, values_only=True))
    assert len(original_rows) == len(flat_rows) == m['dataRowCount']
    schools = school_keys(reference_database)
    result = []
    for line, (source_cells, flat_cells) in enumerate(zip(original_rows, flat_rows), spec['start']):
        assert len(source_cells) == len(flat_cells) == 14
        for col, (actual, flat) in enumerate(zip(source_cells, flat_cells), 1):
            assert equivalent_source_flat(actual, flat), (line, col, actual, flat)
        school_id = str(source_cells[3]).zfill(4)[-4:]
        assert len(schools.get(school_id, set())) == 1, (line, school_id)
        kind = KINDS[source_cells[5]]
        for index, rank in enumerate(RANKS):
            row = {'sourceRowNumber': line,
                   'NON_REGULAR_AVG_SALARY_SERIAL_KEY': 1,
                   'YEAR': 114, 'DATA_SOURCE': spec['source'],
                   'UNIVERSITY_KEY': next(iter(schools[school_id])),
                   'OFFICIAL_POST': 'Out', 'TEACHER_KIND': kind,
                   'CONTRACT_RANK': rank,
                   'AVG_SALARY': salary(source_cells[6 + 2 * index], spec['source']),
                   'AVG_RATIO': ratio(source_cells[7 + 2 * index], spec['source']),
                   'HAVE_DATA': 'Y', 'ACTIVE': 'N', 'TRX_USER_KEY': 'Robot',
                   'TRX_USER_SERIAL_KEY': 1}
            result.append(row)
    original_book.close()
    flat_book.close()
    assert len(result) == len(original_rows) * 4
    return result, len(original_rows), m


def canonical(rows):
    return sorted(rows, key=lambda x: (x['sourceRowNumber'], x['CONTRACT_RANK']))


def verify_preview(expected_rows, path):
    actual = json.loads(Path(path).read_text())
    assert actual['success'] and actual['transactionStatus'] == 'preview'
    assert len(actual['previewRows']) == len(expected_rows)
    for expected_row, actual_row in zip(canonical(expected_rows), canonical(actual['previewRows'])):
        for key in ('sourceRowNumber', *FIELDS):
            assert actual_row[key] == expected_row[key], (key, expected_row['sourceRowNumber'],
                                                           expected_row['CONTRACT_RANK'])
    return sha(path)


def decode_salary(value):
    if value is None:
        return None
    return bytes(value).decode('cp950')


def verify_sql(expected_rows, database, source):
    connection = pymssql.connect(**local_options(), database=database)
    cursor = connection.cursor(as_dict=True)
    cursor.execute('''SELECT RPT_SEQ,NON_REGULAR_AVG_SALARY_KEY,
        NON_REGULAR_AVG_SALARY_SERIAL_KEY,YEAR,DATA_SOURCE,UNIVERSITY_KEY,
        OFFICIAL_POST,TEACHER_KIND,CONTRACT_RANK,
        CONVERT(VARBINARY(10),AVG_SALARY) AS SALARY_BYTES,
        CONVERT(VARBINARY(10),AVG_RATIO) AS RATIO_BYTES,
        HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY
        FROM dbo.MOE_TEACHER_AVG_SALARY WHERE YEAR=114 AND DATA_SOURCE=%s
        AND OFFICIAL_POST='Out' ''', (source,))
    actual = cursor.fetchall()
    connection.close()
    assert len(actual) == len(expected_rows), (len(actual), len(expected_rows))
    natural = lambda row: tuple(row[key] for key in ('DATA_SOURCE', 'UNIVERSITY_KEY',
        'TEACHER_KIND', 'CONTRACT_RANK'))
    by_key = {natural(row): row for row in actual}
    assert len(by_key) == len(expected_rows)
    for expected_row in expected_rows:
        row = by_key[natural(expected_row)]
        for key in FIELDS:
            value = decode_salary(row['SALARY_BYTES']) if key == 'AVG_SALARY' else (
                decode_salary(row['RATIO_BYTES']) if key == 'AVG_RATIO' else row[key])
            assert value == expected_row[key], (key, expected_row['sourceRowNumber'],
                                                expected_row['CONTRACT_RANK'], value, expected_row[key])
        assert row['RPT_SEQ'] > 0
        assert len(row['NON_REGULAR_AVG_SALARY_KEY']) == 12
        assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}', row['TRX_DATE'])
    assert len({row['RPT_SEQ'] for row in actual}) == len(actual)
    assert len({row['NON_REGULAR_AVG_SALARY_KEY'] for row in actual}) == len(actual)
    return hashlib.sha256(json.dumps(sorted((natural(row), row['RPT_SEQ']) for row in actual),
        ensure_ascii=False).encode()).hexdigest()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--source', choices=sorted(SOURCES), required=True)
    parser.add_argument('--database', choices=sorted(ALLOWED), required=True)
    parser.add_argument('--preview', type=Path, required=True)
    parser.add_argument('--check-sql', action='store_true')
    args = parser.parse_args()
    rows, original_count, manifest = expected(args.source, args.database)
    local = DOC / '.local'
    local.mkdir(exist_ok=True)
    expected_path = local / f'expected-{args.source}.json'
    expected_path.write_text(json.dumps(rows, ensure_ascii=False, sort_keys=True, indent=2) + '\n')
    preview_sha = verify_preview(rows, args.preview)
    sql_digest = verify_sql(rows, args.database, SOURCES[args.source]['source']) if args.check_sql else None
    print(json.dumps({'source': args.source, 'database': args.database,
        'originalRows': original_count, 'expectedRawRows': len(rows),
        'flatRowsCompared': original_count, 'flatCellsCompared': original_count * 14,
        'previewFieldsCompared': len(rows) * (len(FIELDS) + 1),
        'expectedSha256': sha(expected_path), 'previewSha256': preview_sha,
        'sqlChecked': bool(args.check_sql), 'sqlKeyDigestSha256': sql_digest,
        'sourceSha256': manifest['sourceSha256'], 'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
