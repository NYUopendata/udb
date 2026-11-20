"""Recover only the proven empty v18 remnant left by the v10 fault test."""
import sys,re,hashlib,json
from pathlib import Path
sys.path.insert(0,'external/as-is-candidates/verification/local-db')
import manage
manage.guard(manage.inspect());manage.endpoint()
source=Path('src/verification/src/IP.Verification.Infrastructure/SchemaMigrator.cs').read_text()
part=source[source.index('string[] queries ='):source.index('var content = new StringBuilder();')]
queries=re.findall(r'"(SELECT[^\n]+)"',part)
assert len(queries)==7
with manage.connect('VerificationMigration',admin=True) as connection:
 connection.autocommit(False);q=connection.cursor()
 try:
  q.execute("SELECT COUNT(*) FROM sys.dm_exec_requests WHERE database_id=DB_ID() AND session_id<>@@SPID");assert q.fetchone()[0]==0
  q.execute('SELECT MAX(Version) FROM verification.SchemaMigration');assert q.fetchone()[0]==10
  q.execute('SELECT COUNT(*) FROM verification.SchoolApplicabilityChange WITH(TABLOCKX,HOLDLOCK)');assert q.fetchone()[0]==0
  q.execute('SELECT SchemaHash FROM verification.SchemaMigration WHERE Version=10');expected=q.fetchone()[0]
  q.execute('DROP TABLE verification.SchoolApplicabilityChange')
  content=''
  for sql in queries:
   q.execute(sql);content+=''.join(row[0] for row in q.fetchall())+'\n'
  actual=hashlib.sha256(content.encode()).hexdigest().upper()
  assert actual==expected, 'Not the exact trusted v10 schema; rollback required'
  connection.commit()
  print(json.dumps({'status':'RESTORED_EXACT_V10','schema_hash':actual,'removed_empty_remnant':'SchoolApplicabilityChange','remaining_data':'PRESERVED','live_database':'NOT_ACCESSED'}))
 except Exception:
  connection.rollback();raise
