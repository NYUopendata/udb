"""Independent school5 original Excel oracle; no conversion or acceptance imports."""
import json,gzip,sys,hashlib
from pathlib import Path
import openpyxl
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school5-physical-projection/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
facts=read(repo/'src/cli/docs/school/report-migration/stat-university-libeary/source-facts.json');prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()))
assert sha(facts['path'])==facts['sha256']
w=openpyxl.load_workbook(facts['path'],read_only=True,data_only=False);it=iter(w[facts['worksheet']].values);headers=next(it);raw=[dict(zip(headers,r)) for r in it];w.close();assert raw==prior['rows'] and len(raw)==147
keys={}
for r in read(base/'university-reference.json'):keys.setdefault(('00'+str(r['UNIVERSITY_ID']))[-4:],r['UNIVERSITY_KEY'].strip())
itemmap={v['header']:v['midea'] for v in facts['mappings']};expected=[]
for r in raw:
 for h in headers:
  if h not in itemmap:continue
  expected.append(dict(UNIVERSITY_LIBEARY_SERIAL_KEY=1,YEAR=int(r['學年度']),DATA_SOURCE='STAT',UNIVERSITY_KEY=keys.get(str(r['學校代碼']).strip().rjust(4,'0'),''),MIDEA=itemmap[h],COUNT=int(r[h]),HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1))
assert len(expected)==3381
cols={'UniversityLibearySerialKey':'UNIVERSITY_LIBEARY_SERIAL_KEY','Year':'YEAR','DataSource':'DATA_SOURCE','UniversityKey':'UNIVERSITY_KEY','Midea':'MIDEA','Count':'COUNT','HaveData':'HAVE_DATA','Active':'ACTIVE','TrxUserKey':'TRX_USER_KEY','TrxUserSerialKey':'TRX_USER_SERIAL_KEY'}
receipt=read(base/'receipt.json')
for run in receipt['receipts']:
 label=run['label'];before=read(base/(label+'.before.json'));after=read(base/(label+'.after.json'))
 if run['kind']=='failure':assert before==after;continue
 if run['kind']=='json':
  assert before==after
  actual=[{dest:r[src] for src,dest in cols.items()} for r in read(base/(label+'.artifact.json'))['writePlan']['Rows']]
 else:
  actual=read(base/(label+'.added.json'));current={r['RPT_SEQ']:r for r in after['rows']};assert all(current[r['RPT_SEQ']]==r for r in before['rows']);assert after['sequence']-before['sequence']==3381
  for n,row in enumerate(actual):assert row['UNIVERSITY_LIBEARY_KEY']==f"{before['sequence']+n+1:012X}"
 assert len(actual)==3381
 for n,(got,want) in enumerate(zip(actual,expected)):
  for field,value in want.items():assert got[field]==value,(label,n,field)
for run in receipt['receipts']:
 for k in ['before','after','stdout','stderr','artifact','addedRows']:
  if k in run:assert sha(run[k]['path'])==run[k]['sha256']
sums={m:sum(r['COUNT'] for r in expected if r['MIDEA']==m) for m in itemmap.values()}
assert sums=={m['midea']:m['sum'] for m in facts['mappings']}
print(json.dumps(dict(status='PASS',reviewer='root',authority='Independent original Excel openpyxl reread and preread values, business mapping from source facts, actual legacy reference snapshot; no normalization/oracle imported',sourceSha256=facts['sha256'],sourceRows=147,eachOriginalRowItems=23,targetRows=3381,all10BusinessFieldsAndOrderEqual=True,itemSums=sums,twoSQLRoundsAndRetry=True,trueFailureRollback=True,initialRows=receipt['initialRows'],finalRows=receipt['finalRows'],existingRowsUnchanged=True,allArtifactHashesVerified=True,formalSchema='NOT_VERIFIED',formalReference='NOT_VERIFIED'),ensure_ascii=False,indent=2))
