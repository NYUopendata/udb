import sys,os,subprocess
sys.path.insert(0,'external/as-is-candidates/verification/local-db')
import manage
info=manage.guard(manage.inspect());manage.endpoint();secret=manage.credentials()
def quote(v):return '"'+v.replace('"','""')+'"'
connection='Server=127.0.0.1,14339;Database=VerificationMigration;User ID='+quote(secret['username'])+';Password='+quote(secret['password'])+';Encrypt=True;TrustServerCertificate=True;Connect Timeout=5;Application Name=VerificationSqlTests'
env=dict(os.environ,VERIFICATION_SQL_CONNECTION=connection,VERIFICATION_SQL_MACHINE=info['Config']['Hostname'])
sys.exit(subprocess.run(['dotnet','test','src/verification/tests/IP.Verification.Sql.Tests/IP.Verification.Sql.Tests.csproj','--no-build','--verbosity','quiet','--filter','FullyQualifiedName~PreUploadCheckCommandTests.Signature_|FullyQualifiedName~PreUploadCheckCommandTests.Internal_history|FullyQualifiedName~InitialSchoolAssignmentSqlTests.Submission_history|FullyQualifiedName~PreUploadCheckCommandTests.Deleting_current_attachment|FullyQualifiedName~PreUploadCheckCommandTests.Failed_content_cleanup|FullyQualifiedName~PreUploadCheckCommandTests.Deleted_attachment_content|FullyQualifiedName~SignatureUploadJournalTests|FullyQualifiedName~PreUploadCheckCommandTests.UploadApplication_|FullyQualifiedName~PreUploadCheckCommandTests.UploadHttp_'],env=env).returncode)
