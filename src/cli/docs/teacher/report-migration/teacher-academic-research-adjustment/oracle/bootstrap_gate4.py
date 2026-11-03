"""教17 Gate4 本機隔離資料庫；正式庫嚴格 SELECT，且只建立 allowlist 新庫。"""
import hashlib
import json
import subprocess
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

import pymssql
from openpyxl import load_workbook

ROOT = Path(__file__).resolve().parents[7]
DOC = ROOT / 'src/cli/docs/teacher/report-migration/teacher-academic-research-adjustment'
SOURCE = Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部/人事室/教17.私立學校調整學術研究加給情形.xlsx')
TABLE = 'sird_payment_of_academic_research'
DB = {name: f'IPWEB_TEACHER17_{name}_20261012' for name in
      ('MAIN', 'YBOOT', 'PARTIAL', 'DIFF', 'OLDKEY', 'FAULT')}
ALLOWED = set(DB.values())


def digest(value):
    return hashlib.sha256(json.dumps(value, ensure_ascii=False, sort_keys=True,
        default=str, separators=(',', ':')).encode()).hexdigest()


def isolated(database='master'):
    assert database == 'master' or database in ALLOWED
    item = json.loads(subprocess.check_output(['docker', 'inspect',
        'udb-acceptance-teacher12-20261012']))[0]
    assert item['State']['Running']
    password = next(x.split('=', 1)[1] for x in item['Config']['Env']
                    if x.startswith('MSSQL_SA_PASSWORD='))
    return pymssql.connect(server='127.0.0.1', port=14352, user='sa',
                           password=password, database=database, autocommit=True)


def formal():
    app = ET.parse(ROOT / 'ImportExcel/App.config').getroot()
    raw = next(x.attrib['connectionString'] for x in app.findall('.//connectionStrings/add')
               if x.attrib.get('name') == 'HEIP_Conn')
    fields = dict((k.strip().lower(), v.strip()) for k, v in
                  (p.split('=', 1) for p in raw.strip(';').split(';') if '=' in p))
    assert fields['initial catalog'] == 'HEIP_114_PRODUCTION'
    return pymssql.connect(server=fields['data source'], user=fields['user id'],
                           password=fields['password'], database=fields['initial catalog'])


def authority():
    ws = load_workbook(SOURCE, read_only=True, data_only=True)['工作表1']
    source = list(ws.iter_rows(min_row=2, max_row=201, max_col=9, values_only=True))
    codes = sorted({str(r[4]).zfill(4) for r in source})
    assert len(source) == 200 and len(codes) == 100
    db = formal()
    try:
        q = db.cursor(as_dict=True)
        q.execute(f'''SELECT c.column_id,c.name,t.name AS type_name,c.max_length,
                     c.is_nullable,c.is_identity,c.collation_name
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
        return columns, indexes, periods, schools, source
    finally:
        db.rollback()
        db.close()


def bootstrap(database):
    assert database in ALLOWED
    master = isolated()
    q = master.cursor()
    q.execute('SELECT DB_ID(%s)', (database,))
    assert q.fetchone()[0] is None, 'Refusing to reuse existing acceptance database'
    columns, indexes, periods, schools, source = authority()
    unique = [r['column_name'] for r in indexes if r['is_unique'] and not r['is_primary_key']]
    assert len(columns) == 12 and columns[0]['name'] == 'rpt_seq'
    assert unique == ['serial_number', 'period_key', 'data_source', 'university_key', 'adjustment']
    assert len([r for r in periods if r['ACTIVE'] == 'Y' and
                (r['YEAR'], r['SEMESTER']) in {(113, 2), (114, 1)}]) == 2
    current = [r for r in schools if r['ACTIVE'] == 'Y' and r['IS_OLD'] != 'Y']
    assert len(current) == 100 and {r['UNIVERSITY_ID'] for r in current} == {
        str(row[4]).zfill(4) for row in source}
    q.execute(f'CREATE DATABASE [{database}] COLLATE Chinese_Taiwan_Stroke_CI_AS')
    master.close()
    db = isolated(database)
    try:
        q = db.cursor()
        defs = []
        for col in columns:
            typ = col['type_name']
            assert typ in ('varchar', 'int')
            sqltype = (f"varchar({col['max_length']}) COLLATE {col['collation_name']}"
                       if typ == 'varchar' else 'int')
            defs.append(f"[{col['name']}] {sqltype}"+
                        (' IDENTITY(1,1)' if col['is_identity'] else '')+
                        (' NULL' if col['is_nullable'] else ' NOT NULL'))
        q.execute(f'CREATE TABLE dbo.[{TABLE}] ('+','.join(defs)+')')
        q.execute(f'ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT PK_T17 PRIMARY KEY ([rpt_seq])')
        q.execute(f'CREATE UNIQUE INDEX UK_T17 ON dbo.[{TABLE}] ('+
                  ','.join(f'[{name}]' for name in unique)+')')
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
        q.execute(f'SELECT COUNT(*) FROM dbo.[{TABLE}]')
        assert q.fetchone()[0] == 0
        return {'schema':'teacher17.gate4.bootstrap.v1','database':database,
                'endpoint':'127.0.0.1:14352','targetColumns':len(columns),
                'targetColumnMetadataSha256':digest(columns),'targetUniqueColumns':unique,
                'targetIndexMetadataSha256':digest(indexes),'periodRows':len(periods),
                'periodSha256':digest(periods),'schoolReferenceRows':len(schools),
                'schoolReferenceSha256':digest(schools),'currentSchoolCount':len(current),
                'targetRows':0,'formalAccess':'SELECT only','formalWrites':0}
    finally:
        db.close()


if __name__ == '__main__':
    print(json.dumps(bootstrap(sys.argv[1]), ensure_ascii=False, indent=2))
