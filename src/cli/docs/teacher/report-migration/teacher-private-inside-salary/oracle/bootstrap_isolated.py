"""Create a new local 教9 SQL database from the read-only formal schema snapshot.

Only the local Docker SQL instance is writable. Reference schools come from the
teacher8 isolated copy previously verified against the formal 206-row digest.
"""
import argparse
import hashlib
import json
import subprocess
from pathlib import Path

import openpyxl
import pymssql

ROOT = Path(__file__).resolve().parents[7]
DOC = ROOT / 'src/cli/docs/teacher/report-migration/teacher-private-inside-salary'
SOURCE = 'IPWEB_TEACHER_CLASS_HOUR_20261008'
ALLOWED = {'IPWEB_TEACHER9_20261008', 'IPWEB_TEACHER9_PARTIAL_20261008',
           'IPWEB_TEACHER9_ROLLBACK_20261008', 'IPWEB_TEACHER9_INVALID_20261008'}
SOURCE_MASTER_DIGEST = '03c1ac848eecb7955318eb34682c8ae3d8df5e35275d56d9b80ecc928f841385'
TABLE = 'MOE_TEACHER_AVG_SALARY'


def local_options():
    data = json.loads(subprocess.check_output(['docker', 'inspect',
        'udb-acceptance-teacher-real-20261007']))[0]
    env = dict(x.split('=', 1) for x in data['Config']['Env'] if '=' in x)
    return dict(server='127.0.0.1', port=14349, user='sa',
                password=env['MSSQL_SA_PASSWORD'])


def digest(rows):
    return hashlib.sha256('\n'.join(sorted(json.dumps(row, ensure_ascii=False,
        sort_keys=True, default=str) for row in rows)).encode()).hexdigest()


def source_ids():
    source = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/第二次/教9.編制內專任教師平均支給數額與公立學校支給數額比較表.xlsx')
    assert hashlib.sha256(source.read_bytes()).hexdigest() == '5b20e2e76c438fa0a54ea6d59bae5f35f8c899154a5c7cf142ebd2d7a2d20b2c'
    book = openpyxl.load_workbook(source, read_only=True, data_only=True)
    ids = [str(row[3]) for row in list(book['工作表1'].values)[1:]]
    book.close()
    assert len(ids) == len(set(ids)) == 100
    return ids


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', required=True, choices=sorted(ALLOWED))
    args = parser.parse_args()
    snapshot_path = DOC / 'formal-schema-readonly-snapshot.json'
    snapshot = json.loads(snapshot_path.read_text())
    assert snapshot['objectIdPresent'] and snapshot['database'] == 'HEIP_114_PRODUCTION'
    columns = snapshot['queries']['columns']['rows']
    indexes = snapshot['queries']['indexes']['rows']
    assert len(columns) == 16
    assert [x['name'] for x in indexes if x['name'].startswith('UK_')] == ['UK_' + TABLE] * 6
    opts = local_options()
    source = pymssql.connect(**opts, database=SOURCE)
    cur = source.cursor(as_dict=True)
    cur.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    schools = cur.fetchall()
    assert len(schools) == 206 and digest(schools) == SOURCE_MASTER_DIGEST
    cur.execute('SELECT UNIVERSITY_ID,UNIVERSITY_KEY,UNIVERSITY_NAME,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY')
    school_rows = cur.fetchall()
    pairs = {}
    for school_id in source_ids():
        matched = {(r['UNIVERSITY_KEY'], r['UNIVERSITY_NAME']) for r in school_rows
                   if str(r['UNIVERSITY_ID']).zfill(4)[-4:] == school_id
                   and r['ACTIVE'] == 'Y' and r['IS_OLD'] != 'Y'}
        assert len(matched) == 1, school_id
        pairs[school_id] = next(iter(matched))[0]
    assert len(set(pairs.values())) == 100
    source.close()
    admin = pymssql.connect(**opts, database='master', autocommit=True)
    cur = admin.cursor()
    cur.execute('SELECT DB_ID(%s)', (args.database,))
    assert cur.fetchone()[0] is None, 'Refusing to reuse an acceptance database'
    cur.execute(f'CREATE DATABASE [{args.database}]')
    admin.close()
    target = pymssql.connect(**opts, database=args.database, autocommit=True)
    cur = target.cursor()
    cur.execute(f'SELECT * INTO dbo.SYS_B_UNIVERSITY FROM [{SOURCE}].dbo.SYS_B_UNIVERSITY')
    cur.execute(f'SELECT * INTO dbo.SYS_SEQ FROM [{SOURCE}].dbo.SYS_SEQ')
    defs = []
    for col in columns:
        sql_type = col['type_name']
        if sql_type == 'varchar':
            sql_type += f"({col['max_length']}) COLLATE {col['collation_name']}"
        elif sql_type != 'int':
            raise ValueError(sql_type)
        defs.append(f"[{col['name']}] {sql_type}"
                    + (' IDENTITY(1,1)' if col['is_identity'] else '')
                    + (' NULL' if col['is_nullable'] else ' NOT NULL'))
    uk = [x['column_name'] for x in indexes if x['name'] == 'UK_' + TABLE]
    defs += [f'CONSTRAINT [PK_{TABLE}] PRIMARY KEY CLUSTERED ([RPT_SEQ])',
             f'CONSTRAINT [UK_{TABLE}] UNIQUE NONCLUSTERED ('
             + ','.join('[' + x + ']' for x in uk) + ')']
    cur.execute(f'CREATE TABLE dbo.{TABLE} (' + ','.join(defs) + ')')
    cur = target.cursor(as_dict=True)
    cur.execute('''SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
                  c.is_nullable,c.is_identity FROM sys.columns c JOIN sys.types t
                  ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID(%s)
                  ORDER BY c.column_id''', ('dbo.' + TABLE,))
    actual_columns = cur.fetchall()
    assert [(x['name'], x['type_name'], x['max_length'], x['is_nullable'], x['is_identity'])
            for x in actual_columns] == [(x['name'], x['type_name'], x['max_length'],
            x['is_nullable'], x['is_identity']) for x in columns]
    cur.execute(f'SELECT COUNT(*) AS n FROM dbo.{TABLE}')
    assert cur.fetchone()['n'] == 0
    out = {'schema': 'teacher9.isolated-bootstrap.v1', 'database': args.database,
           'formalSchemaSnapshotSha256': hashlib.sha256(snapshot_path.read_bytes()).hexdigest(),
           'schoolReferenceSource': SOURCE, 'schoolReferenceFullDigestSha256': SOURCE_MASTER_DIGEST,
           'schoolReferenceRows': 206, 'sourceSchoolMatches': len(pairs),
           'sourceSchoolKeyCollisions': len(pairs) - len(set(pairs.values())),
           'sourceSchoolPairsDigestSha256': digest([{'id': k, 'key': v} for k, v in pairs.items()]),
           'formalSchoolEvidence': 'teacher9 prior 206-row digest and 100 unique matches; live formal retry 18456',
           'tableColumns': len(actual_columns), 'uniqueKeyColumns': uk, 'targetRows': 0,
           'formalWrites': 0, 'result': 'PASS'}
    print(json.dumps(out, ensure_ascii=False))
    target.close()


if __name__ == '__main__':
    main()
