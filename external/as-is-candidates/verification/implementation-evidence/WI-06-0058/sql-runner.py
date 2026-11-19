import sys,os,subprocess
sys.path.insert(0,'external/as-is-candidates/verification/local-db')
import manage
info=manage.guard(manage.inspect());manage.endpoint();secret=manage.credentials()
def quote(v):return '"'+v.replace('"','""')+'"'
connection='Server=127.0.0.1,14339;Database=VerificationMigration;User ID='+quote(secret['username'])+';Password='+quote(secret['password'])+';Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;Application Name=VerificationSqlTests'
env=dict(os.environ,VERIFICATION_SQL_CONNECTION=connection,VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
sys.exit(subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj','--no-build','--verbosity','quiet','--filter','FullyQualifiedName~StageRepositoryTests.Two_stages|FullyQualifiedName~StageRepositoryTests.Concurrent_different|FullyQualifiedName~StageRepositoryTests.Sql_failure|FullyQualifiedName~StageRepositoryTests.Expired_receipt|FullyQualifiedName~ReportConfigHttpTests.Real_close_http|FullyQualifiedName~ReportConfigHttpTests.Duplicate_http_request|FullyQualifiedName~ReportConfigHttpTests.Real_sql_failure|FullyQualifiedName~ReportConfigUpdateSqlTests.Create_update_close'],env=env).returncode)
