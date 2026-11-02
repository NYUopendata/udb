"""Read-only pin and full baseline; never resets identities or writes data."""
from pathlib import Path
from types import SimpleNamespace
import sys,json,subprocess
from decimal import Decimal
repo=Path(sys.argv[1]).resolve();out=Path(sys.argv[2]).resolve();out.mkdir(parents=True,exist_ok=False)
sys.path.insert(0,str(repo/'src/cli/tools/acceptance'))
from school_teacher_teaching_ratio_acceptance import LocalSql,save
args=SimpleNamespace(output=out,settings=repo/'src/cli/.local/udb-acceptance-school17-flatten-20261006/appsettings.local.json',endpoint='127.0.0.1,14384',database='IPWEB_SCHOOL17_FLATTEN_20261006',container='udb-acceptance-school17-flatten-20261006')
sql=LocalSql(args);assert sql.container=='4773eb165169b818d7ee359d60c49139274d1c2296281bf248a0fbab0b3b94c7'
state=sql.state();save(out/'state.json',state)
refs={t:sql.execute(f'SELECT * FROM dbo.{t} FOR JSON PATH,INCLUDE_NULL_VALUES',True) for t in ['SYS_B_UNIVERSITY','SYS_B_PERIOD','SYS_SEQ']};save(out/'references.json',refs)
schema=sql.execute("SELECT t.name table_name,c.column_id,c.name,TYPE_NAME(c.user_type_id) type_name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,c.collation_name FROM sys.tables t JOIN sys.columns c ON c.object_id=t.object_id WHERE t.name IN ('SIRD_REGULAR_ADJUNCT_TEACHER_RATIO','SIRD_REGULAR_COURSE_TEACHING_ALLOCATION','SYS_B_UNIVERSITY','SYS_B_PERIOD','SYS_SEQ') ORDER BY t.name,c.column_id FOR JSON PATH,INCLUDE_NULL_VALUES",True);save(out/'schema.json',schema)
historical=json.loads((repo/'src/cli/.local/school17-normalization/historical/sql-acceptance/final-state.json').read_text(),parse_float=Decimal)
assert state['rows']==historical['rows'],'Historical rows drift'
assert state['sequence']==historical['sequence']==0,'SEQ drift'
result={'containerId':sql.container,'endpoint':args.endpoint,'database':args.database,'rows':[len(x) for x in state['rows']],'sequence':state['sequence'],'identities':state['identities'],'historicalIdentities':historical['identities'],'historyRowsEqual':True,'identityEqual':state['identities']==historical['identities']};save(out/'result.json',result);print(json.dumps(result))
assert result['identityEqual'],'Identity baseline drift; preserve evidence and obtain root approval before any write.'
