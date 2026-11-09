"""New-SOP replay of the approved shared school8/9 boundary; reuse the locked independent source oracle."""
import argparse,hashlib,json,os,re,subprocess,sys,importlib.util
from pathlib import Path
from datetime import datetime
from decimal import Decimal
from openpyxl import Workbook
ROOT=Path(__file__).resolve().parents[4]
ORACLE=ROOT/'src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py'
spec=importlib.util.spec_from_file_location('approved_accommodation_oracle',ORACLE);oracle=importlib.util.module_from_spec(spec);spec.loader.exec_module(oracle)
TABLE='STAT_ACCOMMODATION_STATUS'
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def save(p,x):
 with Path(p).open('x') as f:json.dump(x,f,ensure_ascii=False,indent=2,default=lambda v:float(v) if isinstance(v,Decimal) else str(v));f.write('\n')
def target(a):
 if not re.fullmatch(r'127\.0\.0\.1,\d+',a.endpoint or '') or not re.fullmatch(r'IPWEB_SCHOOL89_[A-Z0-9_]+',a.database or ''):raise ValueError('school89 scope required')
def manifests(a):
 values=[oracle.read_json(p) for p in a.normalized.glob('*.manifest.json')];values.sort(key=lambda m:m['configId']);assert len(values)==2
 for m in values:oracle.literal_rows(m)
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
def render(a):
 target(a);ms=manifests(a);a.output.mkdir(parents=True,exist_ok=False)
 schools=sorted({r[16].strip().zfill(4) for m in ms for r in oracle.literal_rows(m)});counties=sorted({re.sub(r'[\d-]','',r[4]).strip() for m in ms for r in oracle.literal_rows(m)})
 ref=a.output/'simulated-reference';ref.mkdir();w=Workbook();s=w.active;s.title='學校清單';s.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
 for i,school in enumerate(schools,1):s.append([i,'公立','一般大學',school,'模擬學校'+school])
 w.save(ref/'simulated-schools.xlsx');w.close()
 cmd=[sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render','--output-dir',str(a.output.resolve()),'--database',a.database,'--university-source-dir',str(ref.resolve()),'--period','114/1=RPTMST1141','--target-table',TABLE]
 r=subprocess.run(cmd,capture_output=True,text=True,cwd=ROOT);(a.output/'render.log').write_text(r.stdout+r.stderr);assert r.returncode==0
 seed=a.output/'03-reference-seed.sql';values=[]
 for i,name in enumerate(counties,1):values.append("('CITY%08d',1,'CITY','C%02d',N'%s','%s','2026/10/06 00:00:00','Fixture',1)"%(i,i,name.replace("'","''"),'N' if i==1 else 'Y'))
 seed.write_text(seed.read_text()+"\nINSERT dbo.SSYS_COMBOBOX_LIST(COMBOBOX_KEY,COMBOBOX_SERIAL_KEY,DATA_TYPE,DATA_ID,DATA_NAME,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES"+','.join(values)+";\n")
 manifest=a.output/'bootstrap-summary.json';x=json.loads(manifest.read_text());x['artifacts'][seed.name]=dict(path=seed.name,sha256=sha(seed),size=seed.stat().st_size);x['offlineOverlay']=dict(nonidentity=True,formalMetadata='NOT_VERIFIED',references='SYNTHETIC_SOURCE_DERIVED',schools=len(schools),counties=len(counties));manifest.write_text(json.dumps(x,ensure_ascii=False,indent=2)+'\n');save(a.output/'scope.json',dict(endpoint=a.endpoint,database=a.database,sourceSha256=ms[0]['sourceSha256'],manifestSha256=[sha(p) for p in sorted(a.normalized.glob('*.manifest.json'))]));return dict(success=True,schools=len(schools),counties=len(counties),manifestSha256=sha(manifest),sqlApplied=False)
def replay(a):
 target(a);ms=manifests(a);scope=json.loads((a.bundle/'scope.json').read_text());assert (scope['endpoint'],scope['database'],scope['sourceSha256'])==(a.endpoint,a.database,ms[0]['sourceSha256']);a.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(a)
 assert not sql.rows() and sql.seq()==0
 schema_query=f"SELECT c.name,TYPE_NAME(c.user_type_id) sql_type,c.max_length,c.is_nullable,c.precision,c.scale,c.is_identity FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH"
 pk_query=f"SELECT c.name,ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ix.object_id=OBJECT_ID('dbo.{TABLE}') AND ix.is_primary_key=1 ORDER BY ic.key_ordinal FOR JSON PATH"
 schema=sql.execute(schema_query,True);pk=sql.execute(pk_query,True);expected=oracle.canonical_schema(ROOT/'Docs/ERD/HEIP_114_PRODUCTION/tables/STAT_ACCOMMODATION_STATUS.md');assert [{k:v for k,v in r.items() if k!='is_identity'} for r in schema]==expected;assert all(not r['is_identity'] for r in schema);assert pk==[dict(name='RPT_SEQ',key_ordinal=1)];save(a.output/'schema.json',schema);save(a.output/'pk.json',pk)
 queries={'university':"SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'county':"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='CITY' ORDER BY DATA_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'master':"SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES"}
 refs={k:sql.execute(q,True) for k,q in queries.items()}
 for k,v in refs.items():save(a.output/(k+'-reference.json'),v)
 universities={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'] for r in refs['university'] if r['ACTIVE']=='Y' and r['IS_OLD']!='Y'};counties={r['DATA_NAME']:r['DATA_ID'] for r in refs['county']};master=[r for r in refs['master'] if r['YEAR']==114 and r['SEMESTER']==1 and r['ACTIVE']=='Y'];assert len(master)==1;master=master[0]['RPT_MST_KEY'].strip()
 projected=[oracle.project_rows(oracle.literal_rows(m),'N' if m['configId'].endswith('-all') else '1',0,universities,counties,master) for m in ms]
 def selected(indices):
  rows=[]
  for i in indices:rows+=oracle.project_rows(oracle.literal_rows(ms[i]),'N' if i==0 else '1',len(rows),universities,counties,master)
  return rows
 for i,m in enumerate(ms):save(a.output/f'profile{i}-manifest.json',m);save(a.output/f'profile{i}-oracle.json',projected[i])
 save(a.output/'combined-oracle.json',selected([0,1]))
 sql.execute(f"INSERT dbo.{TABLE}(RPT_SEQ,ACCOMMODATION_KEY,ACCOMMODATION_SERIAL_KEY,DATA_SOURCE,RPT_MST_KEY,UNIVERSITY_KEY,COUNTY_ID,NUMBER_OF_APPLICANTS,OWNERS_RESIDENCE_MALE,OWNERS_RESIDENCE_FEMALE,RENT_RESIDENCE_MALE,RENT_RESIDENCE_FEMALE,RESIDENCE_PERCENT,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,GRADE,OUTSIDE_RESIDENCE_MALE,OUTSIDE_RESIDENCE_FEMALE) VALUES(0,'000000000001',1,'FIXTURE','SENTINEL','SENTINEL','C00',0,0,0,0,0,0,'Y','N','2000/01/01 00:00:00','Fixture',1,'X',0,0); UPDATE dbo.SYS_SEQ SET NOW_VALUE=1 WHERE ID='SEQ_RPT';")
 sentinel=sql.state();save(a.output/'sentinel.json',sentinel)
 env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=sql.connection)
 save(a.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])))
 (a.output/'appsettings.local.json').chmod(0o600)
 def invoke(indices,label,provider='mssql',success=True):
  artifact=a.output/(label+'.artifact.json');cmd=['dotnet',str(a.cli.resolve()),'student-stat-accommodation-status','import','--semester','1']  # replayed reference data is semester 1; the CLI no longer defaults it
  for i in indices:cmd+=['--all-file' if i==0 else '--freshman-file',ms[i]['outputPath']]
  cmd+=['--target',provider,'--format','json']
  if provider=='json':cmd+=['--output',str(artifact.resolve())]
  begin=datetime.now().replace(microsecond=0);r=subprocess.run(cmd,cwd=a.output,env=env,capture_output=True,text=True,timeout=120);end=datetime.now().replace(microsecond=0)
  save(a.output/(label+'.process.json'),dict(argv=cmd,exit=r.returncode,begin=begin.isoformat(),end=end.isoformat()))
  for name,text in [('stdout',r.stdout),('stderr',r.stderr)]:(a.output/(label+'.'+name+'.log')).write_text(text.replace(sql.password,'[REDACTED]'))
  outcome=json.loads(r.stdout);assert r.returncode==(0 if success else 2) and outcome['success']==success,(label,outcome)
  if success:assert outcome['sourceRowCount']==outcome['preparedRowCount']==len(selected(indices));assert [r['stage'] for r in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
  return outcome,artifact,begin,end
 for indices,label in [([0,1],'combined-json'),([0],'profile0-json'),([1],'profile1-json')]:
  before=sql.state();_,artifact,_,_=invoke(indices,label,'json');oracle.verify_plan(oracle.read_json(artifact),selected(indices));assert sql.state()==before;save(a.output/(label+'-comparison.json'),dict(rows=len(selected(indices)),all20PlanFields=True,databaseUnchanged=True))
 def sums(rows):return {field:sum((Decimal(str(r[field])) for r in rows),Decimal(0)) for field in oracle.NUMERIC}
 records=[]
 def batch(indices,label):
  before=sql.state();_,_,begin,end=invoke(indices,label);after=sql.state();old={r['RPT_SEQ']:r for r in before['rows']};added=[r for r in after['rows'] if r['RPT_SEQ'] not in old];assert len(added)==len(selected(indices));assert all(r in after['rows'] for r in before['rows']);assert after['sequence']==before['sequence']+len(added)
  for i,(got,want) in enumerate(zip(added,selected(indices))):
   assert set(got)==set(oracle.COLUMNS)
   for column,field in oracle.COLUMNS.items():
    if column=='TRX_DATE':assert begin<=datetime.strptime(got[column],'%Y/%m/%d %H:%M:%S')<=end
    else:assert got[column]==(before['sequence']+i if column=='RPT_SEQ' else f"{before['sequence']+i+1:012X}" if column=='ACCOMMODATION_KEY' else want[field]),(label,i,column)
  save(a.output/(label+'.rows.json'),added);record=dict(label=label,rows=len(added),sequenceBefore=before['sequence'],sequenceAfter=after['sequence'],all21Columns=True,existingUnchanged=True,numericSums=sums(selected(indices)),countyGradeBuckets=len({(r['countyId'],r['grade']) for r in selected(indices)}));records.append(record)
 batch([0,1],'round1-combined');batch([0,1],'round2-combined')
 rollbacks=[]
 for indices,label,grade in [([0,1],'combined','1'),([0],'profile0','N'),([1],'profile1','1')]:
  before=sql.state();save(a.output/(label+'-rollback-before.json'),before);constraint='CK_SCHOOL89_'+label.upper();sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(GRADE <> '{grade}');")
  try:
   result,_,_,_=invoke(indices,label+'-rollback',success=False);after=sql.state();save(a.output/(label+'-rollback-after.json'),after);assert before==after;assert any(constraint in issue['message'] for issue in result['issues']);assert any(t['stage']=='PrepareWrite' and t['outputCount']==len(selected(indices)) for t in result['stageTraces'])
  finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
  assert sql.state()==before;batch(indices,label+'-retry');rollbacks.append(dict(scope=label,rowsAndSequenceUnchanged=True,retry=True))
 for key,query in queries.items():
  after=sql.execute(query,True);save(a.output/(key+'-reference-after.json'),after);assert after==refs[key]
 assert sql.execute(schema_query,True)==schema and sql.execute(pk_query,True)==pk
 for m in ms:assert sha(m['sourcePath'])==m['sourceSha256'] and sha(m['outputPath'])==m['outputSha256']
 final=sql.state();save(a.output/'final-state.json',final);assert sentinel['rows'][0] in final['rows'];receipt=dict(success=True,endpoint=a.endpoint,database=a.database,containerId=sql.container,finalRows=len(final['rows']),finalSequence=final['sequence'],replays=records,rollbacks=rollbacks,sourceHashesUnchanged=True,formalSchema='NOT_VERIFIED',formalReferences='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED',nonidentity='OFFLINE_OVERLAY');save(a.output/'receipt.json',receipt);return dict(success=True,finalRows=len(final['rows']),receiptSha256=sha(a.output/'receipt.json'))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['render','replay']);
 for name in ['output','bundle','normalized','settings','cli']:p.add_argument('--'+name,type=Path,required=name in ['output','normalized'])
 for name in ['endpoint','database','container']:p.add_argument('--'+name)
 a=p.parse_args();print(json.dumps(dict(render=render,replay=replay)[a.action](a),ensure_ascii=False))
