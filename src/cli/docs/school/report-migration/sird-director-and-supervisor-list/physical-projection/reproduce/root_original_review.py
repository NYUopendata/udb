"""Root original workbook oracle; does not import converter or acceptance projector."""
import json,gzip,hashlib,sys,zipfile,re
from pathlib import Path
from datetime import datetime
from xml.etree import ElementTree as E
from openpyxl import load_workbook
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school13-normalization/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()))
# References are synthetic; independently apply the approved active/current/non-old lookup.
refs=read(base/'university-reference.json');states=read(base/'current-reference.json');keys={}
for r in refs:
 state=next((m['UNIVERSITY_STATE'] for m in states if m['STAT_UNIVERSITY_ID']==r['UNIVERSITY_ID']),None)
 if r['ACTIVE']=='Y' and r.get('IS_OLD')!='Y' and (state or '').upper().strip()=='CURRENT':keys.setdefault(r['UNIVERSITY_ID'],r['UNIVERSITY_KEY'])
roles={'董事長':'Chairman','董事':'Director','監察人':'Controller','公益監察人':'PublicController'};expected_by={};diags_by={};facts=[]
ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
for source in prior:
 profile=source['profile'];assert sha(source['source'])==source['sha256'];w=load_workbook(source['source'],data_only=False);rows=[list(r) for r in w[source['sheet']].values];w.close();assert rows==source['rows'];expected=[];diagnostics=[];reconciliation=[]
 for n,row in enumerate(rows[1:],2):
  year,code,school,corp,role,gender,name,period,begin,end=[str(x or '').strip() for x in row];assert re.fullmatch(r'20\d\d/\d\d/\d\d',begin) and re.fullmatch(r'20\d\d/\d\d/\d\d',end)
  anchor=datetime(int(year)+1911,10,15);bd=datetime.strptime(begin,'%Y/%m/%d');ed=datetime.strptime(end,'%Y/%m/%d')
  def diagnostic(c,f):diagnostics.append(dict(code=c,sourceRowNumber=n,field=f))
  if not corp:diagnostic('EmptyCorporateName','CorporateName')
  if not gender:diagnostic('EmptyGender','Gender')
  if ed<bd:diagnostic('EndBeforeBegin','Dates')
  if bd<anchor.replace(year=anchor.year-4):diagnostic('BeginBeforeAnchorMinusFourYears','BeginDate')
  if ed>anchor.replace(year=anchor.year+4):diagnostic('EndAfterAnchorPlusFourYears','EndDate')
  if not bd<anchor<=ed:diagnostic('AnchorOutsideTerm','Dates')
  if role in roles:
   expected.append(dict(rptSeq=len(expected),directorAndSupervisorKey='',directorAndSupervisorSerialKey=1,year=str(int(year)),dataSource=profile.upper(),universityKey=keys[code.zfill(4)],corporateName=corp,status=roles[role],gender={'男':'Male','女':'Female'}.get(gender,gender),name=name,period=period or '-',beginDate=begin,endDate=end,haveData='Y',active='N',trxUserKey='Robot',trxUserSerialKey=1))
  reconciliation.append((n,row,role in roles,len(expected)-1 if role in roles else None))
 expected_by[profile]=expected;diags_by[profile]=diagnostics
 rec=read(base/(profile+'-source-reconciliation.json'));assert len(rec)==len(reconciliation)
 for got,(n,row,kept,ordinal) in zip(rec,reconciliation):
  assert got['sourceRow']==n and got['sourceValues']==row
  assert got['disposition']==('retained' if kept else 'filtered-role') and got['reason']==(None if kept else 'role-outside-four-approved-statuses') and got['targetOrdinals']==([ordinal] if kept else [])
 manifest=read(next((base.parent/'normalized'/profile).glob('*.manifest.json')))
 with zipfile.ZipFile(source['source']) as z:
  shared=[''.join(t.itertext()) for t in E.fromstring(z.read('xl/sharedStrings.xml'))] if 'xl/sharedStrings.xml' in z.namelist() else []
  wb=E.fromstring(z.read('xl/workbook.xml'));sh=next(x for x in wb.find('s:sheets',ns) if x.get('name')==source['sheet']);rid=sh.get('{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id');rels=E.fromstring(z.read('xl/_rels/workbook.xml.rels'));target=next(x.get('Target') for x in rels if x.get('Id')==rid);target=target.lstrip('/') if target.startswith('/') else 'xl/'+target;root=E.fromstring(z.read(target));cells={}
  for c in root.findall('.//s:row/s:c',ns):
   value=c.findtext('s:v',default='',namespaces=ns)
   if c.get('t')=='s':value=shared[int(value)]
   elif c.get('t')=='inlineStr':value=''.join(c.find('s:is',ns).itertext())
   cells[c.get('r')]=(value,c.get('t'))
  observed={c['coordinate']:(c['rawValue'],c['type']) for entry in manifest['sourceHeaderLedger']+manifest['sourceRowLedger'] for c in entry['sourceCells']};assert observed==cells
  assert manifest['sourcePhysicalRowNumbers']==[int(r.get('r')) for r in root.findall('.//s:sheetData/s:row',ns)]
 assert not manifest['excludedRows']
 for entry in manifest['sourceRowLedger']:
  selected=[o['sourceCoordinate'] for o in entry['outputs']];assert not entry['omittedCells'];assert selected==[c['coordinate'] for c in entry['sourceCells']]
 actual=read(base/(profile+'-json.artifact.json'))['writePlan'];assert actual['rows']==expected;assert actual['diagnostics']==diagnostics
 facts.append(dict(profile=profile,sourceRows=len(rows)-1,retained=len(expected),excluded=len(rows)-1-len(expected),originalPhysicalCells=len(cells),diagnostics=len(diagnostics)))

