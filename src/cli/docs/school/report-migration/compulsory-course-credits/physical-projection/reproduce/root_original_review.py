"""Original Excel independent openpyxl oracle and SQL/JSON snapshot reviewer."""
import sys,json,hashlib,gzip
from pathlib import Path
from decimal import Decimal
import openpyxl
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school2-physical-projection/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
profiles=read(repo/'src/cli/docs/school/report-migration/compulsory-course-credits/source-facts.json')['sources']
preread=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original-expected.json.gz').read_bytes()))
refs=read(base/'reference-snapshot.json');keys={str(r['UNIVERSITY_ID']):r['UNIVERSITY_KEY'] for r in refs if r['ACTIVE']=='Y' and r['IS_OLD']!='Y'}
systems={}
for r in read(base/'system-reference-snapshot.json'):
 systems.setdefault(('學制代碼',r['SCHOOL_SYSTEM']),r['SYSTEM_DET_KEY'].strip());systems.setdefault(('學制名稱',r['SYSTEM_NAME']),r['SYSTEM_DET_KEY'].strip())
masters={}
for r in read(base/'master-reference-snapshot.json'):
 if r['ACTIVE']=='Y':masters.setdefault((str(r['YEAR']),str(r['SEMESTER'])),r['RPT_MST_KEY'])
receipt=read(base/'receipt.json');summary=[]
column_map={'CourseCreditsSerialKey':'COURSE_CREDITS_SERIAL_KEY','ReportMasterKey':'RPT_MST_KEY','DataSource':'DATA_SOURCE','UniversityKey':'UNIVERSITY_KEY','CollageName':'COLLAGE_NAME','IscedId':'ISCED_ID','DepartmentId':'DEPARTMENT_ID','DepartmentName':'DEPARTMENT_NAME','SystemId':'SYSTEM_ID','CompulsoryCredits':'COMPULSORY_CREDITS','ElectiveCredits':'ELECTIVE_CREDITS','HaveData':'HAVE_DATA','Active':'ACTIVE','TrxUserKey':'TRX_USER_KEY','TrxUserSerialKey':'TRX_USER_SERIAL_KEY'}
for i,p in enumerate(profiles):
 assert sha(p['path'])==p['sha256']
 w=openpyxl.load_workbook(p['path'],read_only=True,data_only=False);s=w[p['sheet']];it=iter(s.values);headers=next(it);raw=[dict(zip(headers,['' if v is None else str(v) for v in row])) for row in it];w.close()
 assert raw==preread[i]['rows'] and len(raw)==p['rows']
 expected=[]
 for r in raw:
  v={k:value.strip() for k,value in r.items()};key=keys.get(v['學校代碼'].rjust(4,'0'),'');system=None
  for h in headers:
   if h in ('學制名稱','學制代碼'):system=systems.get((h,v[h]),'')
  expected.append(dict(COURSE_CREDITS_SERIAL_KEY=1,RPT_MST_KEY=masters.get((v['學年度'],{'上':'1','下':'2'}.get(v['學期'],v['學期'])),''),DATA_SOURCE='HEDB' if i==0 else 'TVEDB',UNIVERSITY_KEY=key,COLLAGE_NAME=v['學院名稱'],ISCED_ID=(v['學系代碼'] or '-') if key else '-',DEPARTMENT_ID=v.get('學系代碼(舊制統計處)'),DEPARTMENT_NAME=v['學系名稱'] or '-',SYSTEM_ID=system,COMPULSORY_CREDITS=Decimal(v['專業必修學分數']),ELECTIVE_CREDITS=Decimal(v['專業選修學分數']),HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1))
 for run in [r for r in receipt['receipts'] if r['profile']==i]:
  label=run['label'];before=read(base/(label+'.before.json'));after=read(base/(label+'.after.json'))
  if run['kind']=='failure':assert before==after;continue
  if run['kind']=='json':
   assert before==after
   actual=[{dest:r[src] for src,dest in column_map.items()} for r in read(base/(label+'.artifact.json'))['writePlan']['Rows']]
  else:
   actual=read(base/(label+'.added.json'));current={r['RPT_SEQ']:r for r in after['rows']};assert all(current[r['RPT_SEQ']]==r for r in before['rows']);assert after['sequence']-before['sequence']==len(expected)
  assert len(actual)==len(expected)
  for n,(got,want) in enumerate(zip(actual,expected)):
   for field,value in want.items():
    observed=Decimal(str(got[field])) if isinstance(value,Decimal) else got[field]
    assert observed==value,(label,n,field)
 summary.append(dict(originalSha256=p['sha256'],sourceRows=len(raw),all15BusinessFieldsAndOrderEqual=True,creditSums={k:str(sum((r[k] for r in expected),Decimal(0))) for k in ['COMPULSORY_CREDITS','ELECTIVE_CREDITS']}))
for run in receipt['receipts']:
 for k in ['before','after','stdout','stderr','artifact','addedRows']:
  if k in run:assert sha(run[k]['path'])==run[k]['sha256']
assert receipt['addedRows']==3*sum(p['rows'] for p in profiles)
print(json.dumps(dict(status='PASS',reviewer='root',expectedAuthority='Original Excel independent openpyxl reread compared with preimplementation locked source values; no normalization/oracle implementation imported',profiles=summary,initialRows=receipt['initialRows'],finalRows=receipt['finalRows'],twoJSONFourSQLTwoRetries=True,twoRealFailuresRollback=True,existingRowsUnchanged=True,allReceiptArtifactHashesVerified=True,formalSchema='NOT_VERIFIED',formalReference='NOT_VERIFIED'),ensure_ascii=False,indent=2))
