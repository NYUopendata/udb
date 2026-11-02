"""Independent original Excel reader; no production mapping or worker oracle import."""
import json,gzip,hashlib,sys,zipfile
from pathlib import Path
from datetime import datetime
from xml.etree import ElementTree as E
from openpyxl import load_workbook
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school12-normalization/acceptance-final'
def read(p):return json.loads(Path(p).read_text())
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()))
refs=read(base/'university-reference.json');keys={}
for r in refs:keys.setdefault(('00'+r['UNIVERSITY_ID'])[-4:],r['UNIVERSITY_KEY'].strip())
masters={}
for r in read(base/'master-reference.json'):
 if r['ACTIVE']=='Y':masters.setdefault((str(r['YEAR']),str(r['SEMESTER'])),r['RPT_MST_KEY'])
kinds=['Low-Income','Middle-low-Income','Disability','SpecialSituation','Native'];all_expected={};facts=[]
ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
for profile,source in zip(['hedb','tvedb'],prior):
 assert sha(source['source'])==source['sha256'];w=load_workbook(source['source'],data_only=False);rows=[list(r) for r in w[source['sheet']].values];w.close();assert rows==source['rows']
 ix=2 if profile=='hedb' else 4;expected=[]
 for row in rows[1:]:
  for k,n in zip(kinds,row[-5:]):
   expected.append(dict(rptSeq=len(expected),feesExemptionKey='',feesExemptionSerialKey=1,reportMasterKey=masters[str(row[0]),str(row[1])],dataSource=profile.upper(),universityKey=keys[str(row[ix]).strip()],kind=k,count=n,haveData='Y',active='N',trxUserKey='Robot',trxUserSerialKey=1))
 all_expected[profile]=expected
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
  original={c['coordinate'] for c in entry['sourceCells']};selected=[o['sourceCoordinate'] for o in entry['outputs']];omitted=[o['coordinate'] for o in entry['omittedCells']];assert len(selected+omitted)==len(set(selected+omitted)) and set(selected+omitted)==original
  for o in entry['omittedCells']:assert profile=='tvedb' and o['coordinate'][0] in ['C','D'] and o['reason']=='not-selected-column'
 rec=read(base/(profile+'-source-reconciliation.json'));assert len(rec)==len(rows)-1
 for n,(row,entry) in enumerate(zip(rows[1:],rec),2):
  assert entry['sourceRow']==n and entry['targetOrdinals']==list(range((n-2)*5,(n-1)*5))
  assert entry['sourceValues']==['' if v is None else str(v) for v in row]
 facts.append(dict(profile=profile,sourceRows=len(rows)-1,targetRows=len(expected),originalPhysicalCells=len(cells),allRawCellsAndDispositions=True))
r=read(base/'receipt.json');cols=dict(rptSeq='RPT_SEQ',feesExemptionKey='FEES_EXEMPTION_KEY',feesExemptionSerialKey='FEES_EXEMPTION_SERIAL_KEY',reportMasterKey='RPT_MST_KEY',dataSource='DATA_SOURCE',universityKey='UNIVERSITY_KEY',kind='KIND',count='COUNT',haveData='HAVE_DATA',active='ACTIVE',trxUserKey='TRX_USER_KEY',trxUserSerialKey='TRX_USER_SERIAL_KEY')
for run in r['json']:
 label=run['label'];expected=all_expected[label.split('-')[0]];assert read(base/run['before'])==read(base/run['after']);assert read(base/run['artifact'])['writePlan']['rows']==expected
for run in r['replays']:
 label=run['label'];profile='hedb' if 'hedb' in label else 'tvedb';expected=all_expected[profile];before=read(base/run['before']);after=read(base/run['after']);actual=read(base/run['addedRows']);assert len(actual)==len(expected)
 key=lambda x:(x['RPT_SEQ'],x['FEES_EXEMPTION_KEY'],x['FEES_EXEMPTION_SERIAL_KEY']);current={key(x):x for x in after['rows']};assert all(current[key(x)]==x for x in before['rows']);assert after['sequence']-before['sequence']==len(actual)
 process=read(base/(label+'.process.json'));begin=datetime.fromisoformat(process['begin']);end=datetime.fromisoformat(process['end'])
 for i,(got,want) in enumerate(zip(actual,expected)):
  for field,value in want.items():assert got[cols[field]]==(f'{before["sequence"]+i+1:012X}' if field=='feesExemptionKey' else value),(label,i,field)
  assert begin<=datetime.strptime(got['TRX_DATE'],'%Y/%m/%d %H:%M:%S')<=end
for run in r['rollbacks']:assert read(base/run['before'])==read(base/run['after'])
for p,h in r['files'].items():assert sha(base/p)==h,p
for n in ['university-reference','master-reference','schema','pk']:assert read(base/(n+'.json'))==read(base/(n+'-after.json'))
assert r['initialRows']==4351 and r['finalRows']==8701 and r['finalSequence']==8701
print(json.dumps(dict(status='PASS',reviewer='root',authority='Independent original Excel openpyxl+OOXML; no normalized expected or shared projector',profiles=facts,json12Fields=True,sql13FieldsIncludingClock=True,sqlBatches=len(r['replays']),trueRollbackCases=len(r['rollbacks']),existingCompositeKeysUnchanged=True,allEvidenceHashesVerified=True,initialRows=4351,finalRows=8701,formalDatabase='NOT_CONNECTED',formalSchema='NOT_VERIFIED',references='SYNTHETIC'),ensure_ascii=False,indent=2))
