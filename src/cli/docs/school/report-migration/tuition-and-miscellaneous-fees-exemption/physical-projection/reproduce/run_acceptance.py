"""Offline school 12 replay; original first-sheet cells independently project all SQL values."""
import argparse,hashlib,json,os,re,subprocess,sys
from pathlib import Path
from datetime import datetime
from decimal import Decimal
from openpyxl import Workbook,load_workbook
ROOT=next(p for p in Path(__file__).resolve().parents if (p/"IP_Web.sln").exists())
TABLE='MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION'
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def save(p,x):
 with Path(p).open('x')as f:json.dump(x,f,ensure_ascii=False,indent=2,default=lambda v:float(v)if isinstance(v,Decimal)else str(v));f.write('\n')
def target(a):
 if not re.fullmatch(r'127\.0\.0\.1,\d+',a.endpoint or '')or not re.fullmatch(r'IPWEB_SCHOOL12_[A-Z0-9_]+',a.database or ''):raise ValueError('school12 scope required')
KIND_HEADERS=['低收入戶學生人數','中低收入戶學生人數','身心障礙學生及身心障礙人士子女人數','特殊境遇家庭之子女人數','原住民學生人數']
KINDS=['Low-Income','Middle-low-Income','Disability','SpecialSituation','Native']
COLUMNS=dict(zip(['RPT_SEQ','FEES_EXEMPTION_KEY','FEES_EXEMPTION_SERIAL_KEY','RPT_MST_KEY','DATA_SOURCE','UNIVERSITY_KEY','KIND','COUNT','HAVE_DATA','ACTIVE','TRX_DATE','TRX_USER_KEY','TRX_USER_SERIAL_KEY'],['rptSeq','feesExemptionKey','feesExemptionSerialKey','reportMasterKey','dataSource','universityKey','kind','count','haveData','active',None,'trxUserKey','trxUserSerialKey']))
def rows(path):
 w=load_workbook(path,data_only=False);sheet=w.worksheets[0];headers=[str(c.value).strip()for c in sheet[1]];result=[]
 for cells in sheet.iter_rows(min_row=2):
  if all(c.value is None for c in cells):break
  assert not any(c.data_type=='f' for c in cells)
  result.append({h:str(c.value).strip()if c.value is not None else ''for h,c in zip(headers,cells)})
 w.close();return result

def manifests(a):
 import importlib.util
 spec=importlib.util.spec_from_file_location('original_ooxml',ROOT/'src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py');original=importlib.util.module_from_spec(spec);spec.loader.exec_module(original)
 facts=json.loads((ROOT/'src/cli/docs/school/report-migration/tuition-and-miscellaneous-fees-exemption/source-facts-2026-10-06.json').read_text());result=[]
 for profile,source,f in zip(['hedb','tvedb'],['HEDB','TVEDB'],facts):
  path=next((a.normalized/profile).glob('*.manifest.json'));m=json.loads(path.read_text());assert m['schema']=='ipweb.school.normalized-sheet.v1' and m['normalizationMode']=='physicalProjection'
  assert m['sourcePath']==f['path'] and sha(f['path'])==m['sourceSha256']==f['sha256'] and sha(m['outputPath'])==m['outputSha256']
  assert m['configId']=='school-tuition-fees-exemption-'+profile+'-113' and m['sourceSheet']==f['sheet']
  assert m['sourceRowCount']==m['dataRowCount']==f['sourceRows'] and not m['excludedRows']
  raw=original.worksheet(f['path'],f['sheet'],len(f['headers']));ledger=m['sourceHeaderLedger']+m['sourceRowLedger'];assert len(ledger)==f['sourceRows']+1
  for n,entry in enumerate(ledger,1):
   assert entry['sourceRow']==n and entry['sourceValues']==raw[n]
   assert [c['rawValue'] for c in entry['sourceCells']]==raw[n]
   if n>1:
    cells={c['coordinate']:c for c in entry['sourceCells']};seen=[]
    for o in entry['outputs']:assert o['value']==cells[o['sourceCoordinate']]['value'];seen.append(o['sourceCoordinate'])
    seen += [o['coordinate']for o in entry['omittedCells']];assert len(seen)==len(set(seen))==len(cells)
  m.update(profile=profile,dataSource=source,sourceRows=f['sourceRows'],manifestPath=str(path.resolve()),sourceReconciliation=[dict(sourceRow=n,sourceValues=raw[n],disposition='five-kind-expansion',targetOrdinals=list(range((n-2)*5,(n-1)*5)))for n in sorted(raw) if n>1]);result.append(m)
 return result
