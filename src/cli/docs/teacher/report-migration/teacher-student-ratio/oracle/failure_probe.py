"""Inject a constraint failure only in the isolated 教5 acceptance DB."""

import argparse
import hashlib
import json
import os

import pymssql


DB = os.environ.get('TEACHER5_ACCEPTANCE_DB', 'IPWEB_TEACHER5_20261008')
assert DB in {'IPWEB_TEACHER5_20261008', 'IPWEB_TEACHER5_ROLLBACK_20261008'}
TABLE = 'STAT_UNIVERSITY_TEACHER_STUDENT_RATIO'
CHECK = 'CK_TEACHER5_INJECT_FAILURE'


def connect():
    raw = os.environ['TEACHER5_SQL_CONNECTION_STRING']
    parts = {k.strip().lower(): v.strip() for k, v in
             (item.split('=', 1) for item in raw.split(';') if '=' in item)}
    assert parts['server'] == '127.0.0.1,14349' and parts['database'] == DB
    return pymssql.connect(server='127.0.0.1', port=14349, user=parts['user id'],
                           password=parts['password'], database=DB, autocommit=True)


def state(cursor):
    cursor.execute(f'SELECT * FROM dbo.{TABLE} ORDER BY RPT_SEQ')
    rows = [[str(value) if value is not None else None for value in row] for row in cursor.fetchall()]
    cursor.execute("SELECT NOW_VALUE FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT'")
    sequence = str(cursor.fetchone()[0])
    payload = json.dumps(rows, ensure_ascii=False, separators=(',', ':'))
    return {'rows': rows, 'rowSha256': hashlib.sha256(payload.encode()).hexdigest(), 'sequence': sequence}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('action', choices=['seed', 'check_failure', 'remove_constraint', 'check_success', 'snapshot_success', 'check_reimport'])
    parser.add_argument('--baseline', required=True)
    args = parser.parse_args()
    db = connect()
    cur = db.cursor()
    if args.action == 'seed':
        before = state(cur)
        assert before['rows'] == []
        cur.execute(f'''INSERT dbo.{TABLE}
            (TEACHER_STUDENT_RATIO_KEY,TEACHER_STUDENT_RATIO_SERIAL_KEY,[YEAR],DATA_SOURCE,
             UNIVERSITY_KEY,STUDENT_COUNT,TEACHER_COUNT,RATIO,HAVE_DATA,ACTIVE,
             TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
            VALUES (%s,1,114,'OTHER','SENTINEL',0,0,0,'Y','N','2026/10/08 00:00:00','Robot',1)''',
                    ('SENTINEL0001',))
        cur.execute(f'ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {CHECK} CHECK (RATIO < 0)')
        baseline = state(cur)
        assert len(baseline['rows']) == 1
        with open(args.baseline, 'w') as file:
            json.dump(baseline, file)
        result = 'SEEDED_FAILURE_CONSTRAINT'
    elif args.action == 'check_failure':
        baseline = json.load(open(args.baseline))
        assert state(cur) == baseline
        result = 'ROLLBACK_EXISTING_AND_SEQUENCE_UNCHANGED'
    elif args.action == 'remove_constraint':
        cur.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {CHECK}')
        result = 'FAILURE_CONSTRAINT_REMOVED'
        current = state(cur)
    elif args.action == 'snapshot_success':
        current = state(cur)
        assert len(current['rows']) == 148
        with open(args.baseline, 'w') as file:
            json.dump(current, file)
        result = 'SUCCESS_STATE_SNAPSHOTTED'
    else:
        baseline = json.load(open(args.baseline))
        current = state(cur)
        assert current['rows'][0] == baseline['rows'][0]
        assert len(current['rows']) == 148
        if args.action == 'check_reimport':
            assert current == baseline
            result = 'REIMPORT_REJECTED_AND_STATE_UNCHANGED'
        else:
            result = 'SUCCESS_WITH_EXISTING_ROW_PRESERVED'
    db.close()
    report_state = baseline if args.action in ('seed', 'check_failure') else current
    print(json.dumps({'schema': 'teacher5.isolated-failure-probe.v1', 'database': DB,
                      'action': args.action, 'result': result,
                      'rowCount': len(report_state['rows']), 'rowSha256': report_state['rowSha256'],
                      'sequence': report_state['sequence']}, ensure_ascii=False))


if __name__ == '__main__':
    main()
