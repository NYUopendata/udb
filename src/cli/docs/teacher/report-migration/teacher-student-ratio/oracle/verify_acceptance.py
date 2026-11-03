"""Independent raw-XLSX oracle for 教5 JSON preview and isolated SQL rows."""

import argparse
import hashlib
import json
import os
from datetime import datetime
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path

import pymssql
from openpyxl import load_workbook


HEADERS = ('學年度', '設立別', '學校類別', '學校代碼', '學校名稱', '日間學生數', '日間專任教師(含助教)', '日間生師比')


def db_connection():
    raw = os.environ['TEACHER5_SQL_CONNECTION_STRING']
    parts = {k.strip().lower(): v.strip() for k, v in
             (item.split('=', 1) for item in raw.split(';') if '=' in item)}
    assert parts['server'] == '127.0.0.1,14349' and parts['database'] in {
        'IPWEB_TEACHER5_20261008', 'IPWEB_TEACHER5_ROLLBACK_20261008'}
    return pymssql.connect(server='127.0.0.1', port=14349, user=parts['user id'],
                           password=parts['password'], database=parts['database'])


def independent_expected(source, universities):
    rows = list(load_workbook(source, read_only=True, data_only=True)['工作表1'].values)
    assert rows[0] == HEADERS and len(rows) == 148
    lookup = {}
    for u in universities:
        if u['ACTIVE'] != 'Y' or u['IS_OLD'] == 'Y':
            continue
        code = ('00' + str(u['UNIVERSITY_ID']))[-4:]
        lookup.setdefault(code, []).append(str(u['UNIVERSITY_KEY']))
    result = {}
    for number, row in enumerate(rows[1:], 2):
        assert len(row) == 8 and all(value is not None for value in row), number
        year, _build, _kind, code, _name, students, teachers, ratio = row
        assert str(year) == '114' and isinstance(students, int) and isinstance(teachers, int)
        assert students >= 0 and teachers >= 0
        candidates = lookup.get(str(code), [])
        assert len(candidates) == 1, (number, str(code), len(candidates))
        university_key = candidates[0]
        assert university_key not in result, number
        result[university_key] = {
            'OriginalRowNumber': number, 'Year': 114, 'UniversityId': str(code),
            'UniversityKey': university_key, 'StudentCount': students, 'TeacherCount': teachers,
            'Ratio': Decimal(str(ratio)).quantize(Decimal('0.01'), rounding=ROUND_HALF_UP),
            'DataSource': 'STAT', 'HaveData': 'Y', 'Active': 'N',
            'SerialKey': 1, 'TrxUserKey': 'Robot', 'TrxUserSerialKey': 1,
        }
    assert len(result) == 147
    return result


def compare_preview(expected, preview):
    data = json.loads(preview.read_text())
    assert data['schema'] == 'teacher5.raw-import-preview.v1' and len(data['rows']) == 147
    seen = set()
    for actual in data['rows']:
        key = actual['UniversityKey']
        assert key in expected and key not in seen
        seen.add(key)
        wanted = expected[key]
        assert set(actual) == set(wanted)
        for field in wanted:
            value = Decimal(str(actual[field])) if field == 'Ratio' else actual[field]
            assert value == wanted[field], (field, wanted['OriginalRowNumber'])
    assert seen == set(expected)


def compare_sql(expected, connection):
    cur = connection.cursor(as_dict=True)
    cur.execute("SELECT * FROM dbo.STAT_UNIVERSITY_TEACHER_STUDENT_RATIO WHERE [YEAR]=114 AND DATA_SOURCE='STAT'")
    rows = cur.fetchall()
    assert len(rows) == 147
    seen = set()
    rpt_sequences = set()
    business_keys = set()
    trx_dates = set()
    for actual in rows:
        key = str(actual['UNIVERSITY_KEY'])
        assert key in expected and key not in seen
        seen.add(key)
        wanted = expected[key]
        fields = {
            'YEAR': 'Year', 'DATA_SOURCE': 'DataSource', 'UNIVERSITY_KEY': 'UniversityKey',
            'STUDENT_COUNT': 'StudentCount', 'TEACHER_COUNT': 'TeacherCount', 'RATIO': 'Ratio',
            'HAVE_DATA': 'HaveData', 'ACTIVE': 'Active',
            'TEACHER_STUDENT_RATIO_SERIAL_KEY': 'SerialKey',
            'TRX_USER_KEY': 'TrxUserKey', 'TRX_USER_SERIAL_KEY': 'TrxUserSerialKey',
        }
        for actual_field, expected_field in fields.items():
            assert actual[actual_field] == wanted[expected_field], (actual_field, wanted['OriginalRowNumber'])
        assert isinstance(actual['RPT_SEQ'], int) and actual['RPT_SEQ'] > 0
        assert actual['RPT_SEQ'] not in rpt_sequences
        rpt_sequences.add(actual['RPT_SEQ'])
        business_key = str(actual['TEACHER_STUDENT_RATIO_KEY'])
        assert len(business_key) == 12 and int(business_key, 16) > 0
        assert business_key not in business_keys
        business_keys.add(business_key)
        stamp = str(actual['TRX_DATE'])
        assert len(stamp) == 19 and datetime.strptime(stamp, '%Y/%m/%d %H:%M:%S').strftime('%Y/%m/%d %H:%M:%S') == stamp
        trx_dates.add(stamp)
    assert seen == set(expected)
    assert len(rpt_sequences) == 147
    assert business_keys == {format(number, '012X') for number in range(1, 148)}
    assert len(trx_dates) == 1
    cur.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    assert int(cur.fetchone()['NOW_VALUE']) == 147
    return rows


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--source', required=True, type=Path)
    parser.add_argument('--preview', required=True, type=Path)
    parser.add_argument('--sql', action='store_true')
    args = parser.parse_args()
    db = db_connection()
    cur = db.cursor(as_dict=True)
    cur.execute('SELECT UNIVERSITY_ID,UNIVERSITY_KEY,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY')
    universities = cur.fetchall()
    expected = independent_expected(args.source, universities)
    compare_preview(expected, args.preview)
    sql_rows = compare_sql(expected, db) if args.sql else []
    db.close()
    digest = hashlib.sha256(json.dumps([
        (key, str(value['Ratio']), value['StudentCount'], value['TeacherCount'])
        for key, value in sorted(expected.items())], ensure_ascii=False).encode()).hexdigest()
    print(json.dumps({'schema': 'teacher5.independent-oracle.v1', 'sourceRows': len(expected),
                      'sourceSha256': hashlib.sha256(args.source.read_bytes()).hexdigest(),
                      'referenceRows': len(universities), 'previewRows': len(expected),
                      'sqlRows': len(sql_rows), 'rowFieldDifferences': 0,
                      'studentCountSum': sum(v['StudentCount'] for v in expected.values()),
                      'teacherCountSum': sum(v['TeacherCount'] for v in expected.values()),
                      'dynamicColumnChecks': 'business keys 000000000001..000000000093 unique; SEQ_RPT=147; TRX_DATE one parseable yyyy/MM/dd HH:mm:ss; RPT_SEQ positive unique; failure identity gap allowed' if args.sql else None,
                      'expectedDigest': digest, 'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
