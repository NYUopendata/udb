"""Run migration upgrade/rollback tests on the disposable empty database; drop it only after a passing run."""
import sys,os,subprocess,json
sys.path.insert(0,'external/as-is-candidates/verification/local-db')
import manage
info=manage.guard(manage.inspect());manage.endpoint();secret=manage.credentials()
print(json.dumps({k:v for k,v in manage.empty_create().items() if k!='environment'}),flush=True)
def quote(v):return '"'+v.replace('"','""')+'"'
connection='Server=127.0.0.1,14339;Database='+manage.EMPTY+';User ID='+quote(secret['username'])+';Password='+quote(secret['password'])+';Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;Application Name=VerificationSqlTests'
env=dict(os.environ,VERIFICATION_SQL_CONNECTION=connection,VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
rc=subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj','--no-build','--logger','console;verbosity=normal','--filter','FullyQualifiedName~MigrationTests'],env=env).returncode
if rc==0:
    print(json.dumps(manage.empty_drop()),flush=True)
else:
    print(json.dumps({'status':'RETAINED_FOR_DIAGNOSIS','database':manage.EMPTY,'next':'inspect, then manage.py empty-drop'}),flush=True)
sys.exit(rc)
