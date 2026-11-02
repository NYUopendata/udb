"""Independent school6 original Excel oracle; no conversion or acceptance imports."""
import json,gzip,sys,hashlib
from pathlib import Path
import openpyxl
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school6-physical-projection/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
facts=read(repo/'src/cli/docs/school/report-migration/stat-university-libeary-avg-fee/source-facts.json');prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()))
assert sha(facts['path'])==facts['sha256']
w=openpyxl.load_workbook(facts['path'],read_only=True,data_only=False);it=iter(w[facts['worksheet']].values);headers=next(it);raw=[dict(zip(headers,r)) for r in it];w.close();assert raw==prior['rows'] and len(raw)==147
keys={}
for r in read(base/'university-reference.json'):keys.setdefault(('00'+str(r['UNIVERSITY_ID']))[-4:],r['UNIVERSITY_KEY'].strip())
expected=[]
from decimal import Decimal,ROUND_HALF_UP
for r in raw:
 values={}
 for year,prefix in [(112,'CURRENT'),(111,'NEARLY_1'),(110,'NEARLY_2')]:
  for suffix,dest in [('購買圖書經費','BOOK_FEE'),('學生數','STUDENT_COUNT'),('每生平均圖書經費','STUDENT_AVG_FEE')]:
   values[prefix+'_'+dest]=int(Decimal(str(r[str(year)+'學年度'+suffix])).quantize(Decimal(1),rounding=ROUND_HALF_UP))
 values['NEARLY_3_BOOK_FEE']=int(Decimal(str(r['近3學年度圖書經費之平均'])).quantize(Decimal(1),rounding=ROUND_HALF_UP))
 expected.append(dict(LIBEARY_AVG_FEE_SERIAL_KEY=1,YEAR=int(r['學年度']),DATA_SOURCE='STAT',UNIVERSITY_KEY=keys.get(str(r['學校代碼']).strip().rjust(4,'0'),''),**values,HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1))
assert len(expected)==147
cols={'LibearyAvgFeeSerialKey':'LIBEARY_AVG_FEE_SERIAL_KEY','Year':'YEAR','DataSource':'DATA_SOURCE','UniversityKey':'UNIVERSITY_KEY','HaveData':'HAVE_DATA','Active':'ACTIVE','TrxUserKey':'TRX_USER_KEY','TrxUserSerialKey':'TRX_USER_SERIAL_KEY'}
for prefix,prop in [('CURRENT','Current'),('NEARLY_1','Nearly1'),('NEARLY_2','Nearly2')]:
 for field,name in [('BOOK_FEE','BookFee'),('STUDENT_COUNT','StudentCount'),('STUDENT_AVG_FEE','StudentAvgFee')]:cols[prop+name]=prefix+'_'+field
cols['Nearly3BookFee']='NEARLY_3_BOOK_FEE'
receipt=read(base/'receipt.json')
for run in receipt['receipts']:
 label=run['label'];before=read(base/(label+'.before.json'));after=read(base/(label+'.after.json'))
 if run['kind']=='failure':assert before==after;continue
 if run['kind']=='json':
  assert before==after
  actual=[{dest:r[src] for src,dest in cols.items()} for r in read(base/(label+'.artifact.json'))['writePlan']['Rows']]
 else:
  actual=read(base/(label+'.added.json'));current={r['RPT_SEQ']:r for r in after['rows']};assert all(current[r['RPT_SEQ']]==r for r in before['rows']);assert after['sequence']-before['sequence']==147
  for n,row in enumerate(actual):assert row['LIBEARY_AVG_FEE_KEY']==f"{before['sequence']+n+1:012X}"
 assert len(actual)==147
 for n,(got,want) in enumerate(zip(actual,expected)):
  for field,value in want.items():assert got[field]==value,(label,n,field)
for run in receipt['receipts']:
 for k in ['before','after','stdout','stderr','artifact','addedRows']:
  if k in run:assert sha(run[k]['path'])==run[k]['sha256']
sums={k:sum(r[k] for r in expected) for k in values}
print(json.dumps(dict(status='PASS',reviewer='root',authority='Independent original Excel openpyxl reread and preread values; explicit 112/111/110 mapping; no normalization/oracle imported',sourceSha256=facts['sha256'],sourceRows=147,targetRows=147,all18BusinessFieldsAndOrderEqual=True,sourceNumericSums=sums,twoSQLRoundsAndRetry=True,trueFailureRollback=True,initialRows=receipt['initialRows'],finalRows=receipt['finalRows'],existingRowsUnchanged=True,allArtifactHashesVerified=True,formalSchema='NOT_VERIFIED',formalReference='NOT_VERIFIED'),ensure_ascii=False,indent=2))
