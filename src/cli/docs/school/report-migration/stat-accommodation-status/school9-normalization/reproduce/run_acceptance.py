"""New-SOP replay of the approved shared school8/9 boundary; reuse the locked independent source oracle."""
import argparse,hashlib,json,os,re,subprocess,sys,importlib.util
from pathlib import Path
from datetime import datetime
from decimal import Decimal
from openpyxl import Workbook
ROOT=next(p for p in Path(__file__).resolve().parents if (p/'CHARTER.md').exists())
ORACLE=ROOT/'src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py'
spec=importlib.util.spec_from_file_location('approved_accommodation_oracle',ORACLE);oracle=importlib.util.module_from_spec(spec);spec.loader.exec_module(oracle)
TABLE='STAT_ACCOMMODATION_STATUS'
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def save(p,x):
 with Path(p).open('x') as f:json.dump(x,f,ensure_ascii=False,indent=2,default=lambda v:float(v) if isinstance(v,Decimal) else str(v));f.write('\n')
def target(a):
 if not re.fullmatch(r'127\.0\.0\.1,\d+',a.endpoint or '') or not re.fullmatch(r'IPWEB_SCHOOL89_[A-Z0-9_]+',a.database or ''):raise ValueError('school89 scope required')
def original_rows(m):
 assert sha(m['sourcePath'])==m['sourceSha256']
 raw=oracle.worksheet(m['sourcePath'],'校9',17)
 assert sorted(raw)==list(range(1,169))
 return [raw[n] for n in range(6,169)]
def manifests(a):
 values=[oracle.read_json(p) for p in a.normalized.glob('*.manifest.json') if '-freshmen-' in p.name];assert len(values)==1
 m=values[0];assert m['configId']=='school-stat-accommodation-status-freshmen-114';rows=original_rows(m)
 assert m['dataRowCount']==m['sourceRowCount']==len(rows)==163
 assert m['sourcePhysicalRowNumbers']==list(range(1,169)) and not m['excludedRows']
 assert len(m['sourceRowLedger'])==163
 raw=oracle.worksheet(m['sourcePath'],'校9',17)
 assert len(m['sourceHeaderLedger'])==5
 for n,h in enumerate(m['sourceHeaderLedger'],1):
  assert h['sourceRow']==n
  for c in h['sourceCells']:assert c['rawValue']==raw[n][c['column']-1],('original header raw',n,c['coordinate'])
 for index,(raw,ledger) in enumerate(zip(rows,m['sourceRowLedger'])):
  assert ledger['sourceRow']==index+6 and ledger['sourceRowOrdinal']==index
  assert ledger['sourceValues']==raw
  cells=ledger['sourceCells'];assert len(cells)==17 and not ledger['omittedCells']
  assert [c['rawValue'] for c in cells]==raw
  assert [o['value'] for o in ledger['outputs']]==raw
  assert [o['sourceCoordinate'] for o in ledger['outputs']]==[c['coordinate'] for c in cells]
 return values
