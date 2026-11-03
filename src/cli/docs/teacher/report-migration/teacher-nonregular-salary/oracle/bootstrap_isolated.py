"""Create named local-only 教10 acceptance databases from verified read-only sources."""

import argparse
import hashlib
import json
import subprocess
from pathlib import Path

import pymssql

ROOT = Path(__file__).resolve().parents[7]
DOC = ROOT / 'src/cli/docs/teacher/report-migration/teacher-nonregular-salary'
SOURCE = 'IPWEB_TEACHER_CLASS_HOUR_20261008'
ALLOWED = {
    'IPWEB_TEACHER10_MAIN_20261008',
    'IPWEB_TEACHER10_PARTIAL_20261008',
    'IPWEB_TEACHER10_HIST_20261008',
    'IPWEB_TEACHER10_ROLLBACK_20261008',
    'IPWEB_TEACHER10_INVALID_20261008',
    'IPWEB_TEACHER10_INDEPENDENT_20261008',
}
SOURCE_MASTER_DIGEST = '03c1ac848eecb7955318eb34682c8ae3d8df5e35275d56d9b80ecc928f841385'
TABLE = 'MOE_TEACHER_AVG_SALARY'


def local_options():
    data = json.loads(subprocess.check_output(
        ['docker', 'inspect', 'udb-acceptance-teacher-real-20261007']))[0]
    env = dict(value.split('=', 1) for value in data['Config']['Env'] if '=' in value)
    return dict(server='127.0.0.1', port=14349, user='sa',
                password=env['MSSQL_SA_PASSWORD'])


def digest(rows):
    return hashlib.sha256('\n'.join(sorted(json.dumps(row, ensure_ascii=False,
        sort_keys=True, default=str) for row in rows)).encode()).hexdigest()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', choices=sorted(ALLOWED), required=True)
    args = parser.parse_args()
    snapshot_path = DOC.parent / 'teacher-private-inside-salary/formal-schema-readonly-snapshot.json'
    snapshot = json.loads(snapshot_path.read_text())
    assert snapshot['objectIdPresent'] and snapshot['database'] == 'HEIP_114_PRODUCTION'
    columns = snapshot['queries']['columns']['rows']
    indexes = snapshot['queries']['indexes']['rows']
    assert len(columns) == 16
    uk = [x['column_name'] for x in indexes if x['name'] == 'UK_' + TABLE]
    assert uk == ['YEAR', 'DATA_SOURCE', 'UNIVERSITY_KEY', 'OFFICIAL_POST',
                  'TEACHER_KIND', 'CONTRACT_RANK']
    opts = local_options()
    source = pymssql.connect(**opts, database=SOURCE)
    cursor = source.cursor(as_dict=True)
    cursor.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    schools = cursor.fetchall()
    assert len(schools) == 206 and digest(schools) == SOURCE_MASTER_DIGEST
    source.close()

    admin = pymssql.connect(**opts, database='master', autocommit=True)
    cursor = admin.cursor()
    cursor.execute('SELECT DB_ID(%s)', (args.database,))
    assert cursor.fetchone()[0] is None, 'Refusing to reuse an acceptance database'
    cursor.execute(f'CREATE DATABASE [{args.database}]')
    admin.close()

    target = pymssql.connect(**opts, database=args.database, autocommit=True)
    cursor = target.cursor()
    cursor.execute(f'SELECT * INTO dbo.SYS_B_UNIVERSITY FROM [{SOURCE}].dbo.SYS_B_UNIVERSITY')
    cursor.execute(f'SELECT * INTO dbo.SYS_SEQ FROM [{SOURCE}].dbo.SYS_SEQ')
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
    defs += [f'CONSTRAINT [PK_{TABLE}] PRIMARY KEY CLUSTERED ([RPT_SEQ])',
             f'CONSTRAINT [UK_{TABLE}] UNIQUE NONCLUSTERED ('
             + ','.join('[' + value + ']' for value in uk) + ')']
    cursor.execute(f'CREATE TABLE dbo.{TABLE} (' + ','.join(defs) + ')')
    cursor = target.cursor(as_dict=True)
    cursor.execute('''SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
                  c.is_nullable,c.is_identity FROM sys.columns c JOIN sys.types t
                  ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID(%s)
                  ORDER BY c.column_id''', ('dbo.' + TABLE,))
    actual = cursor.fetchall()
    assert [(x['name'], x['type_name'], x['max_length'], x['is_nullable'], x['is_identity'])
            for x in actual] == [(x['name'], x['type_name'], x['max_length'],
            x['is_nullable'], x['is_identity']) for x in columns]
    cursor.execute(f'SELECT COUNT(*) AS n FROM dbo.{TABLE}')
    assert cursor.fetchone()['n'] == 0
    print(json.dumps({'database': args.database, 'sourceReferenceDatabase': SOURCE,
        'schoolRows': 206, 'schoolDigestSha256': SOURCE_MASTER_DIGEST,
        'formalSchemaSnapshotSha256': hashlib.sha256(snapshot_path.read_bytes()).hexdigest(),
        'tableColumns': len(actual), 'uniqueKey': uk, 'targetRows': 0,
        'formalWrites': 0, 'result': 'PASS'}, ensure_ascii=False))
    target.close()


if __name__ == '__main__':
    main()