class LocalSql:
    def __init__(self,args):
        target(args)
        if not re.fullmatch(r'udb-acceptance-school12-[a-z0-9-]+',args.container or ''):raise ValueError('Wrong container scope')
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
    def rows(self):return self.execute(f'SELECT * FROM dbo.{TABLE} ORDER BY FEES_EXEMPTION_KEY,RPT_SEQ,FEES_EXEMPTION_SERIAL_KEY FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    def seq(self):return int(self.execute("SELECT NOW_VALUE v FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",True)[0]['v'])
    def state(self):return dict(rows=self.rows(),sequence=self.seq())
    def identity(self):return int(self.execute(f"SELECT IDENT_CURRENT('dbo.{TABLE}') v FOR JSON PATH",True)[0]['v'])
def project(m,universities):
 result=[]
 for row in rows(m['sourcePath']):
  for header,raw in row.items():
   if header not in KIND_HEADERS:continue
   assert re.fullmatch(r'[+-]?[0-9]+',raw)and -2147483648<=int(raw)<=2147483647
   result.append(dict(rptSeq=len(result),feesExemptionKey='',feesExemptionSerialKey=1,reportMasterKey='RPTMST'+row['學年度']+row['學期'],dataSource=m['dataSource'],universityKey=universities[row['學校代碼']],kind=KINDS[KIND_HEADERS.index(header)],count=int(raw),haveData='Y',active='N',trxUserKey='Robot',trxUserSerialKey=1))
 assert len(result)==m['sourceRows']*5
 return result

def verify_original_projection(actual,expected):
 if len(actual)!=len(expected):raise ValueError('Count differs')
 for i,(got,want) in enumerate(zip(actual,expected)):
  if got!=want:raise ValueError('Field parity differs at '+str(i))

def group_sums(rows):
 keys=sorted({(r['reportMasterKey'],r['kind'])for r in rows})
 return {period+'/'+kind:sum(r['count']for r in rows if (r['reportMasterKey'],r['kind'])==(period,kind))for period,kind in keys}

def canonical_schema():
 ddl=(ROOT/'Docs/ERD/HEIP_114_PRODUCTION/tables/MOE_TUITION_AND_MISCELLANEOUS_FEES_EXEMPTION.md').read_text();result=[]
 for name,typ,length,scale,required in re.findall(r'^\s*\[([A-Z_]+)\]\s+(INT|VARCHAR|DECIMAL)(?:\((\d+)(?:,\s*(\d+))?\))?(\s+NOT NULL)?',ddl,re.M):
  result.append(dict(name=name,sql_type=typ.lower(),max_length=4 if typ=='INT'else 9 if typ=='DECIMAL'else int(length),is_nullable=not bool(required),precision=10 if typ=='INT'else int(length)if typ=='DECIMAL'else 0,scale=int(scale)if typ=='DECIMAL'else 0,is_identity=False,codepage=0 if typ=='INT'else 950))
 assert len(result)==13;return result

def replay(a):
 target(a)
 if not a.cli.is_file():raise ValueError('CLI assembly must exist before any DB action.')
 ms=manifests(a);scope=json.loads((a.bundle/'scope.json').read_text());assert scope==dict(endpoint=a.endpoint,database=a.database,sourceSha256=[m['sourceSha256']for m in ms]);a.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(a)
 assert sql.container=='a6210410e06b9bcadd939ae9099706daade760437769491a9e0a20539feb3fae'
 baseline=json.loads((a.bundle/'state.json').read_text());assert sql.state()==baseline and len(baseline['rows'])==4351 and baseline['sequence']==4351
 schema_query=f"SELECT c.name,TYPE_NAME(c.user_type_id) sql_type,c.max_length,c.is_nullable,c.precision,c.scale,c.is_identity,COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0) codepage FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH"
 pk_query=f"SELECT c.name,ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ix.object_id=OBJECT_ID('dbo.{TABLE}') AND ix.is_primary_key=1 ORDER BY ic.key_ordinal FOR JSON PATH"
 schema=sql.execute(schema_query,True);pk=sql.execute(pk_query,True);assert schema==canonical_schema();assert pk==[dict(name=n,key_ordinal=i+1)for i,n in enumerate(['RPT_SEQ','FEES_EXEMPTION_KEY','FEES_EXEMPTION_SERIAL_KEY'])];save(a.output/'schema.json',schema);save(a.output/'pk.json',pk)
 queries={'university':"SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'master':"SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES"}
 refs={k:sql.execute(q,True)for k,q in queries.items()}
 for k,v in refs.items():save(a.output/(k+'-reference.json'),v)
 universities={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'] for r in refs['university']};assert all(len([r for r in refs['master']if r['YEAR']==113 and r['SEMESTER']==semester and r['ACTIVE']=='Y'])==1 for semester in [1,2])
 expected=[project(m,universities)for m in ms]
 for m,e in zip(ms,expected):
  save(a.output/(m['profile']+'-oracle.json'),e);save(a.output/(m['profile']+'-source-reconciliation.json'),m['sourceReconciliation'])
 sentinel=sql.state();save(a.output/'sentinel.json',sentinel)
 env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=sql.connection)
 save(a.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])));(a.output/'appsettings.local.json').chmod(0o600)
 def invoke(i,label,provider='mssql',success=True):
  m=ms[i];artifact=a.output/(label+'.artifact.json');cmd=['dotnet',str(a.cli.resolve()),'moe-tuition-and-miscellaneous-fees-exemption','import','--file',m['outputPath'],'--manifest',m['manifestPath'],'--target',provider,'--format','json']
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
   assert outcome['sourceRowCount']==ms[i]['sourceRows']and outcome['preparedRowCount']==len(expected[i]);assert [r['stage']for r in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
  return outcome,artifact,begin,end
 for i,m in enumerate(ms):
  before=sql.state();save(a.output/(m['profile']+'-json-before.json'),before);_,artifact,_,_=invoke(i,m['profile']+'-json','json');a1=json.loads(artifact.read_text());verify_original_projection(a1['writePlan']['rows'],expected[i]);assert a1['persistence']['hasDatabaseSideEffects']is False;after=sql.state();save(a.output/(m['profile']+'-json-after.json'),after);assert after==before;save(a.output/(m['profile']+'-json-comparison.json'),dict(all12PlanFields=True,databaseUnchanged=True,rows=len(expected[i])))
 records=[]
 def batch(i,label):
  before=sql.state();save(a.output/(label+"-before.json"),before);_,_,begin,end=invoke(i,label);after=sql.state();save(a.output/(label+"-after.json"),after);old={r['FEES_EXEMPTION_KEY']for r in before['rows']};added=[r for r in after['rows']if r['FEES_EXEMPTION_KEY']not in old];assert len(added)==len(expected[i]);assert all(r in after['rows']for r in before['rows']);assert after['sequence']==before['sequence']+len(added)
  for n,(got,want)in enumerate(zip(added,expected[i])):
   assert set(got)==set(COLUMNS)
   for column,field in COLUMNS.items():
    if column=='TRX_DATE':assert begin<=datetime.strptime(got[column],'%Y/%m/%d %H:%M:%S')<=end
    else:assert got[column]==(f'{before["sequence"]+n+1:012X}'if column=='FEES_EXEMPTION_KEY'else want[field]),(label,n,column,got[column],want.get(field))
  sums=group_sums(expected[i]);assert group_sums([{COLUMNS[c]:v for c,v in row.items()if c!='TRX_DATE'}for row in added])==sums;save(a.output/(label+'.rows.json'),added);records.append(dict(label=label,rows=len(added),sequenceBefore=before['sequence'],sequenceAfter=after['sequence'],all13Columns=True,numericSums=sums,existingUnchanged=True,kind='sql',before=label+'-before.json',after=label+'-after.json',addedRows=label+'.rows.json'))
 for round in [1,2]:
  for i,m in enumerate(ms):batch(i,f'round{round}-'+m['profile'])
 rollbacks=[]
 for i,m in enumerate(ms):
  label=m['profile'];constraint='CK_SCHOOL12_'+str(i);before=sql.state();save(a.output/(label+'-rollback-before.json'),before)
  sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(RPT_MST_KEY <> 'RPTMST1132');")
  try:
   result,_,_,_=invoke(i,label+'-rollback',success=False);after=sql.state();save(a.output/(label+'-rollback-after.json'),after);assert before==after;assert any(constraint in issue['message']for issue in result['issues']);assert any(t['stage']=='PrepareWrite'and t['outputCount']==len(expected[i])for t in result['stageTraces'])
  finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
  assert sql.state()==before;batch(i,label+'-retry');rollbacks.append(dict(scope=label,rowsAndSequenceUnchanged=True,lateSecondPeriodConstraint=True,retry=True,before=label+'-rollback-before.json',after=label+'-rollback-after.json'))
 for k,q in queries.items():
  after=sql.execute(q,True);save(a.output/(k+'-reference-after.json'),after);assert after==refs[k]
 for k,q,want in [('schema',schema_query,schema),('pk',pk_query,pk)]:
  after=sql.execute(q,True);save(a.output/(k+'-after.json'),after);assert after==want
 manifests(a);final=sql.state();assert len(final['rows'])==8701 and final['sequence']==8701 and all(row in final['rows'] for row in sentinel['rows']);save(a.output/'final-state.json',final);receipt=dict(success=True,endpoint=a.endpoint,database=a.database,containerId=sql.container,initialRows=4351,initialSequence=4351,finalRows=len(final['rows']),finalSequence=final['sequence'],replays=records,rollbacks=rollbacks,sourceHashesUnchanged=True,formalSchema='NOT_VERIFIED',formalReferences='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED',nonidentity='OFFLINE_OVERLAY');receipt['json']=[dict(label=m['profile']+'-json',kind='json',before=m['profile']+'-json-before.json',after=m['profile']+'-json-after.json',artifact=m['profile']+'-json.artifact.json')for m in ms];receipt['files']={str(p.relative_to(a.output)):sha(p) for p in a.output.rglob('*') if p.is_file() and 'appsettings' not in p.name};save(a.output/'receipt.json',receipt);return dict(success=True,finalRows=len(final['rows']),receiptSha256=sha(a.output/'receipt.json'))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['replay']);p.add_argument('--resume-from',type=Path)
 for name in ['output','bundle','normalized','settings','cli']:p.add_argument('--'+name,type=Path,required=name in ['output','normalized'])
 for name in ['endpoint','database','container']:p.add_argument('--'+name)
 a=p.parse_args();print(json.dumps(dict(replay=replay)[a.action](a),ensure_ascii=False))
