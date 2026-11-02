"""Independent original openpyxl projection; no normalization or acceptance oracle imports."""
import json,gzip,sys,hashlib
from pathlib import Path
from decimal import Decimal,ROUND_HALF_UP
import openpyxl
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school3-physical-projection/acceptance-final'
def read(p):return json.loads(Path(p).read_text(),parse_float=Decimal)
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
facts=read(repo/'src/cli/docs/school/report-migration/graduate-credit-structure/source-facts.json')
preread=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()))
keys={str(r['UNIVERSITY_ID']):r['UNIVERSITY_KEY'] for r in read(base/'reference-snapshot.json') if r['ACTIVE']=='Y' and r['IS_OLD']!='Y'}
systems={}
for r in read(base/'system-reference-snapshot.json'):
 systems.setdefault(('學制代碼',r['SCHOOL_SYSTEM']),r['SYSTEM_DET_KEY'].strip());systems.setdefault(('學制名稱',r['SYSTEM_NAME']),r['SYSTEM_DET_KEY'].strip())
receipt=read(base/'receipt.json');summaries=[]
cols={'CreditStructureSerialKey':'CREDIT_STRUCTURE_SERIAL_KEY','Year':'YEAR','DataSource':'DATA_SOURCE','UniversityKey':'UNIVERSITY_KEY','CollageName':'COLLAGE_NAME','IscedId':'ISCED_ID','DepartmentId':'DEPARTMENT_ID','DepartmentName':'DEPARTMENT_NAME','SystemId':'SYSTEM_ID','Class':'CLASS','SubjectType':'SUBJECT_TYPE','Credits':'CREDITS','HaveData':'HAVE_DATA','Active':'ACTIVE','TrxUserKey':'TRX_USER_KEY','TrxUserSerialKey':'TRX_USER_SERIAL_KEY'}
def display(v):
 if v is None:return None
 if isinstance(v,(int,float)):
  d=Decimal(format(float(v),'.15g'));assert abs(d)<Decimal('100000000') and d*100==(d*100).to_integral_value();return format(d,'f')
 return str(v)
for i,p in enumerate(facts['sources']):
 assert sha(p['path'])==p['sha256']
 w=openpyxl.load_workbook(p['path'],read_only=True,data_only=False);s=w[p['sheet']];it=iter(s.values);headers=next(it);raw=[dict(zip(headers,r)) for r in it];w.close()
 assert raw==preread[i]['rows'] and len(raw)==p['rows']
 expected=[];excluded=[];budget=len(raw)
 for ordinal,r in enumerate(raw):
  v={h:(display(x).strip() if x is not None else None) for h,x in r.items()}
  name=v['學系名稱'];total=Decimal(v['畢業總學分數'].replace(',',''))
  if '中心' in name or ('不分' in name and total==0):
   excluded.append(dict(sourceRow=ordinal+2,areaOrdinal=ordinal,reason='name contains 中心' if '中心' in name else 'name contains 不分 and Total=0',original=r));continue
  system=None
  for h in headers:
   if h in ('學制代碼','學制名稱'):system=systems.get((h,v[h]),'')
  for h in headers:
   if h not in facts['credit_mapping']:continue
   cls,sub=facts['credit_mapping'][h]
   expected.append(dict(CREDIT_STRUCTURE_SERIAL_KEY=1,YEAR=v['學年度'],DATA_SOURCE='HEDB' if i==0 else 'TVEDB',UNIVERSITY_KEY=keys.get(v['學校代碼'].rjust(4,'0'),''),COLLAGE_NAME=v.get('學院名稱'),ISCED_ID=v.get('學系代碼(新制統計處代碼)'),DEPARTMENT_ID=v.get('學系代碼(舊制統計處)') or '-',DEPARTMENT_NAME=name,SYSTEM_ID=system,CLASS=cls,SUBJECT_TYPE=sub,CREDITS=Decimal(v[h].replace(',','')),HAVE_DATA='Y',ACTIVE='N',TRX_USER_KEY='Robot',TRX_USER_SERIAL_KEY=1,areaOrdinal=ordinal))
 assert len(expected)==p['target_rows'] and len(raw)-len(excluded)==p['eligible_rows']
 for run in [r for r in receipt['receipts'] if r['profile']==i]:
  label=run['label'];before=read(base/(label+'.before.json'));after=read(base/(label+'.after.json'))
  if run['kind']=='failure':assert before==after;continue
  if run['kind']=='json':
   assert before==after
   plan=read(base/(label+'.artifact.json'))['writePlan'];assert plan['AreaAllocationCount']==budget;actual=plan['Rows']
   for n,(got,want) in enumerate(zip(actual,expected)):
    assert got['AreaOrdinal']==want['areaOrdinal'] and got['AreaId']=='' and got['CreditStructureKey']=='' and got['RptSeq']==n
   actual=[{**{dest:r[src] for src,dest in cols.items()},'areaOrdinal':r['AreaOrdinal']} for r in actual]
  else:
   actual=read(base/(label+'.added.json'));current={r['RPT_SEQ']:r for r in after['rows']};assert all(current[r['RPT_SEQ']]==r for r in before['rows']);assert after['sequence']-before['sequence']==budget+len(expected)
   for n,(got,want) in enumerate(zip(actual,expected)):
    assert got['AREA_ID']==f"{before['sequence']+want['areaOrdinal']+1:012X}"
    assert got['CREDIT_STRUCTURE_KEY']==f"{before['sequence']+budget+n+1:012X}"
  assert len(actual)==len(expected)
  for n,(got,want) in enumerate(zip(actual,expected)):
   for field,value in want.items():
    if field=='areaOrdinal':continue
    if field=='CREDITS':
     observed=Decimal(str(got[field]));value=value if run['kind']=='json' else value.quantize(Decimal('.01'),rounding=ROUND_HALF_UP)
    else:observed=got[field]
    assert observed==value,(label,n,field)
 summaries.append(dict(sourceSha256=p['sha256'],sourceRows=len(raw),targetRows=len(expected),areaBudget=budget,all16BusinessFieldsAndOrderEqual=True,areaGroupingAndAllocationEqual=True,excludedOriginalRows=excluded))
for run in receipt['receipts']:
 for k in ['before','after','stdout','stderr','artifact','addedRows']:
  if k in run:assert sha(run[k]['path'])==run[k]['sha256']
print(json.dumps(dict(status='PASS',reviewer='root',expectedAuthority='Original Excel openpyxl plus declared limited G15 display semantics; preread snapshot unchanged; no normalizer or writer oracle imports',profiles=summaries,initialRows=receipt['initialRows'],finalRows=receipt['finalRows'],existingRowsUnchanged=True,twoFailuresRollback=True,allArtifactHashesVerified=True,formalCompatibility='PENDING_ISSUE_327_YEAR_OVERLAY_ONLY'),ensure_ascii=False,indent=2,default=str))
