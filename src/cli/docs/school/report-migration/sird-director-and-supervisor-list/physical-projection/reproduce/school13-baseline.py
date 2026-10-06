import importlib.util,json,tarfile
from pathlib import Path
from types import SimpleNamespace
r=Path.cwd();b=r/'src/cli/.local/school13-normalization';d=b/'baseline';d.mkdir();script=r/'src/cli/docs/school/report-migration/sird-director-and-supervisor-list/physical-projection/reproduce/run_acceptance.py';sp=importlib.util.spec_from_file_location('accept',script);m=importlib.util.module_from_spec(sp);sp.loader.exec_module(m)
a=SimpleNamespace(endpoint='127.0.0.1,14377',database='IPWEB_SCHOOL13_20261006',container='udb-acceptance-school13-20261006',settings=r/'src/cli/.local/udb-acceptance-school13-20261006/appsettings.local.json',output=d);sql=m.LocalSql(a);assert sql.container=='de88df7cbe98dc7abe75f783182a44f832a5b79b249bd6dc6b2ca2f830496016';state=sql.state();m.save(d/'state.json',state)
with tarfile.open(r/'src/cli/docs/school/report-migration/sird-director-and-supervisor-list/evidence/school13-evidence.tar.gz') as t:
 names=[n for n in t.getnames() if n.endswith('acceptance/final-state.json')];assert len(names)==1;old=json.load(t.extractfile(names[0]))
assert state==old and len(state['rows'])==3937 and state['sequence']==3937
paths=[next((b/'normalized'/k).glob('*.manifest.json')) for k in ['hedb','tvedb','all-filtered-synthetic']];hashes=[json.loads(p.read_text())['sourceSha256']for p in paths];m.save(d/'scope.json',dict(endpoint=a.endpoint,database=a.database,sourceSha256=hashes));m.save(d/'receipt.json',dict(containerId=sql.container,rows=3937,sequence=3937,historicalFullStateMatches=True,files={str(p.relative_to(d)):m.sha(p)for p in d.rglob('*')if p.is_file()}));print('PASS baseline3937/3937 exact archive state')
