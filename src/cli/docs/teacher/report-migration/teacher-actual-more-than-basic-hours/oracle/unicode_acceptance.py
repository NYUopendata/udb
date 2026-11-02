"""Local-only teacher20 Unicode acceptance; frozen SELECT snapshot, never formal connections."""
import hashlib,json,os,subprocess,sys
from collections import Counter
from pathlib import Path
from openpyxl import load_workbook

ROOT=Path(__file__).resolve().parents[7]
DOC=Path(__file__).resolve().parents[1]
LOCAL=ROOT/'src/cli/.local/teacher20-unicode-20261102'
SNAPSHOT=LOCAL/'formal-snapshot.json'
CONTAINER='udb-acceptance-teacher12-20261012'
PORT=14352
TABLE='sird_regular_teacher_teaching_hours_greater_then_rules'
NAMES=('EMPTY','SNAPSHOT','PARTIAL','DIFF','OLDKEY','DOUBLEKEY','FAULT','VARCHAR')
DBS={n:'IPWEB_TEACHER20U_'+n+'_20261102' for n in NAMES}
RANKS={'教授':'Prof','副教授':'Associate Prof','助理教授':'Assistant Prof','講師':'Lecturer'}
PERIODS={('113','2'):'00001F02B421',('114','1'):'00002090C5F2'}
SOURCE=Path('/home/cys/external/plan-work/匯入資料/11410/資訊公開/教育部')
SPECS={'tvedb':{'path':SOURCE/'技職司/原始資料/(1階)教19~教21(技職悅音)-回填.xlsx','sheet':'教20-1','first':8,'last':5463,'width':13,'code':4,'department':7,'rank':8,'reasons':9,'source':'TVEDB','sha':'5376ca612cad4c5a2ae0aad86fccfc9c683303c152f2dfffbd4fb90d9e23b1ec'},'moe':{'path':SOURCE/'第二次/教20-1.專任教師實際授課時數大於規定職級之基本授課時數情形-以「系(所)」統計.xlsx','sheet':'工作表3','first':2,'last':20498,'width':11,'code':2,'department':5,'rank':6,'reasons':7,'source':'MOE','sha':'5517c7a6696078f843f024e55e5b5916a2f24bc3b358ac73b2d509094d5b81e5'}}

def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def digest(x):return hashlib.sha256(json.dumps(x,ensure_ascii=False,sort_keys=True,default=str,separators=(',',':')).encode()).hexdigest()
def write(p,x):
 p=Path(p);p.parent.mkdir(parents=True,exist_ok=True);p.write_text(json.dumps(x,ensure_ascii=False,default=str,indent=2)+'\n')
def snapshot():
 receipt=json.loads((DOC/'evidence/formal-readonly-recapture-20261102.json').read_text())
 assert sha(SNAPSHOT)==receipt['snapshotFileSha256']
 return json.loads(SNAPSHOT.read_text())
def password():
 x=json.loads(subprocess.check_output(['docker','inspect',CONTAINER]))[0]
 assert x['State']['Running']
 assert x['HostConfig']['PortBindings']['1433/tcp']==[{'HostIp':'127.0.0.1','HostPort':str(PORT)}]
 return next(e.split('=',1)[1] for e in x['Config']['Env'] if e.startswith('MSSQL_SA_PASSWORD='))
def connect(name='master',autocommit=True):
 import pymssql
 assert name=='master' or name in NAMES
 return pymssql.connect(server='127.0.0.1',port=PORT,user='sa',password=password(),database='master' if name=='master' else DBS[name],charset='UTF-8',autocommit=autocommit,login_timeout=8,timeout=120)
