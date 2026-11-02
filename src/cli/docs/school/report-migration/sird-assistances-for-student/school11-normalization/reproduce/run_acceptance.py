"""School 10/11 approved source split and formal identity/unique constraint offline acceptance."""
import argparse,hashlib,json,os,re,subprocess,sys
from collections import OrderedDict
from datetime import datetime
from decimal import Decimal
from pathlib import Path
from openpyxl import Workbook,load_workbook
ROOT=next(p for p in Path(__file__).resolve().parents if (p/'CHARTER.md').exists())
sys.path.insert(0,str(ROOT/'src/cli/tools/acceptance'))
from school_sird_assistances_acceptance import LocalSql,target,save,sha,TABLE
import importlib.util
spec=importlib.util.spec_from_file_location('original_ooxml',ROOT/'src/cli/docs/student/report-migration/stage-role-audit-2026-10-01/accommodation/verify-acceptance.py');original_ooxml=importlib.util.module_from_spec(spec);spec.loader.exec_module(original_ooxml)
from verify_sird_assistances_for_student_mssql_acceptance import legacy_int,COLUMNS
PROFILES=['higher-non-a','technical-non-a']
KIND={'大專校院弱勢學生助學金':'A','生活助學金':'B','緊急紓困助學金':'C','住宿優惠':'D','校內住宿優惠':'D','工讀助學金':'E','研究生獎助學金':'F'}
def workbook(path):
 b=load_workbook(path,data_only=False);s=b.worksheets[0];v=list(s.values);b.close();return [{h:str(x).strip()if x is not None else ''for h,x in zip(v[0],r)}for r in v[1:]]
def raw_rows(m):
 raw=original_ooxml.worksheet(m['sourcePath'],m['sourceSheet'],len(m['sourceHeaders'][0]));headers=raw[1]
 return [{h:v for h,v in zip(headers,row)} for number,row in sorted(raw.items()) if number>1]
def manifests(a):
 facts=json.loads((ROOT/'src/cli/docs/school/report-migration/sird-assistances-for-student/source-facts-2026-10-06.json').read_text());ms=[]
 for profile,index in [('higher-non-a',1),('technical-non-a',4)]:
  path=next((a.normalized/profile).glob('*.manifest.json'));m=json.loads(path.read_text());f=facts[index]
  assert m['sourcePath']==f['path'] and m['sourceSha256']==f['sha256']==sha(f['path'])
  assert m['configId']=='school-sird-assistances-'+profile+'-113-1' and m['normalizationMode']=='physicalProjection'
  assert sha(m['outputPath'])==m['outputSha256'] and m['dataRowCount']==m['sourceRowCount']==f['rows']
  raw=original_ooxml.worksheet(f['path'],f['sheet'],len(f['headers']))
  assert len(m['sourceRowLedger'])==f['rows'] and not m['excludedRows']
  for number,entry in enumerate(m['sourceHeaderLedger']+m['sourceRowLedger'],1):
   assert entry['sourceRow']==number and entry['sourceValues']==raw[number]
   assert [c['rawValue'] for c in entry['sourceCells']]==raw[number]
   if number>1:
    cells={c['coordinate']:c for c in entry['sourceCells']};seen=[]
    for output in entry['outputs']:
     assert output['value']==cells[output['sourceCoordinate']]['rawValue'];seen.append(output['sourceCoordinate'])
    seen += [o['coordinate'] for o in entry['omittedCells']]
    assert len(seen)==len(set(seen))==len(cells)
  m.update(profile=profile,dataSource='HEDB' if profile=='higher-non-a' else 'TVEDB',manifestPath=str(path.resolve()),sourceRows=f['rows'],sourceHeaders=m['configMapping']['sourceHeaders']);ms.append(m)
 return ms

