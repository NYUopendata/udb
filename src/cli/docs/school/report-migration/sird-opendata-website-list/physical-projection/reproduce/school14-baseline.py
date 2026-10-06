import importlib.util,json,tarfile
from pathlib import Path
from types import SimpleNamespace
r=Path.cwd();b=r/'src/cli/.local/school14-normalization';d=b/'baseline';d.mkdir();script=r/'src/cli/docs/school/report-migration/sird-opendata-website-list/physical-projection/reproduce/run_acceptance.py';sp=importlib.util.spec_from_file_location('accept',script);m=importlib.util.module_from_spec(sp);sp.loader.exec_module(m)
a=SimpleNamespace(endpoint='127.0.0.1,14383',database='IPWEB_SCHOOL14_HTTP_20261006',container='udb-acceptance-school14-http-20261006',settings=r/'src/cli/.local/udb-acceptance-school14-http-20261006/appsettings.local.json',output=d);sql=m.LocalSql(a);assert sql.container=='ebba8b88a551a06ed2a38af6de2cf3e1747169ed725c75d722256fdab03a2451';state=sql.state();m.save(d/'state.json',state)
with tarfile.open(r/'src/cli/docs/school/report-migration/sird-opendata-website-list/http-report-evidence/school14-http-report-evidence.tar.gz') as t:
 names=[n for n in t.getnames() if n.endswith('acceptance/final-state.json')];assert len(names)==1;old=json.load(t.extractfile(names[0]))
assert state==old and len(state['rows'])==1324 and state['sequence']==1324
paths=[next((b/'normalized'/k).glob('*.manifest.json')) for k in ['hedb','tvedb']];hashes=[json.loads(p.read_text())['sourceSha256']for p in paths];m.save(d/'scope.json',dict(endpoint=a.endpoint,database=a.database,sourceSha256=hashes));m.save(d/'receipt.json',dict(containerId=sql.container,rows=1324,sequence=1324,historicalFullStateMatches=True,files={str(p.relative_to(d)):m.sha(p)for p in d.rglob('*')if p.is_file()}));print('PASS baseline1324/1324 exact archive state')
