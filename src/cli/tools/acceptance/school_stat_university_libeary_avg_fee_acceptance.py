"""Independent XML oracle and isolated school6 SQL acceptance."""
import argparse,hashlib,json,os,re,subprocess,sys,zipfile
from pathlib import Path
from decimal import Decimal,ROUND_HALF_UP
from datetime import datetime
from xml.etree import ElementTree as ET
from openpyxl import Workbook
TABLE='STAT_UNIVERSITY_LIBEARY_AVG_FEE'
COLUMNS=['RPT_SEQ', 'LIBEARY_AVG_FEE_KEY', 'LIBEARY_AVG_FEE_SERIAL_KEY', 'YEAR', 'DATA_SOURCE', 'UNIVERSITY_KEY', 'CURRENT_BOOK_FEE', 'CURRENT_STUDENT_COUNT', 'CURRENT_STUDENT_AVG_FEE', 'NEARLY_1_BOOK_FEE', 'NEARLY_1_STUDENT_COUNT', 'NEARLY_1_STUDENT_AVG_FEE', 'NEARLY_2_BOOK_FEE', 'NEARLY_2_STUDENT_COUNT', 'NEARLY_2_STUDENT_AVG_FEE', 'NEARLY_3_BOOK_FEE', 'HAVE_DATA', 'ACTIVE', 'TRX_DATE', 'TRX_USER_KEY', 'TRX_USER_SERIAL_KEY']
PLAN_NAMES=['RptSeq', 'LibearyAvgFeeKey', 'LibearyAvgFeeSerialKey', 'Year', 'DataSource', 'UniversityKey', 'CurrentBookFee', 'CurrentStudentCount', 'CurrentStudentAvgFee', 'Nearly1BookFee', 'Nearly1StudentCount', 'Nearly1StudentAvgFee', 'Nearly2BookFee', 'Nearly2StudentCount', 'Nearly2StudentAvgFee', 'Nearly3BookFee', 'HaveData', 'Active', 'TrxDate', 'TrxUserKey', 'TrxUserSerialKey']
NUMERICS=['CURRENT_BOOK_FEE', 'CURRENT_STUDENT_COUNT', 'CURRENT_STUDENT_AVG_FEE', 'NEARLY_1_BOOK_FEE', 'NEARLY_1_STUDENT_COUNT', 'NEARLY_1_STUDENT_AVG_FEE', 'NEARLY_2_BOOK_FEE', 'NEARLY_2_STUDENT_COUNT', 'NEARLY_2_STUDENT_AVG_FEE', 'NEARLY_3_BOOK_FEE']
FEES=['CURRENT_BOOK_FEE', 'CURRENT_STUDENT_AVG_FEE', 'NEARLY_1_BOOK_FEE', 'NEARLY_1_STUDENT_AVG_FEE', 'NEARLY_2_BOOK_FEE', 'NEARLY_2_STUDENT_AVG_FEE', 'NEARLY_3_BOOK_FEE']
ROOT=Path(__file__).resolve().parents[4]
DEFAULT_FACTS=ROOT/'src/cli/docs/school/report-migration/stat-university-libeary-avg-fee/source-facts.json'
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def save(p,value):
 with Path(p).open('x',encoding='utf-8') as f:json.dump(value,f,ensure_ascii=False,indent=2,default=str);f.write('\n')
def target(args):
 if not re.fullmatch(r'127\.0\.0\.1,\d+',args.endpoint or '') or not re.fullmatch(r'IPWEB_SCHOOL6_[A-Z0-9_]+',args.database or ''):raise ValueError('Explicit school6 loopback/database required')
