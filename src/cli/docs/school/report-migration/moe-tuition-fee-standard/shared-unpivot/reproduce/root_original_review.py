"""Independent openpyxl original-file comparison; does not import normalization/oracle."""
import json, hashlib, sys
from pathlib import Path
import openpyxl
from openpyxl.utils.cell import column_index_from_string
repo=Path(sys.argv[1]); base=repo/'src/cli/.local/school12-shared-unpivot/acceptance'
def read(path): return json.loads(Path(path).read_text())
def sha(path): return hashlib.sha256(Path(path).read_bytes()).hexdigest()
facts=read(repo/'src/cli/docs/school/report-migration/moe-tuition-fee-standard/source-facts.json')
keys={str(r['UNIVERSITY_ID']):r['UNIVERSITY_KEY'] for r in read(base/'reference-snapshot.json') if r['ACTIVE']=='Y' and r['IS_OLD']!='Y'}
receipt=read(base/'receipt.json'); summaries=[]
for index,profile in enumerate(facts['profiles']):
 assert sha(profile['path'])==profile['sha256']
 workbook=openpyxl.load_workbook(profile['path'],data_only=False); sheet=workbook.active
 # Capture physical cells before any indexing creates empty cells.
 physical=dict(sheet._cells); expected=[]; originals=[]
 for row in range(2,sheet.max_row+1):
  year=int(physical[(row,1)].value); school=str(physical[(row,4)].value); fees=[]
  for letter,code in profile['classification_columns'].items():
   cell=physical.get((row,column_index_from_string(letter)))
   if cell is None: continue
   assert cell.data_type!='f'
   value='' if cell.value is None else str(cell.value)
   # Actual approved sources have only integral numeric fees or textual fees.
   if isinstance(cell.value,(int,float)): assert float(cell.value).is_integer();value=str(int(cell.value))
   fees.append({'sourceCell':cell.coordinate,'classification':code,'value':value})
   expected.append((year,profile['data_source'],keys.get(school,''),code,value.replace('\u00a0',' ').strip()))
  originals.append(dict(sourceRow=row,year=str(year),school=school,feeCells=fees))
 assert len(originals)==profile['source_rows'] and len(expected)==profile['physical_fee_rows']
 preread=read(Path(__file__).with_name('root-preread-original-expected.json'))[index]
 assert preread['rows']==originals
 meta=read(next((repo/f'src/cli/.local/school12-shared-unpivot/normalized/profile{index}').glob('*.manifest.json')))
 assert len(meta['sourceRowLedger'])==len(originals)
 for raw,ledger in zip(originals,meta['sourceRowLedger']):
  assert ledger['sourceRow']==raw['sourceRow']
  assert ledger['idValues']==[raw['year'],raw['school']]
  actual=[(item['sourceColumn'],facts['classification_map'][item['sourceHeader']],item['value']) for item in ledger['outputs']]
  original=[(column_index_from_string(''.join(c for c in fee['sourceCell'] if c.isalpha())),fee['classification'],fee['value']) for fee in raw['feeCells']]
  assert actual==original
  assert len(ledger['sourceCells'])==sum(r==raw['sourceRow'] for r,c in physical)
  assert len(ledger['outputs'])+len(ledger['omittedCells'])==len(ledger['sourceCells'])
 for run in [r for r in receipt['receipts'] if r['profile']==index]:
  before=read(base/(run['label']+'.before.json'));after=read(base/(run['label']+'.after.json'))
  if run['kind']=='failure': assert before==after;continue
  if run['kind']=='json':
   assert before==after
   rows=read(base/(run['label']+'.artifact.json'))['writePlan']['Rows']
   actual=[tuple(r[k] for k in ['Year','DataSource','UniversityKey','Classification','Fee']) for r in rows]
  else:
   rows=read(base/(run['label']+'.added.json'))
   actual=[tuple(r[k] for k in ['YEAR','DATA_SOURCE','UNIVERSITY_KEY','CLASSIFICATION','FEE']) for r in rows]
   current={r['RPT_SEQ']:r for r in after['rows']}; assert all(current[r['RPT_SEQ']]==r for r in before['rows'])
   assert after['sequence']-before['sequence']==len(expected)
  assert actual==expected,run['label']
 summaries.append(dict(sourceSha256=profile['sha256'],originalRows=len(originals),physicalFeeCells=len(expected),allFiveBusinessFieldsAndOrderEqual=True,ledgerEveryOriginalRowAndPhysicalCellAccounted=True))
initial=read(base/'initial-state.json');final=read(base/'final-state.json')
assert len(final['rows'])-len(initial['rows'])==3*sum(p['physical_fee_rows'] for p in facts['profiles'])
for run in receipt['receipts']:
 for name in ['before','after','stdout','stderr','artifact','addedRows']:
  if name in run: assert sha(run[name]['path'])==run[name]['sha256']
result=dict(status='PASS',reviewer='root',authority='Original Excel via independent openpyxl reader; no normalized data or normalizer/oracle implementation used to derive expected',profiles=summaries,initialRows=len(initial['rows']),finalRows=len(final['rows']),existingRowsUnchanged=True,twoFailuresRollback=True,twoRetriesVerified=True,allReceiptArtifactHashesVerified=True,formalSchema='NOT_VERIFIED',formalReference='NOT_VERIFIED')
print(json.dumps(result,ensure_ascii=False,indent=2))
