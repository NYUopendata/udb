import json,gzip,hashlib
from pathlib import Path
from openpyxl import load_workbook
base=Path('/home/cys/core/projects/udb-school/src/cli/docs/school/report-migration/tuition-and-miscellaneous-fees-exemption')
facts=json.loads((base/'source-facts-2026-10-06.json').read_text());result=[]
kinds=['Low-Income','Middle-low-Income','Disability','SpecialSituation','Native']
for f in facts:
 p=Path(f['path']);sha=hashlib.sha256(p.read_bytes()).hexdigest();assert sha==f['sha256'];w=load_workbook(p,data_only=False);s=w[f['sheet']];rows=list(s.iter_rows(values_only=True));assert list(rows[0])==f['headers'];assert len(rows)-1==f['sourceRows'];ix=2 if len(rows[0])==9 else 4;expect=[]
 for nr,row in enumerate(rows[1:],2):
  for k,n in zip(kinds,row[-5:]):
   assert isinstance(n,int)
   expect.append({'sourceRow':nr,'year':str(row[0]),'semester':str(row[1]),'school':str(row[ix]).strip(),'kind':k,'count':n})
 result.append({'source':str(p),'sha256':sha,'sheet':s.title,'rows':rows,'expected':expect,'sums':{k:sum(e['count'] for e in expect if e['kind']==k) for k in kinds}});w.close()
out=Path('/tmp/school12-root-original-preread.json.gz');out.write_bytes(gzip.compress(json.dumps(result,ensure_ascii=False).encode(),mtime=0));print(json.dumps({'path':str(out),'sha256':hashlib.sha256(out.read_bytes()).hexdigest(),'sources':[{k:v for k,v in r.items() if k not in ['rows','expected']} for r in result]},ensure_ascii=False))
