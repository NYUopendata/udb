from pathlib import Path
import json,hashlib,collections
from datetime import datetime
from decimal import Decimal
from openpyxl import load_workbook
base=Path('/tmp/udb-school15-evidence');p=base/'acceptance'
def read(n):return json.loads((p/n).read_text(),parse_float=Decimal)
def text(v):return str(v if v is not None else '').strip()
keys={('00'+str(a['UNIVERSITY_ID']))[-4:]:a['UNIVERSITY_KEY'].strip() for a in read('university-reference.json')}
masters={str(a['YEAR']):a['RPT_MST_KEY'] for a in read('master-reference.json') if a['SEMESTER']==1 and a['ACTIVE']=='Y'}
systems=read('system-reference.json');codes={a['SCHOOL_SYSTEM']:a['SYSTEM_DET_KEY'].strip() for a in systems};names={a['SYSTEM_NAME']:a['SYSTEM_DET_KEY'].strip() for a in systems}
fields=dict(RPT_SEQ='rptSeq',DATA_SOURCE='dataSource',RPT_MST_KEY='reportMasterKey',UNIVERSITY_KEY='universityKey',TEACHING_UNIT_CHINESE_NAME='teachingUnitChineseName',ISCED_ID='iscedId',EDU_SYSTEM_ID='eduSystemId',TEACHING_LANGUAGE='teachingLanguage',DOMESTIC_STUDENT_MALE_COUNT='domesticStudentMaleCount',DOMESTIC_STUDENT_FEMALE_COUNT='domesticStudentFemaleCount',FOREIGN_STUDENT_MALE_COUNT='foreignStudentMaleCount',FOREIGN_STUDENT_FEMALE_COUNT='foreignStudentFemaleCount',FULL_TIME_TEACHER='fullTimeTeacher',PART_TIME_TEACHER='partTimeTeacher',HAVE_DATA='haveData',ACTIVE='active',TRX_USER_KEY='trxUserKey',TRX_USER_SERIAL_KEY='trxUserSerialKey')
counts=dict(zip(['本國學生男','本國學生女','境外學生男','境外學生女','專任師資','兼任師資'],['DOMESTIC_STUDENT_MALE_COUNT','DOMESTIC_STUDENT_FEMALE_COUNT','FOREIGN_STUDENT_MALE_COUNT','FOREIGN_STUDENT_FEMALE_COUNT','FULL_TIME_TEACHER','PART_TIME_TEACHER']))
expected={};stats={};projections=[]
for profile,count in [('hedb',268),('tvedb',168)]:
 m=json.loads((base/'normalized'/f'{profile}.manifest.json').read_text());raw=Path(m['sourcePath']);norm=Path(m['outputPath']);assert raw.read_bytes()==norm.read_bytes() and hashlib.sha256(raw.read_bytes()).hexdigest()==m['sourceSha256']==m['outputSha256']
 w=load_workbook(raw,read_only=True,data_only=True);vv=list(w.worksheets[0].values);headers=list(map(text,vv[0]));rows=[dict(zip(headers,map(text,v))) for v in vv[1:] if any(x is not None for x in v)];assert len(rows)==count;out=[]
 for sourceidx,a in enumerate(rows,2):
  system=''
  for h in headers:
   if h=='學制代碼':system=codes.get(a[h],'')
   if h=='學制名稱':system=names.get(a[h],'')
  e=dict(RPT_SEQ=len(out),DATA_SOURCE=profile.upper(),RPT_MST_KEY=masters[a['學年度']],UNIVERSITY_KEY=keys[a['學校代碼'].zfill(4)],TEACHING_UNIT_CHINESE_NAME=a['學系名稱'],ISCED_ID=a['新制學系代碼'],EDU_SYSTEM_ID=system,TEACHING_LANGUAGE=a['授課語言'],HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1)
  for h,col in counts.items():e[col]=int(a[h]) if h in a else 0
  if profile=='tvedb':assert '專任師資' not in a and '兼任師資' not in a
  changed=e['TEACHING_UNIT_CHINESE_NAME'].replace('\uf9e4','理').replace('\uf969','數')
  if changed!=e['TEACHING_UNIT_CHINESE_NAME']:projections.append(dict(profile=profile,sourceRow=sourceidx,source=e['TEACHING_UNIT_CHINESE_NAME'],sql=changed))
  out.append(e)
 w.close();expected[profile]=out;stats[profile]=dict(source=count,rows=len(out),numericSums={col:sum(a[col] for a in out) for col in counts.values()});artifact=read(profile+'-json.artifact.json');assert not artifact['persistence']['hasDatabaseSideEffects'];actual=artifact['writePlan']['rows'];assert len(actual)==count
 for i,(got,want) in enumerate(zip(actual,out)):
  assert len(got)==18
  for col,name in fields.items():assert got[name]==want[col],(profile,i,col)