def physical(profile):
 path=Path(profile['path'])
 if sha(path)!=profile['sha256']:raise ValueError('Source hash drift')
 ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
 with zipfile.ZipFile(path) as z:
  shared=[]
  if 'xl/sharedStrings.xml' in z.namelist():shared=[''.join(x.itertext()) for x in ET.fromstring(z.read('xl/sharedStrings.xml'))]
  rows=ET.fromstring(z.read('xl/worksheets/sheet1.xml')).findall('.//s:row',ns)
  def cell(c):
   raw=c.findtext('s:v',default='',namespaces=ns);typ=c.get('t')
   if typ=='s':raw=shared[int(raw)]
   elif typ=='inlineStr':raw=''.join(c.find('s:is',ns).itertext())
   elif typ in (None,'n') and raw:
    number=Decimal(raw)
    if number!=number.to_integral_value() or not -2147483648<=number<=2147483647:raise ValueError('Unsupported numeric')
    raw=str(int(number))
   return re.sub('[0-9]','',c.get('r')),raw.strip()
  headers=dict(cell(c) for c in rows[0]);out=[]
  for row in rows[1:]:
   cells=list(row)
   if all(c.find('s:v',ns) is None and c.find('s:is',ns) is None and c.get('t') is None for c in cells):break
   values=dict(school='',cells=[])
   for c in cells:
    col,value=cell(c);index=0
    for ch in col:index=index*26+ord(ch)-64
    if c.find('s:v',ns) is None and c.find('s:is',ns) is None and c.get('t') is None and index-1>len(cells):break
    h=headers[col];values['cells'].append((h,value))
    if h=='學校代碼':values['school']=value.rjust(4,'0')
   out.append(values)
 if len(out)!=profile['row_count']:raise ValueError('Row count drift')
 return out

def oracle(profile,rows,keys):
 origin=''
 for token,code in [('高教','HEDB'),('技專','TVEDB'),('統計處','STAT')]:
  if token in profile['path']:origin=code
 def numeric(raw,fee):
  value=raw.strip();negative=value.startswith('(') and value.endswith(')')
  if negative:value=value[1:-1]
  if not re.fullmatch(r'[+-]?(?:[0-9][0-9,]*(?:\.[0-9]*)?|\.[0-9]+)',value) or negative and value[:1] in '+-':raise ValueError('Invalid number')
  number=Decimal(value.replace(',',''))*(-1 if negative else 1)
  if fee:
   number=number.quantize(Decimal(1),rounding=ROUND_HALF_UP)
   if abs(number)>999999999999999999:raise ValueError('Numeric18 overflow')
  elif number!=number.to_integral_value() or not -2147483648<=number<=2147483647:raise ValueError('Invalid Int32')
  return int(number)
 result=[]
 for r in rows:
  year=None;values={k:0 for k in NUMERICS}
  for h,value in r['cells']:
   if h=='學年度':year=value;continue
   if h=='學校代碼':continue
   if year is None or not re.fullmatch(r'[+-]?[0-9]+',year) or not -2147483648<=int(year)<=2147483647:raise ValueError('Invalid year state')
   field=None
   for offset,prefix in [(2,'CURRENT'),(3,'NEARLY_1'),(4,'NEARLY_2')]:
    for suffix,target in [('購買圖書經費','BOOK_FEE'),('學生數','STUDENT_COUNT'),('每生平均圖書經費','STUDENT_AVG_FEE')]:
     if h==str(int(year)-offset)+'學年度'+suffix:field=prefix+'_'+target
   if h=='近3學年度圖書經費之平均':field='NEARLY_3_BOOK_FEE'
   if field:values[field]=numeric(value,field in FEES)
  if year is None:raise ValueError('Missing year')
  result.append(dict(LIBEARY_AVG_FEE_SERIAL_KEY=1,YEAR=int(year),DATA_SOURCE=origin,UNIVERSITY_KEY=keys.get(r['school'],''),**values,HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1))
 return result

def compare(actual,expected,start,json_mode=False):
 if len(actual)!=len(expected):raise ValueError('Count differs')
 times=[]
 for i,(got,want) in enumerate(zip(actual,expected)):
  if set(got)!=set(COLUMNS):raise ValueError('Column set differs')
  if any(got[k]!=v for k,v in want.items()):raise ValueError('Field parity differs '+str(i))
  if got['LIBEARY_AVG_FEE_KEY']!=('' if json_mode else f'{start+i+1:012X}'):raise ValueError('Business key differs')
  if json_mode and got['RPT_SEQ']!=i:raise ValueError('JSON ordinal differs')
  if not json_mode and (got['RPT_SEQ']<101 or (got['RPT_SEQ']-101)%3):raise ValueError('Identity differs')
  datetime.strptime(got['TRX_DATE'],'%Y/%m/%d %H:%M:%S');times.append(got['TRX_DATE'])
 sums={k:sum(r[k] for r in actual) for k in NUMERICS}
 if sums!={k:sum(r[k] for r in expected) for k in sums}:raise ValueError('Sums differ')
 return dict(rows=len(actual),all21ColumnsCompared=True,countSums=sums,auditMin=min(times),auditMax=max(times))