def bootstrap(name):
 assert name in NAMES
 frozen=snapshot();db=connect()
 try:
  q=db.cursor();q.execute('SELECT DB_ID(%s)',(DBS[name],));assert q.fetchone()[0] is None,'Refuse reuse/reset'
  q.execute('CREATE DATABASE ['+DBS[name]+'] COLLATE Chinese_Taiwan_Stroke_CI_AS')
 finally:db.close()
 db=connect(name,False)
 try:
  q=db.cursor();defs=[]
  for c in frozen['columns']:
   assert c['type_name'] in ('int','varchar')
   kind='int' if c['type_name']=='int' else f"varchar({c['max_length']}) COLLATE {c['collation_name']}"
   if c['name']=='department_name' and name!='VARCHAR':kind='nvarchar(150) COLLATE Chinese_Taiwan_Stroke_CI_AS'
   defs.append(f"[{c['name']}] {kind}"+(' IDENTITY(1,1)' if c['is_identity'] else '')+(' NULL' if c['is_nullable'] else ' NOT NULL'))
  q.execute(f'CREATE TABLE dbo.[{TABLE}] ('+','.join(defs)+')')
  q.execute(f'ALTER TABLE dbo.[{TABLE}] ADD CONSTRAINT PK_T20U PRIMARY KEY(rpt_seq)')
  unique=[x['column_name'] for x in frozen['indexes'] if x['is_unique'] and not x['is_primary_key']]
  q.execute(f'CREATE UNIQUE INDEX UK_T20U ON dbo.[{TABLE}] ('+','.join('['+x+']' for x in unique)+')')
  q.execute('CREATE TABLE dbo.SYS_B_UNIVERSITY (UNIVERSITY_KEY varchar(12) NOT NULL,UNIVERSITY_ID varchar(12) NOT NULL,UNIVERSITY_NAME nvarchar(200) NOT NULL,ACTIVE varchar(1) NOT NULL,IS_OLD varchar(1) NULL)')
  q.executemany('INSERT dbo.SYS_B_UNIVERSITY VALUES (%s,%s,%s,%s,%s)',[(x['UNIVERSITY_KEY'],x['UNIVERSITY_ID'],x['UNIVERSITY_NAME'],x['ACTIVE'],x['IS_OLD']) for x in frozen['schools']])
  q.execute('CREATE TABLE dbo.SYS_RPT_MST(RPT_MST_KEY varchar(12) NOT NULL,[YEAR] int NOT NULL,SEMESTER int NOT NULL,ACTIVE varchar(1) NOT NULL)')
  q.executemany('INSERT dbo.SYS_RPT_MST VALUES (%s,%s,%s,%s)',[(x['RPT_MST_KEY'],x['YEAR'],x['SEMESTER'],x['ACTIVE']) for x in frozen['periods']])
  seeded=name not in ('EMPTY','VARCHAR')
  if seeded:
   fields=[c['name'] for c in frozen['columns']]
   q.execute(f'SET IDENTITY_INSERT dbo.[{TABLE}] ON')
   q.executemany(f'INSERT dbo.[{TABLE}] ('+','.join('['+x+']' for x in fields)+') VALUES ('+','.join(['%s']*len(fields))+')',[tuple(r[x] for x in fields) for r in frozen['existing']])
   q.execute(f'SET IDENTITY_INSERT dbo.[{TABLE}] OFF')
  db.commit()
 finally:db.close()
 schema=verify_schema(name)
 result=state(name)
 assert result['rows']==(56792 if seeded else 0)
 write(LOCAL/'bootstrap'/f'{name}.json',result|{'snapshotFileSha256':sha(SNAPSHOT),'departmentStorage':'varchar150' if name=='VARCHAR' else 'nvarchar150','catalog':schema,'referenceColumns':'minimum CLI lookup fields; full view dependencies not installed'})
 print('BOOTSTRAP',name,result['rows'],flush=True)
 return result

def verify_schema(name):
 frozen=snapshot();db=connect(name)
 try:
  q=db.cursor(as_dict=True)
  q.execute(f"""SELECT c.column_id,c.name,t.name AS type_name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name FROM sys.columns c JOIN sys.types t ON t.user_type_id=c.user_type_id WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id""")
  columns=q.fetchall()
  q.execute(f"""SELECT i.is_unique,i.is_primary_key,ic.key_ordinal,c.name AS column_name FROM sys.indexes i JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND ic.key_ordinal>0 ORDER BY i.index_id,ic.key_ordinal""")
  indexes=q.fetchall()
  q.execute(f"""SELECT name,CONVERT(bigint,seed_value) AS seed_value,CONVERT(bigint,increment_value) AS increment_value FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.{TABLE}')""")
  identity=q.fetchall()
 finally:db.close()
 expected=[dict(c) for c in frozen['columns']]
 if name!='VARCHAR':
  c=next(x for x in expected if x['name']=='department_name');c['type_name']='nvarchar';c['max_length']=300
 assert columns==expected,(name,'catalog columns differ')
 expected_indexes=[{k:v for k,v in x.items() if k!='name'} for x in frozen['indexes']]
 assert indexes==expected_indexes,(name,'index shape differs')
 formal=json.loads((DOC/'evidence/formal-identity-20261102.json').read_text())['identity']
 assert identity==[{k:v for k,v in x.items() if k!='last_value'} for x in formal]
 result={'columns':columns,'indexes':indexes,'identity':identity,'differenceFromFormal':'department_name nvarchar(150)' if name!='VARCHAR' else 'none for target column metadata'}
 write(LOCAL/'catalog'/f'{name}.json',result)
 return {'sha256':sha(LOCAL/'catalog'/f'{name}.json'),'columns':len(columns),'uniqueColumns':[x['column_name'] for x in indexes if x['is_unique'] and not x['is_primary_key']],'identity':identity}

def rows(name):
 db=connect(name)
 try:
  q=db.cursor(as_dict=True)
  columns=snapshot()['columns']
  projection=','.join(f'CONVERT(nvarchar(max),[{c["name"]}]) AS [{c["name"]}]' if c['type_name']=='varchar' else '['+c['name']+']' for c in columns)
  q.execute(f'SELECT {projection} FROM dbo.[{TABLE}] ORDER BY rpt_seq');return q.fetchall()
 finally:db.close()
