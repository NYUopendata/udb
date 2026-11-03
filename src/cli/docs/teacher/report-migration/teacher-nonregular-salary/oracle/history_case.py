"""Seed old 0007 key and verify eight new-key records in local SQL only."""

import argparse
import hashlib
import json

import pymssql

from bootstrap_isolated import local_options
from verify_raw import expected

DB = 'IPWEB_TEACHER10_HIST_20261008'
OLD = '0000000A4983'
CURRENT = '00001820B2E6'


def digest(rows):
    return hashlib.sha256('\n'.join(sorted(json.dumps(row, ensure_ascii=False,
        sort_keys=True, default=str) for row in rows)).encode()).hexdigest()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--action', choices=('seed', 'verify'), required=True)
    args = parser.parse_args()
    expected_rows, _, _ = expected('hedb', DB)
    source_rows = [row for row in expected_rows if row['UNIVERSITY_KEY'] == CURRENT]
    assert len(source_rows) == 8
    connection = pymssql.connect(**local_options(), database=DB)
    cursor = connection.cursor(as_dict=True)
    if args.action == 'seed':
        for index, row in enumerate(source_rows):
            cursor.execute('''INSERT INTO dbo.MOE_TEACHER_AVG_SALARY
                (NON_REGULAR_AVG_SALARY_KEY,NON_REGULAR_AVG_SALARY_SERIAL_KEY,
                 YEAR,DATA_SOURCE,UNIVERSITY_KEY,OFFICIAL_POST,TEACHER_KIND,
                 CONTRACT_RANK,AVG_SALARY,AVG_RATIO,HAVE_DATA,ACTIVE,TRX_DATE,
                 TRX_USER_KEY,TRX_USER_SERIAL_KEY)
                VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)''',
                (f'{999999999900 + index:012d}', 1, 114, 'HEDB', OLD, 'Out',
                 row['TEACHER_KIND'], row['CONTRACT_RANK'], row['AVG_SALARY'],
                 row['AVG_RATIO'], 'Y', 'Y', '2020/01/01 00:00:00', 'Robot', 1))
        connection.commit()
    cursor.execute('SELECT * FROM dbo.MOE_TEACHER_AVG_SALARY WHERE YEAR=114 AND DATA_SOURCE=%s AND UNIVERSITY_KEY=%s', ('HEDB', OLD))
    old_rows = cursor.fetchall()
    assert len(old_rows) == 8
    old_digest = digest(old_rows)
    cursor.execute('SELECT * FROM dbo.MOE_TEACHER_AVG_SALARY WHERE YEAR=114 AND DATA_SOURCE=%s AND UNIVERSITY_KEY=%s', ('HEDB', CURRENT))
    new_rows = cursor.fetchall()
    if args.action == 'verify':
        assert len(new_rows) == 8
        old_natural = {(row['TEACHER_KIND'], row['CONTRACT_RANK']) for row in old_rows}
        new_natural = {(row['TEACHER_KIND'], row['CONTRACT_RANK']) for row in new_rows}
        assert old_natural == new_natural and len(new_natural) == 8
        assert all(row['UNIVERSITY_KEY'] == CURRENT and row['ACTIVE'] == 'N' for row in new_rows)
    else:
        assert len(new_rows) == 0
    cursor.execute("SELECT COUNT(*) AS n FROM dbo.MOE_TEACHER_AVG_SALARY WHERE YEAR=114 AND DATA_SOURCE='HEDB'")
    total = cursor.fetchone()['n']
    connection.close()
    print(json.dumps({'action': args.action, 'database': DB,
        'oldUniversityKey': OLD, 'currentUniversityKey': CURRENT,
        'oldKeyRows': len(old_rows), 'oldRowsSha256': old_digest,
        'currentKeyRows': len(new_rows), 'hedbRows': total,
        'formalWrites': 0, 'result': 'PASS'}, ensure_ascii=False))


if __name__ == '__main__':
    main()
