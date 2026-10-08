"""Independent 教7 original-XLSX oracle for JSON and isolated SQL.

Reads the approved originals directly with openpyxl. It does not import the
normalizer, mapping, CLI contract boundary, or generated flat workbooks.
"""

import argparse
import json
import os
from collections import Counter, defaultdict
from pathlib import Path

import pymssql
from openpyxl import load_workbook


SOURCE_ROOT = Path('/home/cys/external/plan-work/匯入資料')
SOURCES = (
    ('TVEDB', '11410/資訊公開/技專/第三次/教職類/113技專教7.專任教師升等通過人數及其通過比率.xlsx', 167),
    ('HEDB', '11410/資訊公開/高教/第三次/教職類/113-高教教7.專任教師升等通過人數及其通過比率.xlsx', 145),
)
HEADERS = ('學年度', '學校代碼', '學校名稱', '是否為教育部全部授權自審學校', '升等方式',
           '申請升等人數', '升等教授人數', '升等副教授人數', '升等助理教授人數')
METHODS = {
    '專門著作': 'AcademicWork',
    '專門著作(學術)': 'AcademicWork-Academic',
    '專門著作(教學實踐研究)': 'AcademicWork-PedagogicalPractice',
    '教學實踐研究(技術報告)': 'Pedagogical',
    '學位論文(文憑送審)': 'Thesis',
    '技術研發(技術報告)': 'AppliedTech',
    '文藝創作展演(作品及成就)': 'ArtWork',
    '體育競賽(作品及成就)': 'Sports',
}
RANKS = (('A', '-'), ('B', 'Prof.'), ('B', 'A.P.'), ('B', 'Asst.Prof.'))


def connect():
    raw = os.environ['TEACHER7_ACCEPTANCE_CONNECTION_STRING']
    values = {k.strip().lower(): v.strip() for k, v in
              (part.split('=', 1) for part in raw.split(';') if '=' in part)}
    server = values['server']
    database = values['database']
    assert server == '127.0.0.1,14349'
    assert database in {'IPWEB_TEACHER_REAL_20261007', 'IPWEB_TEACHER7_20261008',
                        'IPWEB_TEACHER7_ROLLBACK_20261008', 'IPWEB_TEACHER7_PARTIAL_20261008',
                        'IPWEB_TEACHER7_FINAL_20261008'}
    return pymssql.connect(server='127.0.0.1', port=14349,
                           user=values['user id'], password=values['password'], database=database)


def university_keys(connection):
    cur = connection.cursor(as_dict=True)
    cur.execute('SELECT UNIVERSITY_ID, UNIVERSITY_KEY, ACTIVE, IS_OLD FROM dbo.SYS_B_UNIVERSITY')
    candidates = defaultdict(list)
    for row in cur.fetchall():
        if row['ACTIVE'] != 'Y' or row['IS_OLD'] == 'Y':
            continue
        code = ('00' + str(row['UNIVERSITY_ID']))[-4:]
        candidates[code].append(str(row['UNIVERSITY_KEY']))
    return candidates


def expected_rows(keys):
    result = []
    sources = {}
    for data_source, path, count in SOURCES:
        rows = list(load_workbook(SOURCE_ROOT / path, read_only=True, data_only=True)['工作表1'].values)
        assert rows[0] == HEADERS and len(rows) == count + 1
        sources[data_source] = count
        for line, values in enumerate(rows[1:], 2):
            year, code, _name, auth, method, *numbers = values
            assert str(year) == '113' and auth in ('是', '否') and method.strip() in METHODS
            assert len(keys[str(code)]) == 1, (data_source, line, code)
            parsed = [int(value) for value in numbers]
            assert all(value >= 0 for value in parsed)
            for index, ((status, rank), number) in enumerate(zip(RANKS, parsed)):
                result.append({
                    'OriginalRowNumber': line, 'Year': 113, 'DataSource': data_source,
                    'UniversityId': str(code), 'UniversityKey': keys[str(code)][0],
                    'MoeAuthorize': 'Y' if auth == '是' else 'N',
                    'OriginalPromotionType': method,
                    'PromotionType': METHODS[method.strip()],
                    'PromotionStatus': status, 'Rank': rank, 'Count': number,
                    'TeacherPromotionSerialKey': 1, 'HaveData': 'Y', 'Active': 'N',
                    'TrxUserKey': 'Robot', 'TrxUserSerialKey': 1,
                })
    assert len(result) == 1248
    return result, sources


