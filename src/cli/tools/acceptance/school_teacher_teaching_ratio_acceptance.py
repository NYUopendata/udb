"""Offline school 17 replay; original first-sheet cells independently project all SQL values."""
import argparse,hashlib,json,os,re,subprocess,sys
from pathlib import Path
from datetime import datetime
from decimal import Decimal
from openpyxl import Workbook,load_workbook
ROOT=Path(__file__).resolve().parents[4]
TABLES=['SIRD_REGULAR_ADJUNCT_TEACHER_RATIO','SIRD_REGULAR_COURSE_TEACHING_ALLOCATION']
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def save(p,x):
 with Path(p).open('x')as f:json.dump(x,f,ensure_ascii=False,indent=2,default=lambda v:float(v)if isinstance(v,Decimal)else str(v));f.write('\n')
def target(a):
 if not re.fullmatch(r'127\.0\.0\.1,\d+',a.endpoint or '')or not re.fullmatch(r'IPWEB_SCHOOL17_[A-Z0-9_]+',a.database or ''):raise ValueError('school17 scope required')
PROFILES=[('technical_base',147),('technical_correction',8),('higher_113_2',74),('higher_114_1',73)]
COLUMNS=[dict(zip(['rpt_seq','serial_number','id','data_source','period_key','university_key','full_time_teacher_teaching_ratio','part_time_teacher_teaching_ratio','active','trx_date','trx_user','trx_user_serial_key'],['rptSeq','serialNumber','id','dataSource','periodKey','universityKey','fullTimeTeacherTeachingRatio','partTimeTeacherTeachingRatio','active',None,'transactionUser','transactionUserSerialKey'])),dict(zip(['rpt_seq','serial_number','teacher_course_id','teacher_type','course_type','allocation','active','trx_date','trx_user','trx_user_serial_key'],['rptSeq','serialNumber','teacherCourseId','teacherType','courseType','allocation','active',None,'transactionUser','transactionUserSerialKey']))]
def rows(path):
 w=load_workbook(path,data_only=False);sheet=w.worksheets[0];headers=[str(c.value).strip()for c in sheet[1]];result=[]
 for cells in sheet.iter_rows(min_row=2):
  if all(c.value is None for c in cells):break
  assert not any(c.data_type=='f' for c in cells)
  result.append({h:str(c.value).strip()if c.value is not None else ''for h,c in zip(headers,cells)})
 w.close();return result

def manifests(a):
 result=[]
 for profile,count in PROFILES:
  path=a.normalized/(profile+'.manifest.json');m=json.loads(path.read_text())
  assert m['schema']=='ipweb.school.teacher-teaching-ratio.source-manifest.v1' and m['profile']==profile
  assert sha(m['sourcePath'])==m['sourceSha256']==sha(m['outputPath'])==m['outputSha256']
  assert Path(m['sourcePath']).read_bytes()==Path(m['outputPath']).read_bytes()
  raw=rows(m['sourcePath']);assert raw==rows(m['outputPath'])and len(raw)==count
  m.update(sourceRows=count,manifestPath=str(path.resolve()));result.append(m)
 return result
class LocalSql:
    def __init__(self,args):
        target(args)
        if not re.fullmatch(r'udb-acceptance-school17-[a-z0-9-]+',args.container or ''):raise ValueError('Wrong container scope')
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
    def rows(self,table):return self.execute(f'SELECT * FROM dbo.{table} ORDER BY rpt_seq FOR JSON PATH,INCLUDE_NULL_VALUES',True)
    def seq(self):return int(self.execute("SELECT NOW_VALUE v FROM dbo.SYS_SEQ WHERE ID='SEQ_RPT' FOR JSON PATH",True)[0]['v'])
    def state(self):return dict(rows=[self.rows(t)for t in TABLES],sequence=self.seq(),identities=[self.identity(t)for t in TABLES])
    def identity(self,table):return self.execute(f"SELECT name,CONVERT(bigint,seed_value) seed,CONVERT(bigint,increment_value) increment,CONVERT(bigint,last_value) last FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.{table}') FOR JSON PATH,INCLUDE_NULL_VALUES",True)[0]
