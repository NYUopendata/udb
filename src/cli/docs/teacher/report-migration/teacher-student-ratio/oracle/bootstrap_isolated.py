"""Create a new local 教5 acceptance DB from verified schema and reference snapshot."""

import hashlib
import json
import os

import pymssql


SOURCE_DB = 'IPWEB_TEACHER_REAL_20261007'
TARGET_DB = os.environ.get('TEACHER5_ACCEPTANCE_DB', 'IPWEB_TEACHER5_20261008')
assert TARGET_DB in {'IPWEB_TEACHER5_20261008', 'IPWEB_TEACHER5_ROLLBACK_20261008'}
TABLE = 'STAT_UNIVERSITY_TEACHER_STUDENT_RATIO'


def connection():
    raw = os.environ['TEACHER5_SQL_CONNECTION_STRING']
    parts = {k.strip().lower(): v.strip() for k, v in
             (item.split('=', 1) for item in raw.split(';') if '=' in item)}
    assert parts['server'] == '127.0.0.1,14349' and parts['database'] == SOURCE_DB
    return dict(server='127.0.0.1', port=14349, user=parts['user id'], password=parts['password'])


def digest(rows):
    payload = json.dumps(sorted(rows, key=lambda r: json.dumps(r, ensure_ascii=False, default=str, sort_keys=True)),
                         ensure_ascii=False, default=str, sort_keys=True, separators=(',', ':'))
    return hashlib.sha256(payload.encode()).hexdigest()


def main():
    kwargs = connection()
    db = pymssql.connect(**kwargs, database='master', autocommit=True)
    cur = db.cursor()
    cur.execute('SELECT DB_ID(%s)', (TARGET_DB,))
    assert cur.fetchone()[0] is None, 'Refusing to reuse existing acceptance database'
    cur.execute(f'CREATE DATABASE [{TARGET_DB}]')
    db.close()
    db = pymssql.connect(**kwargs, database=TARGET_DB, autocommit=True)
    cur = db.cursor()
    cur.execute(f'SELECT * INTO dbo.SYS_B_UNIVERSITY FROM [{SOURCE_DB}].dbo.SYS_B_UNIVERSITY')
    cur.execute(f'SELECT * INTO dbo.SYS_SEQ FROM [{SOURCE_DB}].dbo.SYS_SEQ')
    cur.execute(f'''CREATE TABLE dbo.{TABLE} (
        RPT_SEQ int IDENTITY(1,1) NOT NULL,
        TEACHER_STUDENT_RATIO_KEY varchar(12) NOT NULL,
        TEACHER_STUDENT_RATIO_SERIAL_KEY int NOT NULL,
        [YEAR] int NOT NULL,
        DATA_SOURCE varchar(12) NOT NULL,
        UNIVERSITY_KEY varchar(12) NOT NULL,
        STUDENT_COUNT int NOT NULL,
        TEACHER_COUNT int NOT NULL,
        RATIO decimal(10,2) NOT NULL,
        HAVE_DATA varchar(1) NOT NULL,
        ACTIVE varchar(1) NOT NULL,
        TRX_DATE varchar(19) NOT NULL,
        TRX_USER_KEY varchar(12) NOT NULL,
        TRX_USER_SERIAL_KEY int NOT NULL,
        CONSTRAINT PK_{TABLE} PRIMARY KEY (RPT_SEQ),
        CONSTRAINT UK_{TABLE} UNIQUE ([YEAR],DATA_SOURCE,UNIVERSITY_KEY)
    )''')
    cur = db.cursor(as_dict=True)
    cur.execute('SELECT * FROM dbo.SYS_B_UNIVERSITY')
    copied = cur.fetchall()
    cur.execute(f'SELECT * FROM [{SOURCE_DB}].dbo.SYS_B_UNIVERSITY')
    original = cur.fetchall()
    assert len(copied) == len(original) == 206 and digest(copied) == digest(original)
    cur.execute('SELECT * FROM dbo.SYS_SEQ')
    sequence = cur.fetchall()
    assert len(sequence) == 1
    result = {'schema': 'teacher5.isolated-bootstrap.v1', 'database': TARGET_DB,
              'endpoint': '127.0.0.1:14349', 'sourceReferenceDatabase': SOURCE_DB,
              'formalReferenceOrigin': 'HEIP_114_PRODUCTION snapshot validated 2026-10-07',
              'universityRows': len(copied), 'universityRowsSha256': digest(copied),
              'sequenceRows': len(sequence), 'targetTable': TABLE,
              'targetRowCount': 0, 'targetIdentity': 'RPT_SEQ IDENTITY(1,1)',
              'targetUniqueKey': ['YEAR', 'DATA_SOURCE', 'UNIVERSITY_KEY'],
              'formalSchemaMetadataRef': '../formal-schema-readonly-check.json'}
    print(json.dumps(result, ensure_ascii=False))
    db.close()


if __name__ == '__main__':
    main()
