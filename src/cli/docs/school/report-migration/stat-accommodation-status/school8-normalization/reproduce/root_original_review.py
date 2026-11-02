"""Root independent Excel-to-actual review, no normalizer or acceptance imports."""
from pathlib import Path
import sys,json,gzip,hashlib,re,zipfile
from decimal import Decimal,ROUND_HALF_UP
from xml.etree import ElementTree as E
import openpyxl
repo=Path(sys.argv[1]);base=repo/'src/cli/.local/school8-normalization/acceptance-final'
def read(p):return json.loads(Path(p).read_text(),parse_float=Decimal)
facts=read(repo/'src/cli/docs/school/report-migration/stat-accommodation-status/source-facts-2026-10-05.json');src=Path(facts['path']);assert hashlib.sha256(src.read_bytes()).hexdigest()==facts['sha256']
prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()))
w=openpyxl.load_workbook(src,read_only=True,data_only=False);raw=[list(r) for r in w['校8 '].iter_rows(min_row=6,values_only=True)];w.close();assert raw==prior['rows'] and len(raw)==166
manifest=read(base/'profile0-manifest.json');ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
with zipfile.ZipFile(src) as z:
 wb=E.fromstring(z.read('xl/workbook.xml'));sheet=next(s for s in wb.find('s:sheets',ns) if s.get('name')=='校8 ');rid=sheet.get('{http://schemas.openxmlformats.org/officeDocument/2006/relationships}id');rels=E.fromstring(z.read('xl/_rels/workbook.xml.rels'));target=next(x.get('Target') for x in rels if x.get('Id')==rid);target=target.lstrip('/') if target.startswith('/') else 'xl/'+target
 shared=[''.join(t.itertext()) for t in E.fromstring(z.read('xl/sharedStrings.xml'))] if 'xl/sharedStrings.xml' in z.namelist() else []
 root=E.fromstring(z.read(target));cells={}
 for c in root.findall('.//s:row/s:c',ns):
  value=c.findtext('s:v',default='',namespaces=ns)
  if c.get('t')=='s':value=shared[int(value)]
  elif c.get('t')=='inlineStr':value=''.join(c.find('s:is',ns).itertext())
  cells[c.get('r')]=(value,c.get('t'))
 for ledger in manifest['sourceHeaderLedger']+manifest['sourceRowLedger']:
  number=ledger['sourceRow'];rowcells={k:v for k,v in cells.items() if int(re.search(r'\d+$',k).group())==number};actual={c['coordinate']:(c['rawValue'],c['type']) for c in ledger['sourceCells']};assert actual==rowcells,number
 assert len(manifest['sourceRowLedger'])==166
 merges=sorted(m.get('ref') for m in root.findall('.//s:mergeCell',ns));assert merges==manifest['sourceHeaderMergedRanges']
u={str(r['UNIVERSITY_ID']).strip().zfill(4):r['UNIVERSITY_KEY'].strip() for r in read(base/'university-reference.json') if r['ACTIVE']=='Y' and r.get('IS_OLD')!='Y'}
counties={r['DATA_NAME']:r['DATA_ID'] for r in read(base/'county-reference.json')};masters=[r['RPT_MST_KEY'].strip() for r in read(base/'master-reference.json') if r['ACTIVE']=='Y' and int(r['YEAR'])==114 and int(r['SEMESTER'])==1];assert len(masters)==1
fields={'numberOfApplicants':'NUMBER_OF_APPLICANTS','ownersResidenceMale':'OWNERS_RESIDENCE_MALE','ownersResidenceFemale':'OWNERS_RESIDENCE_FEMALE','rentResidenceMale':'RENT_RESIDENCE_MALE','rentResidenceFemale':'RENT_RESIDENCE_FEMALE','outsideResidenceMale':'OUTSIDE_RESIDENCE_MALE','outsideResidenceFemale':'OUTSIDE_RESIDENCE_FEMALE','residencePercent':'RESIDENCE_PERCENT','serialKey':'ACCOMMODATION_SERIAL_KEY','reportMasterKey':'RPT_MST_KEY','dataSource':'DATA_SOURCE','universityKey':'UNIVERSITY_KEY','countyId':'COUNTY_ID','grade':'GRADE','haveData':'HAVE_DATA','active':'ACTIVE','transactionUserKey':'TRX_USER_KEY','transactionUserSerialKey':'TRX_USER_SERIAL_KEY'}
expected=[]
for row in raw:
 nums=[int(row[i]) for i in [5,7,8,10,11,13,14]];percent=Decimal(str(row[15])).quantize(Decimal('.0001'),rounding=ROUND_HALF_UP)
 expected.append(dict(zip(list(fields)[:8],nums+[percent]))|dict(serialKey=1,reportMasterKey=masters[0],dataSource='STAT',universityKey=u[str(row[16]).strip().zfill(4)],countyId=counties.get(re.sub(r'[\d-]','',row[4]).strip(),''),grade='N',haveData='Y',active='N',transactionUserKey='Robot',transactionUserSerialKey=1))
actual=read(base/'profile0-json.artifact.json')['writePlan']['rows'];assert len(actual)==166
for i,(got,want) in enumerate(zip(actual,expected)):
 assert all(got[k]==v for k,v in want.items()),i
 assert got['rptSeq']==i and got['temporaryKey']==f'AC{i+1:010d}'
for label in ['round1','round2','profile0-retry']:
 before=read(base/(label+'-before.json'));after=read(base/(label+'-after.json'));actual=read(base/(label+'.rows.json'));assert len(actual)==166 and after['sequence']-before['sequence']==166;current={r['RPT_SEQ']:r for r in after['rows']};assert all(current[r['RPT_SEQ']]==r for r in before['rows'])
 for i,(got,want) in enumerate(zip(actual,expected)):
  assert all(got[fields[k]]==v for k,v in want.items()),(label,i)
  assert got['RPT_SEQ']==before['sequence']+i and got['ACCOMMODATION_KEY']==f"{before['sequence']+i+1:012X}"
assert read(base/'profile0-rollback-before.json')==read(base/'profile0-rollback-after.json')
for name in ['university','county','master']:assert read(base/(name+'-reference.json'))==read(base/(name+'-reference-after.json'))
supplement=base.parent/'json-state-supplement'
assert read(supplement/'before.json')==read(supplement/'after.json')
assert read(supplement/'artifact.json')['writePlan']==read(base/'profile0-json.artifact.json')['writePlan']
r=read(base/'receipt.json')
print(json.dumps(dict(status='PASS',reviewer='root',authority='Original openpyxl values plus direct OOXML header/data cell inventory; no normalization/oracle imports',sourceSHA256=facts['sha256'],sourceRows=166,originalColumns=17,headerRows=5,headerMerges=len(merges),all18BusinessFieldsAndOrderEqual=True,originalPhysicalCells=len(cells),allPhysicalRawValuesAndTypesEqual=True,originalSubtotalRetained=True,jsonSupplementCompleteStateUnchanged=True,jsonAndTwoSQLRoundsAndRetry=True,rollbackRowsAndSequenceUnchanged=True,referencesUnchanged=True,initialRows=r['initialRows'],finalRows=r['finalRows'],formalSchema='NOT_VERIFIED',formalReference='NOT_VERIFIED'),ensure_ascii=False,indent=2))
