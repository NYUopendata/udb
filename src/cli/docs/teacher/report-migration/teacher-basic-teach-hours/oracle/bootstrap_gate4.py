"""教19 Gate 4: formal SELECT-only authority and allowlisted isolated SQL bootstrap."""
import hashlib
import json
import subprocess
import sys
import xml.etree.ElementTree as ET
from collections import Counter
from datetime import datetime, timezone
from decimal import Decimal
from pathlib import Path

import pymssql
from openpyxl import load_workbook

ROOT = Path(__file__).resolve().parents[7]
DOC = ROOT / 'src/cli/docs/teacher/report-migration/teacher-basic-teach-hours'
SOURCE_ROOT = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
TVEDB = SOURCE_ROOT / '技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx'
MOE = SOURCE_ROOT / '第二次/教19.專任教師基本授課時數-以「校」統計.xlsx'
TABLE = 'sird_regular_teacher_teaching_hours'
DB = {name: f'IPWEB_TEACHER19_{name}_20261013' for name in
      ('MAIN', 'PARTIAL', 'DIFF', 'OLDKEY', 'INCOMPLETE', 'DOUBLEKEY', 'FAULT')}
ALLOWED = set(DB.values())
CONTAINER = 'udb-acceptance-teacher12-20261012'
PORT = 14352


def digest(value):
    return hashlib.sha256(json.dumps(value, ensure_ascii=False, sort_keys=True,
        default=str, separators=(',', ':')).encode()).hexdigest()


def source_codes():
    result = set()
    for path, sheet, start, end, index in ((TVEDB, '教19', 6, 152, 4),
                                            (MOE, '工作表2', 2, 150, 2)):
        ws = load_workbook(path, read_only=True, data_only=True)[sheet]
        for row in ws.iter_rows(min_row=start, max_row=end, values_only=True):
            result.add(str(row[index]))
    return sorted(result)


def isolated(database='master'):
    assert database == 'master' or database in ALLOWED
    item = json.loads(subprocess.check_output(['docker', 'inspect', CONTAINER]))[0]
    assert item['State']['Running']
    password = next(x.split('=', 1)[1] for x in item['Config']['Env']
                    if x.startswith('MSSQL_SA_PASSWORD='))
    return pymssql.connect(server='127.0.0.1', port=PORT, user='sa',
                           password=password, database=database, autocommit=True)


def formal():
    app = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    raw = next(x.attrib['connectionString'] for x in app.findall('.//connectionStrings/add')
               if x.attrib.get('name') == 'HEIP_Conn')
    fields = dict((k.strip().lower(), v.strip()) for k, v in
                  (p.split('=', 1) for p in raw.strip(';').split(';') if '=' in p))
    assert fields['initial catalog'] == 'HEIP_114_PRODUCTION'
    return pymssql.connect(server=fields['data source'], user=fields['user id'],
                           password=fields['password'], database=fields['initial catalog'],
                           login_timeout=8, timeout=30)


def authority():
    codes = source_codes()
    db = formal()
    try:
        q = db.cursor(as_dict=True)
        q.execute("""SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
                    c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name
                    FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
                    WHERE c.object_id=OBJECT_ID('dbo.sird_regular_teacher_teaching_hours')
                    ORDER BY c.column_id""")
        columns = q.fetchall()
        q.execute("""SELECT i.name,i.is_unique,i.is_primary_key,ic.key_ordinal,
                    c.name AS column_name FROM sys.indexes i
                    JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
                    JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
                    WHERE i.object_id=OBJECT_ID('dbo.sird_regular_teacher_teaching_hours')
                      AND ic.key_ordinal>0 ORDER BY i.index_id,ic.key_ordinal""")
        indexes = q.fetchall()
        q.execute("""SELECT RPT_MST_KEY,[YEAR],SEMESTER,ACTIVE FROM dbo.SYS_RPT_MST
                    WHERE ([YEAR]=113 AND SEMESTER=2) OR ([YEAR]=114 AND SEMESTER=1)""")
        periods = q.fetchall()
        q.execute(f"""SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD
                    FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID IN
                    ({','.join(['%s'] * len(codes))})""", tuple(codes))
        schools = q.fetchall()
        q.execute("""SELECT r.* FROM dbo.sird_regular_teacher_teaching_hours r
                    WHERE r.period_key IN (%s,%s) AND r.data_source IN ('MOE','TVEDB')
                    ORDER BY r.rpt_seq""", ('00001F02B421', '00002090C5F2'))
        existing = q.fetchall()
        return columns, indexes, periods, schools, existing, codes
    finally:
        db.rollback()
        db.close()


