"""Independent 教11 original XLSX XML oracle; no normalization mapping/runtime imports."""

import argparse
import hashlib
import json
import re
import subprocess
import zipfile
from collections import Counter
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path
from xml.etree import ElementTree as ET

import pymssql

ROOT = Path(__file__).resolve().parents[7]
DOC = ROOT / 'src/cli/docs/teacher/report-migration/teacher-nonregular-count'
LOCAL = ROOT / 'src/cli/.local/teacher-nonregular-count-gate2'
SOURCES = {
    'tvedb': ('技職司/教11. 教育部技職編制外專任教師數及其比率-以「校」統計(每年10月).xlsx',
              '工作表1', 219, 'fd04033afcfaf4a34b2c6110fb2b33e723fb3a1fa8b91c3448fddbc9635dd9e9'),
    'hedb-main': ('高教司/教11. 教育部編制外專任教師數及其比率-以「校」統計(每年10月).xlsx',
                  '工作表2', 222, 'fb1dd3f63b13a4e9641d80355c1a6342e49522606159371e33d88295805ad3cc'),
    'hedb-correction': ('高教司/教11. 教育部編制外專任教師數及其比率-以「校」統計(每年10月) - 修正.xlsx',
                        '工作表1', 6, '67ccc74cec06ffc644b84ee0984510e17c3747bbcf1f7d50dac0ce9d84a6ca52'),
}
SOURCE_ROOT = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
KINDS = {'專案教學人員': 'Project', '專業技術人員': 'Technical',
         '專業技術教師': 'TechnicalTeacher'}
FIELDS = ('UniversityKey', 'DataSource', 'TeacherType', 'RegularTeacher',
          'NonRegularTeacher', 'Prof', 'Ap', 'AsstProf', 'Instructor', 'Ratio')
XML = '{http://schemas.openxmlformats.org/spreadsheetml/2006/main}'
ALLOWED = {
    'IPWEB_TEACHER11_MAIN_20261008', 'IPWEB_TEACHER11_PARTIAL_20261008',
    'IPWEB_TEACHER11_DIFF_20261008', 'IPWEB_TEACHER11_ROLLBACK_20261008',
}


def sha(path):
    return hashlib.sha256(Path(path).read_bytes()).hexdigest()


def local_options():
    item = json.loads(subprocess.check_output(
        ['docker', 'inspect', 'udb-acceptance-teacher-real-20261007']))[0]
    env = dict(x.split('=', 1) for x in item['Config']['Env'] if '=' in x)
    return dict(server='127.0.0.1', port=14349, user='sa',
                password=env['MSSQL_SA_PASSWORD'])


def xlsx_cells(path, sheet_name):
    with zipfile.ZipFile(path) as archive:
        workbook = ET.fromstring(archive.read('xl/workbook.xml'))
        sheets = workbook.find(XML + 'sheets')
        assert [x.attrib['name'] for x in sheets] == [sheet_name]
        shared = []
        if 'xl/sharedStrings.xml' in archive.namelist():
            strings = ET.fromstring(archive.read('xl/sharedStrings.xml'))
            shared = [''.join(n.text or '' for n in item.iter(XML + 't'))
                      for item in strings.findall(XML + 'si')]
        root = ET.fromstring(archive.read('xl/worksheets/sheet1.xml'))
        result = {}
        for row in root.iter(XML + 'row'):
            line = int(row.attrib['r'])
            cells = [''] * 13
            for cell in row.findall(XML + 'c'):
                address = cell.attrib['r']
                letters = re.match(r'[A-Z]+', address).group()
                col = 0
                for letter in letters:
                    col = col * 26 + ord(letter) - ord('A') + 1
                if col > 13:
                    continue
                value = cell.find(XML + 'v')
                raw = value.text if value is not None and value.text is not None else ''
                if cell.attrib.get('t') == 's':
                    raw = shared[int(raw)]
                elif cell.attrib.get('t') == 'inlineStr':
                    raw = ''.join(n.text or '' for n in cell.iter(XML + 't'))
                cells[col - 1] = raw
            result[line] = cells
        return result


