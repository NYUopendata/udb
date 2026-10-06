"""Read only the existing school12 isolated database, retain its complete state."""
from pathlib import Path
from types import SimpleNamespace
import sys,json,tarfile
ROOT=next(p for p in Path(__file__).resolve().parents if (p/'CHARTER.md').exists());sys.path.insert(0,str(ROOT/'src/cli/tools/acceptance'))
from school_tuition_and_miscellaneous_fees_exemption_acceptance import LocalSql,save,sha
b=ROOT/'src/cli/.local/school12-normalization';out=b/'db-baseline';out.mkdir(exist_ok=False)
a=SimpleNamespace(output=out,settings=ROOT/'src/cli/.local/udb-acceptance-school12-20261006/appsettings.local.json',endpoint='127.0.0.1,14376',database='IPWEB_SCHOOL12_20261006',container='udb-acceptance-school12-20261006');sql=LocalSql(a);assert sql.container=='a6210410e06b9bcadd939ae9099706daade760437769491a9e0a20539feb3fae';x=sql.state();assert len(x['rows'])==4351 and x['sequence']==4351;historical=ROOT/'src/cli/docs/school/report-migration/tuition-and-miscellaneous-fees-exemption/evidence/school12-evidence.tar.gz'
with tarfile.open(historical) as archive:assert x==json.loads(archive.extractfile('acceptance/final-state.json').read())
save(out/'state.json',x)
for k,t in [('university','SYS_B_UNIVERSITY'),('master','SYS_RPT_MST')]:save(out/(k+'-reference.json'),sql.execute(f'SELECT * FROM {t} FOR JSON PATH,INCLUDE_NULL_VALUES',True))
facts=json.loads((ROOT/'src/cli/docs/school/report-migration/tuition-and-miscellaneous-fees-exemption/source-facts-2026-10-06.json').read_text());save(out/'scope.json',dict(endpoint=a.endpoint,database=a.database,sourceSha256=[f['sha256']for f in facts]));save(out/'receipt.json',dict(status='PASS',rows=4351,sequence=4351,containerId=sql.container,historicalEqual=True,stateSha256=sha(out/'state.json'),readonly=True))
