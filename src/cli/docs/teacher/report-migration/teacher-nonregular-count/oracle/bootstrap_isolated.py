"""Create only named local 教11 acceptance databases from formal read-only schema."""

import argparse
import hashlib
import json
from pathlib import Path

import pymssql

from verify_original import ALLOWED, DOC, local_options

REFERENCE = 'IPWEB_TEACHER_CLASS_HOUR_20261008'
SCHOOL_DIGEST = '03c1ac848eecb7955318eb34682c8ae3d8df5e35275d56d9b80ecc928f841385'
TABLE = 'MOE_NON_REGULAR_TEACHER_STATISTICS'


def digest(rows):
    return hashlib.sha256('\n'.join(sorted(json.dumps(row, ensure_ascii=False,
        sort_keys=True, default=str) for row in rows)).encode()).hexdigest()


def bootstrap(database):
    assert database in ALLOWED
    snapshot_path = DOC / 'evidence/formal-schema-readonly-snapshot.json'
    snapshot = json.loads(snapshot_path.read_text())
    assert snapshot['database'] == 'HEIP_114_PRODUCTION'
    columns = snapshot['queries']['columns']['rows']
    indexes = snapshot['queries']['indexes']['rows']
    assert len(columns) == 19
    uk = [x['column_name'] for x in indexes if x['name'] == 'UK_' + TABLE]
    assert uk == ['YEAR', 'DATA_SOURCE', 'UNIVERSITY_KEY', 'TeacherType']
    opts = local_options()
    source = pymssql.connect(**opts, database=REFERENCE)
    cursor = source.cursor(as_dict=True)
    cursor.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    schools = cursor.fetchall()
    assert len(schools) == 206 and digest(schools) == SCHOOL_DIGEST
    source.close()

    admin = pymssql.connect(**opts, database='master', autocommit=True)
    cursor = admin.cursor()
    cursor.execute('SELECT DB_ID(%s)', (database,))
    assert cursor.fetchone()[0] is None, 'Refusing to reuse acceptance database'
    cursor.execute(f'CREATE DATABASE [{database}]')
    admin.close()

    target = pymssql.connect(**opts, database=database, autocommit=True)
    cursor = target.cursor()
    cursor.execute(f'SELECT * INTO dbo.SYS_B_UNIVERSITY FROM [{REFERENCE}].dbo.SYS_B_UNIVERSITY')
    cursor.execute(f'SELECT * INTO dbo.SYS_SEQ FROM [{REFERENCE}].dbo.SYS_SEQ')
    defs = []
    for col in columns:
        sql_type = col['type_name']
        if sql_type == 'varchar':
            sql_type += f"({col['max_length']}) COLLATE {col['collation_name']}"
        elif sql_type != 'int':
            raise ValueError(sql_type)
        default = col['default_definition']
        defs.append(f"[{col['name']}] {sql_type}"
                    + (' IDENTITY(1,1)' if col['is_identity'] else '')
                    + (' NULL' if col['is_nullable'] else ' NOT NULL')
                    + (f' DEFAULT {default}' if default else ''))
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
    target.close()
    return {'schema': 'teacher11.gate4.bootstrap.v1', 'database': database,
            'formalSchemaSnapshotSha256': hashlib.sha256(snapshot_path.read_bytes()).hexdigest(),
            'schoolRows': 206, 'schoolDigestSha256': SCHOOL_DIGEST,
            'tableColumns': 19, 'uniqueKey': uk, 'targetRows': 0,
            'formalWrites': 0, 'result': 'PASS'}


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', choices=sorted(ALLOWED), required=True)
    args = parser.parse_args()
    print(json.dumps(bootstrap(args.database), ensure_ascii=False))
