"""Offline school 13 replay; original first-sheet cells independently project all SQL values."""
import argparse,hashlib,json,os,re,subprocess,sys
from pathlib import Path
from datetime import datetime
from decimal import Decimal
from openpyxl import Workbook,load_workbook
ROOT=Path(__file__).resolve().parents[4]
TABLE='SIRD_DIRECTOR_AND_SUPERVISOR_LIST'
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def save(p,x):
 with Path(p).open('x')as f:json.dump(x,f,ensure_ascii=False,indent=2,default=lambda v:float(v)if isinstance(v,Decimal)else str(v));f.write('\n')
def target(a):
 if not re.fullmatch(r'127\.0\.0\.1,\d+',a.endpoint or '')or not re.fullmatch(r'IPWEB_SCHOOL13_[A-Z0-9_]+',a.database or ''):raise ValueError('school13 scope required')
ROLES={'董事長':'Chairman','董事':'Director','監察人':'Controller','公益監察人':'PublicController'}
COLUMNS=dict(zip(['RPT_SEQ','DIRECTOR_AND_SUPERVISOR_KEY','DIRECTOR_AND_SUPERVISOR_SERIAL_KEY','YEAR','DATA_SOURCE','UNIVERSITY_KEY','CORPORATE_NAME','STATUS','GENDER','NAME','PERIOD','BEGIN_DATE','END_DATE','HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY'],['rptSeq','directorAndSupervisorKey','directorAndSupervisorSerialKey','year','dataSource','universityKey','corporateName','status','gender','name','period','beginDate','endDate','haveData','active',None,'trxUserKey','trxUserSerialKey']))
def rows(path):
 w=load_workbook(path,data_only=False);sheet=w.worksheets[0];headers=[str(c.value).strip()for c in sheet[1]];result=[]
 for cells in sheet.iter_rows(min_row=2):
  if all(c.value is None for c in cells):break
  assert not any(c.data_type=='f' for c in cells)
  result.append({h:str(c.value).strip()if c.value is not None else ''for h,c in zip(headers,cells)})
 w.close();return result

def manifests(a):
 result=[]
 for profile,source,source_count in [('hedb','HEDB',623),('tvedb','TVEDB',727),('all-filtered-synthetic','HEDB',1)]:
  path=a.normalized/(profile+'.manifest.json');m=json.loads(path.read_text())
  assert m['schema']=='ipweb.school.sird-director-and-supervisor-list.source-manifest.v1'
  assert sha(m['sourcePath'])==m['sourceSha256']==sha(m['outputPath'])==m['outputSha256']
  assert Path(m['sourcePath']).read_bytes()==Path(m['outputPath']).read_bytes()
  raw=rows(m['sourcePath']);assert raw==rows(m['outputPath'])and len(raw)==source_count
  assert {r['學年度']for r in raw}=={'114'}
  m.update(profile=profile,dataSource=source,sourceRows=len(raw),manifestPath=str(path.resolve()))
  result.append(m)
 return result
