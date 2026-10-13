"""Build new allowlisted local acceptance databases from SELECT-only formal schema/refs."""
from __future__ import annotations
import hashlib
import json
import subprocess
import xml.etree.ElementTree as ET
from pathlib import Path
from openpyxl import load_workbook
import pymssql

ROOT = Path(__file__).resolve().parents[7]
TABLE = 'sird_regular_teacher_reducing_teaching_hours'
DB = {x: f'IPWEB_TEACHER21_{x}_20261013' for x in
      ('MAIN', 'OLD', 'DIFF', 'FAULT', 'PARTIAL',
       'UMAIN', 'UOLD', 'UDIFF', 'UFAULT', 'UPARTIAL', 'UTRANS',
       'UINCOMP', 'UDUAL')}
ALLOWED = set(DB.values())
UNIQUE = ['serial_number', 'period_key', 'data_source', 'university_key', 'isced_id',
          'department_name', 'class', 'reasons']


def digest(obj):
    return hashlib.sha256(json.dumps(obj, ensure_ascii=False, sort_keys=True,
        default=str, separators=(',', ':')).encode()).hexdigest()


def isolated(database='master', charset='cp950'):
    assert database == 'master' or database in ALLOWED
    item = json.loads(subprocess.check_output(['docker', 'inspect',
        'udb-acceptance-teacher12-20261012']))[0]
    assert item['State']['Running']
    password = next(x.split('=', 1)[1] for x in item['Config']['Env']
                    if x.startswith('MSSQL_SA_PASSWORD='))
    return pymssql.connect(server='127.0.0.1', port=14352, user='sa',
                           password=password, database=database, charset=charset, autocommit=True)


def formal():
    app = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    raw = next(x.attrib['connectionString'] for x in app.findall('.//connectionStrings/add')
               if x.attrib.get('name') == 'HEIP_Conn')
    fields = dict((k.strip().lower(), v.strip()) for k, v in
                  (p.split('=', 1) for p in raw.strip(';').split(';') if '=' in p))
    assert fields['initial catalog'] == 'HEIP_114_PRODUCTION'
    return pymssql.connect(server=fields['data source'], user=fields['user id'],
                           password=fields['password'], database=fields['initial catalog'])


def source_codes():
    base = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
    workbooks = [(base/'技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx',
                  '教21-1', 8, 4215, 5), (base/'第二次/2.xlsx', 'Sheet1', 2, 7405, 3)]
    codes = set()
    for path, sheet, first, last, col in workbooks:
        ws = load_workbook(path, read_only=True, data_only=True)[sheet]
        for row in ws.iter_rows(min_row=first, max_row=last, min_col=col,
                                max_col=col, values_only=True):
            codes.add(str(row[0]).zfill(4))
    return sorted(codes)


def authority():
    codes = source_codes()
    assert len(codes) == 149
    db = formal()
    try:
        q = db.cursor(as_dict=True)
        q.execute(f'''SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
                     c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name
                     FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id
                     WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id''')
        columns = q.fetchall()
        q.execute(f'''SELECT i.name,i.is_unique,i.is_primary_key,ic.key_ordinal,
                     c.name AS column_name FROM sys.indexes i
                     JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
                     JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
                     WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND ic.key_ordinal>0
                     ORDER BY i.name,ic.key_ordinal''')
        indexes = q.fetchall()
        q.execute('SELECT RPT_MST_KEY,[YEAR],SEMESTER,ACTIVE FROM dbo.SYS_RPT_MST '
                  "WHERE ([YEAR]='113' AND SEMESTER='2') OR ([YEAR]='114' AND SEMESTER='1')")
        periods = q.fetchall()
        q.execute('SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD '
                  'FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID IN ('+
                  ','.join(['%s'] * len(codes))+')', tuple(codes))
        schools = q.fetchall()
        return columns, indexes, periods, schools, codes
    finally:
        db.rollback(); db.close()


