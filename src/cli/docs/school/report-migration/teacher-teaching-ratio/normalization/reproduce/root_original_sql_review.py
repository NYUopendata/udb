import json,hashlib,gzip
from pathlib import Path
from decimal import Decimal
from datetime import datetime
P=Path('/home/cys/core/projects/udb-school/src/cli/.local/school17-normalization');D=P/'acceptance-final'
def load(p):return json.loads(Path(p).read_text(),parse_float=Decimal)
source={x['source']:x for x in json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()),parse_float=Decimal)}
profiles=load(P/'normalized-final/profiles.json');universities={x['UNIVERSITY_ID']:x['UNIVERSITY_KEY']for x in load(D/'university-before.json')};periods={(str(x['YEAR']),str(x['SEMESTER'])):x['PERIOD_KEY']for x in load(D/'period-before.json')}
ratio_names=['rpt_seq','serial_number','id','data_source','period_key','university_key','full_time_teacher_teaching_ratio','part_time_teacher_teaching_ratio','active','trx_user','trx_user_serial_key']
ratio_json=['rptSeq','serialNumber','id','dataSource','periodKey','universityKey','fullTimeTeacherTeachingRatio','partTimeTeacherTeachingRatio','active','transactionUser','transactionUserSerialKey']
detail_names=['rpt_seq','serial_number','teacher_course_id','teacher_type','course_type','allocation','active','trx_user','trx_user_serial_key']
detail_json=['rptSeq','serialNumber','teacherCourseId','teacherType','courseType','allocation','active','transactionUser','transactionUserSerialKey']
all_new=[[],[]];review=[]
for prof in profiles:
 name=prof['profile'];m=load(prof['manifestPath']);s=source[m['sourcePath']];expected=[[],[]]
 for n,row in enumerate(s['retained']):
  year,sem,code,*v=row['values'];sem={'上':'1','下':'2'}[sem];code=code.zfill(4);id=f'{year}-S20-{code}-{sem}'
  expected[0].append(dict(zip(ratio_names,[n,1,id,'TVEDB' if name.startswith('technical')else'HEDB',periods[(year,sem)],universities[code],Decimal(row['percent2dp'][0]),Decimal(row['percent2dp'][1]),'N','Robot',1])))
  for j,(teacher,course) in enumerate([('Full','Required'),('Full','Elective'),('Part','Required'),('Part','Elective')]):expected[1].append(dict(zip(detail_names,[n*4+j,1,id,teacher,course,int(v[j]),'N','Robot',1])))
 assert load(D/(name+'-json.before.json'))==load(D/(name+'-json.after.json'))
 artifact=load(D/(name+'-json.artifact.json'));assert artifact['persistence']['hasDatabaseSideEffects']is False
 for got,want,keys in zip([artifact['writePlan']['ratioRows'],artifact['writePlan']['allocationRows']],expected,[dict(zip(ratio_names,ratio_json)),dict(zip(detail_names,detail_json))]):
  assert [{k:row[v]for k,v in keys.items()} for row in got]==want
 for label in ['round1-'+name,'round2-'+name,name+'-retry']:
  before=load(D/(label+'.before.json'));after=load(D/(label+'.after.json'));rows=load(D/(label+'.rows.json'));proc=load(D/(label+'.process.json'));assert proc['exit']==0;assert before['sequence']==after['sequence']==0
  assert load(D/(label+'.connection-pin.json'))['connections']=={k:{'server':'127.0.0.1,14384','database':'IPWEB_SCHOOL17_FLATTEN_20261006'}for k in ['OPENDATA','ULIST']}
  begin=datetime.fromisoformat(proc['begin']);end=datetime.fromisoformat(proc['end']);clock=set()
  for t in range(2):
   assert len(rows[t])==len(expected[t]);assert after['rows'][t]==before['rows'][t]+rows[t]
   first=before['identities'][t]['last']+1
   assert after['identities'][t]['last']==first+len(rows[t])-1
   for n,(got,want) in enumerate(zip(rows[t],expected[t])):
    assert got==dict(want,rpt_seq=first+n,trx_date=got['trx_date'])
    assert begin<=datetime.strptime(got['trx_date'],'%Y/%m/%d %H:%M:%S')<=end;clock.add(got['trx_date'])
   all_new[t].extend(rows[t])
  assert len(clock)==1
 before=load(D/(name+'-rollback-before.json'));after=load(D/(name+'-rollback-after.json'));dropped=load(D/(name+'-rollback-after-drop.json'));retry=load(D/(name+'-retry.before.json'))
 assert before['rows']==after['rows'] and before['sequence']==after['sequence']==0 and after==dropped==retry
 assert all(after['identities'][t]['last']>before['identities'][t]['last']for t in range(2))
 assert load(D/(name+'-rollback.process.json'))['exit']==2
 review.append({'profile':name,'sourceRows':len(expected[0]),'jsonFields':True,'sqlAll12And10Fields':True,'roundsAndRetry':3,'rollbackBothTablesAndSequence':True,'identityGapsPreserved':True})
final=load(D/'final-state.json');sentinel=load(D/'initial-state.json')
assert list(map(len,final['rows']))==[3577,14305];assert final['sequence']==0
for t in range(2):assert sorted(all_new[t]+sentinel['rows'][t],key=lambda x:x['rpt_seq'])==final['rows'][t]
for name in ['university','current','combo','period','master','SIRD_REGULAR_ADJUNCT_TEACHER_RATIO-schema','SIRD_REGULAR_COURSE_TEACHING_ALLOCATION-schema','SIRD_REGULAR_ADJUNCT_TEACHER_RATIO-pk','SIRD_REGULAR_COURSE_TEACHING_ALLOCATION-pk']:
 assert load(D/(name+'-before.json'))==load(D/(name+'-after.json'))
receipt=load(D/'receipt.json')
for p,h in receipt['files'].items():assert hashlib.sha256(Path(p).read_bytes()).hexdigest()==h,p
rc={'success':True,'rootIndependentSourceXmlOracle':True,'profiles':review,'finalRows':[3577,14305],'finalIdentities':[x['last'] for x in final['identities']],'sentinelAndReferencesUnchanged':True,'sourceHashesUnchanged':all(hashlib.sha256(Path(x['source']).read_bytes()).hexdigest()==x['sourceSha256']for x in source.values()),'scope':'isolated synthetic references and identities, not formal DB acceptance'}
(P/'root-reproduce/sql-review.json').write_text(json.dumps(rc,ensure_ascii=False,indent=2)+'\n');print(json.dumps(rc))