class LocalSql:
    def __init__(self,args):
        target(args)
        if not re.fullmatch(r'udb-acceptance-school89-[a-z0-9-]+',args.container or ''):raise ValueError('Wrong container scope')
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
    def rows(self):return self.execute(f'SELECT * FROM dbo.{TABLE} ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    def seq(self):return int(self.execute("SELECT NOW_VALUE v FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",True)[0]['v'])
    def state(self):return dict(rows=self.rows(),sequence=self.seq())
    def identity(self):return int(self.execute(f"SELECT IDENT_CURRENT('dbo.{TABLE}') v FOR JSON PATH",True)[0]['v'])
def replay(a):
 target(a);ms=manifests(a);a.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(a)
 assert sql.container=='1613916c95d18ccd265d5a8e34137e0e1216f16667f857ef61c7b5a8ac5e47fd'
 initial=sql.state();assert len(initial['rows'])>=1815 and initial['sequence']>=1815;save(a.output/'initial-state.json',initial)
 schema_query=f"SELECT c.name,TYPE_NAME(c.user_type_id) sql_type,c.max_length,c.is_nullable,c.precision,c.scale,c.is_identity FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH"
 pk_query=f"SELECT c.name,ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ix.object_id=OBJECT_ID('dbo.{TABLE}') AND ix.is_primary_key=1 ORDER BY ic.key_ordinal FOR JSON PATH"
 schema=sql.execute(schema_query,True);pk=sql.execute(pk_query,True);expected=oracle.canonical_schema(ROOT/'Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_ACCOMMODATION_STATUS.md');assert [{k:v for k,v in r.items() if k!='is_identity'} for r in schema]==expected;assert all(not r['is_identity'] for r in schema);assert pk==[dict(name='RPT_SEQ',key_ordinal=1)];save(a.output/'schema.json',schema);save(a.output/'pk.json',pk)
 queries={'university':"SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'county':"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='CITY' ORDER BY DATA_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'master':"SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES"}
 refs={k:sql.execute(q,True) for k,q in queries.items()}
 for k,v in refs.items():save(a.output/(k+'-reference.json'),v)
 universities={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'] for r in refs['university'] if r['ACTIVE']=='Y' and r['IS_OLD']!='Y'};counties={r['DATA_NAME']:r['DATA_ID'] for r in refs['county']};master=[r for r in refs['master'] if r['YEAR']==114 and r['SEMESTER']==1 and r['ACTIVE']=='Y'];assert len(master)==1;master=master[0]['RPT_MST_KEY'].strip()
 projected=[oracle.project_rows(original_rows(m),'1',0,universities,counties,master) for m in ms]
 def selected(indices):
  rows=[]
  for i in indices:rows+=oracle.project_rows(original_rows(ms[i]),'1',len(rows),universities,counties,master)
  return rows
 for i,m in enumerate(ms):save(a.output/f'profile{i}-manifest.json',m);save(a.output/f'profile{i}-oracle.json',projected[i])
 env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=sql.connection)
 save(a.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])))
 (a.output/'appsettings.local.json').chmod(0o600)
 def invoke(indices,label,provider='mssql',success=True):
  artifact=a.output/(label+'.artifact.json');cmd=['dotnet',str(a.cli.resolve()),'student-stat-accommodation-status','import']
  for i in indices:cmd+=['--freshman-file',ms[i]['outputPath'],'--freshman-manifest',str(next(p for p in a.normalized.glob('*.manifest.json') if '-freshmen-' in p.name).resolve())]
  cmd+=['--target',provider,'--format','json']
  if provider=='json':cmd+=['--output',str(artifact.resolve())]
  begin=datetime.now().replace(microsecond=0);r=subprocess.run(cmd,cwd=a.output,env=env,capture_output=True,text=True,timeout=120);end=datetime.now().replace(microsecond=0)
  save(a.output/(label+'.process.json'),dict(argv=cmd,exit=r.returncode,begin=begin.isoformat(),end=end.isoformat()))
  for name,text in [('stdout',r.stdout),('stderr',r.stderr)]:(a.output/(label+'.'+name+'.log')).write_text(text.replace(sql.password,'[REDACTED]'))
  outcome=json.loads(r.stdout);assert r.returncode==(0 if success else 2) and outcome['success']==success,(label,outcome)
  if success:assert outcome['sourceRowCount']==outcome['preparedRowCount']==len(selected(indices));assert [r['stage'] for r in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
  return outcome,artifact,begin,end
 for indices,label in [([0],'profile0-json')]:
  before=sql.state();save(a.output/(label+'-before.json'),before);_,artifact,_,_=invoke(indices,label,'json');oracle.verify_plan(oracle.read_json(artifact),selected(indices));after=sql.state();save(a.output/(label+'-after.json'),after);assert after==before;save(a.output/(label+'-comparison.json'),dict(rows=len(selected(indices)),all20PlanFields=True,databaseUnchanged=True))
 def sums(rows):return {field:sum((Decimal(str(r[field])) for r in rows),Decimal(0)) for field in oracle.NUMERIC}
 records=[]
 def batch(indices,label):
  before=sql.state();save(a.output/(label+'-before.json'),before);_,_,begin,end=invoke(indices,label);after=sql.state();save(a.output/(label+'-after.json'),after);old={r['RPT_SEQ']:r for r in before['rows']};added=[r for r in after['rows'] if r['RPT_SEQ'] not in old];assert len(added)==len(selected(indices));assert all(r in after['rows'] for r in before['rows']);assert after['sequence']==before['sequence']+len(added)
  for i,(got,want) in enumerate(zip(added,selected(indices))):
   assert set(got)==set(oracle.COLUMNS)
   for column,field in oracle.COLUMNS.items():
    if column=='TRX_DATE':assert begin<=datetime.strptime(got[column],'%Y/%m/%d %H:%M:%S')<=end
    else:assert got[column]==(before['sequence']+i if column=='RPT_SEQ' else f"{before['sequence']+i+1:012X}" if column=='ACCOMMODATION_KEY' else want[field]),(label,i,column)
  save(a.output/(label+'.rows.json'),added);record=dict(label=label,rows=len(added),sequenceBefore=before['sequence'],sequenceAfter=after['sequence'],all21Columns=True,existingUnchanged=True,numericSums=sums(selected(indices)),countyGradeBuckets=len({(r['countyId'],r['grade']) for r in selected(indices)}));records.append(record)
 batch([0],'round1');batch([0],'round2')
 rollbacks=[]
 for indices,label,grade in [([0],'profile0','1')]:
  before=sql.state();save(a.output/(label+'-rollback-before.json'),before);constraint='CK_SCHOOL89_'+label.upper();sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(GRADE <> '{grade}');")
  try:
   result,_,_,_=invoke(indices,label+'-rollback',success=False);after=sql.state();save(a.output/(label+'-rollback-after.json'),after);assert before==after;assert any(constraint in issue['message'] for issue in result['issues']);assert any(t['stage']=='PrepareWrite' and t['outputCount']==len(selected(indices)) for t in result['stageTraces'])
  finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
  assert sql.state()==before;batch(indices,label+'-retry');rollbacks.append(dict(scope=label,rowsAndSequenceUnchanged=True,retry=True))
 for key,query in queries.items():
  after=sql.execute(query,True);save(a.output/(key+'-reference-after.json'),after);assert after==refs[key]
 assert sql.execute(schema_query,True)==schema and sql.execute(pk_query,True)==pk
 for m in ms:assert sha(m['sourcePath'])==m['sourceSha256'] and sha(m['outputPath'])==m['outputSha256']
 final=sql.state();save(a.output/'final-state.json',final);assert all(r in final['rows'] for r in initial['rows']);receipt=dict(success=True,endpoint=a.endpoint,database=a.database,containerId=sql.container,initialRows=len(initial['rows']),initialSequence=initial['sequence'],finalRows=len(final['rows']),finalSequence=final['sequence'],replays=records,rollbacks=rollbacks,sourceHashesUnchanged=True,formalSchema='NOT_VERIFIED',formalReferences='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED',nonidentity='OFFLINE_OVERLAY');save(a.output/'receipt.json',receipt);return dict(success=True,finalRows=len(final['rows']),receiptSha256=sha(a.output/'receipt.json'))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['replay']);
 for name in ['output','bundle','normalized','settings','cli']:p.add_argument('--'+name,type=Path,required=name in ['output','normalized'])
 for name in ['endpoint','database','container']:p.add_argument('--'+name)
 a=p.parse_args();print(json.dumps(dict(replay=replay)[a.action](a),ensure_ascii=False))
