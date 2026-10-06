import importlib.util,json,tarfile
from pathlib import Path
from types import SimpleNamespace
r=Path.cwd();b=r/'src/cli/.local/school16-normalization';d=b/'baseline';d.mkdir();script=r/'src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/physical-projection/reproduce/run_acceptance.py';sp=importlib.util.spec_from_file_location('accept',script);m=importlib.util.module_from_spec(sp);sp.loader.exec_module(m)
a=SimpleNamespace(endpoint='127.0.0.1,14380',database='IPWEB_SCHOOL16_20261006',container='udb-acceptance-school16-20261006',settings=r/'src/cli/.local/udb-acceptance-school16-20261006/appsettings.local.json',output=d);sql=m.LocalSql(a);assert sql.container=='2d577ba277373bdabdaa199f1b61c7e849673539a96fd711b1e755e92c0fde8c';state=sql.state();m.save(d/'state.json',state)
with tarfile.open(r/'src/cli/docs/school/report-migration/member-of-the-board-relatives-by-blood/evidence/school16-evidence.tar.gz') as t:
 names=[n for n in t.getnames() if n.endswith('acceptance/final-state.json')];assert len(names)==1;old=json.load(t.extractfile(names[0]))
assert state==old and len(state['rows'])==310 and state['sequence']==0 and state['identity']['last']==413
paths=[next((b/'normalized'/k).glob('*.manifest.json')) for k in ['hedb113','mixed114','all-filtered-synthetic']];hashes=[json.loads(p.read_text())['sourceSha256']for p in paths];m.save(d/'scope.json',dict(endpoint=a.endpoint,database=a.database,sourceSha256=hashes));m.save(d/'receipt.json',dict(containerId=sql.container,rows=310,sequence=0,identity=state['identity'],historicalFullStateMatches=True,files={str(p.relative_to(d)):m.sha(p)for p in d.rglob('*')if p.is_file()}));print('PASS baseline310/SEQ0/identity413 exact archive state')
