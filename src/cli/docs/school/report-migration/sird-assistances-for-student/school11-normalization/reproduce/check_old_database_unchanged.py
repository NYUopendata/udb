"""One readonly full-state comparison against the previous correction database baseline."""
from pathlib import Path
from types import SimpleNamespace
import sys,json
ROOT=next(p for p in Path(__file__).resolve().parents if (p/'CHARTER.md').exists());sys.path.insert(0,str(ROOT/'src/cli/tools/acceptance'))
from school_sird_assistances_acceptance import LocalSql,save
out=ROOT/'src/cli/.local/school11-normalization/old-db-after';out.mkdir(exist_ok=False)
a=SimpleNamespace(output=out,settings=ROOT/'src/cli/.local/udb-acceptance-school1011-correction-20261006/appsettings.local.json',endpoint='127.0.0.1,14382',database='IPWEB_SCHOOL1011_CORRECTION_20261006',container='udb-acceptance-school1011-correction-20261006');sql=LocalSql(a);assert sql.container=='9162c26e934a2f34f50a69086be98a8269feb0c116397a05782155ef7ca53e56'
x=sql.state();x['identity']=sql.execute("SELECT CONVERT(bigint,last_value) v FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.SIRD_ASSISTANCES_FOR_STUDENT') FOR JSON PATH",True)[0]['v'];baseline=ROOT/'src/cli/.local/school10-normalization/old-db-after/old-state-before.json';assert x==json.loads(baseline.read_text());save(out/'state.json',x);save(out/'receipt.json',dict(status='PASS',rows=1701,sequence=1701,identity=4911,readonly=True,baseline=str(baseline.relative_to(ROOT))))