r=read(base/'receipt.json');cols=dict(rptSeq='RPT_SEQ',directorAndSupervisorKey='DIRECTOR_AND_SUPERVISOR_KEY',directorAndSupervisorSerialKey='DIRECTOR_AND_SUPERVISOR_SERIAL_KEY',year='YEAR',dataSource='DATA_SOURCE',universityKey='UNIVERSITY_KEY',corporateName='CORPORATE_NAME',status='STATUS',gender='GENDER',name='NAME',period='PERIOD',beginDate='BEGIN_DATE',endDate='END_DATE',haveData='HAVE_DATA',active='ACTIVE',trxUserKey='TRX_USER_KEY',trxUserSerialKey='TRX_USER_SERIAL_KEY')
for run in r['json']:
 assert read(base/run['before'])==read(base/run['after'])
 if run['label'].startswith('all-filtered'):assert read(base/run['artifact'])['writePlan']['rows']==[]
for run in r['replays']:
 label=run['label'];profile='hedb' if 'hedb' in label else 'tvedb';expected=expected_by[profile];before=read(base/run['before']);after=read(base/run['after']);actual=read(base/run['addedRows']);assert len(actual)==len(expected)
 current={x['RPT_SEQ']:x for x in after['rows']};assert all(current[x['RPT_SEQ']]==x for x in before['rows']);assert after['sequence']-before['sequence']==len(actual)
 process=read(base/(label+'.process.json'));begin=datetime.fromisoformat(process['begin']);end=datetime.fromisoformat(process['end'])
 for i,(got,want) in enumerate(zip(actual,expected)):
  for field,value in want.items():
   if field=='rptSeq':value=before['sequence']+i
   elif field=='directorAndSupervisorKey':value=f'{before["sequence"]+i+1:012X}'
   assert got[cols[field]]==value,(label,i,field)
  assert begin<=datetime.strptime(got['TRX_DATE'],'%Y/%m/%d %H:%M:%S')<=end
 assert len({x['TRX_DATE'] for x in actual})==1
 outcome=read(base/(label+'.stdout.log'));assert outcome['diagnostics']==diags_by[profile]
for run in r['rollbacks']:assert read(base/run['before'])==read(base/run['after'])
assert read(base/'all-filtered-sql-before.json')==read(base/'all-filtered-sql-after.json')
for p,h in r['files'].items():assert sha(base/p)==h,p
for n in ['university-reference','current-reference','combo-reference','master-reference','schema','pk']:assert read(base/(n+'.json'))==read(base/(n+'-after.json'))
assert r['initialRows']==3937 and r['finalRows']==7873 and r['finalSequence']==7873
print(json.dumps(dict(status='PASS',reviewer='root',authority='Independent original Excel openpyxl+OOXML; no converter or acceptance projector',profiles=facts,json17Fields=True,sql18FieldsIncludingClock=True,all1350SourceDispositionsVerified=True,sqlBatches=len(r['replays']),trueRollbackCases=len(r['rollbacks']),allFilteredNoop=True,existingRowsUnchanged=True,allEvidenceHashesVerified=True,initialRows=3937,finalRows=7873,formalDatabase='NOT_CONNECTED',formalSchema='NOT_VERIFIED',references='SYNTHETIC'),ensure_ascii=False,indent=2))
