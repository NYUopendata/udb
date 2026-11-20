"""Offline school 16 replay; original first-sheet cells independently project all SQL values."""
import argparse,hashlib,json,os,re,subprocess,sys
from pathlib import Path
from datetime import datetime
from decimal import Decimal
from openpyxl import Workbook,load_workbook
ROOT=next(p for p in Path(__file__).resolve().parents if (p/"IP_Web.sln").exists())
TABLE='sird_member_of_the_board_relatives_by_blood'
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def save(p,x):
 with Path(p).open('x')as f:json.dump(x,f,ensure_ascii=False,indent=2,default=lambda v:float(v)if isinstance(v,Decimal)else str(v));f.write('\n')
def target(a):
 if not re.fullmatch(r'127\.0\.0\.1,\d+',a.endpoint or '')or not re.fullmatch(r'IPWEB_SCHOOL16_[A-Z0-9_]+',a.database or ''):raise ValueError('school16 scope required')
COLUMNS=dict(zip(['rpt_seq','serial_number','data_source','year','university_key','count','active','trx_date','trx_user','trx_user_serial_key'],['rptSeq','serialNumber','dataSource','year','universityKey','count','active',None,'trxUser','trxUserSerialKey']))
def rows(path):
 w=load_workbook(path,data_only=False);sheet=w.worksheets[0];headers=[str(c.value).strip()for c in sheet[1]];result=[]
 for cells in sheet.iter_rows(min_row=2):
  if all(c.value is None for c in cells):break
  assert not any(c.data_type=='f' for c in cells)
  result.append({h:(format(c.value,',.0f')if c.data_type=='n'and c.number_format=='#,##0'else str(c.value)).strip()if c.value is not None else ''for h,c in zip(headers,cells)})
 w.close();return result

def manifests(a):
 import importlib.util
 spec=importlib.util.spec_from_file_location('original_ooxml',ROOT/'src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py');original=importlib.util.module_from_spec(spec);spec.loader.exec_module(original)
 facts=json.loads((ROOT/'src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/source-facts-2026-10-06.json').read_text())['profiles'];facts=dict(zip(['hedb113','mixed114'],facts));result=[]
 for profile in ['hedb113','mixed114','all-filtered-synthetic']:
  path=next((a.normalized/profile).glob('*.manifest.json'));m=json.loads(path.read_text());assert m['schema']=='ipweb.school.normalized-sheet.v1' and m['normalizationMode']=='physicalProjection'
  if profile in facts:
   f=facts[profile];count=f['data_rows'];assert m['sourcePath']==f['path'] and sha(f['path'])==m['sourceSha256']==f['sha256'] and m['sourceSheet']=='工作表1'
  else:count=1
  assert sha(m['sourcePath'])==m['sourceSha256'] and sha(m['outputPath'])==m['outputSha256'];assert m['sourceRowCount']==m['dataRowCount']==count and not m['excludedRows']
  raw=original.worksheet(m['sourcePath'],m['sourceSheet'],6);ledger=m['sourceHeaderLedger']+m['sourceRowLedger'];assert len(ledger)==count+1;reconciliation=[]
  for n,entry in enumerate(ledger,1):
   assert entry['sourceRow']==n and entry['sourceValues']==raw[n];assert [c['rawValue']for c in entry['sourceCells']]==raw[n]
   if n>1:
    cells={c['coordinate']:c for c in entry['sourceCells']};seen=[]
    for o in entry['outputs']:assert o['value']==cells[o['sourceCoordinate']]['value'];seen.append(o['sourceCoordinate'])
    seen += [o['coordinate']for o in entry['omittedCells']];assert len(seen)==len(set(seen))==len(cells);assert not entry['derivedColumns']and not entry['missingColumns']
    kept=profile!='all-filtered-synthetic';reconciliation.append(dict(sourceRow=n,sourceValues=raw[n],disposition='retained'if kept else'filtered-university-missing',reason=None if kept else'UniversityMissing',targetOrdinals=[n-2]if kept else[]))
  m.update(profile=profile,sourceRows=count,manifestPath=str(path.resolve()),sourceReconciliation=reconciliation);result.append(m)
 return result

