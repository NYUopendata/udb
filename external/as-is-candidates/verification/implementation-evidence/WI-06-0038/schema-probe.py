import sys,importlib,re,json,uuid
from pathlib import Path
from contextlib import closing
sys.path.insert(0,'external/as-is-candidates/verification/local-db')
base=importlib.import_module('legacy-consolidated')
upgrade=importlib.import_module('legacy-form-config-upgrade')
sql=Path('external/as-is-candidates/verification/local-db/legacy-form-config.sql').read_text()
seed="""INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY) VALUES(%s,1,%s,N'First',%s,N'Processing',N'Y',N'2026/11/19 00:00:00',N'WI06',1)"""
before=base.verify()
with closing(base.connect()) as c:
 c.autocommit(False);q=c.cursor();key=uuid.uuid4().hex[:12]
 try:
  q.execute(seed,(key,key,key))
  for batch in re.split(r'(?im)^GO\s*$',sql):
   if batch.strip():q.execute(batch)
  q.execute('SELECT RESOURCE_ID,CREATED_AT_UTC,UPDATED_AT_UTC,DISPLAY_ORDER,QA_OPENDATA_STAT_SERIAL_KEY FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s',(key,))
  assert q.fetchone()==('l'+key.encode('utf-16le').hex(),None,None,None,1)
  q.execute('INSERT dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG(QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,TRX_MODE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,LOCAL_HOST_IP,LOCAL_HOST_NAME,RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC) SELECT QA_OPENDATA_STAT_KEY,QA_OPENDATA_STAT_SERIAL_KEY,PERIOD_KEY,SECTION,FORM_KEY,CHECK_STATUS,ACTIVE,\'Update\',TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,\'\',\'\',RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s',(key,))
  q.execute('SELECT RESOURCE_ID FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM_LOG WHERE QA_OPENDATA_STAT_KEY=%s',(key,));assert q.fetchone()[0]=='l'+key.encode('utf-16le').hex()
  q.execute(";THROW 51038,'planned feature rollback',1")
 except Exception as error:
  if not error.args or error.args[0]!=51038:raise
 finally:c.rollback()
assert base.verify()['schema_sha256']==before['schema_sha256']
first=upgrade.apply();second=upgrade.apply();assert first['status']=='APPLIED';assert second['status']=='ALREADY_APPLIED'
with closing(base.connect()) as c:
 c.autocommit(False);q=c.cursor();key=uuid.uuid4().hex[:12]
 try:
  q.execute(seed,(key,key,key))
  q.execute('UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM SET RESOURCE_ID=%s,DISPLAY_ORDER=17 WHERE QA_OPENDATA_STAT_KEY=%s',('a'*63,key))
  q.execute('SELECT RESOURCE_ID,DISPLAY_ORDER,CREATED_AT_UTC,UPDATED_AT_UTC FROM dbo.QA_OPENDATA_STAT_AUDIT_FORM WHERE QA_OPENDATA_STAT_KEY=%s',(key,));row=q.fetchone();assert row[0]=='a'*63 and row[1]==17 and row[2] is not None and row[3] is not None
  other=uuid.uuid4().hex[:12];q.execute(seed,(other,key,other))
  q.execute('UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM SET RESOURCE_ID=%s WHERE QA_OPENDATA_STAT_KEY=%s',('a'*63,other))
  raise AssertionError('Duplicate resource was accepted')
 except Exception as error:
  if not error.args or error.args[0] not in (2601,2627):raise
 finally:c.rollback()
with closing(base.connect()) as c:
 c.autocommit(False);q=c.cursor();key=uuid.uuid4().hex[:12]
 try:
  q.execute(seed,(key,key,key))
  q.execute('UPDATE dbo.QA_OPENDATA_STAT_AUDIT_FORM SET RESOURCE_ID=%s WHERE QA_OPENDATA_STAT_KEY=%s',('invalid_id',key))
  raise AssertionError('Invalid resource identifier was accepted')
 except Exception as error:
  if not error.args or error.args[0]!=547:raise
 finally:c.rollback()
print(json.dumps(dict(rollback='PASS',legacy_name_and_unknown_times='PASS',log_snapshot_columns='PASS',resource63_and_defaults='PASS',duplicate_uk='PASS',invalid_identifier='PASS',apply=first,reapply=second,before=before,after=base.verify()),ensure_ascii=False,indent=2))