def project(m,universities):
 groups=OrderedDict();ledger=[]
 for ordinal,row in enumerate(raw_rows(m)):
  kind=KIND.get(row['助學措施類別'],row['助學措施類別'])
  if m['profile'].endswith('non-a')and kind=='A':
   ledger.append(dict(sourceRow=ordinal+2,sourceValues=row,disposition='excluded',reason='non-A-profile-excludes-A',targetOrdinals=[]));continue
  if not m['profile'].endswith('non-a'):assert kind=='A'
  code=row['學校代碼'].zfill(4);key=(code,kind)
  if key not in groups:groups[key]=[0]*6
  headers=['補助人數(次)-男','教育部補助經費-男','學校自籌經費-男','補助人數(次)-女','教育部補助經費-女','學校自籌經費-女'] if m['profile']=='technical-non-a' else ['補助人數(次)男','教育部補助經費(A)男','學校自籌經費(B)男','補助人數(次)女','教育部補助經費(A)女','學校自籌經費(B)女']
  values=[legacy_int(row.get(h))for h in headers]
  ledger.append(dict(sourceRow=ordinal+2,sourceValues=row,disposition='aggregated',reason='school-period-sector-canonical-kind-grain',group=list(key)))
  groups[key]=[a+b for a,b in zip(groups[key],values)]
 for entry in ledger:
  if entry['disposition']=='aggregated':
   index=list(groups).index(tuple(entry['group']));entry['targetOrdinals']=[index,index+len(groups)]
 m['sourceReconciliation']=ledger
 result=[]
 for gender,start in [('Male',0),('Female',3)]:
  for(code,kind),values in groups.items():
   result.append(dict(rptSeq=len(result),temporaryKey=f'AS{len(result)+1:010d}',serialKey=1,reportMasterKey='RPTMST1131',dataSource=m['dataSource'],universityKey=universities[code],measuresKind=kind,gender=gender,count=values[start],moeDollar=values[start+1],schoolDollar=values[start+2],haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1))
 return result

def verify_original_projection(actual,expected):
 if len(actual)!=len(expected):raise ValueError('Count differs')
 for i,(got,want) in enumerate(zip(actual,expected)):
  if got!=want:raise ValueError('Field parity differs at '+str(i))

