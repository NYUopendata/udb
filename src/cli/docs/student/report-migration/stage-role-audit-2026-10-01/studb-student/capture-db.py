"""Readonly STUDB student statistics target, schema and SYS_SEQ snapshot; no import/reset."""
from pathlib import Path
import argparse,json,os,re,subprocess
p=argparse.ArgumentParser();p.add_argument('--database',required=True);p.add_argument('--workdir',type=Path,required=True);p.add_argument('--phase',required=True);a=p.parse_args()
assert re.fullmatch(r'IPWEB_[A-Z0-9_]+',a.database)
assert re.fullmatch(r'[a-z0-9-]+',a.phase)
assert os.environ.get('SQLCMDPASSWORD'), 'SQLCMDPASSWORD environment is required'
tables=['STUDB_STUDENT_STATISTICS']
tags=['student']
def read(sql):
    r=subprocess.run(['sqlcmd','-S','127.0.0.1,14336','-U','sa','-C','-b','-d',a.database,'-h','-1','-y','0','-Q','SET NOCOUNT ON; '+sql],text=True,capture_output=True,check=True)
    value=''.join(r.stdout.splitlines()).strip();json.loads(value);return value+'\n'
a.workdir.mkdir(exist_ok=True,parents=True)
for tag,table in zip(tags,tables):
    (a.workdir/f'{a.phase}-db.json').write_text(read(f'SELECT * FROM {table} ORDER BY rpt_seq FOR JSON PATH,INCLUDE_NULL_VALUES'))
    (a.workdir/f'{a.phase}-schema.json').write_text(read(f"SELECT c.name,t.name AS sql_type,c.max_length,c.is_nullable,c.precision,c.scale FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('{table}') ORDER BY c.column_id FOR JSON PATH"))
(a.workdir/f'{a.phase}-sequence.json').write_text(read('SELECT * FROM SYS_SEQ ORDER BY ID FOR JSON PATH,INCLUDE_NULL_VALUES'))
print(json.dumps({'phase':a.phase,'tables':1,'mode':'readonly'}))

(a.workdir/f'{a.phase}-master.json').write_text(read('SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY FOR JSON PATH,INCLUDE_NULL_VALUES'))
(a.workdir/f'{a.phase}-schools.json').write_text(read('SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID FOR JSON PATH,INCLUDE_NULL_VALUES'))


(a.workdir/f'{a.phase}-school-schema.json').write_text(read("SELECT c.name,t.name AS sql_type,c.max_length,c.is_nullable,c.precision,c.scale FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('SYS_B_UNIVERSITY') ORDER BY c.column_id FOR JSON PATH"))
(a.workdir/f'{a.phase}-school-primary-key.json').write_text(read("SELECT kc.name,kc.type_desc,i.type_desc AS index_type,ic.key_ordinal,c.name AS column_name,ic.is_descending_key FROM sys.key_constraints kc JOIN sys.indexes i ON kc.parent_object_id=i.object_id AND kc.unique_index_id=i.index_id JOIN sys.index_columns ic ON i.object_id=ic.object_id AND i.index_id=ic.index_id JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE kc.parent_object_id=OBJECT_ID('SYS_B_UNIVERSITY') ORDER BY kc.name,ic.key_ordinal FOR JSON PATH"))
