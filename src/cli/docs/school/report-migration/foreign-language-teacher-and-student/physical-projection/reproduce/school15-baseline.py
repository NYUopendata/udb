import importlib.util,json,tarfile
from pathlib import Path
from types import SimpleNamespace
r=Path.cwd();b=r/'src/cli/.local/school15-normalization';d=b/'baseline';d.mkdir();script=r/'src/cli/docs/school/report-migration/foreign-language-teacher-and-student/physical-projection/reproduce/run_acceptance.py';sp=importlib.util.spec_from_file_location('accept',script);m=importlib.util.module_from_spec(sp);sp.loader.exec_module(m)
a=SimpleNamespace(endpoint='127.0.0.1,14379',database='IPWEB_SCHOOL15_20261006',container='udb-acceptance-school15-20261006',settings=r/'src/cli/.local/udb-acceptance-school15-20261006/appsettings.local.json',output=d);sql=m.LocalSql(a);assert sql.container=='632adfbb8e083bc65cbb30c2554580525f6eb4b4b15a8c84c8984c5d1da64def';state=sql.state();m.save(d/'state.json',state)
with tarfile.open(r/'src/cli/docs/school/report-migration/foreign-language-teacher-and-student/evidence/school15-evidence.tar.gz') as t:
 names=[n for n in t.getnames() if n.endswith('acceptance/final-state.json')];assert len(names)==1;old=json.load(t.extractfile(names[0]))
assert state==old and len(state['rows'])==1309 and state['sequence']==1309
paths=[next((b/'normalized'/k).glob('*.manifest.json')) for k in ['hedb','tvedb']];hashes=[json.loads(p.read_text())['sourceSha256']for p in paths];m.save(d/'scope.json',dict(endpoint=a.endpoint,database=a.database,sourceSha256=hashes));m.save(d/'receipt.json',dict(containerId=sql.container,rows=1309,sequence=1309,historicalFullStateMatches=True,files={str(p.relative_to(d)):m.sha(p)for p in d.rglob('*')if p.is_file()}));print('PASS baseline1309/1309 exact archive state')
