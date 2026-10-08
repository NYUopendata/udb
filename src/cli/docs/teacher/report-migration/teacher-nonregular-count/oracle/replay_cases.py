"""Local-only 教11 seed, fault, and immutable-state scans."""

import argparse
import hashlib
import json

import pymssql

from verify_original import ALLOWED, local_options, oracle

TABLE = 'MOE_NON_REGULAR_TEACHER_STATISTICS'
PARTIAL = 'IPWEB_TEACHER11_PARTIAL_20261008'
DIFF = 'IPWEB_TEACHER11_DIFF_20261008'
ROLLBACK = 'IPWEB_TEACHER11_ROLLBACK_20261008'
FAULT = 'CK_TEACHER11_ACCEPTANCE_FAULT'


def connect(database):
    assert database in ALLOWED
    return pymssql.connect(**local_options(), database=database, autocommit=True)


def digest(rows):
    return hashlib.sha256('\n'.join(sorted(json.dumps(row, ensure_ascii=False,
        sort_keys=True, default=str) for row in rows)).encode()).hexdigest()


def scan(database):
    connection = connect(database)
    cursor = connection.cursor(as_dict=True)
    cursor.execute(f'SELECT * FROM dbo.{TABLE}')
    rows = cursor.fetchall()
    cursor.execute("SELECT * FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    sequence = cursor.fetchall()
    connection.close()
    assert len(sequence) == 1
    return {'database': database, 'rows': len(rows), 'rawDigestSha256': digest(rows),
            'uniqueNaturalKeys': len({(r['YEAR'], r['DATA_SOURCE'], r['UNIVERSITY_KEY'], r['TeacherType']) for r in rows}),
            'activeY': sum(r['ACTIVE'] == 'Y' for r in rows),
            'activeN': sum(r['ACTIVE'] == 'N' for r in rows),
            'sequenceNowValue': sequence[0]['NOW_VALUE'],
            'sequenceDigestSha256': digest(sequence), 'formalWrites': 0}


def seed(database, changed):
    assert database in (PARTIAL, DIFF)
    expected, _ = oracle(database)
    candidates = [x['target'] for x in expected if x['target'] is not None]
    targets = candidates[:2] if database == PARTIAL else candidates[:1]
    connection = connect(database)
    cursor = connection.cursor()
    for i, item in enumerate(targets, 1):
        cursor.execute(f'''INSERT dbo.{TABLE} (
            NON_REGULAR_TEACHER_KEY,NON_REGULAR_TEACHER_SERIAL_KEY,YEAR,DATA_SOURCE,
            UNIVERSITY_KEY,REGULAR_TEACHER,NON_REGULAR_PROF,NON_REGULAR_AP,
            NON_REGULAR_ASST_PROF,NON_REGULAR_INSTRUCTOR,NON_REGULAR_TEACHER,
            NON_REGULAR_RATIO,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,
            TRX_USER_SERIAL_KEY,TeacherType)
            VALUES (%s,1,114,'MOE',%s,%s,%s,%s,%s,%s,%s,%s,'Y','Y',
                    '2026/10/08 00:00:00','Robot',1,%s)''',
            (f'T11P{i:08d}', item['UniversityKey'],
             item['RegularTeacher'] + (1 if changed else 0), item['Prof'], item['Ap'],
             item['AsstProf'], item['Instructor'], item['NonRegularTeacher'],
             item['Ratio'], item['TeacherType']))
    connection.close()
    return {'case': 'difference' if changed else 'partial', 'seeded': len(targets),
            'changedRegularTeacher': changed, 'state': scan(database), 'result': 'PASS'}


def arm_rollback():
    connection = connect(ROLLBACK)
    cursor = connection.cursor()
    cursor.execute(f'ALTER TABLE dbo.{TABLE} ADD CONSTRAINT {FAULT} CHECK (NON_REGULAR_TEACHER=-1)')
    connection.close()
    return {'case': 'rollback_arm', 'fault': FAULT, 'state': scan(ROLLBACK), 'result': 'PASS'}


def disarm_rollback():
    connection = connect(ROLLBACK)
    cursor = connection.cursor()
    cursor.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {FAULT}')
    connection.close()
    return {'case': 'rollback_disarm', 'state': scan(ROLLBACK), 'result': 'PASS'}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('action', choices=['scan', 'partial-seed', 'diff-seed',
                                            'rollback-arm', 'rollback-disarm'])
    parser.add_argument('--database', choices=sorted(ALLOWED))
    args = parser.parse_args()
    if args.action == 'scan':
        assert args.database
        result = scan(args.database)
    elif args.action == 'partial-seed':
        result = seed(PARTIAL, False)
    elif args.action == 'diff-seed':
        result = seed(DIFF, True)
    elif args.action == 'rollback-arm':
        result = arm_rollback()
    else:
        result = disarm_rollback()
    print(json.dumps(result, ensure_ascii=False))


if __name__ == '__main__':
    main()
