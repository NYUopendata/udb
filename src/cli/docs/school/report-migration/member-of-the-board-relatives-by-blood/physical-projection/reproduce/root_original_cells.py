import json,gzip,zipfile,hashlib
from pathlib import Path
from xml.etree import ElementTree as E
from openpyxl import load_workbook
repo=Path('/home/cys/core/projects/udb-school');base=repo/'src/cli/.local/school16-normalization'
prior=json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()));facts=[];ns={'s':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'}
for source,profile in zip(prior,['hedb113','mixed114']):
 assert hashlib.sha256(Path(source['source']).read_bytes()).hexdigest()==source['sha256'];w=load_workbook(source['source'],data_only=False);s=w[source['sheet']];assert [list(r) for r in s.values]==source['rows'];m=json.loads(next((base/'normalized'/profile).glob('*.manifest.json')).read_text());flat=load_workbook(m['outputPath'],data_only=False);f=flat[m['outputSheet']];assert len(m['sourceRowLedger'])==s.max_row-1 and not m['excludedRows']
 with zipfile.ZipFile(source['source']) as z:
  shared=[''.join(t.itertext()) for t in E.fromstring(z.read('xl/sharedStrings.xml'))] if 'xl/sharedStrings.xml' in z.namelist() else [];root=E.fromstring(z.read('xl/worksheets/sheet1.xml'));cells={}
  for c in root.findall('.//s:row/s:c',ns):
   v=c.findtext('s:v',default='',namespaces=ns)
   if c.get('t')=='s':v=shared[int(v)]
   elif c.get('t')=='inlineStr':v=''.join(c.find('s:is',ns).itertext())
   cells[c.get('r')]=(v,c.get('t'))
 assert {c['coordinate']:(c['rawValue'],c['type']) for e in m['sourceHeaderLedger']+m['sourceRowLedger'] for c in e['sourceCells']}==cells
 assert m['sourcePhysicalRowNumbers']==[int(r.get('r')) for r in root.findall('.//s:sheetData/s:row',ns)]
 for i,e in enumerate(m['sourceRowLedger'],2):
  assert e['sourceRow']==i and e['sourceRowOrdinal']==i-2
  assert e['omittedCells']==[{'coordinate':f'{c}{i}','reason':'not-selected-column'} for c in ['B','C','E']]
  assert not e['derivedColumns'] and not e['missingColumns']
  for c in e['sourceCells']:
   raw=s[c['coordinate']];display=format(raw.value,',.0f') if raw.data_type=='n' and raw.number_format=='#,##0' else str(raw.value);assert c['value']==display and c['numberFormatCode']==raw.number_format
  exp=[str(i),str(i-2)]+[e['sourceCells'][j]['value'] for j in [0,3,5]]
  assert [f.cell(i,j).value for j in range(1,6)]==exp
  assert json.loads(f.cell(i,6).value)==['學年度','學校代碼','人數']
 facts.append(dict(profile=profile,rows=s.max_row-1,rawPhysicalCells=len(cells),countSum=sum(int(r[5]) for r in source['rows'][1:])))
 flat.close();w.close()
print(json.dumps(dict(status='PASS',authority='root direct original openpyxl and XML without normalizer imports',profiles=facts),ensure_ascii=False,indent=2))