def verify_original_projection(actual,expected):
 assert actual==expected,'Original ordered per-field projection differs'

class LocalSql:
    def __init__(self,args):
        target(args)
        if not re.fullmatch(r'udb-acceptance-school16-[a-z0-9-]+',args.container or ''):raise ValueError('Wrong container scope')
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
    def rows(self):return self.execute(f'SELECT * FROM dbo.{TABLE} ORDER BY rpt_seq FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    def seq(self):return int(self.execute("SELECT NOW_VALUE v FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",True)[0]['v'])
    def state(self):return dict(rows=self.rows(),sequence=self.seq(),identity=self.identity())
    def identity(self):return self.execute(f"SELECT name,CONVERT(bigint,seed_value) seed,CONVERT(bigint,increment_value) increment,CONVERT(bigint,last_value) last FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.{TABLE}') FOR JSON PATH,INCLUDE_NULL_VALUES",True)[0]
def project(m,universities):
 result=[]
 for row in rows(m['sourcePath']):
  year=int(row['學年度']);reference=universities.get(row['學校代碼'].zfill(4))
  raw=row['人數']
  try:count=int(raw) if re.fullmatch(r'[+-]?[0-9]+',raw) else 0
  except ValueError:count=0
  if not -2147483648<=count<=2147483647:count=0
  if reference is None:continue
  result.append(dict(rptSeq=len(result),serialNumber=1,dataSource='MOE',year=year,universityKey=reference,count=count,active='N',trxUser='Robot',trxUserSerialKey=1))
 return result

def canonical_schema():
 ddl=(ROOT/'Docs/ERD/HEIP_114_PRODUCTION/tables/sird_member_of_the_board_relatives_by_blood.md').read_text();result=[]
 for name,typ,length,required in re.findall(r'^\s*\[([a-z_]+)\]\s+(INT|VARCHAR)(?:\((\d+)\))?(\s+NOT NULL)?',ddl,re.M):
  result.append(dict(name=name,sql_type=typ.lower(),max_length=4 if typ=='INT'else int(length),is_nullable=not bool(required),precision=10 if typ=='INT'else 0,scale=0,is_identity=name=='rpt_seq',code_page=950 if typ=='VARCHAR'else 0))
 assert len(result)==10;return result

def replay(a):
 target(a)
 if not a.cli.is_file():raise ValueError('CLI assembly must exist before any DB action.')
 ms=manifests(a);scope=json.loads((a.bundle/'scope.json').read_text());assert scope==dict(endpoint=a.endpoint,database=a.database,sourceSha256=[m['sourceSha256']for m in ms]);a.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(a)
 assert sql.container=='2d577ba277373bdabdaa199f1b61c7e849673539a96fd711b1e755e92c0fde8c'
 baseline=json.loads((a.bundle/'state.json').read_text());assert sql.state()==baseline and len(baseline['rows'])==310 and baseline['sequence']==0 and baseline['identity']['last']==1353
 schema_query=f"SELECT c.name,TYPE_NAME(c.user_type_id) sql_type,c.max_length,c.is_nullable,c.precision,c.scale,c.is_identity,CASE WHEN TYPE_NAME(c.user_type_id)='varchar' THEN CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) ELSE 0 END code_page FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH"
 pk_query=f"SELECT c.name,ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ix.object_id=OBJECT_ID('dbo.{TABLE}') AND ix.is_primary_key=1 ORDER BY ic.key_ordinal FOR JSON PATH"
 schema=sql.execute(schema_query,True);pk=sql.execute(pk_query,True);assert schema==canonical_schema();assert pk==[dict(name='rpt_seq',key_ordinal=1)];save(a.output/'schema.json',schema);save(a.output/'pk.json',pk)
 queries={'university':"SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'current':"SELECT * FROM OPENDATA_B_SBRD_UNIVERSITY_MTL ORDER BY STAT_UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'combo':"SELECT * FROM SSYS_COMBOBOX_LIST ORDER BY DATA_TYPE,DATA_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'system':"SELECT * FROM SYS_SYSTEM_DET ORDER BY SYSTEM_DET_KEY,SYSTEM_DET_SERIAL_KEY FOR JSON PATH,INCLUDE_NULL_VALUES",'master':"SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES"}
 refs={k:sql.execute(q,True)for k,q in queries.items()}
 for k,v in refs.items():save(a.output/(k+'-reference.json'),v)
 universities={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY']for r in refs['university']if r['ACTIVE']=='Y'and r['IS_OLD']!='Y'};assert len(universities)==83
 expected=[project(m,universities)for m in ms]
 for m,e in zip(ms,expected):
  save(a.output/(m['profile']+'-oracle.json'),e);save(a.output/(m['profile']+'-source-reconciliation.json'),m['sourceReconciliation'])
 sentinel=sql.state();save(a.output/'sentinel.json',sentinel)
 env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=sql.connection)
 save(a.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])));(a.output/'appsettings.local.json').chmod(0o600)
 def invoke(i,label,provider='mssql',success=True):
  m=ms[i];artifact=a.output/(label+'.artifact.json');cmd=['dotnet',str(a.cli.resolve()),'member-of-the-board-relatives-by-blood','import','--file',m['outputPath'],'--manifest',m['manifestPath'],'--target',provider,'--format','json']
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
   assert outcome['sourceRowCount']==ms[i]['sourceRows']and outcome['preparedRowCount']==len(expected[i]);assert outcome['diagnostics']==([dict(code='UniversityMissing',sourceRowNumber=2,field='學校代碼')]if i==2 else[]);assert [r['stage']for r in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
  return outcome,artifact,begin,end
 for i,m in enumerate(ms):
  before=sql.state();save(a.output/(m['profile']+'-json-before.json'),before);_,artifact,_,_=invoke(i,m['profile']+'-json','json');a1=json.loads(artifact.read_text());verify_original_projection(a1['writePlan']['rows'],expected[i]);assert a1['persistence']['hasDatabaseSideEffects']is False;after=sql.state();save(a.output/(m['profile']+'-json-after.json'),after);assert after==before;save(a.output/(m['profile']+'-json-comparison.json'),dict(all9PlanFields=True,databaseUnchanged=True,rows=len(expected[i])))
 records=[]
 def batch(i,label):
  before=sql.state();save(a.output/(label+'.before.json'),before);_,_,begin,end=invoke(i,label);after=sql.state();save(a.output/(label+'.after.json'),after)
  old={r['rpt_seq']for r in before['rows']};added=[r for r in after['rows']if r['rpt_seq']not in old];assert len(added)==len(expected[i])and all(r in after['rows']for r in before['rows']);assert before['sequence']==after['sequence']==0
  start=before['identity']['last']+1;assert after['identity']['last']==start+len(added)-1
  for n,(got,want)in enumerate(zip(added,expected[i])):
   assert set(got)==set(COLUMNS)
   for column,field in COLUMNS.items():
    if column=='trx_date':assert begin<=datetime.strptime(got[column],'%Y/%m/%d %H:%M:%S')<=end
    else:assert got[column]==(start+n if column=='rpt_seq'else want[field]),(label,n,column,got[column],want.get(field))
  assert len({r['trx_date']for r in added})==1
  sums=sum(r['count']for r in added);assert sums==sum(r['count']for r in expected[i]);save(a.output/(label+'.rows.json'),added)
  records.append(dict(label=label,rows=len(added),sequenceBefore=0,sequenceAfter=0,identityBefore=before['identity'],identityAfter=after['identity'],all10Columns=True,countSum=sums,existingUnchanged=True,oneBatchSlashClock=True,kind='sql',before=label+'.before.json',after=label+'.after.json',addedRows=label+'.rows.json'))
 for round in [1,2]:
  for i,m in enumerate(ms[:2]):batch(i,f'round{round}-'+m['profile'])
 rollbacks=[]
 for i,m in enumerate(ms[:2]):
  label=m['profile'];constraint='CK_SCHOOL16_'+str(i);before=sql.state();save(a.output/(label+'-rollback-before.json'),before);blocked=before['identity']['last']+len(expected[i])
  sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(rpt_seq <> {blocked});")
  try:
   result,_,_,_=invoke(i,label+'-rollback',success=False);after=sql.state();save(a.output/(label+'-rollback-after.json'),after)
   assert before['rows']==after['rows']and before['sequence']==after['sequence']==0
   assert after['identity']['last']>=before['identity']['last']and any(constraint in issue['message']for issue in result['issues'])
   assert any(t['stage']=='PrepareWrite'and t['outputCount']==len(expected[i])for t in result['stageTraces'])
  finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
  dropped=sql.state();assert dropped==after;batch(i,label+'-retry');rollbacks.append(dict(scope=label,rowsAndSequenceUnchanged=True,lateLastSourceRowConstraint=True,identityBefore=before['identity'],identityAfterFailure=after['identity'],identityGapPreservedNoReseed=True,retry=True,before=label+'-rollback-before.json',after=label+'-rollback-after.json'))
 empty_before=sql.state();save(a.output/'empty-sql-before.json',empty_before);invoke(2,'empty-sql');empty_after=sql.state();save(a.output/'empty-sql-after.json',empty_after);assert empty_before==empty_after
 for k,q in queries.items():
  after=sql.execute(q,True);save(a.output/(k+'-reference-after.json'),after);assert after==refs[k]
 for k,q,want in [('schema',schema_query,schema),('pk',pk_query,pk)]:
  after=sql.execute(q,True);save(a.output/(k+'-after.json'),after);assert after==want
 manifests(a);final=sql.state();assert len(final['rows'])==619 and final['sequence']==0 and all(row in final['rows']for row in sentinel['rows']);save(a.output/'final-state.json',final)
 receipt=dict(success=True,endpoint=a.endpoint,database=a.database,containerId=sql.container,initialRows=310,initialSequence=0,initialIdentity=baseline['identity'],finalRows=len(final['rows']),finalSequence=final['sequence'],finalIdentity=final['identity'],replays=records,rollbacks=rollbacks,clock='ONCE_PER_BATCH_yyyy/MM/dd HH:mm:ss',emptySQLUnchanged=True,sourceHashesUnchanged=True,formalSchema='NOT_VERIFIED',formalReferences='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED',identityOverlay='SYNTHETIC_IDENTITY_1_1_NOT_FORMAL_METADATA',nonidentityTarget='NOT_SUPPORTED');receipt['json']=[dict(label=m['profile']+'-json',kind='json',before=m['profile']+'-json-before.json',after=m['profile']+'-json-after.json',artifact=m['profile']+'-json.artifact.json')for m in ms];receipt['files']={str(p.relative_to(a.output)):sha(p) for p in a.output.rglob('*') if p.is_file() and 'appsettings' not in p.name};save(a.output/'receipt.json',receipt);return dict(success=True,finalRows=len(final['rows']),receiptSha256=sha(a.output/'receipt.json'))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['replay'])
 for name in ['output','bundle','normalized','settings','cli']:p.add_argument('--'+name,type=Path,required=name in ['output','normalized'])
 for name in ['endpoint','database','container']:p.add_argument('--'+name)
 a=p.parse_args();print(json.dumps(dict(replay=replay)[a.action](a),ensure_ascii=False))
