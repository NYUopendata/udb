import json,hashlib,zipfile,gzip
from pathlib import Path
from xml.etree import ElementTree as E
from openpyxl import load_workbook
from openpyxl.styles.numbers import BUILTIN_FORMATS
b=Path('/home/cys/core/projects/udb-school/src/cli/.local/school17-normalization');prior={s['source']:s for s in json.loads(gzip.decompress(Path(__file__).with_name('root-preread-original.json.gz').read_bytes()).decode())};profiles=json.loads((b/'normalized-final/profiles.json').read_text());summary=[]
for p in profiles:
 m=json.loads(Path(p['manifestPath']).read_text());s=prior[m['sourcePath']];assert hashlib.sha256(Path(s['source']).read_bytes()).hexdigest()==s['sourceSha256'];ledger=m['sourceWorksheetLedger'];physical=s['allPhysicalRows'];assert [r['sourceRow'] for r in ledger['physicalRows']]==list(map(int,physical));assert ledger['physicalCellCount']==sum(map(len,physical.values()));w=load_workbook(s['source'],data_only=False);ws=w[s['sheet']];assert sorted(ledger['merges'])==sorted(str(v) for v in ws.merged_cells.ranges);assert m['scopeExcluded']==[dict(sheetName=n,sourceSha256=s['sourceSha256'],reason='not-selected-worksheet') for n in w.sheetnames if n!=s['sheet']]
 with zipfile.ZipFile(s['source']) as z:
  styles=E.fromstring(z.read('xl/styles.xml'));ns={'x':'http://schemas.openxmlformats.org/spreadsheetml/2006/main'};formats=dict(BUILTIN_FORMATS);formats.update({int(x.get('numFmtId')):x.get('formatCode') for x in styles.findall('x:numFmts/x:numFmt',ns)});styleformats=[int(x.get('numFmtId','0')) for x in styles.findall('x:cellXfs/x:xf',ns)]
 retained={r['sourceRow']:r for r in s['retained']};problem={r['row']:r for r in s['excluded']};selection={r['row']:r for r in s['selectionRejected']};raw=s['id'].startswith('raw');off=21 if s['id'].startswith('raw-hedb') else 1;selected=list(range(off,off+12)) if raw else list(range(1,10));output=[selected[i-1] for i in [1,2,5,7,8,9,10,11,12]] if raw else selected;start=5 if s['id']=='raw-tvedb' else 4 if raw else 2;end=152 if s['id']=='raw-tvedb' else 151 if raw else len(physical)
 expecteddata=[]
 for row in ledger['physicalRows']:
  rn=row['sourceRow'];original=physical[str(rn)];assert [c['coordinate'] for c in row['cells']]==list(original)
  for c in row['cells']:
   o=original[c['coordinate']];assert c['rawValue']==(o['value'] or '') and c['type']==o['type'] and c['cachedValue']==o['cachedValue'],(p['profile'],c,o);assert c['formula']==(o['formula'] or '') and c['formulaPresent']==o['formulaPresent'] and c['formulaAttributes']==o['formulaAttributes'] and c['styleIndex']==int(o['styleIndex'] or 0),(p['profile'],c,o);assert c['numberFormatId']==styleformats[int(o['styleIndex'] or 0)];assert c['numberFormatCode']==formats[styleformats[int(o['styleIndex'] or 0)]],(p['profile'],c,formats[styleformats[int(o['styleIndex'] or 0)]])
   col=ws[c['coordinate']].column
   want='header' if rn<start else 'after-data-boundary' if rn>end else 'outside-source-range' if col not in selected else 'approved-problem' if rn in problem else 'selection' if rn in selection else 'retained-output' if col in output else 'source-column-not-selected';assert c['disposition']==want,(p['profile'],c['coordinate'],c['disposition'],want)
   if want=='retained-output':assert c['outputColumn']==output.index(col)+1
   else:assert 'outputColumn' not in c
  if start<=rn<=end:
   if rn in retained:expecteddata.append(dict(sourceRow=rn,kind='retained',outputRow=len([d for d in expecteddata if d['kind']=='retained'])+2))
   else:
    e=next(x for x in m['excludedRows'] if x['sourceRow']==rn);assert e['reason'];assert e['kind']==('approved-problem' if rn in problem else 'selection');expecteddata.append(dict(sourceRow=rn,kind='excluded',reason=e['reason']))
    for coord,o in original.items():assert (e['sourceValues'][ws[coord].column-1] if ws[coord].column<=len(e['sourceValues']) else '')==(o['value'] or '')
 assert ledger['dataRows']==expecteddata;assert m['sourceRowNumbers']==list(retained);assert len(m['excludedRows'])==len(problem)+len(selection)
 flat=load_workbook(m['outputPath'],data_only=False);f=flat[m['outputSheet']];assert [list(r) for r in list(f.values)[1:]]==[r['values'] for r in retained.values()];flat.close();w.close();summary.append(dict(profile=p['profile'],originalDataRows=len(expecteddata),retained=len(retained),excluded=len(problem)+len(selection),physicalCells=ledger['physicalCellCount']))
assert sum(x['physicalCells'] for x in summary)==13754 and sum(x['originalDataRows'] for x in summary)==746
print(json.dumps(dict(status='PASS',reviewer='root',authority='independent original OOXML+openpyxl with literal contract source ranges, no mapper imports',profiles=summary,allPhysicalCells13754=True,originalTypeAndCacheAbsentDistinction=True,allCellDispositions=True,originalToFlat9Values=True),ensure_ascii=False,indent=2))
