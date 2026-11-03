"""Prepared isolated SQL bootstrap for 教20-1; do not run before glyph ruling.

Formal HEIP_114_PRODUCTION access is SELECT-only. All DDL/DML targets a fresh,
explicitly allowlisted database in the local acceptance container.
"""

import hashlib
import json
import subprocess
import sys
from collections import Counter
from datetime import datetime, timezone
from pathlib import Path

import pymssql
from openpyxl import load_workbook

from verify_gate4_original_flat_json import ROOT, SPECS, connection


TABLE = 'sird_regular_teacher_teaching_hours_greater_then_rules'
DATABASES = {name: f'IPWEB_TEACHER20_1_{name}_20261013' for name in
             ('MAIN', 'PARTIAL', 'DIFF', 'OLDKEY', 'DOUBLEKEY', 'FAULT')}
ALLOWED = set(DATABASES.values())
CONTAINER = 'udb-acceptance-teacher12-20261012'
PORT = 14352


def digest(value):
    return hashlib.sha256(json.dumps(value, ensure_ascii=False, sort_keys=True,
        default=str, separators=(',', ':')).encode()).hexdigest()


def isolated(database='master'):
    assert database == 'master' or database in ALLOWED
    item = json.loads(subprocess.check_output(['docker', 'inspect', CONTAINER]))[0]
    assert item['State']['Running']
    password = next(x.split('=', 1)[1] for x in item['Config']['Env']
                    if x.startswith('MSSQL_SA_PASSWORD='))
    return pymssql.connect(server='127.0.0.1', port=PORT, user='sa',
                           password=password, database=database, charset='CP950',
                           autocommit=True)


def source_codes():
    codes = set()
    for spec in SPECS.values():
        book = load_workbook(spec['path'], read_only=True, data_only=True)
        try:
            sheet = book[spec['sheet']]
            for row in sheet.iter_rows(min_row=spec['first'], max_row=spec['last'],
                                       values_only=True):
                if row[spec['rank']] != '助教':
                    codes.add(str(row[spec['code']]))
        finally:
            book.close()
    return sorted(codes)


def authority():
    codes = source_codes()
    _, db = connection()
    try:
        q = db.cursor(as_dict=True)
        q.execute(f"""SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
                    c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name
                    FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
                    WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id""")
        columns = q.fetchall()
        q.execute(f"""SELECT i.name,i.is_unique,i.is_primary_key,ic.key_ordinal,
                    c.name AS column_name FROM sys.indexes i
                    JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
                    JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
                    WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND ic.key_ordinal>0
                    ORDER BY i.index_id,ic.key_ordinal""")
        indexes = q.fetchall()
        q.execute("""SELECT RPT_MST_KEY,[YEAR],SEMESTER,ACTIVE FROM dbo.SYS_RPT_MST
                    WHERE ([YEAR]=113 AND SEMESTER=2) OR ([YEAR]=114 AND SEMESTER=1)""")
        periods = q.fetchall()
        q.execute('SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD '
                  'FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID IN ('+
                  ','.join(['%s'] * len(codes))+')', tuple(codes))
        schools = q.fetchall()
        q.execute(f"""SELECT r.* FROM dbo.{TABLE} r
                    WHERE r.period_key IN (%s,%s) AND r.data_source IN ('MOE','TVEDB')
                    ORDER BY r.rpt_seq""", ('00001F02B421', '00002090C5F2'))
        existing = q.fetchall()
        return columns, indexes, periods, schools, existing, codes
    finally:
        db.rollback()
        db.close()


def verify_authority(columns, indexes, periods, schools, existing, codes):
    expected = ['rpt_seq', 'serial_number', 'period_key', 'data_source',
        'university_key', 'isced_id', 'department_name', 'class', 'reasons',
        'count', 'active', 'trx_date', 'trx_user', 'trx_user_serial_key']
    assert [x['name'] for x in columns] == expected
    assert columns[0]['is_identity'] and columns[9]['type_name'] == 'int'
    assert columns[6]['type_name'] == 'varchar' and columns[6]['max_length'] == 150
    assert columns[6]['collation_name'] == 'Chinese_Taiwan_Stroke_CI_AS'
    unique = [x['column_name'] for x in indexes
              if x['is_unique'] and not x['is_primary_key']]
    assert unique == ['serial_number', 'period_key', 'data_source', 'university_key',
                      'isced_id', 'department_name', 'class', 'reasons']
    assert {(int(x['YEAR']), int(x['SEMESTER']), x['RPT_MST_KEY'])
            for x in periods if x['ACTIVE'] == 'Y'} == {
            (113, 2, '00001F02B421'), (114, 1, '00002090C5F2')}
    current = Counter(x['UNIVERSITY_ID'] for x in schools
                      if x['ACTIVE'] == 'Y' and x['IS_OLD'] != 'Y')
    assert all(current[code] == 1 for code in codes)
    assert len(existing) == 56792
    assert all(x['active'] == 'Y' and x['serial_number'] == 1 for x in existing)
    assert len({x['rpt_seq'] for x in existing}) == len(existing)
    return unique


