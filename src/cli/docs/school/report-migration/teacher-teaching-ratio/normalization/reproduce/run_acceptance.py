"""No-reset seven-profile acceptance. Expected derives only from original OOXML."""
import argparse,hashlib,json,os,re,subprocess,sys
from pathlib import Path
from datetime import datetime
from decimal import Decimal
ROOT=Path(__file__).resolve().parents[8]
sys.path.insert(0,str(ROOT/'src/cli/tools/acceptance'))
from school_teacher_teaching_ratio_acceptance import LocalSql,save,sha,target,TABLES,COLUMNS,canonical_schema
from original_oracle import original,verify_source,project,PROFILES

def manifests(a):
 profiles=json.loads((a.normalized/'profiles.json').read_text());assert [(x['profile'],x['retained'])for x in profiles]==PROFILES
 result=[]
 for entry in profiles:
  path=Path(entry['manifestPath']);m=json.loads(path.read_text());assert sha(m['sourcePath'])==m['sourceSha256']and sha(m['outputPath'])==m['outputSha256']and sha(m['configPath'])==m['configSha256'];m.update(profile=entry['profile'],sourceRows=entry['retained'],originalRows=entry['sourceRows'],manifestPath=str(path));verify_source(m);result.append(m)
 return result

def replay(a):
 target(a)
 if not a.cli.is_file():raise ValueError('CLI assembly must exist before any DB action.')
 ms=manifests(a);a.output.mkdir(parents=True,exist_ok=False);sql=LocalSql(a)
 assert sql.container=='4773eb165169b818d7ee359d60c49139274d1c2296281bf248a0fbab0b3b94c7'
 empty=sql.state();save(a.output/'initial-state.json',empty)
 baseline=json.loads(a.baseline.read_text(),parse_float=Decimal);assert empty==baseline
 assert [len(x)for x in empty['rows']]==[1789,7153]and empty['sequence']==0 and [x['last']for x in empty['identities']]==[3312,10245]
 queries={}
 for t in TABLES:
  queries[t+'-schema']=f"SELECT c.name,TYPE_NAME(c.user_type_id) sql_type,c.max_length,c.is_nullable,c.precision,c.scale,c.is_identity,CASE WHEN TYPE_NAME(c.user_type_id)='varchar' THEN CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')) ELSE 0 END code_page FROM sys.columns c WHERE c.object_id=OBJECT_ID('dbo.{t}') ORDER BY c.column_id FOR JSON PATH"
  queries[t+'-pk']=f"SELECT c.name,ic.key_ordinal FROM sys.indexes ix JOIN sys.index_columns ic ON ix.object_id=ic.object_id AND ix.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ix.object_id=OBJECT_ID('dbo.{t}') AND ix.is_primary_key=1 ORDER BY ic.key_ordinal FOR JSON PATH"
 queries.update({'university':"SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'current':"SELECT * FROM OPENDATA_B_SBRD_UNIVERSITY_MTL ORDER BY STAT_UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'combo':"SELECT * FROM SSYS_COMBOBOX_LIST ORDER BY DATA_TYPE,DATA_ID FOR JSON PATH,INCLUDE_NULL_VALUES",'period':"SELECT * FROM SYS_B_PERIOD ORDER BY PERIOD_KEY FOR JSON PATH,INCLUDE_NULL_VALUES",'master':"SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES"})
 refs={k:sql.execute(q,True)for k,q in queries.items()}
 for k,v in refs.items():
  save(a.output/(k+'-before.json'),v)
 for t in TABLES:
  assert refs[t+'-schema']==canonical_schema(t);assert refs[t+'-pk']==[dict(name='rpt_seq',key_ordinal=1)]
 universities={r['UNIVERSITY_ID']:r['UNIVERSITY_KEY'].strip()for r in refs['university']if r['ACTIVE']=='Y'and r['IS_OLD']!='Y'};periods={(int(r['YEAR']),int(r['SEMESTER'])):r['PERIOD_KEY'].strip()for r in refs['period']};assert {r[2].zfill(4)for m in ms for r in original(m['sourcePath'],m['profile'])['retained']} <= set(universities);assert set(periods)=={(113,2),(114,1)}
 expected=[project(m,universities,periods)for m in ms]
 for m,e in zip(ms,expected):save(a.output/(m['profile']+'-rawxml-oracle.json'),e)
 sentinel=empty
 for m in ms:save(a.output/(m['profile']+'-source-reconciliation.json'),verify_source(m))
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
   assert outcome['sourceRowCount']==m['originalRows']and outcome['preparedRowCount']==m['sourceRows']*5 and outcome['issues']==[];assert [t['stage']for t in outcome['stageTraces']]==['ReadSource','Validate','ApplyBusinessRules','ShapeTarget','PrepareWrite','Commit','ProjectResult']
  return outcome,artifact,begin,end
 for i,m in enumerate(ms):
  before=sql.state();save(a.output/(m['profile']+'-json.before.json'),before);_,artifact,_,_=invoke(i,m['profile']+'-json','json');data=json.loads(artifact.read_text(),parse_float=Decimal);assert [data['writePlan']['ratioRows'],data['writePlan']['allocationRows']]==expected[i];assert data['persistence']['hasDatabaseSideEffects']is False;after=sql.state();save(a.output/(m['profile']+'-json.after.json'),after);assert after==before;save(a.output/(m['profile']+'-json-comparison.json'),dict(all11RatioAnd9DetailFields=True,databaseUnchanged=True,ratioRows=len(expected[i][0]),detailRows=len(expected[i][1])))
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
 manifests(a);final=sql.state();assert final['sequence']==0 and all(sentinel['rows'][t][0]in final['rows'][t]for t in range(2));assert [len(x)for x in final['rows']]==[len(sentinel['rows'][0])+3*sum(count for _,count in PROFILES),len(sentinel['rows'][1])+12*sum(count for _,count in PROFILES)];save(a.output/'final-state.json',final)
 receipt=dict(success=True,endpoint=a.endpoint,database=a.database,containerId=sql.container,finalRows=[len(x)for x in final['rows']],finalSequence=0,finalIdentities=final['identities'],replays=records,rollbacks=rollbacks,sourceHashesUnchanged=True,sourceNumericOracle='RAW_XML_DECIMAL',flatPrecisionEvidence='rawXML_NPOI_final2dp_locked',correction='INDEPENDENT_APPEND_NOT_MERGED_LATEST_DATASET',formalSchema='NOT_VERIFIED',formalReferences='NOT_RUN',referenceMode='SIMULATED_SOURCE_DERIVED',identityOverlay='BOTH_SYNTHETIC_IDENTITY_1_1',nonidentityTargets='NOT_SUPPORTED');receipt['baselineRows']=[len(x)for x in sentinel['rows']];receipt['baselineIdentities']=sentinel['identities'];receipt['profiles']=[dict(profile=m['profile'],sourcePath=m['sourcePath'],sourceSha256=m['sourceSha256'],manifestPath=m['manifestPath'],sourceRows=m['originalRows'],retained=m['sourceRows'])for m in ms];receipt['files']={str(p.resolve()):sha(p)for p in a.output.rglob('*')if p.is_file()and p.name!='appsettings.local.json'};save(a.output/'receipt.json',receipt);return dict(success=True,finalRows=receipt['finalRows'],receiptSha256=sha(a.output/'receipt.json'))
if __name__=='__main__':
 p=argparse.ArgumentParser()
 for name in ['output','normalized','settings','cli','baseline']:p.add_argument('--'+name,type=Path,required=True)
 p.add_argument('--endpoint',default='127.0.0.1,14384');p.add_argument('--database',default='IPWEB_SCHOOL17_FLATTEN_20261006');p.add_argument('--container',default='udb-acceptance-school17-flatten-20261006');a=p.parse_args();print(json.dumps(replay(a),ensure_ascii=False))
