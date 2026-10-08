"""Independent original-XLSX oracle for 教9 raw SQL rows; prints digests only."""
import argparse
import hashlib
import json
import re
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path

import openpyxl
import pymssql

from bootstrap_isolated import ALLOWED, DOC, TABLE, local_options, source_ids

SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/第二次/教9.編制內專任教師平均支給數額與公立學校支給數額比較表.xlsx')
RANKS = ('PROF', 'AP', 'Asst Prof', 'INSTRUCTOR')
COLUMNS = ('YEAR', 'DATA_SOURCE', 'UNIVERSITY_KEY', 'OFFICIAL_POST',
           'TEACHER_KIND', 'CONTRACT_RANK', 'AVG_SALARY', 'AVG_RATIO',
           'NON_REGULAR_AVG_SALARY_SERIAL_KEY', 'HAVE_DATA', 'ACTIVE',
           'TRX_USER_KEY', 'TRX_USER_SERIAL_KEY')


def digest(rows):
    return hashlib.sha256('\n'.join(sorted(json.dumps(r, ensure_ascii=False,
        sort_keys=True, default=str) for r in rows)).encode()).hexdigest()


def oracle(source_rows, school_keys):
    expected = []
    for index, row in enumerate(source_rows, 2):
        assert len(row) == 15 and str(row[0]) == '114' and row[5] == '編制內' and row[6] == '一般教師'
        source_id = str(row[3])
        key = school_keys[source_id]
        for offset, rank in enumerate(RANKS):
            salary = row[7 + 2 * offset]
            ratio = row[8 + 2 * offset]
            assert isinstance(salary, int) and salary >= 0
            assert isinstance(ratio, (int, float)) and ratio >= 0
            value = (Decimal(str(ratio)) * 100).quantize(Decimal('0.01'), rounding=ROUND_HALF_UP)
            ratio_text = str(int(value)) if isinstance(ratio, int) else f'{value:.2f}'
            expected.append(dict(zip(COLUMNS, (114, 'MOE', key, 'In', 'Normal', rank,
                f'{salary:,}', ratio_text, 1, 'Y', 'N', 'Robot', 1))))
    return expected


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', required=True, choices=sorted(ALLOWED))
    parser.add_argument('--active', choices=['N', 'Y'], default='N')
    parser.add_argument('--expected-count', type=int, default=400)
    parser.add_argument('--exclude-first-row', action='store_true')
    args = parser.parse_args()
    assert hashlib.sha256(SOURCE.read_bytes()).hexdigest() == '5b20e2e76c438fa0a54ea6d59bae5f35f8c899154a5c7cf142ebd2d7a2d20b2c'
    book = openpyxl.load_workbook(SOURCE, read_only=True, data_only=True)
    source_rows = list(book['工作表1'].values)[1:]
    book.close()
    assert len(source_rows) == len(source_ids()) == 100
    conn = pymssql.connect(**local_options(), database=args.database)
    cur = conn.cursor(as_dict=True)
    cur.execute('SELECT UNIVERSITY_ID,UNIVERSITY_KEY,UNIVERSITY_NAME,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY')
    schools = cur.fetchall()
    school_keys = {}
    for school_id in source_ids():
        matches = {r['UNIVERSITY_KEY'] for r in schools
                   if str(r['UNIVERSITY_ID']).zfill(4)[-4:] == school_id
                   and r['ACTIVE'] == 'Y' and r['IS_OLD'] != 'Y'}
        assert len(matches) == 1, school_id
        school_keys[school_id] = next(iter(matches))
    expected = oracle(source_rows, school_keys)
    if args.exclude_first_row:
        expected = expected[4:]
    cur.execute('SELECT * FROM dbo.' + TABLE + ' WHERE YEAR=114 AND DATA_SOURCE=%s AND OFFICIAL_POST=%s AND TEACHER_KIND=%s',
                ('MOE', 'In', 'Normal'))
    observed = cur.fetchall()
    conn.close()
    assert len(observed) == args.expected_count, ('row count', len(observed), args.expected_count)
    for row in observed:
        assert isinstance(row['RPT_SEQ'], int) and row['RPT_SEQ'] > 0
        assert re.fullmatch(r'[0-9A-F]{12}', row['NON_REGULAR_AVG_SALARY_KEY'])
        assert re.fullmatch(r'\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}', row['TRX_DATE'])
    if args.expected_count == len(expected):
        projected = [{k: r[k] for k in COLUMNS} for r in observed]
        desired = [dict(r, ACTIVE=args.active) for r in expected]
        assert digest(projected) == digest(desired), 'Independent original-XLSX row/field oracle mismatch'
    print(json.dumps({'schema': 'teacher9.original-oracle.v1', 'database': args.database,
        'sourceRows': 100, 'expectedTargetRows': len(expected), 'observedTargetRows': len(observed),
        'expectedDigestSha256': digest(expected),
        'observedDigestSha256': digest([{k: r[k] for k in COLUMNS} for r in observed]),
        'allFieldsMatch': args.expected_count == len(expected), 'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