def school_keys(database):
    assert database in ALLOWED
    connection = pymssql.connect(**local_options(), database=database)
    cursor = connection.cursor(as_dict=True)
    cursor.execute('SELECT UNIVERSITY_ID,UNIVERSITY_KEY,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY')
    schools = cursor.fetchall()
    connection.close()
    assert len(schools) == 206
    keys = {}
    for school in schools:
        if school['ACTIVE'] != 'Y' or school['IS_OLD'] == 'Y':
            continue
        code = str(school['UNIVERSITY_ID']).zfill(4)[-4:]
        keys.setdefault(code, set()).add(school['UNIVERSITY_KEY'])
    return {code: next(iter(values)) for code, values in keys.items() if len(values) == 1}


def ratio(raw):
    value = Decimal(raw).quantize(Decimal('0.01'), rounding=ROUND_HALF_UP)
    text = format(value, 'f')
    return text.rstrip('0').rstrip('.') if '.' in text else text


def oracle(database):
    originals, flat_paths = {}, {}
    for source, (relative, sheet, count, expected_sha) in SOURCES.items():
        path = SOURCE_ROOT / relative
        assert sha(path) == expected_sha, source
        flats = list((LOCAL / source).glob('*.normalized.xlsx'))
        assert len(flats) == 1, source
        flat_paths[source] = flats[0]
        raw = xlsx_cells(path, sheet)
        flat = xlsx_cells(flats[0], sheet)
        assert all(all(value == '' for value in cells)
                   for line, cells in raw.items() if line > count + 1), source
        assert [line for line in sorted(raw) if line <= count + 1] == list(range(1, count + 2)), source
        assert sorted(flat) == list(range(1, count + 2)), source
        for line in range(1, count + 2):
            assert raw[line] == flat[line], (source, line)
        originals[source] = raw
    keys = school_keys(database)
    output = []
    for source, rows in originals.items():
        for line in sorted(rows):
            if line == 1 or line > SOURCES[source][2] + 1:
                continue
            cells = rows[line]
            assert cells[0] == '114' and len(cells) == 13
            code, kind = cells[3], cells[5]
            assert re.fullmatch(r'[0-9A-Z]{4}', code) and kind in KINDS
            assert code in keys, (source, line, code)
            fate = ('excluded' if source == 'hedb-main' and code == '1195' else
                    'superseded' if source == 'hedb-main' and code == '1125' else 'ready')
            target = None
            if fate == 'ready':
                numbers = [int(Decimal(x)) for x in cells[6:12]]
                assert all(n >= 0 for n in numbers)
                assert sum(numbers[2:]) == numbers[1]
                expected_ratio = ratio(cells[12])
                assert numbers[0] > 0
                assert expected_ratio == ratio(Decimal(numbers[1]) * 100 / Decimal(numbers[0]))
                assert len(expected_ratio) <= 6
                target = dict(UniversityId=code, UniversityKey=keys[code],
                              DataSource='MOE', TeacherType=KINDS[kind],
                              RegularTeacher=numbers[0], NonRegularTeacher=numbers[1],
                              Prof=numbers[2], Ap=numbers[3], AsstProf=numbers[4],
                              Instructor=numbers[5], Ratio=expected_ratio)
            output.append(dict(source=source, sourceRowNumber=line,
                               originalCells=cells, status=fate, target=target))
    assert len(output) == 447
    assert Counter(x['status'] for x in output) == {'ready': 441, 'excluded': 3, 'superseded': 3}
    targets = [x['target'] for x in output if x['target']]
    assert len({(x['UniversityKey'], x['TeacherType']) for x in targets}) == 441
    return output, flat_paths


