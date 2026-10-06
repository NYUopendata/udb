"""School 10/11 approved source split and formal identity/unique constraint offline acceptance."""
import argparse,hashlib,json,os,re,subprocess,sys
from collections import OrderedDict
from datetime import datetime
from decimal import Decimal
from pathlib import Path
from openpyxl import Workbook,load_workbook
from school_sird_assistances_acceptance import LocalSql,target,save,sha,ROOT,TABLE
from verify_sird_assistances_for_student_mssql_acceptance import legacy_int,COLUMNS
PROFILES=['higher-a','higher-non-a','technical-a','technical-non-a']
KIND={'大專校院弱勢學生助學金':'A','生活助學金':'B','緊急紓困助學金':'C','住宿優惠':'D','校內住宿優惠':'D','工讀助學金':'E','研究生獎助學金':'F'}
def workbook(path):
 b=load_workbook(path,data_only=False);s=b.worksheets[0];v=list(s.values);b.close();return [{h:str(x).strip()if x is not None else ''for h,x in zip(v[0],r)}for r in v[1:]]
def manifests(a):
 ms=[json.loads((a.normalized/(p+'.manifest.json')).read_text())for p in PROFILES]
 for m in ms:
  assert m['schema']=='ipweb.school.assistances.source-manifest.v2'and m['period']==dict(year='113',semester='1')
  assert sha(m['sourcePath'])==m['sourceSha256']and sha(m['outputPath'])==m['outputSha256']
  original=workbook(m['sourcePath']);normalized=workbook(m['outputPath']);assert len(original)==len(normalized)==m['sourceRows']
  for raw,row in zip(original,normalized):
   wanted={m['aliases'].get(h,h):v for h,v in raw.items()};wanted.update({k:str(v)for k,v in m['derivedColumns'].items()});assert wanted==row
 return ms

def project(m,universities):
 groups=OrderedDict()
 for row in workbook(m['outputPath']):
  kind=KIND.get(row['助學措施類別'],row['助學措施類別'])
  if m['profile'].endswith('non-a')and kind=='A':continue
  if not m['profile'].endswith('non-a'):assert kind=='A'
  code=row['學校代碼'].zfill(4);key=(code,kind)
  if key not in groups:groups[key]=[0]*6
  values=[legacy_int(row[h])for h in ['補助人數(次)男','教育部補助經費(A)男','學校自籌經費(B)男','補助人數(次)女','教育部補助經費(A)女','學校自籌經費(B)女']]
  groups[key]=[a+b for a,b in zip(groups[key],values)]
 result=[]
 for gender,start in [('Male',0),('Female',3)]:
  for(code,kind),values in groups.items():
   result.append(dict(rptSeq=len(result),temporaryKey=f'AS{len(result)+1:010d}',serialKey=1,reportMasterKey='RPTMST1131',dataSource=m['dataSource'],universityKey=universities[code],measuresKind=kind,gender=gender,count=values[start],moeDollar=values[start+1],schoolDollar=values[start+2],haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1))
 return result