assert len(projections)==1 and projections[0]['profile']=='hedb' and projections[0]['sourceRow']==139
receipt=read('receipt.json');checks=[]
for batch in receipt['replays']:
 label=batch['label'];profile='tvedb' if 'tvedb' in label else 'hedb';rows=read(label+'.rows.json');proc=read(label+'.process.json');assert proc['exit']==0 and len(rows)==len(expected[profile]);assert batch['sequenceAfter']==batch['sequenceBefore']+len(rows)
 for i,(got,want) in enumerate(zip(rows,expected[profile])):
  assert len(got)==19
  for k,v in want.items():
   value=batch['sequenceBefore']+i if k=='RPT_SEQ' else v.replace('\uf9e4','理').replace('\uf969','數') if k=='TEACHING_UNIT_CHINESE_NAME' else v
   assert got[k]==value,(label,i,k,got[k],value)
  dt=datetime.fromisoformat(got['TRX_DATE']);assert dt.microsecond==0 and datetime.fromisoformat(proc['begin'])<=dt<=datetime.fromisoformat(proc['end'])
 checks.append(dict(label=label,rows=len(rows)))
for profile in expected:
 assert read(profile+'-rollback-before.json')==read(profile+'-rollback-after.json');assert read(profile+'-rollback.process.json')['exit']==2
for name in ['schema','pk','university-reference','master-reference','system-reference']:assert read(name+'.json')==read(name+'-after.json')
for f in p.glob('*.connection-pin.json'):
 a=json.loads(f.read_text());assert a['capturedBeforeProcess'] and a['environment']=='Test';assert all(x=={'server':'127.0.0.1,14379','database':'IPWEB_SCHOOL15_20261006'} for x in a['connections'].values())
for f in p.glob('*.process.json'):
 proc=read(f.name)
 if proc['exit']==0:
  outcome=read(f.name.replace('.process.json','.stdout.log'));ds=outcome['diagnostics'];assert len(ds)==(1 if 'hedb' in f.name else 0)
  if ds:assert ds[0]['code']=='LegacyVarcharBestFitProjection'
final=read('final-state.json');assert len(final['rows'])==final['sequence']==1309
byseq={a['RPT_SEQ']:a for a in final['rows']};assert len(byseq)==1309
for a in read('sentinel.json')['rows']:assert byseq[a['RPT_SEQ']]==a
for b in receipt['replays']:
 for a in read(b['label']+'.rows.json'):assert byseq[a['RPT_SEQ']]==a
result=dict(status='PASS',reader='root independent openpyxl explicit field mapping; no worker oracle imports',profiles=stats,sourceByteCopy='PASS',json18FieldsRawUnicode='PASS',sql19FieldsWithApprovedProjection='PASS',irreversibleProjections=projections,teacherDefaults='TVEDB two missing fields explicitly zero; not source facts',batches=checks,rollbackSnapshots='PASS',schemaPkReferencesUnchanged=True,connectionPins='PASS',sentinelUnchanged=True,finalRows=1309,finalSequence=1309,scope='113 third-delivery two profiles; nonidentity allocatedRptSeq overlay; one explicit CP950 irreversible field; formalFramework not run')
(base/'root-independent-review.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps(result,ensure_ascii=False))