def replay(a):
 target(a);assert a.cli.is_file();ms=manifests(a);scope=json.loads((a.bundle/'scope.json').read_text());assert scope['endpoint']==a.endpoint and scope['database']==a.database and scope['sourceSHA256']==[m['sourceSha256']for m in ms];a.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(a);assert sql.container=='9162c26e934a2f34f50a69086be98a8269feb0c116397a05782155ef7ca53e56'
 def state():
  x=sql.state();x['identity']=sql.execute(f"SELECT CONVERT(bigint,last_value) lastValue FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.{TABLE}') FOR JSON PATH,INCLUDE_NULL_VALUES",True)[0]['lastValue'];return x
 baseline=json.loads((a.bundle.parent/'db-baseline/state.json').read_text());assert state()==baseline;assert len(baseline['rows'])==281 and baseline['sequence']==281 and baseline['identity']==707
 schemaquery=f"SELECT c.name,TYPE_NAME(c.user_type_id) sql_type,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,COLLATIONPROPERTY(c.collation_name,'CodePage') code_page FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{TABLE}') ORDER BY c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES"
 keyquery=f"SELECT i.name,i.is_primary_key,i.is_unique_constraint,i.is_disabled,i.has_filter,i.ignore_dup_key,c.name column_name,ic.key_ordinal FROM sys.indexes i JOIN sys.index_columns ic ON i.object_id=ic.object_id AND i.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE i.object_id=OBJECT_ID('dbo.{TABLE}') AND (i.is_primary_key=1 OR i.is_unique_constraint=1) ORDER BY i.index_id,ic.key_ordinal FOR JSON PATH"
 schema=sql.execute(schemaquery,True);keys=sql.execute(keyquery,True);assert len(schema)==16 and schema[0]['is_identity'];assert len(keys)==6;save(a.output/'schema.json',schema);save(a.output/'keys.json',keys)
 uq="SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES";mq="SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES";refs=sql.execute(uq,True);masters=sql.execute(mq,True);save(a.output/'university-reference.json',refs);save(a.output/'master-reference.json',masters);universities={x['UNIVERSITY_ID']:x['UNIVERSITY_KEY']for x in refs if x['ACTIVE']=='Y'and x['IS_OLD']!='Y'};expected=[project(m,universities)for m in ms];assert [len(x)for x in expected]==[748,672]
 for m,x in zip(ms,expected):
  save(a.output/(m['profile']+'-oracle.json'),x);save(a.output/(m['profile']+'-source-reconciliation.json'),m['sourceReconciliation']);assert len(m['sourceReconciliation'])==m['sourceRows']
 sentinel=state();save(a.output/'sentinel.json',sentinel);env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=sql.connection);save(a.output/'appsettings.local.json',dict(EnvironmentName='Test',Persistence=dict(AllowedTargets=['json','mssql'])));(a.output/'appsettings.local.json').chmod(0o600)
 def invoke(i,label,provider='mssql',success=True,file=None,manifest=None):
  m=ms[i];artifact=a.output/(label+'.artifact.json');cmd=['dotnet',str(a.cli.resolve()),'student-sird-assistances-for-student','import','--file',str(file or m['outputPath']),'--sheet',m['sourceSheet'],'--data-source',m['dataSource'],'--source-profile',m['profile'],'--manifest',str(manifest or m['manifestPath']),'--target',provider,'--format','json']
  if provider=='json':cmd+=['--output',str(artifact.resolve())]
  pins={}
  for name in ['OPENDATA','ULIST']:
   parts=dict(p.split('=',1)for p in env['IPWEB_ACCOUNTING_IMPORT_'+name+'_CONNECTION_STRING'].split(';')if p);assert parts['Server']==a.endpoint and parts['Database']==a.database;pins[name]=dict(server=parts['Server'],database=parts['Database'])
  save(a.output/(label+'.connection-pin.json'),dict(environment='Test',connections=pins,capturedBeforeProcess=True));begin=datetime.now().replace(microsecond=0);p=subprocess.run(cmd,cwd=a.output,env=env,capture_output=True,text=True,timeout=180);end=datetime.now().replace(microsecond=0);save(a.output/(label+'.process.json'),dict(argv=cmd,exit=p.returncode,begin=begin.isoformat(),end=end.isoformat()))
  for k,text in [('stdout',p.stdout),('stderr',p.stderr)]:(a.output/(label+'.'+k+'.log')).write_text(text.replace(sql.password,'[REDACTED]'))
  outcome=json.loads(p.stdout);assert p.returncode==(0 if success else 2)and outcome['success']==success,(label,outcome)
  return outcome,artifact,begin,end
 for i,m in enumerate(ms):
  before=state();save(a.output/(m['profile']+'-json-before.json'),before);out,artifact,_,_=invoke(i,m['profile']+'-json','json');verify_original_projection(json.loads(artifact.read_text())['writePlan']['rows'],expected[i]);after=state();save(a.output/(m['profile']+'-json-after.json'),after);assert after==before and out['persistence']['hasDatabaseSideEffects']is False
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
 # Explicit synthetic derivative: new university followed by an existing unique grain.
 fixture=a.output/'synthetic-113-高教校11-mixed.xlsx';w=load_workbook(ms[0]['sourcePath']);sheet=w.worksheets[0];original=list(sheet.values);headers=list(original[0]);sheet.delete_rows(2,sheet.max_row);row=list(original[1]);row[headers.index('學校代碼')]='9999';sheet.append(row);sheet.append(list(original[1]));w.save(fixture);w.close()
 cmd=[sys.executable,str(ROOT/'src/cli/tools/excel/normalize_excel.py'),'--source',str(fixture),'--config',str(ROOT/'src/cli/config/school-normalization.headers.json'),'--out',str(a.output/'mixed-normalized')];p=subprocess.run(cmd,capture_output=True,text=True);save(a.output/'mixed-normalize-process.json',dict(argv=cmd,exit=p.returncode));(a.output/'mixed-normalize.log').write_text(p.stdout+p.stderr);assert p.returncode==0
 item=json.loads(p.stdout)['succeeded'][0];norm=item['outputPath'];manifest=item['manifestPath'];save(a.output/'mixed-fixture.json',dict(synthetic=True,sourceBaseSha256=ms[0]['sourceSha256'],syntheticUniversity='9999',purpose='new non-A business grain followed by original existing grain; transaction must rollback'))
 before=state();save(a.output/'mixed-before.json',before);out,_,_,_=invoke(0,'mixed',success=False,file=norm,manifest=manifest);after=state();save(a.output/'mixed-after.json',after);assert after['rows']==before['rows'] and after['sequence']==before['sequence'];assert any('UK_SIRD_ASSISTANCES_FORMAL' in x['message'] for x in out['issues'])
 # Non-A selection of an A-only technical source is a true no-op, including identity.
 fixture=a.output/'synthetic-113-技專校10-A-only.xlsx';w=load_workbook(ms[1]['sourcePath']);sheet=w[ms[1]['sourceSheet']];allrows=list(sheet.values);headers=list(allrows[0]);selected=next(row for row in allrows[1:] if KIND.get(str(row[headers.index('助學措施類別')]),str(row[headers.index('助學措施類別')]))=='A');sheet.delete_rows(2,sheet.max_row);sheet.append(selected);w.save(fixture);w.close()
 cmd=[sys.executable,str(ROOT/'src/cli/tools/excel/normalize_excel.py'),'--source',str(fixture),'--config',str(ROOT/'src/cli/config/school-normalization.headers.json'),'--mapping-id','school-sird-assistances-technical-non-a-113-1','--out',str(a.output/'noop-normalized')];p=subprocess.run(cmd,capture_output=True,text=True);save(a.output/'noop-normalize-process.json',dict(argv=cmd,exit=p.returncode));(a.output/'noop-normalize.log').write_text(p.stdout+p.stderr);assert p.returncode==0;item=json.loads(p.stdout)['succeeded'][0]
 before=state();save(a.output/'noop-before.json',before);out,_,_,_=invoke(1,'noop',file=item['outputPath'],manifest=item['manifestPath']);after=state();save(a.output/'noop-after.json',after);assert before==after and out['sourceRowCount']==1 and out['preparedRowCount']==0
 for name,query,want in [('schema',schemaquery,schema),('keys',keyquery,keys),('university-reference',uq,refs),('master-reference',mq,masters)]:
  got=sql.execute(query,True);save(a.output/(name+'-after.json'),got);assert got==want
 manifests(a);final=state();assert len(final['rows'])==1701 and final['sequence']==1701 and all(row in final['rows'] for row in sentinel['rows']);save(a.output/'final-state.json',final);receipt=dict(success=True,endpoint=a.endpoint,database=a.database,containerId=sql.container,initialRows=281,initialSequence=281,finalRows=1701,finalSequence=1701,identity=final['identity'],profiles=results,mixedAtomicRollback=True,emptySelectionNoop=True,sourceHashesUnchanged=True,formalShape='READONLY_SNAPSHOT_MATCHED',referenceMode='SIMULATED_SOURCE_DERIVED',productionConnections=0,productionWrites=0);save(a.output/'receipt.json',receipt);return receipt
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('action',choices=['replay'])
 for n in ['output','normalized','bundle','settings','cli']:p.add_argument('--'+n,type=Path,required=n in ['output','normalized'])
 for n in ['endpoint','database','container']:p.add_argument('--'+n)
 a=p.parse_args();print(json.dumps(dict(replay=replay)[a.action](a),ensure_ascii=False))