def bootstrap(name):
    database = DB[name]
    assert database in ALLOWED
    master = isolated()
    q = master.cursor()
    q.execute('SELECT DB_ID(%s)', (database,))
    assert q.fetchone()[0] is None, 'Refusing to reuse existing acceptance database'
    columns, indexes, periods, schools, codes = authority()
    unique = [r['column_name'] for r in indexes if r['is_unique'] and not r['is_primary_key']]
    assert len(columns) == 14 and columns[0]['name'] == 'rpt_seq'
    assert unique == UNIQUE
    assert columns[9]['type_name'] == 'decimal' and (columns[9]['precision'], columns[9]['scale']) == (10, 2)
    assert all(not x['is_nullable'] for x in columns)
    current = [r for r in schools if r['ACTIVE'] == 'Y' and r['IS_OLD'] != 'Y']
    assert len(current) == 149 and {r['UNIVERSITY_ID'] for r in current} == set(codes)
    assert len([r for r in periods if r['ACTIVE'] == 'Y']) == 2
    q.execute(f'CREATE DATABASE [{database}] COLLATE Chinese_Taiwan_Stroke_CI_AS')
    master.close()
    db = isolated(database)
    try:
        q = db.cursor()
        defs = []
        for col in columns:
            typ = col['type_name']
            assert typ in ('varchar', 'int', 'decimal')
            sqltype = (f"nvarchar(150) COLLATE {col['collation_name']}"
                       if name.startswith('U') and col['name'] == 'department_name' else
                       f"varchar({col['max_length']}) COLLATE {col['collation_name']}"
                       if typ == 'varchar' else
                       f"decimal({col['precision']},{col['scale']})" if typ == 'decimal' else 'int')
            defs.append(f"[{col['name']}] {sqltype}"+
                        (' IDENTITY(1,1)' if col['is_identity'] else '')+' NOT NULL')
        q.execute(f'CREATE TABLE dbo.[{TABLE}] ('+','.join(defs)+')')
        q.execute(f'ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT PK_T21 PRIMARY KEY ([rpt_seq])')
        q.execute(f'CREATE UNIQUE INDEX UK_T21 ON dbo.[{TABLE}] ('+
                  ','.join(f'[{x}]' for x in UNIQUE)+')')
        q.execute('''CREATE TABLE dbo.SYS_B_UNIVERSITY (
           UNIVERSITY_KEY varchar(12) NOT NULL, UNIVERSITY_ID varchar(12) NOT NULL,
           UNIVERSITY_NAME nvarchar(200) NOT NULL, ACTIVE varchar(1) NOT NULL,
           IS_OLD varchar(1) NULL)''')
        q.executemany('INSERT dbo.SYS_B_UNIVERSITY VALUES (%s,%s,%s,%s,%s)',
            [(r['UNIVERSITY_KEY'],r['UNIVERSITY_ID'],r['UNIVERSITY_NAME'],r['ACTIVE'],r['IS_OLD'])
             for r in schools])
        q.execute('''CREATE TABLE dbo.SYS_RPT_MST (
           RPT_MST_KEY varchar(12) NOT NULL, [YEAR] int NOT NULL,
           SEMESTER int NOT NULL, ACTIVE varchar(1) NOT NULL)''')
        q.executemany('INSERT dbo.SYS_RPT_MST VALUES (%s,%s,%s,%s)',
            [(r['RPT_MST_KEY'],r['YEAR'],r['SEMESTER'],r['ACTIVE']) for r in periods])
        return {'database': database, 'targetColumns': len(columns), 'targetUniqueColumns': unique,
                'departmentStorage': 'nvarchar(150)' if name.startswith('U') else 'varchar(150)',
                'targetColumnMetadataSha256': digest(columns), 'targetIndexMetadataSha256': digest(indexes),
                'periodRows': len(periods), 'periodSha256': digest(periods),
                'schoolReferenceRows': len(schools), 'schoolReferenceSha256': digest(schools),
                'currentSchoolCount': len(current), 'targetRows': 0, 'formalAccess': 'SELECT only'}
    finally:
        db.close()


if __name__ == '__main__':
    import sys
    print(json.dumps([bootstrap(x) for x in sys.argv[1:]], ensure_ascii=False, indent=2))