def verify_preview(expected, path):
    preview = json.loads(Path(path).read_text())
    assert preview['success'] and preview['transactionStatus'] == 'preview'
    actual = {(x['source'], x['sourceRowNumber']): x for x in preview['rows']}
    assert len(actual) == len(expected) == 447
    for row in expected:
        key = row['source'], row['sourceRowNumber']
        got = actual[key]
        assert got['originalCells'] == row['originalCells'], key
        assert got['status'] == row['status'], key
        if row['target'] is not None:
            for field, value in row['target'].items():
                assert got['target'][field] == value, (key, field)
        else:
            assert got['target'] is None
    assert preview['totals']['ready'] == 441
    return len(expected) * 13, 441 * 11


def verify_sql(expected, database, published_existing=0):
    assert database in ALLOWED
    connection = pymssql.connect(**local_options(), database=database)
    cursor = connection.cursor(as_dict=True)
    cursor.execute('SELECT * FROM dbo.MOE_NON_REGULAR_TEACHER_STATISTICS WHERE YEAR=114 AND DATA_SOURCE=%s', ('MOE',))
    actual = cursor.fetchall()
    connection.close()
    assert len(actual) == 441
    by_key = {(x['UNIVERSITY_KEY'], x['TeacherType']): x for x in actual}
    assert len(by_key) == 441
    for item in expected:
        target = item['target']
        if target is None:
            continue
        key = target['UniversityKey'], target['TeacherType']
        row = by_key[key]
        for field, name in [('RegularTeacher', 'REGULAR_TEACHER'),
                            ('NonRegularTeacher', 'NON_REGULAR_TEACHER'),
                            ('Prof', 'NON_REGULAR_PROF'), ('Ap', 'NON_REGULAR_AP'),
                            ('AsstProf', 'NON_REGULAR_ASST_PROF'),
                            ('Instructor', 'NON_REGULAR_INSTRUCTOR'),
                            ('Ratio', 'NON_REGULAR_RATIO')]:
            assert row[name] == target[field], (key, name)
        assert row['NON_REGULAR_TEACHER_SERIAL_KEY'] == 1
        assert row['HAVE_DATA'] == 'Y'
        expected_active = 'Y' if row['NON_REGULAR_TEACHER_KEY'].startswith('T11P') else 'N'
        assert row['ACTIVE'] == expected_active
        assert row['TRX_USER_KEY'] == 'Robot' and row['TRX_USER_SERIAL_KEY'] == 1
        assert len(row['NON_REGULAR_TEACHER_KEY']) == 12
        assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}', row['TRX_DATE'])
        assert row['RPT_SEQ'] > 0
    assert sum(x['ACTIVE'] == 'Y' for x in actual) == published_existing
    return len(actual) * 12


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', choices=sorted(ALLOWED), required=True)
    parser.add_argument('--preview', type=Path, required=True)
    parser.add_argument('--check-sql', action='store_true')
    parser.add_argument('--published-existing', type=int, default=0)
    args = parser.parse_args()
    expected, flats = oracle(args.database)
    original_cells, raw_fields = verify_preview(expected, args.preview)
    sql_fields = verify_sql(expected, args.database, args.published_existing) if args.check_sql else 0
    output = {'schema': 'teacher11.gate4.original-oracle.v1', 'database': args.database,
              'sourceHashes': {key: spec[3] for key, spec in SOURCES.items()},
              'flatHashes': {key: sha(value) for key, value in flats.items()},
              'originalRows': len(expected), 'originalCellsCompared': original_cells,
              'previewRawFieldsCompared': raw_fields, 'sqlFieldsCompared': sql_fields,
              'expectedRawRows': 441, 'previewSha256': sha(args.preview),
              'sqlChecked': args.check_sql, 'formalWrites': 0, 'result': 'PASS'}
    print(json.dumps(output, ensure_ascii=False))


if __name__ == '__main__':
    main()
