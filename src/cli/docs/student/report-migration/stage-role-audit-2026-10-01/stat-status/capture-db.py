"""Read-only complete target and actual schema capture; SQLCMDPASSWORD comes from environment."""
from pathlib import Path
import argparse, json, os, re, subprocess
p=argparse.ArgumentParser();p.add_argument('--database',required=True);p.add_argument('--kind',choices=['suspend','dropout'],required=True);p.add_argument('--output',type=Path,required=True);p.add_argument('--server',default='127.0.0.1,14336');p.add_argument('--user',default='sa');a=p.parse_args();assert re.fullmatch(r'[A-Za-z0-9_]+',a.database)
assert os.environ.get('SQLCMDPASSWORD')
a.output.mkdir(parents=True,exist_ok=True)
detail='STAT_SUSPEND_STUDENT_STATISTICS' if a.kind=='suspend' else 'STAT_DROP_OUT_STUDENT_STATISTICS';university='STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS' if a.kind=='suspend' else 'STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS'
def capture(sql,name):
 raw=a.output/(name+'.sqlcmd');dest=a.output/(name+'.json')
 with raw.open('w') as f:
  r=subprocess.run(['sqlcmd','-S',a.server,'-U',a.user,'-C','-b','-d',a.database,'-h','-1','-y','0','-Q','SET NOCOUNT ON; '+sql],stdout=f,stderr=subprocess.PIPE,text=True);assert r.returncode==0,r.stderr
 with raw.open() as src,dest.open('w') as output:
  for line in src:output.write(line.rstrip('\r\n'))
 return dest
metadata=json.loads(capture(f"SELECT DB_NAME() AS [database], (SELECT COUNT_BIG(*) FROM {detail}) AS detailRows, (SELECT COUNT_BIG(*) FROM {university}) AS universityRows, (SELECT NOW_VALUE FROM SYS_SEQ WHERE ID='SEQ_RPT') AS sequenceValue FOR JSON PATH, WITHOUT_ARRAY_WRAPPER",'metadata').read_text());assert metadata['database']==a.database
for label,table in [('detail',detail),('university',university)]:
 capture(f'SELECT * FROM {table} ORDER BY RPT_SEQ FOR JSON PATH, INCLUDE_NULL_VALUES',label)
 capture(f"SELECT c.name AS name,t.name AS sqlType,c.max_length AS maxLength,c.precision AS precision,c.scale AS scale,c.is_nullable AS nullable FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id WHERE c.object_id=OBJECT_ID('dbo.{table}') ORDER BY c.column_id FOR JSON PATH",label+'-schema')
print(json.dumps(metadata))
