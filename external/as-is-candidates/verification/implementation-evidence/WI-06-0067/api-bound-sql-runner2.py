import sys,os,subprocess
sys.path.insert(0,'external/as-is-candidates/verification/local-db')
import manage
info=manage.guard(manage.inspect());manage.endpoint();secret=manage.credentials()
def quote(v):return '"'+v.replace('"','""')+'"'
connection='Server=127.0.0.1,14339;Database=VerificationMigration;User ID='+quote(secret['username'])+';Password='+quote(secret['password'])+';Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;Application Name=VerificationSqlTests'
env=dict(os.environ,VERIFICATION_SQL_CONNECTION=connection,VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
sys.exit(subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj','--no-build','--verbosity','quiet','--filter','(FullyQualifiedName~IP.Verification.Sql.Tests.BatchHostSqlTests.|FullyQualifiedName~IP.Verification.Sql.Tests.BatchOperationApiSqlTests.|FullyQualifiedName~IP.Verification.Sql.Tests.ConfigurationListHttpTests.|FullyQualifiedName~IP.Verification.Sql.Tests.InitialSchoolAssignmentSqlTests.|FullyQualifiedName~IP.Verification.Sql.Tests.PreUploadCheckCommandTests.|FullyQualifiedName~IP.Verification.Sql.Tests.ReportCheckReadSqlTests.|FullyQualifiedName~IP.Verification.Sql.Tests.ReportConfigHttpTests.|FullyQualifiedName~IP.Verification.Sql.Tests.SchoolProgressListSqlTests.|FullyQualifiedName~IP.Verification.Sql.Tests.SchoolProgressReadSqlTests.|FullyQualifiedName~IP.Verification.Sql.Tests.StageHttpTests.)&FullyQualifiedName!~BatchHost_','--logger','console;verbosity=normal','--logger','console;verbosity=normal'],env=env).returncode)