class LocalSql:
    def __init__(self,args):
        target(args)
        if not re.fullmatch(r'udb-acceptance-school6-[a-z0-9-]+',args.container or ''):raise ValueError('Wrong container scope')
        self.database=args.database
        self.logs=args.output/'raw-sql';self.logs.mkdir(exist_ok=True);self.sql_index=0
        settings=json.loads(args.settings.read_text());self.connection=settings['ConnectionStrings']['HEIP_Conn_Test'];parts=dict(p.split('=',1) for p in self.connection.split(';') if p)
        if parts.get('Server')!=args.endpoint or parts.get('Database')!=args.database:raise ValueError('Settings scope differs')
        self.password=parts['Password'];cmd=['docker','--host','unix:///var/run/docker.sock','inspect','--format','{{.Id}} {{json .NetworkSettings.Ports}}',args.container]
        proc=subprocess.run(cmd,capture_output=True,text=True,check=True);self.container,raw=proc.stdout.strip().split(' ',1)
        if json.loads(raw).get('1433/tcp')!=[dict(HostIp='127.0.0.1',HostPort=args.endpoint.split(',')[1])]:raise ValueError('Container binding differs')
    def execute(self,sql,read=False):
        cmd=['docker','--host','unix:///var/run/docker.sock','exec','-i','-e','SQLCMDPASSWORD',self.container,'/opt/mssql-tools18/bin/sqlcmd','-S','localhost','-U','sa','-C','-b','-r','1','-d',self.database,'-y','0','-w','65535']
        proc=subprocess.run(cmd,input='SET NOCOUNT ON;\n'+sql+'\nGO\n',env=dict(os.environ,SQLCMDPASSWORD=self.password),capture_output=True,text=True,timeout=120)
        self.sql_index+=1
        prefix=self.logs/f'{self.sql_index:04d}'
        prefix.with_suffix('.sql').write_text(sql+'\n')
        prefix.with_suffix('.stdout.log').write_text(proc.stdout.replace(self.password,'[REDACTED]'))
        prefix.with_suffix('.stderr.log').write_text(proc.stderr.replace(self.password,'[REDACTED]'))
        prefix.with_suffix('.exit').write_text(str(proc.returncode)+'\n')
        if proc.returncode:raise ValueError('Isolated SQL failed; see raw-sql log')
        return json.loads(''.join(proc.stdout.splitlines()).strip() or '[]') if read else None
    def rows(self):return self.execute(f'SELECT * FROM dbo.{TABLE} ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    def seq(self):return int(self.execute("SELECT NOW_VALUE v FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",True)[0]['v'])
    def state(self):return dict(rows=self.rows(),sequence=self.seq())
    def identity(self):return int(self.execute(f"SELECT IDENT_CURRENT('dbo.{TABLE}') v FOR JSON PATH",True)[0]['v'])

def render(args):
 target(args);profile=json.loads(args.facts.read_text());args.output.mkdir(parents=True,exist_ok=False)
 schools=sorted({r['school'] for r in physical(profile)})
 ref=args.output/'simulated-reference';ref.mkdir();w=Workbook();sheet=w.active;sheet.title='學校清單';sheet.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
 for i,code in enumerate(schools,1):sheet.append([i,'公立','一般大學',code,'模擬學校'+code])
 w.save(ref/'simulated-schools.xlsx');w.close()
 cmd=[sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render','--output-dir',str(args.output.resolve()),'--database',args.database,'--university-source-dir',str(ref.resolve()),'--period','114/1=P1141','--target-table',TABLE]
 proc=subprocess.run(cmd,capture_output=True,text=True,cwd=ROOT);(args.output/'renderer.stdout.log').write_text(proc.stdout);(args.output/'renderer.stderr.log').write_text(proc.stderr)
 if proc.returncode:raise ValueError('Bootstrap render failed')
 schema=args.output/'02-slice-target-schema.sql';text,n=re.subn(r'(\[RPT_SEQ\]\s+INT)(\s+NOT NULL)',r'\1 IDENTITY(101,3)\2',schema.read_text(),flags=re.I)
 if n!=1:raise ValueError('Identity overlay count differs')
 schema.write_text(text)
 seed=args.output/'03-reference-seed.sql'
 cases=dict(inactive=schools[0],old=schools[1],missing='9999',duplicate='9988')
 extra=f"UPDATE dbo.SYS_B_UNIVERSITY SET ACTIVE='N' WHERE UNIVERSITY_ID='{schools[0]}';\nUPDATE dbo.SYS_B_UNIVERSITY SET IS_OLD='Y' WHERE UNIVERSITY_ID='{schools[1]}';\n"
 extra+="INSERT dbo.SYS_B_UNIVERSITY(UNIVERSITY_KEY,UNIVERSITY_SERIAL_KEY,UNIVERSITY_ID,UNIVERSITY_NAME,UNIVERSITY_TYPE,UNIVERSITY_KIND,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,IS_OLD) VALUES(' DUP_A ',1,'9988',N'DuplicateA','Reg','Public','N','2026/10/05 00:00:00','Fixture',1,'Y'),(' DUP_B ',1,'9988',N'DuplicateB','Reg','Public','Y','2026/10/05 00:00:00','Fixture',1,'N');\n"
 seed.write_text(seed.read_text()+extra)
 manifest=args.output/'bootstrap-summary.json';v=json.loads(manifest.read_text())
 for path in [schema,seed]:v['artifacts'][path.name]=dict(path=path.name,sha256=sha(path),size=path.stat().st_size)
 v['offlineOverlay']=dict(identity=[101,3],formalSchema='NOT_VERIFIED',references='SIMULATED_SOURCE_DERIVED',cases=cases);manifest.write_text(json.dumps(v,ensure_ascii=False,indent=2)+'\n')
 save(args.output/'scope.json',dict(endpoint=args.endpoint,database=args.database,factsPath=str(args.facts.resolve()),factsSha256=sha(args.facts),profiles=[profile],referenceCases=cases))
 return dict(success=True,schools=len(schools),sqlApplied=False,manifestSha256=sha(manifest))

def replay(args):
 target(args);scope=json.loads((args.bundle/'scope.json').read_text());facts={'profiles':[json.loads(args.facts.read_text())]}
 if (scope['endpoint'],scope['database'],scope['factsSha256'])!=(args.endpoint,args.database,sha(args.facts)):raise ValueError('Scope drift')
 args.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(args)
 if sql.rows() or sql.seq()!=0:raise ValueError('New fixture must be empty before initial sentinel')
 schema_query=f"SELECT c.name,TYPE_NAME(c.user_type_id) type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name,CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) codepage FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES"
 pk_query=f"SELECT ic.key_ordinal,c.name FROM sys.indexes ix JOIN sys.index_columns ic ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ix.object_id=OBJECT_ID('dbo.{TABLE}') AND ix.is_primary_key=1 ORDER BY ic.key_ordinal FOR JSON PATH"
 schema=sql.execute(schema_query,True);pk=sql.execute(pk_query,True)
 if [x['name'] for x in schema]!=COLUMNS or not schema[0]['is_identity'] or any(x['is_nullable']!=(x['name'] in FEES) for x in schema) or pk!=[dict(key_ordinal=1,name='RPT_SEQ')]:raise ValueError('Schema/PK differs')
 save(args.output/'schema.json',schema);save(args.output/'pk.json',pk)
 identity_query=f"SELECT IDENT_SEED('dbo.{TABLE}') seed,IDENT_INCR('dbo.{TABLE}') increment FOR JSON PATH"
 identity=sql.execute(identity_query,True)
 if identity!=[dict(seed=101,increment=3)]:raise ValueError('Identity differs')
 save(args.output/'identity.json',identity)
 reference_queries={'university':'SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_KEY FOR JSON PATH,INCLUDE_NULL_VALUES'}
 refs={k:sql.execute(q,True) for k,q in reference_queries.items()}
 for k,v in refs.items():save(args.output/(k+'-reference.json'),v)
 keys={}
 for r in refs['university']:
  code=('00'+str(r['UNIVERSITY_ID']))[-4:]
  if code not in keys:keys[code]=r['UNIVERSITY_KEY'].strip()
 sql.execute(f"INSERT dbo.{TABLE} (LIBEARY_AVG_FEE_KEY,LIBEARY_AVG_FEE_SERIAL_KEY,YEAR,DATA_SOURCE,UNIVERSITY_KEY,{','.join(NUMERICS)},HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('000000000001',1,100,'FIXTURE','SENTINEL',{','.join('0' for _ in NUMERICS)},'Y','N','2000/01/01 00:00:00','Fixture',1); UPDATE dbo.SYS_SEQ SET NOW_VALUE=1 WHERE ID='SEQ_RPT';")
 save(args.output/'sentinel.json',sql.state())
 env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection)
 save(args.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])))
 entries=[]
 for i,p in enumerate(facts['profiles']):
  manifest=args.normalized/f'profile{i}.manifest.json';m=json.loads(manifest.read_text())
  if m['sourcePath']!=p['path'] or m['sourceSha256']!=p['sha256'] or sha(m['outputPath'])!=m['outputSha256']:raise ValueError('Manifest drift')
  expected=oracle(p,physical(p),keys)
  if not expected:raise ValueError('Empty expected')
  save(args.output/f'profile{i}-oracle.json',expected);entries.append((p,manifest,m,expected))
 def invoke(entry,label,provider='mssql',success=True):
  artifact=args.output/(label+'.artifact.json');cmd=['dotnet',str(args.cli.resolve()),'stat-university-libeary-avg-fee','import','--file',entry[2]['outputPath'],'--manifest',str(entry[1].resolve()),'--target',provider,'--format','json']
  if provider=='json':cmd+=['--output',str(artifact.resolve())]
  begin=datetime.now().replace(microsecond=0);p=subprocess.run(cmd,cwd=args.output,env=env,capture_output=True,text=True,timeout=120);end=datetime.now().replace(microsecond=0)
  save(args.output/(label+'.process.json'),dict(argv=cmd,exit=p.returncode,begin=begin.isoformat(),end=end.isoformat()))
  for name,text in [('stdout',p.stdout),('stderr',p.stderr)]: (args.output/(label+'.'+name+'.log')).write_text(text.replace(sql.password,'[REDACTED]'))
  result=json.loads(p.stdout)
  if p.returncode!=(0 if success else 2) or result['success']!=success:raise ValueError('CLI outcome differs '+label)
  if success and (result['sourceRowCount']!=entry[0]['row_count'] or result['preparedRowCount']!=len(entry[3]) or [t['stage'] for t in result['stageTraces']]!=['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']):raise ValueError('Pipeline summary differs '+label)
  return result,artifact,begin,end
 for i,e in enumerate(entries):
  before=sql.state();_,artifact,begin,end=invoke(e,f'profile{i}-json','json');plan=json.loads(artifact.read_text())['writePlan'];actual=[dict(zip(COLUMNS,[r[k] for k in PLAN_NAMES])) for r in plan['Rows']];checked=compare(actual,e[3],0,True)
  if sql.state()!=before or not begin<=datetime.strptime(checked['auditMin'],'%Y/%m/%d %H:%M:%S')<=datetime.strptime(checked['auditMax'],'%Y/%m/%d %H:%M:%S')<=end:raise ValueError('JSON DB side effects/clock')
  save(args.output/f'profile{i}-json-comparison.json',checked)
 records=[]
 def run_batch(e,label):
  before=sql.state();ident=sql.identity();_,_,begin,end=invoke(e,label);after=sql.state();old={r['RPT_SEQ']:r for r in before['rows']};new={r['RPT_SEQ']:r for r in after['rows']}
  if any(new.get(k)!=r for k,r in old.items()):raise ValueError('Existing rows changed')
  added=[r for r in after['rows'] if r['RPT_SEQ'] not in old];checked=compare(added,e[3],before['sequence'])
  if [r['RPT_SEQ'] for r in added]!=[ident+3*(i+1) for i in range(len(added))]:raise ValueError('Identity allocation differs')
  if after['sequence']!=before['sequence']+len(added) or not begin<=datetime.strptime(checked['auditMin'],'%Y/%m/%d %H:%M:%S')<=datetime.strptime(checked['auditMax'],'%Y/%m/%d %H:%M:%S')<=end:raise ValueError('SEQ/clock differs')
  save(args.output/(label+'.rows.json'),added);records.append(dict(label=label,sequenceBefore=before['sequence'],sequenceAfter=after['sequence'],existingRowsUnchanged=True,**checked))
 for n in [1,2]:
  for i,e in enumerate(entries):run_batch(e,f'round{n}-profile{i}')
 rollbacks=[]
 for i,e in enumerate(entries):
  before=sql.state();ident=sql.identity();save(args.output/f'rollback{i}-before.json',before);constraint=f'CK_SCHOOL6_ROLLBACK_{i}';kind=e[3][0]['DATA_SOURCE'];sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(DATA_SOURCE <> '{kind}');")
  try:
   result,_,_,_=invoke(e,f'rollback{i}',success=False);after=sql.state();save(args.output/f'rollback{i}-after.json',after)
   if before!=after or not any(constraint in x['message'] for x in result['issues']):raise ValueError('Real bulk rollback unproven')
   if not any(t['stage']=='PrepareWrite' and t['outputCount']==len(e[3]) for t in result['stageTraces']) or any(t['stage']=='Commit' for t in result['stageTraces']):raise ValueError('Did not reach actual commit failure')
   failed=sql.identity()
   if failed<=ident:raise ValueError('Bulk did not allocate identity')
  finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
  if sql.state()!=before:raise ValueError('Constraint cleanup changes state')
  run_batch(e,f'retry-profile{i}');rollbacks.append(dict(profile=i,rowsAndSequenceUnchanged=True,identityBefore=ident,identityAfterFailure=failed,retry=True))
 for k,q in reference_queries.items():
  after=sql.execute(q,True);save(args.output/(k+'-reference-after.json'),after)
  if after!=refs[k]:raise ValueError('References changed '+k)
 for label,query,before in [('schema',schema_query,schema),('pk',pk_query,pk),('identity',identity_query,identity)]:
  after=sql.execute(query,True);save(args.output/(label+'-after.json'),after)
  if after!=before:raise ValueError('Schema/identity/PK changed')
 for _,_,m,_ in entries:
  if sha(m['sourcePath'])!=m['sourceSha256'] or sha(m['outputPath'])!=m['outputSha256']:raise ValueError('Source/copy hash drift')
 final=sql.state();save(args.output/'final-state.json',final);receipt=dict(success=True,endpoint=args.endpoint,database=args.database,containerId=sql.container,profiles=1,replays=records,rollbacks=rollbacks,finalRows=len(final['rows']),finalSequence=final['sequence'],sourceAndNormalizedHashesUnchanged=True,formalSchema='NOT_VERIFIED',formalReference='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED');save(args.output/'receipt.json',receipt);return dict(success=True,finalRows=receipt['finalRows'],receiptSha256=sha(args.output/'receipt.json'))

if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['render','replay']);p.add_argument('--facts',type=Path,default=DEFAULT_FACTS)
 for name in ['output','bundle','normalized','settings','cli']:p.add_argument('--'+name,type=Path,required=name=='output')
 for name in ['endpoint','database','container']:p.add_argument('--'+name)
 args=p.parse_args();print(json.dumps(dict(render=render,replay=replay)[args.action](args),ensure_ascii=False))
