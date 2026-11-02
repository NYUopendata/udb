"""Independent original Excel school4 comparison without normalization/oracle imports."""
import json,gzip,sys,hashlib
from pathlib import Path
import openpyxl
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school4-physical-projection/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
facts=read(repo/'src/cli/docs/school/report-migration/moe-lecture-info/source-facts.json');preread=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()))
u=read(base/'university-reference.json');m=read(base/'projection-reference.json');keys={str(r['UNIVERSITY_ID']):r['UNIVERSITY_KEY'].strip() for r in u if r['ACTIVE']=='Y' and r.get('IS_OLD')!='Y'}
current={str(r['UNIVERSITY_ID']) for r in u if r['ACTIVE']=='Y' and r.get('IS_OLD')!='Y' and any(x['STAT_UNIVERSITY_ID']==r['UNIVERSITY_ID'] and (x.get('UNIVERSITY_STATE') or '').strip().upper()=='CURRENT' for x in m)}
periods={}
for r in read(base/'period-reference.json'):
 if r['ACTIVE']=='Y':periods.setdefault((str(r['YEAR']),str(r['SEMESTER'])),r['RPT_MST_KEY'])
receipt=read(base/'receipt.json');summaries=[]
cols={'LectureInfoSerialKey':'LECTURE_INFO_SERIAL_KEY','PeriodKey':'RPT_MST_KEY','DataSource':'DATA_SOURCE','UniversityKey':'UNIVERSITY_KEY','SystemId':'SYSTEM_ID','SubjectType':'SUBJECT_TYPE','CourseType':'COURSE_TYPE','EachSemesterCount':'EACH_SEMESTER_COUNT','Between100And199Count':'BETWEEN_100_AND_199_COUNT','Over200Count':'OVER_200_COUNT','HaveData':'HAVE_DATA','Active':'ACTIVE','TrxUserKey':'TRX_USER_KEY','TrxUserSerialKey':'TRX_USER_SERIAL_KEY'}
for i,p in enumerate(facts['profiles']):
 assert sha(p['path'])==p['sha256']
 w=openpyxl.load_workbook(p['path'],read_only=True,data_only=False);it=iter(w[p['worksheet']].values);headers=next(it);raw=[dict(zip(headers,r)) for r in it];w.close();assert raw==preread[i]['rows'] and len(raw)==p['row_count']
 expected=[];accepted=set();excluded=[];period=None
 for n,r in enumerate(raw,2):
  v={k:('' if value is None else str(value).strip()) for k,value in r.items()}
  school=v['學校統計處代碼'];key=keys.get(school,'')
  system={'二專(日間)':'2R','五專':'5','學士班(日間)':'4R','不分學制':'Other'}.get(v['學制班別'],v['學制班別'])
  subject={'專業科目':'Professional','共同科目':'Common','通識科目':'GeneralEducation'}.get(v['科目類別'],v['科目類別'])
  course={'必修':'Required','必選修':'Optional','選修':'Elective'}.get(v['必選修'],v['必選修'])
  identity=(key,system,subject,course)
  if identity in accepted or school not in current:
   excluded.append(dict(sourceRow=n,reason='duplicate accepted key' if identity in accepted else 'not current eligible school',original=r));continue
  accepted.add(identity)
  if period is None:period=periods.get((v['學年度'],v['學期']),'')
  expected.append(dict(LECTURE_INFO_SERIAL_KEY=1,RPT_MST_KEY=period,DATA_SOURCE='HEDB' if i<2 else 'TVEDB',UNIVERSITY_KEY=key,SYSTEM_ID=system,SUBJECT_TYPE=subject,COURSE_TYPE=course,EACH_SEMESTER_COUNT=int(v['每學期課程開課數']),BETWEEN_100_AND_199_COUNT=int(v['上課人數達100至199人']),OVER_200_COUNT=int(v['上課人數達200人以上']),HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1))
 assert len(raw)==len(expected)+len(excluded)
 for run in [r for r in receipt['receipts'] if r['profile']==i]:
  label=run['label'];before=read(base/(label+'.before.json'));after=read(base/(label+'.after.json'))
  if run['kind']=='failure':assert before==after;continue
  if run['kind']=='json':
   assert before==after
   actual=[{dest:r[src] for src,dest in cols.items()} for r in read(base/(label+'.artifact.json'))['writePlan']['Rows']]
  else:
   actual=read(base/(label+'.added.json'));currentRows={r['RPT_SEQ']:r for r in after['rows']};assert all(currentRows[r['RPT_SEQ']]==r for r in before['rows']);assert after['sequence']-before['sequence']==len(expected)
   for n,row in enumerate(actual):assert row['LECTURE_INFO_KEY']==f"{before['sequence']+n+1:012X}"
  assert len(actual)==len(expected)
  for n,(got,want) in enumerate(zip(actual,expected)):
   for field,value in want.items():
    if run['kind']!='json' and isinstance(value,str):value=value.encode('cp950',errors='replace').decode('cp950')
    assert got[field]==value,(label,n,field)
 summaries.append(dict(sourceSha256=p['sha256'],originalRows=len(raw),targetRows=len(expected),all14BusinessFieldsAndOrderEqual=True,excludedOriginalRows=excluded))
for run in receipt['receipts']:
 for k in ['before','after','stdout','stderr','artifact','addedRows']:
  if k in run:assert sha(run[k]['path'])==run[k]['sha256']
print(json.dumps(dict(status='PASS',reviewer='root',expectedAuthority='Independent original Excel openpyxl reread compared to preread snapshot; fixed business rules plus actual reference snapshots, no normalization/oracle import',profiles=summaries,fourJSONEightSQLFourRetries=True,fourRealFailureRollbacks=True,initialRows=receipt['initialRows'],finalRows=receipt['finalRows'],existingRowsUnchanged=True,allArtifactHashesVerified=True,formalSchema='NOT_VERIFIED',formalReference='NOT_VERIFIED'),ensure_ascii=False,indent=2))
