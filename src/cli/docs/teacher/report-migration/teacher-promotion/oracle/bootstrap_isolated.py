"""Build a new local 教7 acceptance DB from read-only formal metadata/reference checks."""

import argparse
import hashlib
import json
import os
import xml.etree.ElementTree as ET
from pathlib import Path

import pymssql


ROOT = Path(__file__).resolve().parents[7]
SOURCE_DB = 'IPWEB_TEACHER_REAL_20261007'
ALLOWED = {'IPWEB_TEACHER7_20261008', 'IPWEB_TEACHER7_ROLLBACK_20261008',
           'IPWEB_TEACHER7_PARTIAL_20261008', 'IPWEB_TEACHER7_FINAL_20261008',
           'IPWEB_TEACHER7_ROLLBACK_FINAL_20261008', 'IPWEB_TEACHER7_PARTIAL_FINAL_20261008'}
TABLE = 'SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS'


def connection_options():
    raw = os.environ['TEACHER7_ACCEPTANCE_CONNECTION_STRING']
    values = {k.strip().lower(): v.strip() for k, v in
              (part.split('=', 1) for part in raw.split(';') if '=' in part)}
    assert values['server'] == '127.0.0.1,14349' and values['database'] == SOURCE_DB
    return dict(server='127.0.0.1', port=14349,
                user=values['user id'], password=values['password'])


def formal_options():
    path = ROOT / 'ImportExcel/App.config'
    element = next(item for item in ET.parse(path).getroot().findall('.//connectionStrings/add')
                   if item.attrib.get('name') == 'HEIP_Conn')
    values = {k.strip().lower(): v.strip() for k, v in
              (part.split('=', 1) for part in element.attrib['connectionString'].split(';') if '=' in part)}
    assert values['initial catalog'] == 'HEIP_114_PRODUCTION'
    return dict(server=values['data source'], user=values['user id'],
                password=values['password'], database=values['initial catalog'])


def digest(rows):
    lines = [json.dumps(row, ensure_ascii=False, sort_keys=True, default=str) for row in rows]
    return hashlib.sha256('\n'.join(sorted(lines)).encode()).hexdigest()


def columns(connection):
    cursor = connection.cursor(as_dict=True)
    cursor.execute('''SELECT c.column_id,c.name,t.name AS type_name,c.max_length,c.precision,c.scale,
                             c.is_nullable,c.is_identity
                      FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
                      WHERE c.object_id=OBJECT_ID(%s) ORDER BY c.column_id''', ('dbo.' + TABLE,))
    return cursor.fetchall()


def indexes(connection):
    cursor = connection.cursor(as_dict=True)
    cursor.execute('''SELECT i.name,i.is_unique,i.is_primary_key,i.type_desc,
                             ic.key_ordinal,c.name AS column_name
                      FROM sys.indexes i
                      JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
                      JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
                      WHERE i.object_id=OBJECT_ID(%s) AND ic.key_ordinal>0
                      ORDER BY i.name,ic.key_ordinal''', ('dbo.' + TABLE,))
    return cursor.fetchall()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--database', required=True, choices=sorted(ALLOWED))
    args = parser.parse_args()
    local_opts = connection_options()
    formal = pymssql.connect(**formal_options())
    formal_columns, formal_indexes = columns(formal), indexes(formal)
    assert len(formal_columns) == 16 and len(formal_indexes) == 8
    cursor = formal.cursor(as_dict=True)
    cursor.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    formal_universities = cursor.fetchall()
    formal.close()
    local = pymssql.connect(**local_opts, database=SOURCE_DB)
    cursor = local.cursor(as_dict=True)
    cursor.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    source_universities = cursor.fetchall()
    assert len(formal_universities) == len(source_universities) == 206
    assert digest(formal_universities) == digest(source_universities), 'Formal and local source master differ'
    local.close()
    master = pymssql.connect(**local_opts, database='master', autocommit=True)
    cursor = master.cursor()
    cursor.execute('SELECT DB_ID(%s)', (args.database,))
    assert cursor.fetchone()[0] is None, 'Refusing to reuse an existing acceptance database'
    cursor.execute(f'CREATE DATABASE [{args.database}]')
    master.close()
    target = pymssql.connect(**local_opts, database=args.database, autocommit=True)
    cursor = target.cursor()
    cursor.execute(f'SELECT * INTO dbo.SYS_B_UNIVERSITY FROM [{SOURCE_DB}].dbo.SYS_B_UNIVERSITY')
    cursor.execute(f'SELECT * INTO dbo.SYS_SEQ FROM [{SOURCE_DB}].dbo.SYS_SEQ')
    cursor.execute(f'''CREATE TABLE dbo.{TABLE} (
        RPT_SEQ int IDENTITY(1,1) NOT NULL,
        TEACHER_PROMOTION_KEY nvarchar(12) NOT NULL,
        TEACHER_PROMOTION_SERIAL_KEY int NOT NULL,
        [YEAR] int NOT NULL,
        DATA_SOURCE nvarchar(12) NOT NULL,
        UNIVERSITY_KEY nvarchar(12) NOT NULL,
        MOE_AUTHORIZE nvarchar(1) NOT NULL,
        PROMOTION_TYPE nvarchar(50) NULL,
        PROMOTION_STATUS nvarchar(1) NOT NULL,
        [RANK] nvarchar(20) NOT NULL,
        [COUNT] int NOT NULL,
        HAVE_DATA varchar(1) NOT NULL,
        ACTIVE nvarchar(1) NOT NULL,
        TRX_DATE nvarchar(19) NOT NULL,
        TRX_USER_KEY nvarchar(12) NOT NULL,
        TRX_USER_SERIAL_KEY int NOT NULL,
        CONSTRAINT PK_{TABLE} PRIMARY KEY CLUSTERED (RPT_SEQ),
        CONSTRAINT UK_{TABLE} UNIQUE NONCLUSTERED
            ([YEAR],DATA_SOURCE,UNIVERSITY_KEY,MOE_AUTHORIZE,PROMOTION_TYPE,PROMOTION_STATUS,[RANK])
    )''')
    assert columns(target) == formal_columns
    assert indexes(target) == formal_indexes
    cursor = target.cursor(as_dict=True)
    cursor.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    copied = cursor.fetchall()
    assert digest(copied) == digest(formal_universities)
    cursor.execute(f'SELECT COUNT(*) AS n FROM dbo.{TABLE}')
    assert cursor.fetchone()['n'] == 0
    print(json.dumps({'schema': 'teacher7.isolated-bootstrap.v1', 'database': args.database,
                      'sourceDatabase': SOURCE_DB, 'formalDatabase': 'HEIP_114_PRODUCTION',
                      'formalWrites': 0, 'columnsEqual': True, 'indexesEqual': True,
                      'sourceMasterRows': len(copied), 'sourceMasterDigest': digest(copied),
                      'targetRows': 0, 'result': 'PASS'}, ensure_ascii=False))
    target.close()


if __name__ == '__main__':
    main()