def state(name):
 data=rows(name);db=connect(name)
 try:
  q=db.cursor();q.execute(f"SELECT IDENT_CURRENT('dbo.{TABLE}')");identity=str(q.fetchone()[0])
  q.execute('SELECT UNIVERSITY_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,ACTIVE,IS_OLD FROM dbo.SYS_B_UNIVERSITY ORDER BY UNIVERSITY_KEY');refs=q.fetchall()
  q.execute('SELECT RPT_MST_KEY,[YEAR],SEMESTER,ACTIVE FROM dbo.SYS_RPT_MST ORDER BY RPT_MST_KEY');periods=q.fetchall()
 finally:db.close()
 return {'rowProjection':'unicode-text-v2','database':DBS[name],'rows':len(data),'dataSha256':digest(data),'identityCurrent':identity,'referenceSha256':digest(refs),'periodSha256':digest(periods)}
def artifacts(name):
 folder=LOCAL/'normalized'/name
 flat,=folder.glob('*.normalized.xlsx');manifest,=folder.glob('*.manifest.json')
 return flat,manifest,DOC/f'normalization-{name}.json'
def normalize():
 for name,spec in SPECS.items():
  assert sha(spec['path'])==spec['sha']
  out=LOCAL/'normalized'/name;out.mkdir(parents=True,exist_ok=False)
  args=['python3',str(ROOT/'src/cli/tools/excel/normalize_excel.py'),'--source',str(spec['path']),'--config',str(DOC/f'normalization-{name}.json'),'--out',str(out)]
  with (out/'stdout.log').open('w') as so,(out/'stderr.log').open('w') as se:r=subprocess.run(args,cwd=ROOT,stdout=so,stderr=se)
  write(out/'command.json',args);assert r.returncode==0
  assert sha(spec['path'])==spec['sha'];print('NORMALIZED',name,flush=True)
def cli(dbname,source,phase,target='mssql',expected=0):
 assert dbname in NAMES and source in SPECS
 folder=LOCAL/'runs'/phase;folder.mkdir(parents=True,exist_ok=False)
 flat,manifest,config=artifacts(source)
 args=['dotnet',str(ROOT/'src/cli/src/IPWeb.AccountingImport.Cli/bin/Debug/net10.0/IPWeb.AccountingImport.Cli.dll'),'teacher-actual-more-than-basic-hours','import','--file',str(flat),'--manifest',str(manifest),'--config',str(config),'--target',target,'--error-output',str(folder/'issues.csv')]
 env=os.environ.copy();env['IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING']=f'Server=127.0.0.1,{PORT};Database={DBS[dbname]};User Id=sa;Password={password()};Encrypt=False;TrustServerCertificate=True'
 before=state(dbname)
 with (folder/'stdout.json').open('w') as so,(folder/'stderr.log').open('w') as se:r=subprocess.run(args,cwd=ROOT,env=env,stdout=so,stderr=se,timeout=240)
 write(folder/'command.json',args)
 after=state(dbname)
 response=json.loads((folder/'stdout.json').read_text())
 receipt={'phase':phase,'source':source,'database':DBS[dbname],'target':target,'processExit':r.returncode,'stdoutSha256':sha(folder/'stdout.json'),'issueCsvSha256':sha(folder/'issues.csv'),'before':before,'after':after,'totals':response.get('totals'),'success':response.get('success'),'message':response.get('message')}
 write(folder/'receipt.json',receipt)
 print('CLI',phase,'exit',r.returncode,'totals',response.get('totals'),flush=True)
 assert r.returncode==expected,(phase,r.returncode,'see local stdout')
 if target=='json' or expected!=0:assert before['dataSha256']==after['dataSha256'] and before['referenceSha256']==after['referenceSha256'] and before['periodSha256']==after['periodSha256']
 return response,receipt

def originals(name):
 spec=SPECS[name];assert sha(spec['path'])==spec['sha'];book=load_workbook(spec['path'],read_only=True,data_only=True)
 try:return [(i,['' if v is None else str(v) for v in row]) for i,row in enumerate(book[spec['sheet']].iter_rows(min_row=spec['first'],max_row=spec['last'],max_col=spec['width'],values_only=True),spec['first'])]
 finally:book.close()

def expected_exclusions(name):
 spec=SPECS[name]
 return [{'dataSource':spec['source'],'sourceRowNumber':i,'originalCells':cells,'reason':'助教不在核准四職級範圍'} for i,cells in originals(name) if cells[spec['rank']]=='助教']

if __name__=='__main__':
 action=sys.argv[1]
 if action=='normalize':normalize()
 elif action=='bootstrap':bootstrap(sys.argv[2])
 elif action=='preview':
  for source in SPECS:cli('EMPTY',source,sys.argv[2]+'-'+source,'json')
 else:raise SystemExit('unknown action')