class LocalSql:
    def __init__(self,args):
        target(args)
        if not re.fullmatch(r'udb-acceptance-school13-[a-z0-9-]+',args.container or ''):raise ValueError('Wrong container scope')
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
        return json.loads(''.join(proc.stdout.splitlines()).strip() or '[]',parse_float=Decimal) if read else None
    def rows(self):return self.execute(f'SELECT * FROM dbo.{TABLE} ORDER BY DIRECTOR_AND_SUPERVISOR_KEY,RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    def seq(self):return int(self.execute("SELECT NOW_VALUE v FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",True)[0]['v'])
    def state(self):return dict(rows=self.rows(),sequence=self.seq())
    def identity(self):return int(self.execute(f"SELECT IDENT_CURRENT('dbo.{TABLE}') v FOR JSON PATH",True)[0]['v'])
def project(m,universities):
 result=[]
 for row in rows(m['sourcePath']):
  # All selected original dates are padded AD text; independently assert that domain before identity projection.
  begin=row['本屆任期起日'];end=row['本屆任期迄日']
  assert datetime.strptime(begin,'%Y/%m/%d').strftime('%Y/%m/%d')==begin and datetime.strptime(end,'%Y/%m/%d').strftime('%Y/%m/%d')==end
  key=universities[row['學校代碼'].zfill(4)];status=ROLES.get(row['類別'],row['類別'])
  if status not in ROLES.values():continue
  result.append(dict(rptSeq=len(result),directorAndSupervisorKey='',directorAndSupervisorSerialKey=1,year=str(int(row['學年度'])),dataSource=m['dataSource'],universityKey=key,corporateName=row['學校財團法人名稱'],status=status,gender={'男':'Male','女':'Female'}.get(row['性別'],row['性別']),name=row['姓名'],period=row['本屆屆數']or'-',beginDate=begin,endDate=end,haveData='Y',active='N',trxUserKey='Robot',trxUserSerialKey=1))
 assert len(result)=={'hedb':623,'tvedb':689,'all-filtered-synthetic':0}[m['profile']]
 return result

def diagnostics(m):
 result=[]
 for i,r in enumerate(rows(m['sourcePath']),2):
  def add(code,field):result.append(dict(code=code,sourceRowNumber=i,field=field))
  anchor=datetime(int(r['學年度'])+1911,10,15);begin=datetime.strptime(r['本屆任期起日'],'%Y/%m/%d');end=datetime.strptime(r['本屆任期迄日'],'%Y/%m/%d')
  if not r['學校財團法人名稱']:add('EmptyCorporateName','CorporateName')
  if not r['性別']:add('EmptyGender','Gender')
  if end<begin:add('EndBeforeBegin','Dates')
  if begin<anchor.replace(year=anchor.year-4):add('BeginBeforeAnchorMinusFourYears','BeginDate')
  if end>anchor.replace(year=anchor.year+4):add('EndAfterAnchorPlusFourYears','EndDate')
  if not(begin<anchor<=end):add('AnchorOutsideTerm','Dates')
 return result

def group_sums(rows):
 keys=sorted({(r['status'],r['gender'])for r in rows})
 return {role+'/'+gender:sum(1 for r in rows if (r['status'],r['gender'])==(role,gender))for role,gender in keys}

def render(a):
 target(a);ms=manifests(a);a.output.mkdir(parents=True,exist_ok=False);schools=sorted({r['學校代碼']for m in ms for r in rows(m['sourcePath'])})
 ref=a.output/'simulated-reference';ref.mkdir();w=Workbook();s=w.active;s.title='學校清單';s.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
 for i,school in enumerate(schools,1):s.append([i,'公立','一般大學',school,'模擬學校'+school])
 w.save(ref/'simulated-schools.xlsx');w.close()
 cmd=[sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render','--output-dir',str(a.output.resolve()),'--database',a.database,'--university-source-dir',str(ref.resolve()),'--period','114/1=UNUSED1141','--target-table',TABLE]
 r=subprocess.run(cmd,capture_output=True,text=True,cwd=ROOT);(a.output/'render.log').write_text(r.stdout+r.stderr);assert r.returncode==0
 p=a.output/'bootstrap-summary.json';x=json.loads(p.read_text());x['offlineOverlay']=dict(nonidentity=True,formalMetadata='NOT_VERIFIED',references='SYNTHETIC_SOURCE_DERIVED',schools=len(schools),unusedSharedPeriod='114/1=UNUSED1141',runtimeMasterDependency=False);p.write_text(json.dumps(x,ensure_ascii=False,indent=2)+'\n');save(a.output/'scope.json',dict(endpoint=a.endpoint,database=a.database,sourceSha256=[m['sourceSha256']for m in ms]));return dict(success=True,schools=len(schools),manifestSha256=sha(p),sqlApplied=False)

def canonical_schema():
 ddl=(ROOT/'Docs/ERD/HEIP_114_PRODUCTION/tables/SIRD_DIRECTOR_AND_SUPERVISOR_LIST.md').read_text();result=[]
 for name,typ,length,scale,required in re.findall(r'^\s*\[([A-Z_]+)\]\s+(INT|NVARCHAR|DECIMAL)(?:\((\d+)(?:,\s*(\d+))?\))?(\s+NOT NULL)?',ddl,re.M):
  result.append(dict(name=name,sql_type=typ.lower(),max_length=4 if typ=='INT'else 9 if typ=='DECIMAL'else int(length)*2,is_nullable=not bool(required),precision=10 if typ=='INT'else int(length)if typ=='DECIMAL'else 0,scale=int(scale)if typ=='DECIMAL'else 0,is_identity=False))
 assert len(result)==18;return result

def replay(a):
 target(a)
 if not a.cli.is_file():raise ValueError('CLI assembly must exist before any DB action.')
 ms=manifests(a);scope=json.loads((a.bundle/'scope.json').read_text());assert scope==dict(endpoint=a.endpoint,database=a.database,sourceSha256=[m['sourceSha256']for m in ms]);a.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(a)
 if a.resume_from:
  previous=json.loads((a.resume_from/'sentinel.json').read_text(),parse_float=Decimal);assert sql.state()==previous and len(previous['rows'])==1 and previous['sequence']==1
 else:assert not sql.rows() and sql.seq()==0
 schema_query=f"SELECT c.name,TYPE_NAME(c.user_type_id) sql_type,c.max_length,c.is_nullable,c.precision,c.scale,c.is_identity FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH"
 pk_query=f"SELECT c.name,ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ix.object_id=OBJECT_ID('dbo.{TABLE}') AND ix.is_primary_key=1 ORDER BY ic.key_ordinal FOR JSON PATH"
 schema=sql.execute(schema_query,True);pk=sql.execute(pk_query,True);assert schema==canonical_schema();assert pk==[dict(name='RPT_SEQ',key_ordinal=1)];save(a.output/'schema.json',schema);save(a.output/'pk.json',pk)
 queries={'university':"SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'current':"SELECT * FROM OPENDATA_B_SBRD_UNIVERSITY_MTL ORDER BY STAT_UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'combo':"SELECT * FROM SSYS_COMBOBOX_LIST ORDER BY DATA_TYPE,DATA_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'master':"SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES"}
 refs={k:sql.execute(q,True)for k,q in queries.items()}
 for k,v in refs.items():save(a.output/(k+'-reference.json'),v)
 current={r['STAT_UNIVERSITY_ID']for r in refs['current']if r['UNIVERSITY_STATE'].upper().strip()=='CURRENT'}
 universities={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY']for r in refs['university']if r['ACTIVE']=='Y'and r['IS_OLD']!='Y'and r['UNIVERSITY_ID']in current};assert len(universities)==100
 expected=[project(m,universities)for m in ms]
 for m,e in zip(ms,expected):save(a.output/(m['profile']+'-oracle.json'),e)
 if not a.resume_from:
  sql.execute(f"INSERT dbo.{TABLE}(RPT_SEQ,DIRECTOR_AND_SUPERVISOR_KEY,DIRECTOR_AND_SUPERVISOR_SERIAL_KEY,YEAR,DATA_SOURCE,UNIVERSITY_KEY,CORPORATE_NAME,STATUS,GENDER,NAME,PERIOD,BEGIN_DATE,END_DATE,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(0,'000000000001',1,'0','FIXTURE','SENTINEL',N'合成法人','SENTINEL','X',N'合成哨兵','-','-','-','Y','N','2000/01/01 00:00:00','Fixture',1); UPDATE dbo.SYS_SEQ SET NOW_VALUE=1 WHERE ID='SEQ_RPT';")
 sentinel=sql.state();save(a.output/'sentinel.json',sentinel)
 env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=sql.connection)
 save(a.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])));(a.output/'appsettings.local.json').chmod(0o600)
 def invoke(i,label,provider='mssql',success=True):
  m=ms[i];artifact=a.output/(label+'.artifact.json');cmd=['dotnet',str(a.cli.resolve()),'sird-director-and-supervisor-list','import','--file',m['outputPath'],'--manifest',m['manifestPath'],'--target',provider,'--format','json']
  if provider=='json':cmd+=['--output',str(artifact.resolve())]
  pins={}
  for name in ['OPENDATA','ULIST']:
   parts=dict(p.split('=',1)for p in env['IPWEB_ACCOUNTING_IMPORT_'+name+'_CONNECTION_STRING'].split(';')if p)
   assert parts['Server']==a.endpoint and parts['Database']==a.database
   pins[name]=dict(server=parts['Server'],database=parts['Database'])
  save(a.output/(label+'.connection-pin.json'),dict(environment=env['IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT'],connections=pins,capturedBeforeProcess=True))
  begin=datetime.now().replace(microsecond=0);r=subprocess.run(cmd,cwd=a.output,env=env,capture_output=True,text=True,timeout=120);end=datetime.now().replace(microsecond=0)
  save(a.output/(label+'.process.json'),dict(argv=cmd,exit=r.returncode,begin=begin.isoformat(),end=end.isoformat()))
  for name,text in [('stdout',r.stdout),('stderr',r.stderr)]:(a.output/(label+'.'+name+'.log')).write_text(text.replace(sql.password,'[REDACTED]'))
  outcome=json.loads(r.stdout);assert r.returncode==(0 if success else 2)and outcome['success']==success,(label,outcome)
  if success:
   assert outcome['sourceRowCount']==ms[i]['sourceRows']and outcome['preparedRowCount']==len(expected[i]);assert outcome['diagnostics']==diagnostics(ms[i]);assert [r['stage']for r in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
  return outcome,artifact,begin,end
 for i,m in enumerate(ms):
  before=sql.state();_,artifact,_,_=invoke(i,m['profile']+'-json','json');a1=json.loads(artifact.read_text());assert a1['writePlan']['rows']==expected[i]and a1['persistence']['hasDatabaseSideEffects']is False;assert sql.state()==before;save(a.output/(m['profile']+'-json-comparison.json'),dict(all17PlanFields=True,databaseUnchanged=True,rows=len(expected[i])))
 records=[]
 def batch(i,label):
  before=sql.state();_,_,begin,end=invoke(i,label);after=sql.state();old={r['DIRECTOR_AND_SUPERVISOR_KEY']for r in before['rows']};added=[r for r in after['rows']if r['DIRECTOR_AND_SUPERVISOR_KEY']not in old];assert len(added)==len(expected[i]);assert all(r in after['rows']for r in before['rows']);assert after['sequence']==before['sequence']+len(added)
  for n,(got,want)in enumerate(zip(added,expected[i])):
   assert set(got)==set(COLUMNS)
   for column,field in COLUMNS.items():
    if column=='TRX_DATE':assert begin<=datetime.strptime(got[column],'%Y/%m/%d %H:%M:%S')<=end
    else:assert got[column]==(before['sequence']+n if column=='RPT_SEQ'else f'{before["sequence"]+n+1:012X}'if column=='DIRECTOR_AND_SUPERVISOR_KEY'else want[field]),(label,n,column,got[column],want.get(field))
  assert len({r['TRX_DATE']for r in added})==1
  sums=group_sums(expected[i]);assert group_sums([{COLUMNS[c]:v for c,v in row.items()if c!='TRX_DATE'}for row in added])==sums;save(a.output/(label+'.rows.json'),added);records.append(dict(label=label,rows=len(added),sequenceBefore=before['sequence'],sequenceAfter=after['sequence'],all18Columns=True,numericSums=sums,existingUnchanged=True))
 for round in [1,2]:
  for i,m in enumerate(ms[:2]):batch(i,f'round{round}-'+m['profile'])
 rollbacks=[]
 for i,m in enumerate(ms[:2]):
  label=m['profile'];constraint='CK_SCHOOL13_'+str(i);before=sql.state();save(a.output/(label+'-rollback-before.json'),before)
  sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(RPT_SEQ <> {before['sequence']+len(expected[i])-1});")
  try:
   result,_,_,_=invoke(i,label+'-rollback',success=False);after=sql.state();save(a.output/(label+'-rollback-after.json'),after);assert before==after;assert any(constraint in issue['message']for issue in result['issues']);assert any(t['stage']=='PrepareWrite'and t['outputCount']==len(expected[i])for t in result['stageTraces'])
  finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
  assert sql.state()==before;batch(i,label+'-retry');rollbacks.append(dict(scope=label,rowsAndSequenceUnchanged=True,lateLastRetainedRowConstraint=True,retry=True))
 before=sql.state();save(a.output/'all-filtered-sql-before.json',before);outcome,_,_,_=invoke(2,'all-filtered-synthetic-sql');after=sql.state();save(a.output/'all-filtered-sql-after.json',after);assert before==after and outcome['preparedRowCount']==0 and outcome['persistence']['committedRowCount']==0
 empty_probe=dict(synthetic=True,sourceRows=1,preparedRows=0,committedRows=0,allRowsAndSequenceUnchanged=True,sharedSqlBulkAdapter='PASS_EMPTY_DATATABLE')
 for k,q in queries.items():
  after=sql.execute(q,True);save(a.output/(k+'-reference-after.json'),after);assert after==refs[k]
 for k,q,want in [('schema',schema_query,schema),('pk',pk_query,pk)]:
  after=sql.execute(q,True);save(a.output/(k+'-after.json'),after);assert after==want
 manifests(a);final=sql.state();assert sentinel['rows'][0]in final['rows'];save(a.output/'final-state.json',final);receipt=dict(success=True,endpoint=a.endpoint,database=a.database,containerId=sql.container,finalRows=len(final['rows']),finalSequence=final['sequence'],replays=records,rollbacks=rollbacks,emptyPlanProbe=empty_probe,sourceHashesUnchanged=True,formalSchema='NOT_VERIFIED',formalReferences='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED',nonidentity='OFFLINE_OVERLAY');save(a.output/'receipt.json',receipt);return dict(success=True,finalRows=len(final['rows']),receiptSha256=sha(a.output/'receipt.json'))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['render','replay']);p.add_argument('--resume-from',type=Path)
 for name in ['output','bundle','normalized','settings','cli']:p.add_argument('--'+name,type=Path,required=name in ['output','normalized'])
 for name in ['endpoint','database','container']:p.add_argument('--'+name)
 a=p.parse_args();print(json.dumps(dict(render=render,replay=replay)[a.action](a),ensure_ascii=False))
