"""Read-only foreign target JSONL, full schema, SYS_SEQ, school/master snapshots."""
from pathlib import Path
import argparse, json, os, re, subprocess
p = argparse.ArgumentParser()
p.add_argument('--database', required=True)
p.add_argument('--workdir', type=Path, required=True)
p.add_argument('--phase', required=True)
a = p.parse_args()
assert re.fullmatch(r'IPWEB_[A-Z0-9_]+', a.database)
assert re.fullmatch(r'[a-z0-9-]+', a.phase)
assert os.environ.get('SQLCMDPASSWORD'), 'SQLCMDPASSWORD environment is required'
a.workdir.mkdir(exist_ok=True, parents=True)
args = ['sqlcmd', '-S', '127.0.0.1,14336', '-U', 'sa', '-C', '-b', '-d', a.database, '-h', '-1', '-y', '0', '-w', '65535', '-Q']
def read(sql):
    r = subprocess.run(args + ['SET NOCOUNT ON; ' + sql], text=True, capture_output=True, check=True)
    value = ''.join(r.stdout.splitlines()).strip()
    json.loads(value)
    return value + '\n'
with (a.workdir / f'{a.phase}-db.jsonl').open('w') as stream:
    subprocess.run(args + ['SET NOCOUNT ON; SELECT (SELECT t.* FOR JSON PATH,INCLUDE_NULL_VALUES,WITHOUT_ARRAY_WRAPPER) FROM STAT_FOREIGN_STUDENT_STATISTICS t ORDER BY RPT_SEQ'], text=True, stdout=stream, stderr=subprocess.PIPE, check=True)
for name, sql in {
    'schema': "SELECT c.name,t.name AS sql_type,c.max_length,c.is_nullable,c.precision,c.scale FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('STAT_FOREIGN_STUDENT_STATISTICS') ORDER BY c.column_id",
    'sequence': 'SELECT * FROM SYS_SEQ ORDER BY ID',
    'schools': 'SELECT * FROM SYS_B_UNIVERSITY ORDER BY UNIVERSITY_ID',
    'master': 'SELECT * FROM SYS_RPT_MST ORDER BY RPT_MST_KEY',
}.items():
    (a.workdir / f'{a.phase}-{name}.json').write_text(read(sql + ' FOR JSON PATH,INCLUDE_NULL_VALUES'))
print(json.dumps({'phase': a.phase, 'tables': 1, 'mode': 'readonly', 'targetFormat': 'jsonl'}))