def bootstrap(database):
    assert database in ALLOWED
    master = isolated()
    try:
        q = master.cursor()
        q.execute('SELECT DB_ID(%s)', (database,))
        assert q.fetchone()[0] is None, 'Refusing to reuse existing acceptance database'
    finally:
        master.close()
    columns, indexes, periods, schools, existing, codes = authority()
    unique = verify_authority(columns, indexes, periods, schools, existing, codes)
    master = isolated()
    try:
        master.cursor().execute(f'CREATE DATABASE [{database}] COLLATE Chinese_Taiwan_Stroke_CI_AS')
    finally:
        master.close()
    db = isolated(database)
    try:
        q = db.cursor()
        definitions = []
        for col in columns:
            kind = col['type_name']
            assert kind in ('int', 'varchar')
            sqltype = (f"varchar({col['max_length']}) COLLATE {col['collation_name']}"
                       if kind == 'varchar' else 'int')
            definitions.append(f"[{col['name']}] {sqltype}"+
                (' IDENTITY(1,1)' if col['is_identity'] else '')+
                (' NULL' if col['is_nullable'] else ' NOT NULL'))
        q.execute(f'CREATE TABLE dbo.[{TABLE}] ('+','.join(definitions)+')')
        q.execute(f'ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT PK_T20_1 PRIMARY KEY ([rpt_seq])')
        q.execute(f'CREATE UNIQUE INDEX UK_T20_1 ON dbo.[{TABLE}] ('+
                  ','.join(f'[{name}]' for name in unique)+')')
        q.execute('''CREATE TABLE dbo.SYS_B_UNIVERSITY (
           UNIVERSITY_KEY varchar(12) NOT NULL, UNIVERSITY_ID varchar(12) NOT NULL,
           UNIVERSITY_NAME nvarchar(200) NOT NULL, ACTIVE varchar(1) NOT NULL,
           IS_OLD varchar(1) NULL)''')
        q.executemany('INSERT dbo.SYS_B_UNIVERSITY VALUES (%s,%s,%s,%s,%s)',
            [(x['UNIVERSITY_KEY'], x['UNIVERSITY_ID'], x['UNIVERSITY_NAME'],
              x['ACTIVE'], x['IS_OLD']) for x in schools])
        q.execute('''CREATE TABLE dbo.SYS_RPT_MST (
           RPT_MST_KEY varchar(12) NOT NULL, [YEAR] int NOT NULL,
           SEMESTER int NOT NULL, ACTIVE varchar(1) NOT NULL)''')
        q.executemany('INSERT dbo.SYS_RPT_MST VALUES (%s,%s,%s,%s)',
            [(x['RPT_MST_KEY'], x['YEAR'], x['SEMESTER'], x['ACTIVE']) for x in periods])
        fields = [x['name'] for x in columns]
        q.execute(f'SET IDENTITY_INSERT dbo.[{TABLE}] ON')
        q.executemany(f'''INSERT dbo.[{TABLE}] ('''+
            ','.join(f'[{name}]' for name in fields)+') VALUES ('+
            ','.join(['%s'] * len(fields))+')',
            [tuple(row[name] for name in fields) for row in existing])
        q.execute(f'SET IDENTITY_INSERT dbo.[{TABLE}] OFF')
        q.execute(f'SELECT COUNT(*) FROM dbo.[{TABLE}]')
        assert q.fetchone()[0] == len(existing)
        return {'schema': 'teacher20-1.gate4.bootstrap.v1',
            'capturedUtc': datetime.now(timezone.utc).isoformat(),
            'database': database, 'endpoint': '127.0.0.1:14352',
            'formalAccess': 'SELECT only', 'formalWrites': 0,
            'targetColumnMetadataSha256': digest(columns),
            'targetIndexMetadataSha256': digest(indexes),
            'targetUniqueColumns': unique,
            'periodRows': len(periods), 'periodSha256': digest(periods),
            'schoolReferenceRows': len(schools),
            'schoolReferenceSha256': digest(schools),
            'sourceSchoolCodes': len(codes), 'existingRows': len(existing),
            'existingSnapshotSha256': digest(existing),
            'existingActiveY': sum(x['active'] == 'Y' for x in existing)}
    finally:
        db.close()


if __name__ == '__main__':
    if len(sys.argv) != 2:
        raise SystemExit('usage: bootstrap_gate4_isolated.py ALLOWLISTED_DB_NAME')
    print(json.dumps(bootstrap(sys.argv[1]), ensure_ascii=False, indent=2))
