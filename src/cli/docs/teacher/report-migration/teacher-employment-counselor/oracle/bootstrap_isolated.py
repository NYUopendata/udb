"""Create new local 教8 acceptance databases from verified read-only reference snapshots."""

import argparse
import hashlib
import json
from pathlib import Path

import pymssql


ROOT = Path(__file__).resolve().parents[7]
SOURCE = 'IPWEB_TEACHER_CLASS_HOUR_20261008'
FORMAL_MASTER_DIGEST = '03c1ac848eecb7955318eb34682c8ae3d8df5e35275d56d9b80ecc928f841385'
ALLOWED = {'IPWEB_TEACHER8_20261008', 'IPWEB_TEACHER8_PARTIAL_20261008',
           'IPWEB_TEACHER8_ROLLBACK_20261008', 'IPWEB_TEACHER8_INVALID_20261008'}
TABLE = 'SIRD_EMPLOYMENT_COUNSELOR'


def options():
    path = ROOT / 'src/cli/.local/teacher-class-hour-acceptance-20261008/appsettings.local.json'
    raw = json.loads(path.read_text())['ConnectionStrings']['Opendata']
    parts = {k.strip().lower(): v.strip() for k, v in
             (piece.split('=', 1) for piece in raw.split(';') if '=' in piece)}
    assert parts['server'] == '127.0.0.1,14349' and parts['database'] == SOURCE
    return dict(server='127.0.0.1', port=14349,
                user=parts['user id'], password=parts['password'])


def digest(rows):
    lines = sorted(json.dumps(row, ensure_ascii=False, sort_keys=True, default=str) for row in rows)
    return hashlib.sha256('\n'.join(lines).encode()).hexdigest()


def metadata(conn):
    cursor = conn.cursor(as_dict=True)
    cursor.execute('''SELECT c.column_id,c.name,t.name AS type_name,c.max_length,c.is_nullable,c.is_identity
                      FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
                      WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id''', ('dbo.' + TABLE,))
    columns = cursor.fetchall()
    cursor.execute('''SELECT i.name,i.is_unique,i.is_primary_key,i.type_desc,
                             ic.key_ordinal,c.name AS column_name
                      FROM sys.indexes i
                      JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
                      JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
                      WHERE i.object_id=OBJECT_ID(%s) AND ic.key_ordinal>0
                      ORDER BY i.name,ic.key_ordinal''', ('dbo.' + TABLE,))
    return columns, cursor.fetchall()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', required=True, choices=sorted(ALLOWED))
    args = parser.parse_args()
    opts = options()
    source = pymssql.connect(**opts, database=SOURCE)
    cursor = source.cursor(as_dict=True)
    cursor.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    schools = cursor.fetchall()
    assert len(schools) == 206 and digest(schools) == FORMAL_MASTER_DIGEST
    cursor.execute("SELECT [YEAR],SEMESTER,RPT_MST_KEY,ACTIVE FROM dbo.SYS_RPT_MST WHERE [YEAR]='113'")
    periods = cursor.fetchall()
    assert {(r['SEMESTER'], r['RPT_MST_KEY'], r['ACTIVE']) for r in periods} == {
        (0, '00001F02B422', 'Y'), (1, '00001F02B420', 'Y'), (2, '00001F02B421', 'Y')}
    source.close()
    master = pymssql.connect(**opts, database='master', autocommit=True)
    cursor = master.cursor()
    cursor.execute('SELECT DB_ID(%s)', (args.database,))
    assert cursor.fetchone()[0] is None, 'Refusing to reuse an acceptance database'
    cursor.execute(f'CREATE DATABASE [{args.database}]')
    master.close()
    target = pymssql.connect(**opts, database=args.database, autocommit=True)
    cursor = target.cursor()
    for name in ('SYS_B_UNIVERSITY', 'SYS_RPT_MST', 'SYS_SEQ'):
        cursor.execute(f'SELECT * INTO dbo.{name} FROM [{SOURCE}].dbo.{name}')
    cursor.execute(f'''CREATE TABLE dbo.{TABLE} (
        RPT_SEQ int IDENTITY(1,1) NOT NULL,
        EMPLOYMENT_COUNSELOR_KEY varchar(12) NOT NULL,
        EMPLOYMENT_COUNSELOR_SERIAL_KEY int NOT NULL,
        DATA_SOURCE varchar(12) NOT NULL,
        RPT_MST_KEY varchar(12) NOT NULL,
        UNIVERSITY_KEY varchar(12) NOT NULL,
        SERVICE_KIND varchar(12) NOT NULL,
        HAVE_LICENSE varchar(1) NOT NULL,
        COUNSELOR int NULL,
        EMPLOYMENT_COUNSELOR int NULL,
        HAVE_DATA varchar(1) NOT NULL,
        ACTIVE varchar(1) NOT NULL,
        TRX_DATE varchar(19) NOT NULL,
        TRX_USER_KEY varchar(12) NOT NULL,
        TRX_USER_SERIAL_KEY int NOT NULL,
        CONSTRAINT PK_{TABLE} PRIMARY KEY CLUSTERED (RPT_SEQ),
        CONSTRAINT UK_{TABLE} UNIQUE NONCLUSTERED
            (DATA_SOURCE,RPT_MST_KEY,UNIVERSITY_KEY,SERVICE_KIND,HAVE_LICENSE)
    )''')
    columns, indexes = metadata(target)
    expected_names = ['RPT_SEQ','EMPLOYMENT_COUNSELOR_KEY','EMPLOYMENT_COUNSELOR_SERIAL_KEY',
                      'DATA_SOURCE','RPT_MST_KEY','UNIVERSITY_KEY','SERVICE_KIND',
                      'HAVE_LICENSE','COUNSELOR','EMPLOYMENT_COUNSELOR','HAVE_DATA',
                      'ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY']
    assert [r['name'] for r in columns] == expected_names
    assert len(columns) == 15 and len(indexes) == 6
    assert columns[0]['is_identity'] and all(not r['is_identity'] for r in columns[1:])
    assert [r['column_name'] for r in indexes if r['name'] == 'UK_' + TABLE] == [
        'DATA_SOURCE','RPT_MST_KEY','UNIVERSITY_KEY','SERVICE_KIND','HAVE_LICENSE']
    cursor = target.cursor(as_dict=True)
    cursor.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    assert digest(cursor.fetchall()) == FORMAL_MASTER_DIGEST
    cursor.execute(f'SELECT COUNT(*) AS n FROM dbo.{TABLE}')
    assert cursor.fetchone()['n'] == 0
    print(json.dumps({'schema':'teacher8.bootstrap.v1','database':args.database,
        'referenceSource':SOURCE,'formalMasterDigestEvidence':FORMAL_MASTER_DIGEST,
        'sourceMasterRows':206,'periods113':periods,'targetColumns':columns,
        'targetIndexes':indexes,'targetRows':0,'formalWrites':0,
        'formalLiveConnection':'unavailable_18456','result':'PASS'},
        ensure_ascii=False, default=str))
    target.close()


if __name__ == '__main__':
    main()
