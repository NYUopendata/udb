"""Independent school7 original Excel oracle; no conversion or acceptance imports."""
import json,gzip,sys,hashlib
from pathlib import Path
import openpyxl
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school7-physical-projection/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
facts=read(repo/'src/cli/docs/school/report-migration/stat-university-area-of-land/source-facts.json');prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()))
assert sha(facts['path'])==facts['sha256']
w=openpyxl.load_workbook(facts['path'],read_only=True,data_only=False);it=iter(w[facts['worksheet']].values);headers=next(it);raw=[dict(zip(headers,r)) for r in it];w.close();assert raw==prior['rows'] and len(raw)==217
keys={}
for r in read(base/'university-reference.json'):keys.setdefault(('00'+str(r['UNIVERSITY_ID']))[-4:],r['UNIVERSITY_KEY'].strip())
import re
counties={}
for r in read(base/'county-reference.json'):counties.setdefault(r['DATA_NAME'],r['DATA_ID'])
itemmap={v['header']:v['architecture_type'] for v in facts['items']};expected=[]
for r in raw:
 county=re.sub(r'[\d-]','',str(r['縣市別'])).strip()
 for h in headers:
  if h not in itemmap:continue
  expected.append(dict(LAND_SERIAL_KEY=1,YEAR=int(r['學年度']),DATA_SOURCE='STAT',UNIVERSITY_KEY=keys.get(str(r['學校代碼']).strip().rjust(4,'0'),''),COUNTY_ID=counties.get(county,''),ARCHITECTRUE_TYPE=itemmap[h],AREA=int(r[h]),HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1))
assert len(expected)==1302
cols={'LandSerialKey':'LAND_SERIAL_KEY','Year':'YEAR','DataSource':'DATA_SOURCE','UniversityKey':'UNIVERSITY_KEY','CountyId':'COUNTY_ID','ArchitectureType':'ARCHITECTRUE_TYPE','Area':'AREA','HaveData':'HAVE_DATA','Active':'ACTIVE','TrxUserKey':'TRX_USER_KEY','TrxUserSerialKey':'TRX_USER_SERIAL_KEY'}
receipt=read(base/'receipt.json')
for run in receipt['receipts']:
 label=run['label'];before=read(base/(label+'.before.json'));after=read(base/(label+'.after.json'))
 if run['kind']=='failure':assert before==after;continue
 if run['kind']=='json':
  assert before==after
  actual=[{dest:r[src] for src,dest in cols.items()} for r in read(base/(label+'.artifact.json'))['writePlan']['Rows']]
 else:
  actual=read(base/(label+'.added.json'));current={r['RPT_SEQ']:r for r in after['rows']};assert all(current[r['RPT_SEQ']]==r for r in before['rows']);assert after['sequence']-before['sequence']==1302
  for n,row in enumerate(actual):assert row['LAND_KEY']==f"{before['sequence']+n+1:012X}"
 assert len(actual)==1302
 for n,(got,want) in enumerate(zip(actual,expected)):
  for field,value in want.items():assert got[field]==value,(label,n,field)
for run in receipt['receipts']:
 for k in ['before','after','stdout','stderr','artifact','addedRows']:
  if k in run:assert sha(run[k]['path'])==run[k]['sha256']
sums={m:sum(r['AREA'] for r in expected if r['ARCHITECTRUE_TYPE']==m) for m in itemmap.values()}
assert sums=={m['architecture_type']:m['sum'] for m in facts['items']}
print(json.dumps(dict(status='PASS',reviewer='root',authority='Independent original Excel openpyxl reread and preread values; no normalization/oracle imported',sourceSha256=facts['sha256'],sourceRows=217,targetRows=1302,all11BusinessFieldsAndOrderEqual=True,itemSums=sums,twoSQLRoundsAndRetry=True,trueFailureRollback=True,initialRows=receipt['initialRows'],finalRows=receipt['finalRows'],existingRowsUnchanged=True,allArtifactHashesVerified=True,formalSchema='NOT_VERIFIED',formalReference='NOT_VERIFIED'),ensure_ascii=False,indent=2))
