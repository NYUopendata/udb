"""Supplement saved read-only JSON before/after state; no SQL mutation."""
import importlib.util,json,os,subprocess,sys
from pathlib import Path
from types import SimpleNamespace
p=Path(__file__).with_name('run_acceptance.py');spec=importlib.util.spec_from_file_location('acceptance',p);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
r=m.ROOT;b=r/'src/cli/.local/school8-normalization/acceptance-final';out=r/'src/cli/.local/school8-normalization/json-state-supplement';out.mkdir(exist_ok=False)
a=SimpleNamespace(output=out,endpoint='127.0.0.1,14374',database='IPWEB_SCHOOL89_20261006',container='udb-acceptance-school89-20261006',settings=r/'src/cli/.local/udb-acceptance-school89-20261006/appsettings.local.json')
sql=m.LocalSql(a);assert sql.container=='1613916c95d18ccd265d5a8e34137e0e1216f16667f857ef61c7b5a8ac5e47fd'
before=sql.state();m.save(out/'before.json',before)
prior=json.loads((b/'profile0-json.process.json').read_text());cmd=prior['argv'];cmd[cmd.index('--output')+1]=str(out/'artifact.json')
env=dict(os.environ,IPWEB_ACCOUNTING_IMPORT_ENVIRONMENT='Test',IPWEB_ACCOUNTING_IMPORT_OPENDATA_CONNECTION_STRING=sql.connection,IPWEB_ACCOUNTING_IMPORT_ULIST_CONNECTION_STRING=sql.connection)
p=subprocess.run(cmd,cwd=b,env=env,capture_output=True,text=True,timeout=120)
m.save(out/'process.json',dict(argv=cmd,cwd=str(b),exit=p.returncode))
(out/'stdout.log').write_text(p.stdout.replace(sql.password,'[REDACTED]'));(out/'stderr.log').write_text(p.stderr.replace(sql.password,'[REDACTED]'));assert p.returncode==0
expected=m.oracle.read_json(b/'profile0-oracle.json');m.oracle.verify_plan(m.oracle.read_json(out/'artifact.json'),expected)
after=sql.state();m.save(out/'after.json',after);assert before==after
m.save(out/'receipt.json',dict(status='PASS',rows=len(before['rows']),sequence=before['sequence'],jsonRows=166,databaseUnchanged=True,files={p.name:m.sha(p) for p in out.glob('*.json')}))