def render(a):
 target(a);ms=manifests(a);a.output.mkdir(parents=True,exist_ok=False);schools=sorted({row['學校代碼'].zfill(4)for m in ms for row in workbook(m['sourcePath'])});ref=a.output/'simulated-reference';ref.mkdir();w=Workbook();s=w.active;s.title='學校清單';s.append(['序號','設立別','學校類型','學校代碼','學校名稱'])
 for i,code in enumerate(schools,1):s.append([i,'公立','一般大學',code,'模擬學校'+code])
 w.save(ref/'simulated-schools.xlsx');w.close();cmd=[sys.executable,str(Path(__file__).with_name('bootstrap_acceptance_db.py')),'render','--output-dir',str(a.output.resolve()),'--database',a.database,'--university-source-dir',str(ref.resolve()),'--period','113/1=RPTMST1131','--target-table',TABLE];p=subprocess.run(cmd,capture_output=True,text=True,cwd=ROOT);(a.output/'render.log').write_text(p.stdout+p.stderr);assert p.returncode==0
 p=a.output/'02-slice-target-schema.sql';text=p.read_text();assert '[RPT_SEQ] INT NOT NULL'in text;text=text.replace('[RPT_SEQ] INT NOT NULL','[RPT_SEQ] INT IDENTITY(1,1) NOT NULL');text+=f'\nALTER TABLE dbo.{TABLE} ADD CONSTRAINT UK_SIRD_ASSISTANCES_FORMAL UNIQUE(DATA_SOURCE,RPT_MST_KEY,UNIVERSITY_KEY,MEASURES_KIND,GENDER);\n';p.write_text(text)
 p=a.output/'bootstrap-summary.json';summary=json.loads(p.read_text());summary['artifacts']['02-slice-target-schema.sql']['sha256']=sha(a.output/'02-slice-target-schema.sql');summary['formalShape']=dict(source='readonly_2026_10_06_snapshot',identity='1,1',uniqueColumns=['DATA_SOURCE','RPT_MST_KEY','UNIVERSITY_KEY','MEASURES_KIND','GENDER'],references='SYNTHETIC_SOURCE_DERIVED',schools=len(schools));p.write_text(json.dumps(summary,ensure_ascii=False,indent=2)+'\n');save(a.output/'scope.json',dict(endpoint=a.endpoint,database=a.database,sourceSha256=[m['sourceSha256']for m in ms]));return dict(success=True,schools=len(schools),manifestSha256=sha(p),sqlApplied=False)

