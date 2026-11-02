import json,gzip,hashlib
from pathlib import Path
from openpyxl import load_workbook
b=Path('/home/cys/core/projects/udb-school/src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood');result=[]
for f in json.loads((b/'source-facts-2026-10-06.json').read_text())['profiles']:
 p=Path(f['path']);assert hashlib.sha256(p.read_bytes()).hexdigest()==f['sha256'];w=load_workbook(p,data_only=False);s=w.worksheets[0];rows=[list(r) for r in s.values];assert len(rows)-1==f['data_rows'] and rows[0]==f['headers'];result.append(dict(profile=f['profile'],source=str(p),sha256=f['sha256'],sheet=s.title,rows=rows));w.close()
p=Path('/tmp/school16-root-original-preread.json.gz');p.write_bytes(gzip.compress(json.dumps(result,ensure_ascii=False).encode(),mtime=0));print(json.dumps({'path':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'profiles':[{'profile':x['profile'],'rows':len(x['rows'])-1,'sum':sum(int(r[5]) for r in x['rows'][1:]),'headers':x['rows'][0]} for x in result]},ensure_ascii=False))
