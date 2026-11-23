import sys,os,subprocess
sys.path.insert(0,'external/as-is-candidates/verification/local-db')
import manage
info=manage.guard(manage.inspect());manage.endpoint();secret=manage.credentials()
def quote(v):return '"'+v.replace('"','""')+'"'
connection='Server=127.0.0.1,14339;Database=VerificationMigration;User ID='+quote(secret['username'])+';Password='+quote(secret['password'])+';Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;Application Name=VerificationSqlTests'
env=dict(os.environ,VERIFICATION_SQL_CONNECTION=connection,VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
sys.exit(subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj','--no-build','--verbosity','quiet','--filter','FullyQualifiedName~LegacySqlReportRepositoryTests|FullyQualifiedName~PeriodCloseTests|FullyQualifiedName~ReportCheckReadSqlTests|FullyQualifiedName~ReportConfigCreationTests|FullyQualifiedName~ReportConfigHttpTests|FullyQualifiedName~ReportConfigUpdateSqlTests|FullyQualifiedName~ReportRepositoryTests|FullyQualifiedName~SchoolProgressReadSqlTests|FullyQualifiedName~StageRepositoryTests'],env=env).returncode)