def verify_authority(columns, indexes, periods, schools, existing, codes):
    assert [x['name'] for x in columns] == ['rpt_seq', 'serial_number', 'period_key',
        'data_source', 'university_key', 'class', 'hours', 'active', 'trx_date',
        'trx_user', 'trx_user_serial_key']
    assert columns[0]['is_identity'] and columns[6]['type_name'] == 'decimal'
    assert (columns[6]['precision'], columns[6]['scale']) == (10, 2)
    unique = [x['column_name'] for x in indexes if x['is_unique'] and not x['is_primary_key']]
    assert unique == ['serial_number', 'period_key', 'data_source', 'university_key', 'class']
    assert {(int(x['YEAR']), int(x['SEMESTER']), x['RPT_MST_KEY']) for x in periods if x['ACTIVE'] == 'Y'} == {
        (113, 2, '00001F02B421'), (114, 1, '00002090C5F2')}
    current = Counter(x['UNIVERSITY_ID'] for x in schools if x['ACTIVE'] == 'Y' and
                      x['IS_OLD'] != 'Y')
    assert all(current[code] == 1 for code in codes)
    assert len(existing) == 1176 and all(x['active'] == 'Y' and x['serial_number'] == 1 for x in existing)
    assert len({x['rpt_seq'] for x in existing}) == 1176
    assert len({(x['serial_number'], x['period_key'], x['data_source'], x['university_key'],
                x['class']) for x in existing}) == 1176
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
        defs = []
        for col in columns:
            typ = col['type_name']
            assert typ in ('int', 'varchar', 'decimal')
            sqltype = (f"varchar({col['max_length']}) COLLATE {col['collation_name']}"
                       if typ == 'varchar' else f"decimal({col['precision']},{col['scale']})"
                       if typ == 'decimal' else 'int')
            defs.append(f"[{col['name']}] {sqltype}" +
                        (' IDENTITY(1,1)' if col['is_identity'] else '') +
                        (' NULL' if col['is_nullable'] else ' NOT NULL'))
        q.execute(f'CREATE TABLE dbo.[{TABLE}] ('+','.join(defs)+')')
        q.execute(f'ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT PK_T19 PRIMARY KEY ([rpt_seq])')
        q.execute(f'CREATE UNIQUE INDEX UK_T19 ON dbo.[{TABLE}] ('+
                  ','.join(f'[{name}]' for name in unique)+')')
        q.execute('''CREATE TABLE dbo.SYS_B_UNIVERSITY (
           UNIVERSITY_KEY varchar(12) NOT NULL, UNIVERSITY_ID varchar(12) NOT NULL,
           UNIVERSITY_NAME nvarchar(200) NOT NULL, ACTIVE varchar(1) NOT NULL,
           IS_OLD varchar(1) NULL)''')
        q.executemany('INSERT dbo.SYS_B_UNIVERSITY VALUES (%s,%s,%s,%s,%s)',
            [(x['UNIVERSITY_KEY'],x['UNIVERSITY_ID'],x['UNIVERSITY_NAME'],x['ACTIVE'],x['IS_OLD'])
             for x in schools])
        q.execute('''CREATE TABLE dbo.SYS_RPT_MST (
           RPT_MST_KEY varchar(12) NOT NULL, [YEAR] int NOT NULL,
           SEMESTER int NOT NULL, ACTIVE varchar(1) NOT NULL)''')
        q.executemany('INSERT dbo.SYS_RPT_MST VALUES (%s,%s,%s,%s)',
            [(x['RPT_MST_KEY'],x['YEAR'],x['SEMESTER'],x['ACTIVE']) for x in periods])
        q.execute(f'SET IDENTITY_INSERT dbo.[{TABLE}] ON')
        q.executemany(f'''INSERT dbo.[{TABLE}]
          (rpt_seq,serial_number,period_key,data_source,university_key,[class],hours,
           active,trx_date,trx_user,trx_user_serial_key)
          VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s)''',
            [tuple(x[k] for k in ('rpt_seq','serial_number','period_key','data_source',
             'university_key','class','hours','active','trx_date','trx_user',
             'trx_user_serial_key')) for x in existing])
        q.execute(f'SET IDENTITY_INSERT dbo.[{TABLE}] OFF')
        q.execute(f'SELECT COUNT(*) FROM dbo.[{TABLE}]')
        assert q.fetchone()[0] == 1176
        return {'schema':'teacher19.gate4.bootstrap.v1','capturedUtc':datetime.now(timezone.utc).isoformat(),
                'database':database,'endpoint':'127.0.0.1:14352','formalAccess':'SELECT only',
                'formalWrites':0,'targetColumns':len(columns),
                'targetColumnMetadataSha256':digest(columns),'targetUniqueColumns':unique,
                'targetIndexMetadataSha256':digest(indexes),'periodRows':len(periods),
                'periodSha256':digest(periods),'schoolReferenceRows':len(schools),
                'schoolReferenceSha256':digest(schools),'sourceSchoolCodes':len(codes),
                'existingRows':len(existing),'existingSnapshotSha256':digest(existing),
                'existingActiveY':sum(x['active']=='Y' for x in existing),
                'existingIdentityMinMax':[min(x['rpt_seq'] for x in existing),
                    max(x['rpt_seq'] for x in existing)]}
    finally:
        db.close()


if __name__ == '__main__':
    print(json.dumps(bootstrap(sys.argv[1]), ensure_ascii=False, indent=2))
