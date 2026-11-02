import json,gzip,hashlib
from pathlib import Path
from openpyxl import load_workbook
b=Path('/home/cys/core/projects/udb-school/src/cli/docs/school/report-migration/sird-opendata-website-list');result=[]
for f in json.loads((b/'source-facts-2026-10-06.json').read_text())['inventory']:
 if not f.get('selected'):continue
 p=Path(f['path']);assert hashlib.sha256(p.read_bytes()).hexdigest()==f['sha256'];w=load_workbook(p,data_only=False);s=w[f['sheet']];rows=[list(r) for r in s.values];assert len(rows)-1==f['rows'] and rows[0]==f['headers'];result.append(dict(profile='tvedb' if '技專' in str(p) else 'hedb',source=str(p),sha256=f['sha256'],sheet=f['sheet'],rows=rows,targetRows=(len(rows)-1)*3));w.close()
p=Path('/tmp/school14-root-original-preread.json.gz');p.write_bytes(gzip.compress(json.dumps(result,ensure_ascii=False).encode(),mtime=0));print(json.dumps({'path':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'profiles':[{k:v for k,v in x.items() if k not in ['rows','source']} for x in result]},ensure_ascii=False))