def replay(a):
 target(a);assert a.cli.is_file();ms=manifests(a);assert json.loads((a.bundle/'scope.json').read_text())==dict(endpoint=a.endpoint,database=a.database,sourceSha256=[m['sourceSha256']for m in ms]);a.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(a)
 def state():
  x=sql.state();x['identity']=sql.execute(f"SELECT CONVERT(bigint,last_value) lastValue FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.{TABLE}') FOR JSON PATH,INCLUDE_NULL_VALUES",True)[0]['lastValue'];return x
 assert state()==dict(rows=[],sequence=0,identity=None)
 schemaquery=f"SELECT c.name,TYPE_NAME(c.user_type_id) sql_type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,COLLATIONPROPERTY(c.collation_name,'CodePage') code_page FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES"
 keyquery=f"SELECT i.name,i.is_primary_key,i.is_unique_constraint,i.is_disabled,i.has_filter,i.ignore_dup_key,c.name column_name,ic.key_ordinal FROM sys.indexes i JOIN sys.index_columns ic ON i.object_id=ic.object_id AND i.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND (i.is_primary_key=1 OR i.is_unique_constraint=1) ORDER BY i.index_id,ic.key_ordinal FOR JSON PATH"
 schema=sql.execute(schemaquery,True);keys=sql.execute(keyquery,True);assert len(schema)==16 and schema[0]['is_identity'];assert len(keys)==6;save(a.output/'schema.json',schema);save(a.output/'keys.json',keys)
 uq="SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES";mq="SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES";refs=sql.execute(uq,True);masters=sql.execute(mq,True);save(a.output/'university-reference.json',refs);save(a.output/'master-reference.json',masters);universities={x['UNIVERSITY_ID']:x['UNIVERSITY_KEY']for x in refs if x['ACTIVE']=='Y'and x['IS_OLD']!='Y'};expected=[project(m,universities)for m in ms];assert [len(x)for x in expected]==[134,748,146,672]
 for m,x in zip(ms,expected):save(a.output/(m['profile']+'-oracle.json'),x)
 sql.execute(f"INSERT dbo.{TABLE}(ASSISTANCES_KEY,ASSISTANCES_SERIAL_KEY,DATA_SOURCE,RPT_MST_KEY,UNIVERSITY_KEY,MEASURES_KIND,GENDER,COUNT,MOE_DOLLAR,SCHOOL_DOLLAR,HAVE_DATA,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES('000000000001',1,'FIXTURE','SENTINEL','SENTINEL','SENTINEL','X',0,0,0,'Y','N','2000/01/01 00:00:00','Fixture',1); UPDATE dbo.SYS_SEQ SET NOW_VALUE=1 WHERE ID='SEQ_RPT';")
 sentinel=state();save(a.output/'sentinel.json',sentinel);env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=sql.connection);save(a.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])));(a.output/'appsettings.local.json').chmod(0o600)
 def invoke(i,label,provider='mssql',success=True,file=None,manifest=None):
  m=ms[i];artifact=a.output/(label+'.artifact.json');cmd=['dotnet',str(a.cli.resolve()),'student-sird-assistances-for-student','import','--file',str(file or m['outputPath']),'--sheet',m['sourceSheet'],'--data-source',m['dataSource'],'--source-profile',m['profile'],'--manifest',str(manifest or a.normalized/(m['profile']+'.manifest.json')),'--target',provider,'--format','json']
  if provider=='json':cmd+=['--output',str(artifact.resolve())]
  pins={}
  for name in ['OPENDATA','ULIST']:
   parts=dict(p.split('=',1)for p in env['IPWEB_ACCOUNTING_IMPORT_'+name+'_CONNECTION_STRING'].split(';')if p);assert parts['Server']==a.endpoint and parts['Database']==a.database;pins[name]=dict(server=parts['Server'],database=parts['Database'])
  save(a.output/(label+'.connection-pin.json'),dict(environment='Test',connections=pins,capturedBeforeProcess=True));begin=datetime.now().replace(microsecond=0);p=subprocess.run(cmd,cwd=a.output,env=env,capture_output=True,text=True,timeout=180);end=datetime.now().replace(microsecond=0);save(a.output/(label+'.process.json'),dict(argv=cmd,exit=p.returncode,begin=begin.isoformat(),end=end.isoformat()))
  for k,text in [('stdout',p.stdout),('stderr',p.stderr)]:(a.output/(label+'.'+k+'.log')).write_text(text.replace(sql.password,'[REDACTED]'))
  outcome=json.loads(p.stdout);assert p.returncode==(0 if success else 2)and outcome['success']==success,(label,outcome)
  return outcome,artifact,begin,end
 for i,m in enumerate(ms):
  before=state();out,artifact,_,_=invoke(i,m['profile']+'-json','json');assert json.loads(artifact.read_text())['writePlan']['rows']==expected[i];assert state()==before and out['persistence']['hasDatabaseSideEffects']is False
 results=[]
 for i,m in enumerate(ms):
  label=m['profile'];before=state();save(a.output/(label+'-failure-before.json'),before);constraint='CK_CORRECTION_'+str(i);sql.execute(f"ALTER TABLE dbo.{TABLE} WITH NOCHECK ADD CONSTRAINT {constraint} CHECK(GENDER <> 'Female');")
  try:out,_,_,_=invoke(i,label+'-failure',success=False);after=state();save(a.output/(label+'-failure-after.json'),after);assert after['rows']==before['rows']and after['sequence']==before['sequence'];assert any(constraint in x['message']for x in out['issues']);assert after['identity']>=before['identity']
  finally:sql.execute(f'ALTER TABLE dbo.{TABLE} DROP CONSTRAINT {constraint};')
  before=state();save(a.output/(label+'-retry-before.json'),before);out,_,begin,end=invoke(i,label+'-retry');after=state();save(a.output/(label+'-retry-after.json'),after);added=[x for x in after['rows']if x['RPT_SEQ']not in {r['RPT_SEQ']for r in before['rows']}];assert len(added)==len(expected[i]);assert all(x in after['rows']for x in before['rows']);assert after['sequence']==before['sequence']+len(added)
  for n,(got,want)in enumerate(zip(added,expected[i])):
   assert set(got)==set(COLUMNS)
   for column,field in COLUMNS.items():
    if column=='RPT_SEQ':assert got[column]>before['identity']
    elif column=='ASSISTANCES_KEY':assert got[column]==f'{before["sequence"]+n+1:012X}'
    elif column=='TRX_DATE':assert begin<=datetime.strptime(got[column],'%Y/%m/%d %H:%M:%S')<=end
    else:assert got[column]==want[field],(label,n,column,got[column],want[field])
  assert len({x['TRX_DATE']for x in added})==1;save(a.output/(label+'-retry.rows.json'),added)
  duplicatebefore=state();save(a.output/(label+'-duplicate-before.json'),duplicatebefore);out,_,_,_=invoke(i,label+'-duplicate',success=False);duplicateafter=state();save(a.output/(label+'-duplicate-after.json'),duplicateafter);assert duplicateafter['rows']==duplicatebefore['rows']and duplicateafter['sequence']==duplicatebefore['sequence'];assert any('UK_SIRD_ASSISTANCES_FORMAL'in x['message']for x in out['issues']);results.append(dict(profile=label,rows=len(added),lateCheckRollback=True,retry=True,duplicateRejected=True,all16Columns=True))
 # Mixed new+existing rows must rollback together. Controlled derivative with provenance, never alter originals.
 fixture=a.output/'mixed-source.xlsx';w=load_workbook(ms[1]['sourcePath']);s=w.worksheets[0];original=list(s.values);headers=list(original[0]);s.delete_rows(2,s.max_row);row=list(original[1]);row[headers.index('助學措施類別')]='MIXED-NEW';s.append(row);s.append(list(original[1]));w.save(fixture);w.close();norm=a.output/'mixed-normalized.xlsx';manifest=a.output/'mixed.manifest.json';cmd=[sys.executable,str(ROOT/'src/cli/tools/excel/normalize_sird_assistances_for_student.py'),str(fixture),str(norm),str(manifest),'--profile','higher-non-a','--year','113','--semester','1'];p=subprocess.run(cmd,capture_output=True,text=True);assert p.returncode==0;save(a.output/'mixed-fixture.json',dict(synthetic=True,sourceBaseSha256=ms[1]['sourceSha256'],purpose='new business key followed by duplicate; full transaction rollback'))
 before=state();save(a.output/'mixed-before.json',before);out,_,_,_=invoke(1,'mixed',success=False,file=norm,manifest=manifest);after=state();save(a.output/'mixed-after.json',after);assert after['rows']==before['rows']and after['sequence']==before['sequence'];assert any('UK_SIRD_ASSISTANCES_FORMAL'in x['message']for x in out['issues'])
 # Empty non-A selection is a true no-op: no sequence allocation or identity movement.
 empty_source=a.output/'empty-source.xlsx';w=load_workbook(fixture);sheet=w.worksheets[0]
 for cells in list(sheet.rows)[1:]:cells[headers.index('助學措施類別')].value='A'
 w.save(empty_source);w.close();empty_norm=a.output/'empty-normalized.xlsx';empty_manifest=a.output/'empty.manifest.json';cmd=[sys.executable,str(ROOT/'src/cli/tools/excel/normalize_sird_assistances_for_student.py'),str(empty_source),str(empty_norm),str(empty_manifest),'--profile','higher-non-a','--year','113','--semester','1'];p=subprocess.run(cmd,capture_output=True,text=True);assert p.returncode==0
 before=state();save(a.output/'empty-before.json',before);out,artifact,_,_=invoke(1,'empty-json','json',file=empty_norm,manifest=empty_manifest);assert json.loads(artifact.read_text())['writePlan']['rows']==[];out,_,_,_=invoke(1,'empty-sql',file=empty_norm,manifest=empty_manifest);after=state();save(a.output/'empty-after.json',after);assert after==before and out['preparedRowCount']==0 and out['persistence']['hasDatabaseSideEffects']is False
 for name,query,want in [('schema',schemaquery,schema),('keys',keyquery,keys),('university-reference',uq,refs),('master-reference',mq,masters)]:
  got=sql.execute(query,True);save(a.output/(name+'-after.json'),got);assert got==want
 manifests(a);final=state();assert len(final['rows'])==1701 and final['sequence']==1701 and sentinel['rows'][0]in final['rows'];save(a.output/'final-state.json',final);receipt=dict(success=True,endpoint=a.endpoint,database=a.database,containerId=sql.container,finalRows=1701,finalSequence=1701,identity=final['identity'],profiles=results,mixedAtomicRollback=True,emptySelectionNoOp=True,sourceHashesUnchanged=True,formalShape='READONLY_SNAPSHOT_MATCHED',referenceMode='SIMULATED_SOURCE_DERIVED',productionConnections=0,productionWrites=0);save(a.output/'receipt.json',receipt);return receipt
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['render','replay'])
 for n in ['output','normalized','bundle','settings','cli']:p.add_argument('--'+n,type=Path,required=n in ['output','normalized'])
 for n in ['endpoint','database','container']:p.add_argument('--'+n)
 a=p.parse_args();print(json.dumps(dict(render=render,replay=replay)[a.action](a),ensure_ascii=False))