def key(row):
    return tuple(row[field] for field in
                 ('Year', 'DataSource', 'UniversityKey', 'MoeAuthorize',
                  'PromotionType', 'PromotionStatus', 'Rank'))


def compare_json(expected, path):
    data = json.loads(path.read_text())
    assert data['schema'] == 'teacher7.raw-import-preview.v1'
    assert data['sourceRows'] == 312 and data['expandedRows'] == 1248
    actual = data['rows']
    assert len(actual) == len(expected)
    assert actual == expected, next(((i + 1, wanted, got)
                                    for i, (wanted, got) in enumerate(zip(expected, actual))
                                    if wanted != got), None)
    return len(actual)


def compare_sql(expected, connection):
    cur = connection.cursor(as_dict=True)
    cur.execute("SELECT * FROM dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS WHERE [YEAR]=113 AND DATA_SOURCE IN ('TVEDB','HEDB')")
    actual = cur.fetchall()
    assert len(actual) == len(expected), (len(actual), len(expected))
    wanted_by_key = {key(row): row for row in expected}
    assert len(wanted_by_key) == len(expected)
    seen = set()
    sequences = set()
    business_keys = set()
    for row in actual:
        compact = {
            'Year': row['YEAR'], 'DataSource': row['DATA_SOURCE'],
            'UniversityKey': row['UNIVERSITY_KEY'], 'MoeAuthorize': row['MOE_AUTHORIZE'],
            'PromotionType': row['PROMOTION_TYPE'], 'PromotionStatus': row['PROMOTION_STATUS'],
            'Rank': row['RANK'], 'Count': row['COUNT'],
        }
        identity = key(compact)
        assert identity in wanted_by_key and identity not in seen
        seen.add(identity)
        wanted = wanted_by_key[identity]
        for source_field, target_field in (
            ('Year', 'YEAR'), ('DataSource', 'DATA_SOURCE'), ('UniversityKey', 'UNIVERSITY_KEY'),
            ('MoeAuthorize', 'MOE_AUTHORIZE'), ('PromotionType', 'PROMOTION_TYPE'),
            ('PromotionStatus', 'PROMOTION_STATUS'), ('Rank', 'RANK'), ('Count', 'COUNT'),
            ('TeacherPromotionSerialKey', 'TEACHER_PROMOTION_SERIAL_KEY'),
            ('HaveData', 'HAVE_DATA'), ('Active', 'ACTIVE'),
            ('TrxUserKey', 'TRX_USER_KEY'), ('TrxUserSerialKey', 'TRX_USER_SERIAL_KEY')):
            assert wanted[source_field] == row[target_field], (identity, source_field)
        assert row['RPT_SEQ'] > 0 and row['RPT_SEQ'] not in sequences
        sequences.add(row['RPT_SEQ'])
        assert len(row['TEACHER_PROMOTION_KEY']) == 12
        assert row['TEACHER_PROMOTION_KEY'] not in business_keys
        business_keys.add(row['TEACHER_PROMOTION_KEY'])
        assert len(row['TRX_DATE']) == 19
    assert seen == set(wanted_by_key)
    return len(actual)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--preview', type=Path, required=True)
    parser.add_argument('--sql', action='store_true')
    args = parser.parse_args()
    connection = connect()
    expected, sources = expected_rows(university_keys(connection))
    json_rows = compare_json(expected, args.preview)
    sql_rows = compare_sql(expected, connection) if args.sql else None
    connection.close()
    sums = Counter()
    for row in expected:
        sums[row['PromotionStatus'], row['Rank']] += row['Count']
    print(json.dumps({'schema': 'teacher7.independent-original-oracle.v1',
                      'sourceRows': sources, 'expandedRows': len(expected),
                      'jsonRowsCompared': json_rows, 'sqlRowsCompared': sql_rows,
                      'cellDifferences': 0, 'countSums': {
                          f'{status}:{rank}': value for (status, rank), value in sorted(sums.items())},
                      'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
