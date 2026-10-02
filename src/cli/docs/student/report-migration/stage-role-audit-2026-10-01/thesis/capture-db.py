"""Read-only full thesis target/schema/sequence export; no import/reset capability."""
from pathlib import Path
import argparse,json,os,re,subprocess
p=argparse.ArgumentParser();p.add_argument('--database',required=True);p.add_argument('--workdir',type=Path,required=True);p.add_argument('--phase',required=True);a=p.parse_args()
assert re.fullmatch(r'IPWEB_[A-Z0-9_]+',a.database)
assert re.fullmatch(r'[a-z0-9-]+',a.phase)
assert os.environ.get('SQLCMDPASSWORD'), 'SQLCMDPASSWORD environment is required'
tables=['GRAUDATEDMASTERANDDOCTORATETHESISMASTER','GRAUDATEDMASTERANDDOCTORATETHESISDETAIL']
def read(sql):
    r=subprocess.run(['sqlcmd','-S','127.0.0.1,14336','-U','sa','-C','-b','-d',a.database,'-h','-1','-y','0','-Q','SET NOCOUNT ON; '+sql],text=True,capture_output=True,check=True)
    value=''.join(r.stdout.splitlines()).strip();json.loads(value);return value+'\n'
a.workdir.mkdir(exist_ok=True,parents=True)
for tag,table in zip(['master','detail'],tables):
    (a.workdir/f'{a.phase}-{tag}-db.json').write_text(read(f'SELECT * FROM {table} ORDER BY RptSeq FOR JSON PATH,INCLUDE_NULL_VALUES'))
    (a.workdir/f'{a.phase}-{tag}-schema.json').write_text(read(f"SELECT c.name,t.name AS sql_type,c.max_length,c.is_nullable,c.precision,c.scale FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('{table}') ORDER BY c.column_id FOR JSON PATH"))
(a.workdir/f'{a.phase}-metadata.json').write_text(read(f"SELECT (SELECT COUNT_BIG(*) FROM {tables[0]}) AS masters,(SELECT COUNT_BIG(*) FROM {tables[1]}) AS details,(SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT') AS sequence FOR JSON PATH,WITHOUT_ARRAY_WRAPPER"))
print(json.dumps({'phase':a.phase,'tables':2,'mode':'readonly'}))
