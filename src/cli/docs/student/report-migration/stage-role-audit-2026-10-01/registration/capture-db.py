"""Readonly three registration tables, schema and SYS_SEQ snapshot; no import/reset."""
from pathlib import Path
import argparse,json,os,re,subprocess
p=argparse.ArgumentParser();p.add_argument('--database',required=True);p.add_argument('--workdir',type=Path,required=True);p.add_argument('--phase',required=True);a=p.parse_args()
assert re.fullmatch(r'IPWEB_[A-Z0-9_]+',a.database)
assert re.fullmatch(r'[a-z0-9-]+',a.phase)
assert os.environ.get('SQLCMDPASSWORD'), 'SQLCMDPASSWORD environment is required'
tables=['STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS', 'STAT_SYSTEM_REGISTRATION_RATE_STATISTICS', 'STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS']
tags=['department', 'system', 'university']
def read(sql):
    r=subprocess.run(['sqlcmd','-S','127.0.0.1,14336','-U','sa','-C','-b','-d',a.database,'-h','-1','-y','0','-Q','SET NOCOUNT ON; '+sql],text=True,capture_output=True,check=True)
    value=''.join(r.stdout.splitlines()).strip();json.loads(value);return value+'\n'
a.workdir.mkdir(exist_ok=True,parents=True)
for tag,table in zip(tags,tables):
    (a.workdir/f'{a.phase}-{tag}-db.json').write_text(read(f'SELECT * FROM {table} ORDER BY rpt_seq FOR JSON PATH,INCLUDE_NULL_VALUES'))
    (a.workdir/f'{a.phase}-{tag}-schema.json').write_text(read(f"SELECT c.name,t.name AS sql_type,c.max_length,c.is_nullable,c.precision,c.scale FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('{table}') ORDER BY c.column_id FOR JSON PATH"))
(a.workdir/f'{a.phase}-sequence.json').write_text(read('SELECT * FROM SYS_SEQ ORDER BY ID FOR JSON PATH,INCLUDE_NULL_VALUES'))
print(json.dumps({'phase':a.phase,'tables':3,'mode':'readonly'}))

(a.workdir/f'{a.phase}-periods.json').write_text(read('SELECT * FROM SYS_B_PERIOD ORDER BY RPT_SEQ FOR JSON PATH,INCLUDE_NULL_VALUES'))
