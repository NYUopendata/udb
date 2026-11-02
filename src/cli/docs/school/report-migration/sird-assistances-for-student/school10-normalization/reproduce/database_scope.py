"""New isolated database materialization; existing correction database stays readonly."""
from pathlib import Path
from types import SimpleNamespace
import sys,json,hashlib
ROOT=next(p for p in Path(__file__).resolve().parents if (p/'CHARTER.md').exists());sys.path.insert(0,str(ROOT/'src/cli/tools/acceptance'))
from school_sird_assistances_acceptance import LocalSql,save,sha
B=ROOT/'src/cli/.local/school10-normalization';OLD='IPWEB_SCHOOL1011_CORRECTION_20261006';NEW='IPWEB_SCHOOL1011_SCHOOL10_FIXED_20261006';CONTAINER='udb-acceptance-school1011-correction-20261006';ID='9162c26e934a2f34f50a69086be98a8269feb0c116397a05782155ef7ca53e56'
action=sys.argv[1];out=B/({'snapshot':'old-db-baseline','apply':'db-apply','post':'old-db-after'}[action]);out.mkdir(exist_ok=False)
settings=ROOT/'src/cli/.local/udb-acceptance-school1011-correction-20261006/appsettings.local.json';args=SimpleNamespace(output=out,settings=settings,endpoint='127.0.0.1,14382',database=OLD,container=CONTAINER);sql=LocalSql(args);assert sql.container==ID

def state():
 result=sql.state();result['identity']=sql.execute("SELECT CONVERT(bigint,last_value) v FROM sys.identity_columns WHERE object_id=OBJECT_ID('dbo.SIRD_ASSISTANCES_FOR_STUDENT') FOR JSON PATH",True)[0]['v'];return result
before=state();save(out/'old-state-before.json',before)
if action in ('snapshot','post'):
 if action=='post':assert before==json.loads((B/'old-db-baseline/old-state-before.json').read_text())
 assert len(before['rows'])==1701 and before['sequence']==1701 and before['identity']==4911
 for name,table in [('university','SYS_B_UNIVERSITY'),('master','SYS_RPT_MST')]:save(out/(name+'-reference.json'),sql.execute(f'SELECT * FROM dbo.{table} FOR JSON PATH,INCLUDE_NULL_VALUES',True))
 save(out/'scope.json',dict(containerId=ID,endpoint=args.endpoint,database=OLD,newDatabase=NEW,rows=len(before['rows']),sequence=before['sequence'],identity=before['identity'],oldStateSha256=sha(out/'old-state-before.json'),readonly=True))
elif action=='apply':
 assert json.loads((B/'old-db-baseline/old-state-before.json').read_text())==before
 render=B/'db-render';scope=json.loads((render/'scope.json').read_text());assert scope['database']==NEW and scope['oldDatabase']==OLD and scope['containerId']==ID
 for name,digest in scope['files'].items():assert sha(render/name)==digest
 assert not sql.execute(f"SELECT name FROM sys.databases WHERE name='{NEW}' FOR JSON PATH",True)
 for name in ['00-create-database.sql','01-shared-reference-schema.sql','02-slice-target-schema.sql','03-reference-seed.sql','90-verify-bootstrap.sql']:sql.execute((render/name).read_text())
 after=state();save(out/'old-state-after.json',after);assert before==after
 data=json.loads(settings.read_text());connection=data['ConnectionStrings']['HEIP_Conn_Test'];data['ConnectionStrings']['HEIP_Conn_Test']=connection.replace('Database='+OLD,'Database='+NEW);newsettings=B/'appsettings.isolated.local.json';newsettings.write_text(json.dumps(data));newsettings.chmod(0o600)
 save(out/'receipt.json',dict(status='PASS',newDatabase=NEW,oldDatabase=OLD,oldDatabaseUnchanged=True,sqlHashes=scope['files'],containerId=ID))
else:raise ValueError('snapshot or apply')