def project(m,universities,periods):
 from decimal import ROUND_HALF_UP
 import zipfile,xml.etree.ElementTree as E
 # The numeric oracle uses the original raw XML, not binary float approximations.
 with zipfile.ZipFile(m['sourcePath']) as z:
  ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
  doc=E.fromstring(z.read('xl/worksheets/sheet1.xml'))
  numeric={c.attrib['r']:c.findtext('s:v',namespaces=ns)for c in doc.findall('.//s:c',ns)if c.attrib.get('t','n')=='n'}
 result=[[],[]]
 for i,row in enumerate(rows(m['sourcePath'])):
  year=row['學年度'];semester={'上':'1','下':'2'}[row['學期']];school=row['學校代碼'].zfill(4);key=f'{year}-S20-{school}-{semester}'
  common=dict(serialNumber=1,active='N',transactionUser='Robot',transactionUserSerialKey=1)
  ratio=dict(common,rptSeq=i,id=key,dataSource='HEDB'if m['profile'].startswith('higher')else'TVEDB',periodKey=periods[(int(year),int(semester))],universityKey=universities[school])
  for col,field in [('H','fullTimeTeacherTeachingRatio'),('I','partTimeTeacherTeachingRatio')]:ratio[field]=(Decimal(numeric[f'{col}{i+2}'])*100).quantize(Decimal('.01'),rounding=ROUND_HALF_UP)
  result[0].append(ratio)
  for j,(col,teacher,course)in enumerate([('D','Full','Required'),('E','Full','Elective'),('F','Part','Required'),('G','Part','Elective')]):
   value=Decimal(numeric[f'{col}{i+2}']);assert value==int(value);result[1].append(dict(common,rptSeq=i*4+j,teacherCourseId=key,teacherType=teacher,courseType=course,allocation=int(value)))
 return result

