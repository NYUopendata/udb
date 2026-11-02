"""Apply only the reviewed six missing synthetic universities; preserve all target state."""
from pathlib import Path
from types import SimpleNamespace
import sys,json
ROOT=next(p for p in Path(__file__).resolve().parents if (p/'CHARTER.md').exists());sys.path.insert(0,str(ROOT/'src/cli/tools/acceptance'))
from school_sird_assistances_acceptance import LocalSql,save,sha
B=ROOT/'src/cli/.local/school11-normalization';out=B/'db-apply';out.mkdir(exist_ok=False)
a=SimpleNamespace(output=out,settings=ROOT/'src/cli/.local/school10-normalization/appsettings.isolated.local.json',endpoint='127.0.0.1,14382',database='IPWEB_SCHOOL1011_SCHOOL10_FIXED_20261006',container='udb-acceptance-school1011-correction-20261006');sql=LocalSql(a);assert sql.container=='9162c26e934a2f34f50a69086be98a8269feb0c116397a05782155ef7ca53e56'
def state():
 x=sql.state();x['identity']=sql.execute("SELECT CONVERT(bigint,last_value) v FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.SIRD_ASSISTANCES_FOR_STUDENT') FOR JSON PATH",True)[0]['v'];return x
before=state();assert before==json.loads((B/'db-baseline/state.json').read_text());save(out/'state-before.json',before)
query='SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES';refs=sql.execute(query,True);assert refs==json.loads((B/'db-baseline/university-reference.json').read_text());save(out/'references-before.json',refs)
render=B/'db-render';scope=json.loads((render/'scope.json').read_text());assert scope['database']==a.database and scope['endpoint']==a.endpoint and scope['containerId']==sql.container and scope['baselineSHA256']==sha(B/'db-baseline/state.json')
p=render/'01-add-missing-universities.sql';assert sha(p)==scope['files'][p.name]=='d5a8fff6c678cf3864e704d3bab9bf8906493f000f1c893d98e235cfa435a9b3';sql.execute(p.read_text())
after=state();assert after==before;save(out/'state-after.json',after);new=sql.execute(query,True);save(out/'references-after.json',new);assert all(x in new for x in refs) and len(new)==len(refs)+6;assert {x['UNIVERSITY_ID'] for x in new}-{x['UNIVERSITY_ID'] for x in refs}==set(scope['missingUniversities']);save(out/'receipt.json',dict(status='PASS',onlyMissingReferencesAdded=6,targetFullStateUnchanged=True,sqlSHA256=sha(p)))
