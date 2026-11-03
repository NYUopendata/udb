"""教15 Gate4：正式資料 SELECT only；僅建立明列且尚不存在的本機隔離庫。"""
import hashlib
import json
import subprocess
import sys
from pathlib import Path

from gate1_readonly import ROOT, FLAT, connection as formal_connection
from openpyxl import load_workbook
import pymssql

TABLE = 'SIRD_PART_TIME_TEACHER_RECRUITMENT'
ALLOWED = {f'IPWEB_TEACHER15_{x}_20261012' for x in
           ('MAIN', 'YBOOT', 'PARTIAL', 'DIFF', 'OLDKEY', 'FAULT', 'SOURCE')}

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

def authority():
    sheet = load_workbook(FLAT, read_only=True, data_only=True)['工作表1']
    codes = [str(row[3]) for row in sheet.iter_rows(min_row=2, max_row=148, values_only=True)]
    assert len(codes) == len(set(codes)) == 147
    db = formal_connection()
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
    q.execute('SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD '
              'FROM dbo.SYS_B_UNIVERSITY WHERE UNIVERSITY_ID IN (' + ','.join(['%s']*len(codes)) + ')', tuple(codes))
    schools = q.fetchall()
    q.execute(f'SELECT serial_number,[year],data_source,university_key,situation,major_job,[count],active FROM dbo.{TABLE} '
              "WHERE [year]=114 AND data_source='MOE'")
    existing = q.fetchall()
    db.rollback(); db.close()
    unique = [r['column_name'] for r in indexes if r['is_unique'] and not r['is_primary_key']]
    assert len(columns) == 12 and columns[0]['name'] == 'rpt_seq'
    assert unique == ['serial_number','year','data_source','university_key','situation','major_job']
    current = [r for r in schools if r['ACTIVE']=='Y' and r['IS_OLD']=='N']
    assert len(current)==147 and {r['UNIVERSITY_ID'] for r in current}==set(codes)
    assert len(existing)==882
    assert {r['UNIVERSITY_KEY'] for r in schools if r['UNIVERSITY_ID']=='0007'} >= {'0000000A4983','00001820B2E6'}
    return columns,indexes,unique,schools,existing

def bootstrap(database):
    assert database in ALLOWED
    master=isolated(); q=master.cursor(); q.execute('SELECT DB_ID(%s)',(database,))
    assert q.fetchone()[0] is None, 'Refusing to reuse existing acceptance database'
    columns,indexes,unique,schools,existing=authority()
    q.execute(f'CREATE DATABASE [{database}] COLLATE Chinese_Taiwan_Stroke_CI_AS')
    master.close()
    db=isolated(database); q=db.cursor()
    defs=[]
    for col in columns:
        typ=col['type_name']; assert typ in ('varchar','int')
        sqltype=(f"varchar({col['max_length']}) COLLATE {col['collation_name']}"
                 if typ=='varchar' else 'int')
        defs.append(f"[{col['name']}] {sqltype}"+
                    (' IDENTITY(1,1)' if col['is_identity'] else '')+
                    (' NULL' if col['is_nullable'] else ' NOT NULL'))
    q.execute(f'CREATE TABLE dbo.[{TABLE}] ('+','.join(defs)+')')
    q.execute(f'ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT PK_T15 PRIMARY KEY ([rpt_seq])')
    q.execute(f'CREATE UNIQUE INDEX UK_T15 ON dbo.[{TABLE}] ('+
              ','.join(f'[{name}]' for name in unique)+')')
    q.execute('''CREATE TABLE dbo.SYS_B_UNIVERSITY (
       UNIVERSITY_KEY varchar(12) NOT NULL, UNIVERSITY_ID varchar(12) NOT NULL,
       UNIVERSITY_NAME nvarchar(200) NOT NULL, ACTIVE varchar(1) NOT NULL,
       IS_OLD varchar(1) NULL)''')
    q.executemany('INSERT dbo.SYS_B_UNIVERSITY VALUES (%s,%s,%s,%s,%s)',
                  [(r['UNIVERSITY_KEY'],r['UNIVERSITY_ID'],r['UNIVERSITY_NAME'],r['ACTIVE'],r['IS_OLD']) for r in schools])
    q.execute(f'SELECT COUNT(*) FROM dbo.[{TABLE}]'); assert q.fetchone()[0]==0
    db.close()
    return {'schema':'teacher15.gate4.bootstrap.v1','database':database,'endpoint':'127.0.0.1:14352',
            'targetColumns':len(columns),'targetColumnMetadataSha256':digest(columns),
            'targetUniqueColumns':unique,'targetIndexMetadataSha256':digest(indexes),
            'schoolReferenceRows':len(schools),'schoolReferenceSha256':digest(schools),
            'formalExistingRows114':len(existing),'formalExistingSha256':digest(existing),
            'targetRows':0,'formalAccess':'SELECT only','formalWrites':0}
if __name__=='__main__': print(json.dumps(bootstrap(sys.argv[1]),ensure_ascii=False,indent=2))
