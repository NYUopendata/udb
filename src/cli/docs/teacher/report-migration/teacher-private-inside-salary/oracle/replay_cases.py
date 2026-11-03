"""Deterministic local-only 教9 partial, rollback and retry SQL fixtures."""
import argparse
import json
from pathlib import Path

import openpyxl
import pymssql

from bootstrap_isolated import ALLOWED, TABLE, local_options
from verify_raw import SOURCE, COLUMNS, digest, oracle

PARTIAL = 'IPWEB_TEACHER9_PARTIAL_20261008'
ROLLBACK = 'IPWEB_TEACHER9_ROLLBACK_20261008'
FAULT = 'CK_TEACHER9_ACCEPTANCE_FAULT'


def connect(database):
    assert database in ALLOWED
    return pymssql.connect(**local_options(), database=database, autocommit=True)


def source_and_keys(conn):
    book = openpyxl.load_workbook(SOURCE, read_only=True, data_only=True)
    rows = list(book['工作表1'].values)[1:]
    book.close()
    cur = conn.cursor(as_dict=True)
    cur.execute('SELECT UNIVERSITY_ID,UNIVERSITY_KEY,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY')
    schools = cur.fetchall()
    keys = {}
    for row in rows:
        school_id = str(row[3])
        matches = {x['UNIVERSITY_KEY'] for x in schools
                   if str(x['UNIVERSITY_ID']).zfill(4)[-4:] == school_id
                   and x['ACTIVE'] == 'Y' and x['IS_OLD'] != 'Y'}
        assert len(matches) == 1
        keys[school_id] = next(iter(matches))
    return rows, keys


def sequence(conn):
    cur = conn.cursor(as_dict=True)
    cur.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    return cur.fetchone()['NOW_VALUE']


def partial_seed():
    conn = connect(PARTIAL)
    rows, keys = source_and_keys(conn)
    first_key = keys[str(rows[0][3])]
    cur = conn.cursor()
    for rank, suffix in [('PROF', '1'), ('AP', '2')]:
        cur.execute(f'''INSERT dbo.{TABLE} (NON_REGULAR_AVG_SALARY_KEY,
            NON_REGULAR_AVG_SALARY_SERIAL_KEY,YEAR,DATA_SOURCE,UNIVERSITY_KEY,
            OFFICIAL_POST,TEACHER_KIND,CONTRACT_RANK,AVG_SALARY,AVG_RATIO,
            HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES (%s,1,114,'MOE',%s,'In','Normal',%s,'1','1.00',
                    'Y','Y','2026/10/08 00:00:00','Robot',1)''',
            ('EEEEEEEEEEE' + suffix, first_key, rank))
    before = sequence(conn)
    conn.close()
    return {'case': 'partial_seed', 'seeded': 2, 'active': 'Y',
            'differentSalaryRatio': True, 'sequenceBefore': before, 'result': 'PASS'}


def partial_verify():
    conn = connect(PARTIAL)
    rows, keys = source_and_keys(conn)
    expected = oracle(rows, keys)
    first_key = keys[str(rows[0][3])]
    for row in expected:
        if row['UNIVERSITY_KEY'] == first_key and row['CONTRACT_RANK'] in ('PROF', 'AP'):
            row.update(AVG_SALARY='1', AVG_RATIO='1.00', ACTIVE='Y')
    cur = conn.cursor(as_dict=True)
    cur.execute(f'SELECT * FROM dbo.{TABLE}')
    observed = cur.fetchall()
    assert len(observed) == 400
    projected = [{k: r[k] for k in COLUMNS} for r in observed]
    assert digest(projected) == digest(expected)
    assert sum(r['ACTIVE'] == 'Y' for r in observed) == 2
    assert sum(r['ACTIVE'] == 'N' for r in observed) == 398
    seq = sequence(conn)
    conn.close()
    return {'case': 'partial_verify', 'targetRows': 400, 'keptPublishedRows': 2,
            'newRows': 398, 'expectedDigestSha256': digest(expected),
            'observedDigestSha256': digest(projected), 'sequenceAfter': seq, 'result': 'PASS'}


def rollback_arm():
    conn = connect(ROLLBACK)
    cur = conn.cursor()
    cur.execute(f"ALTER TABLE dbo.{TABLE} ADD CONSTRAINT {FAULT} CHECK (AVG_SALARY='__FAIL__')")
    value = sequence(conn)
    conn.close()
    return {'case': 'rollback_arm', 'sequenceBefore': value,
            'constraint': FAULT, 'result': 'PASS'}


def rollback_check():
    conn = connect(ROLLBACK)
    cur = conn.cursor()
    cur.execute(f'SELECT COUNT(*) FROM dbo.{TABLE}')
    rows = cur.fetchone()[0]
    seq = sequence(conn)
    assert rows == 0
    conn.close()
    return {'case': 'rollback_check', 'targetRows': rows,
            'sequenceAfterFailure': seq, 'result': 'PASS'}


def rollback_disarm():
    conn = connect(ROLLBACK)
    cur = conn.cursor()
    cur.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {FAULT}')
    conn.close()
    return {'case': 'rollback_disarm', 'result': 'PASS'}


def main():
    functions = {x.__name__: x for x in [partial_seed, partial_verify,
        rollback_arm, rollback_check, rollback_disarm]}
    parser = argparse.ArgumentParser()
    parser.add_argument('action', choices=sorted(functions))
    args = parser.parse_args()
    print(json.dumps(functions[args.action](), ensure_ascii=False))


if __name__ == '__main__':
    main()
