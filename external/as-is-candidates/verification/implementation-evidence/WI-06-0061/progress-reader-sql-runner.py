import sys,os,subprocess
sys.path.insert(0,'external/as-is-candidates/verification/local-db')
import manage
info=manage.guard(manage.inspect());manage.endpoint();secret=manage.credentials()
def quote(v):return '"'+v.replace('"','""')+'"'
connection='Server=127.0.0.1,14339;Database=VerificationMigration;User ID='+quote(secret['username'])+';Password='+quote(secret['password'])+';Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;Application Name=VerificationSqlTests'
env=dict(os.environ,VERIFICATION_SQL_CONNECTION=connection,VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
sys.exit(subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj','--no-build','--verbosity','quiet','--filter','FullyQualifiedName~SchoolProgress|FullyQualifiedName~Applicability|FullyQualifiedName~Reminder|FullyQualifiedName~PreUploadCheckCommandTests.Unlock_|FullyQualifiedName~PreUploadCheckCommandTests.Delete_|FullyQualifiedName~PreUploadCheckCommandTests.Deleting_|FullyQualifiedName~PreUploadCheckCommandTests.Failed_content_cleanup_|FullyQualifiedName~PreUploadCheckCommandTests.Pending_http_delete_|FullyQualifiedName~PreUploadCheckCommandTests.Admin_unlock_|FullyQualifiedName~PreUploadCheckCommandTests.Concurrent_same_unlock_|FullyQualifiedName~InitialSchoolAssignmentSqlTests.Native_|FullyQualifiedName~InitialSchoolAssignmentSqlTests.Known_empty_|FullyQualifiedName~InitialSchoolAssignmentSqlTests.Unknown_or_submitted_|FullyQualifiedName~InitialSchoolAssignmentSqlTests.Legacy_or_submitted_'],env=env).returncode)