def render(a):
 target(a);ms=manifests(a);a.output.mkdir(parents=True,exist_ok=False);schools=sorted({r['學校代碼'].zfill(4)for m in ms for r in rows(m['sourcePath'])})
 ref=a.output/'simulated-reference';ref.mkdir();w=Workbook();s=w.active;s.title='學校清單';s.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
 for i,school in enumerate(schools,1):s.append([i,'公立','一般大學',school,'模擬學校'+school])
 w.save(ref/'simulated-schools.xlsx');w.close()
 cmd=[sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render','--output-dir',str(a.output.resolve()),'--database',a.database,'--university-source-dir',str(ref.resolve()),'--period','113/2=PERIOD-113-2','--period','114/1=PERIOD-114-1']
 for t in TABLES:cmd+=['--target-table',t]
 proc=subprocess.run(cmd,capture_output=True,text=True,cwd=ROOT);(a.output/'render.log').write_text(proc.stdout+proc.stderr);assert proc.returncode==0
 sql=a.output/'02-slice-target-schema.sql';text=sql.read_text();assert text.count('[rpt_seq] INT NOT NULL')==2;text=text.replace('[rpt_seq] INT NOT NULL','[rpt_seq] INT IDENTITY(1,1) NOT NULL');sql.write_text('-- BOTH IDENTITY(1,1) SETTINGS ARE SYNTHETIC; formal metadata NOT_VERIFIED.\n'+text)
 p=a.output/'bootstrap-summary.json';x=json.loads(p.read_text());x['artifacts'][sql.name]=dict(path=sql.name,sha256=sha(sql),size=sql.stat().st_size);x['offlineOverlay']=dict(identity='BOTH_SYNTHETIC_IDENTITY_1_1',formalMetadata='NOT_VERIFIED',nonidentityTargets='NOT_SUPPORTED',references='SYNTHETIC_SOURCE_DERIVED',schools=len(schools),schoolIds=schools,periods=['113/2','114/1'],unusedSharedMaster=True,runtimeMasterDependency=False,sequenceConsumption=0,rollbackIdentityGaps='BOTH_PRESERVE_NO_RESEED');p.write_text(json.dumps(x,ensure_ascii=False,indent=2)+'\n');save(a.output/'scope.json',dict(endpoint=a.endpoint,database=a.database,sourceSha256=[m['sourceSha256']for m in ms]));return dict(success=True,schools=len(schools),manifestSha256=sha(p),sqlApplied=False)

def canonical_schema(table):
 ddl=(ROOT/f'Docs/ERD/HEIP_114_PRODUCTION/tables/{table.lower()}.md').read_text();result=[]
 for name,typ,length,scale,required in re.findall(r'^\s*\[([a-z_]+)\]\s+(INT|VARCHAR|DECIMAL)(?:\((\d+)(?:,\s*(\d+))?\))?(\s+NOT NULL)?',ddl,re.M):
  result.append(dict(name=name,sql_type=typ.lower(),max_length=4 if typ=='INT'else 9 if typ=='DECIMAL'else int(length),is_nullable=not bool(required),precision=10 if typ in ['INT','DECIMAL']else 0,scale=int(scale or 0),is_identity=name=='rpt_seq',code_page=950 if typ=='VARCHAR'else 0))
 assert len(result)==(12 if table==TABLES[0]else 10);return result

def replay(a):
 target(a)
 if not a.cli.is_file():raise ValueError('CLI assembly must exist before any DB action.')
 ms=manifests(a);scope=json.loads((a.bundle/'scope.json').read_text());assert scope==dict(endpoint=a.endpoint,database=a.database,sourceSha256=[m['sourceSha256']for m in ms]);a.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(a)
 empty=sql.state();save(a.output/'resume-live-state.json'if a.resume_from else a.output/'initial-state.json',empty)
 if a.resume_from:
  original=json.loads((a.resume_from/'sentinel.json').read_text(),parse_float=Decimal);assert empty==original and [len(x)for x in empty['rows']]==[1,1]and empty['sequence']==0 and all(x['last']==1 for x in empty['identities'])
  save(a.output/'initial-state.json',json.loads((a.resume_from/'initial-state.json').read_text(),parse_float=Decimal));save(a.output/'resume-provenance.json',dict(previousAcceptance=str(a.resume_from.resolve()),reason='Source classification oracle corrected to TVEDB; unchanged full-path regex spans 技職司 to 專兼任. No runtime change.',exactSentinelStateVerified=True,noBootstrapOrSentinelReinsert=True))
 else:assert empty['rows']==[[],[]]and empty['sequence']==0 and all(x['last']is None for x in empty['identities'])
 queries={}
 for t in TABLES:
  queries[t+'-schema']=f"SELECT c.name,TYPE_NAME(c.user_type_id) sql_type,c.max_length,c.is_nullable,c.precision,c.scale,c.is_identity,CASE WHEN TYPE_NAME(c.user_type_id)='varchar' THEN CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) ELSE 0 END code_page FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{t}') ORDER BY c.column_id FOR JSON PATH"
  queries[t+'-pk']=f"SELECT c.name,ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ix.object_id=OBJECT_ID('dbo.{t}') AND ix.is_primary_key=1 ORDER BY ic.key_ordinal FOR JSON PATH"
 queries.update({'university':"SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'current':"SELECT * FROM OPENDATA_B_SBRD_UNIVERSITY_MTL ORDER BY STAT_UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'combo':"SELECT * FROM SSYS_COMBOBOX_LIST ORDER BY DATA_TYPE,DATA_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'period':"SELECT * FROM SYS_B_PERIOD ORDER BY PERIOD_KEY FOR JSON PATH,INCLUDE_NULL_VALUES",'master':"SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES"})
 refs={k:sql.execute(q,True)for k,q in queries.items()}
 for k,v in refs.items():
  if a.resume_from:assert v==json.loads((a.resume_from/(k+'-before.json')).read_text(),parse_float=Decimal)
  save(a.output/(k+'-before.json'),v)
 for t in TABLES:
  assert refs[t+'-schema']==canonical_schema(t);assert refs[t+'-pk']==[dict(name='rpt_seq',key_ordinal=1)]
 universities={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'].strip()for r in refs['university']if r['ACTIVE']=='Y'and r['IS_OLD']!='Y'};periods={(int(r['YEAR']),int(r['SEMESTER'])):r['PERIOD_KEY'].strip()for r in refs['period']};assert set(universities)=={r['學校代碼'].zfill(4)for m in ms for r in rows(m['sourcePath'])};assert set(periods)=={(113,2),(114,1)}
 expected=[project(m,universities,periods)for m in ms]
 for m,e in zip(ms,expected):save(a.output/(m['profile']+'-rawxml-oracle.json'),e)
 if not a.resume_from:sql.execute(f"INSERT dbo.{TABLES[0]}(serial_number,id,data_source,period_key,university_key,full_time_teacher_teaching_ratio,part_time_teacher_teaching_ratio,active,trx_date,trx_user,trx_user_serial_key) VALUES(1,'SENTINEL','FIXTURE','SENTINEL','SENTINEL',0,0,'N','2000/01/01 00:00:00','Fixture',1); INSERT dbo.{TABLES[1]}(serial_number,teacher_course_id,teacher_type,course_type,allocation,active,trx_date,trx_user,trx_user_serial_key) VALUES(1,'SENTINEL','Fixture','Fixture',0,'N','2000/01/01 00:00:00','Fixture',1);")
 sentinel=sql.state();save(a.output/'sentinel.json',sentinel)
 env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=sql.connection)
 save(a.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])));(a.output/'appsettings.local.json').chmod(0o600)
 def invoke(i,label,provider='mssql',success=True):
  m=ms[i];artifact=a.output/(label+'.artifact.json');cmd=['dotnet',str(a.cli.resolve()),'teacher-teaching-ratio','import','--file',m['outputPath'],'--manifest',m['manifestPath'],'--target',provider,'--format','json','--university-lookup','dapper']
  if provider=='json':cmd+=['--output',str(artifact.resolve())]
  pins={}
  for name in ['OPENDATA','ULIST']:
   parts=dict(p.split('=',1)for p in env['IPWEB_ACCOUNTING_IMPORT_'+name+'_CONNECTION_STRING'].split(';')if p);assert parts['Server']==a.endpoint and parts['Database']==a.database;pins[name]=dict(server=parts['Server'],database=parts['Database'])
  save(a.output/(label+'.connection-pin.json'),dict(environment='Test',connections=pins,capturedBeforeProcess=True))
  begin=datetime.now().replace(microsecond=0);proc=subprocess.run(cmd,cwd=a.output,env=env,capture_output=True,text=True,timeout=120);end=datetime.now().replace(microsecond=0)
  save(a.output/(label+'.process.json'),dict(argv=cmd,exit=proc.returncode,begin=begin.isoformat(),end=end.isoformat()))
  for name,text in [('stdout',proc.stdout),('stderr',proc.stderr)]:(a.output/(label+'.'+name+'.log')).write_text(text.replace(sql.password,'[REDACTED]'))
  outcome=json.loads(proc.stdout);assert proc.returncode==(0 if success else 2)and outcome['success']==success,(label,outcome)
  if success:
   assert outcome['sourceRowCount']==m['sourceRows']and outcome['preparedRowCount']==m['sourceRows']*5 and outcome['issues']==[];assert [t['stage']for t in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
  return outcome,artifact,begin,end
 for i,m in enumerate(ms):
  before=sql.state();_,artifact,_,_=invoke(i,m['profile']+'-json','json');data=json.loads(artifact.read_text(),parse_float=Decimal);assert [data['writePlan']['ratioRows'],data['writePlan']['allocationRows']]==expected[i];assert data['persistence']['hasDatabaseSideEffects']is False;assert sql.state()==before;save(a.output/(m['profile']+'-json-comparison.json'),dict(all11RatioAnd9DetailFields=True,databaseUnchanged=True,ratioRows=len(expected[i][0]),detailRows=len(expected[i][1])))
 records=[]
 def batch(i,label):
  before=sql.state();save(a.output/(label+'.before.json'),before);_,_,begin,end=invoke(i,label);after=sql.state();save(a.output/(label+'.after.json'),after);added=[]
  assert before['sequence']==after['sequence']==0
  for t in range(2):
   old={r['rpt_seq']for r in before['rows'][t]};new=[r for r in after['rows'][t]if r['rpt_seq']not in old];added.append(new);assert len(new)==len(expected[i][t])and all(r in after['rows'][t]for r in before['rows'][t]);start=before['identities'][t]['last']+1;assert after['identities'][t]['last']==start+len(new)-1
   for n,(got,want)in enumerate(zip(new,expected[i][t])):
    assert set(got)==set(COLUMNS[t])
    for column,field in COLUMNS[t].items():
     if column=='trx_date':assert begin<=datetime.strptime(got[column],'%Y/%m/%d %H:%M:%S')<=end
     else:assert got[column]==(start+n if column=='rpt_seq'else want[field]),(label,t,n,column,got[column],want.get(field))
  assert len({r['trx_date']for table in added for r in table})==1
  sums=[sum(r['full_time_teacher_teaching_ratio']for r in added[0]),sum(r['part_time_teacher_teaching_ratio']for r in added[0]),sum(r['allocation']for r in added[1])];save(a.output/(label+'.rows.json'),added)
  records.append(dict(label=label,rowCounts=[len(x)for x in added],all12RatioAnd10DetailColumns=True,sums=sums,identityBefore=before['identities'],identityAfter=after['identities'],sequenceUnchangedZero=True,existingUnchanged=True,oneBatchSlashClockAcrossBothTables=True))
 for round in [1,2]:
  for i,m in enumerate(ms):batch(i,f'round{round}-'+m['profile'])
 rollbacks=[]
 for i,m in enumerate(ms):
  label=m['profile'];constraint='CK_SCHOOL17_SECOND_TABLE_'+str(i);before=sql.state();save(a.output/(label+'-rollback-before.json'),before);blocked=before['identities'][1]['last']+len(expected[i][1]);sql.execute(f"ALTER TABLE dbo.{TABLES[1]} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(rpt_seq <> {blocked});")
  try:
   outcome,_,_,_=invoke(i,label+'-rollback',success=False);after=sql.state();save(a.output/(label+'-rollback-after.json'),after)
   assert before['rows']==after['rows']and before['sequence']==after['sequence']==0;assert all(after['identities'][t]['last']>before['identities'][t]['last']for t in range(2));assert any(constraint in x['message']for x in outcome['issues']);assert any(x['stage']=='PrepareWrite'and x['outputCount']==m['sourceRows']*5 for x in outcome['stageTraces'])
  finally:sql.execute(f'ALTER TABLE dbo.{TABLES[1]} DROP CONSTRAINT {constraint};')
  dropped=sql.state();save(a.output/(label+'-rollback-after-drop.json'),dropped);assert dropped==after;batch(i,label+'-retry');rollbacks.append(dict(profile=label,secondTableLateLastRowCHECK=True,bothTablesAndSEQUnchanged=True,identityBefore=before['identities'],identityAfterFailure=after['identities'],bothGapsPreservedNoReseed=True,retry=True))
 for k,q in queries.items():
  after=sql.execute(q,True);save(a.output/(k+'-after.json'),after);assert after==refs[k]
 manifests(a);final=sql.state();assert final['sequence']==0 and all(sentinel['rows'][t][0]in final['rows'][t]for t in range(2));assert [len(x)for x in final['rows']]==[1+3*sum(count for _,count in PROFILES),1+12*sum(count for _,count in PROFILES)];save(a.output/'final-state.json',final)
 receipt=dict(success=True,endpoint=a.endpoint,database=a.database,containerId=sql.container,finalRows=[len(x)for x in final['rows']],finalSequence=0,finalIdentities=final['identities'],replays=records,rollbacks=rollbacks,sourceHashesUnchanged=True,sourceNumericOracle='RAW_XML_DECIMAL',flatPrecisionEvidence='rawXML_NPOI_final2dp_locked',correction='INDEPENDENT_APPEND_NOT_MERGED_LATEST_DATASET',formalSchema='NOT_VERIFIED',formalReferences='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED',identityOverlay='BOTH_SYNTHETIC_IDENTITY_1_1',nonidentityTargets='NOT_SUPPORTED');save(a.output/'receipt.json',receipt);return dict(success=True,finalRows=receipt['finalRows'],receiptSha256=sha(a.output/'receipt.json'))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['render','replay'])
 for name in ['output','bundle','normalized','settings','cli','resume-from']:p.add_argument('--'+name,type=Path,required=name in ['output','normalized'])
 for name in ['endpoint','database','container']:p.add_argument('--'+name)
 a=p.parse_args();print(json.dumps(dict(render=render,replay=replay)[a.action](a),ensure_ascii=False))
